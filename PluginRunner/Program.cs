using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CommandLib;

namespace PluginRunner
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Система загрузки плагинов (с учетом графа зависимостей) ===");

            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var repoDir = Path.GetFullPath(Path.Combine(basePath, "..", "..", "..", ".."));

            var dllFiles = Directory.GetFiles(repoDir, "*.dll", SearchOption.AllDirectories)
                .Where(p => p.Contains("bin") && !p.Contains("obj"))
                .ToList();

            var pluginTypes = new List<Type>();

            foreach (var dll in dllFiles)
            {
                try
                {
                    var assembly = Assembly.LoadFrom(dll);
                    var types = assembly.GetTypes()
                        .Where(t => t.IsClass && typeof(ICommand).IsAssignableFrom(t) && t.GetCustomAttribute<PluginLoadAttribute>() != null);
                    
                    pluginTypes.AddRange(types);
                }
                catch
                {
                }
            }

            if (!pluginTypes.Any())
            {
                Console.WriteLine("Плагины не найдены.");
                return;
            }

            var typeMap = pluginTypes.ToDictionary(t => t.Name, t => t);
            var sortedPlugins = new List<Type>();
            var visited = new HashSet<string>();
            var visiting = new HashSet<string>();

            void DFS(string typeName)
            {
                if (visited.Contains(typeName)) return;
                
                if (visiting.Contains(typeName))
                {
                    Console.WriteLine($"[Ошибка] Обнаружена циклическая зависимость в плагине: {typeName}");
                    return;
                }

                visiting.Add(typeName);

                if (typeMap.TryGetValue(typeName, out var type))
                {
                    var dependencies = type.GetCustomAttributes<PluginDependencyAttribute>();
                    foreach (var dep in dependencies)
                    {
                        DFS(dep.DependencyTypeName);
                    }
                    sortedPlugins.Add(type);
                }

                visiting.Remove(typeName);
                visited.Add(typeName);
            }

            foreach (var type in pluginTypes)
            {
                DFS(type.Name);
            }

            Console.WriteLine($"\nНайдено плагинов для выполнения: {sortedPlugins.Count}");
            Console.WriteLine(new string('-', 40));
            
            foreach (var type in sortedPlugins)
            {
                Console.WriteLine($"Инициализация экземпляра: {type.Name}");
                var command = Activator.CreateInstance(type) as ICommand;
                command?.Execute();
            }
            
            Console.WriteLine(new string('-', 40));
            Console.WriteLine("Все плагины успешно загружены и выполнены.");
        }
    }
}