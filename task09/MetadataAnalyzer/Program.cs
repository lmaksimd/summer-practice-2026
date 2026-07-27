using System;
using System.Linq;
using System.Reflection;

namespace MetadataAnalyzer
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Ошибка: Укажите путь к DLL-библиотеке в качестве аргумента командной строки.");
                return;
            }

            string dllPath = args[0];

            try
            {
                Assembly assembly = Assembly.LoadFrom(dllPath);
                Console.WriteLine($"\n=== Метаданные библиотеки: {assembly.GetName().Name} ===\n");

                foreach (Type type in assembly.GetTypes())
                {
                    if (!type.IsClass) continue;

                    Console.WriteLine($"Класс: {type.FullName}");

                    var classAttributes = type.GetCustomAttributes();
                    if (classAttributes.Any())
                    {
                        Console.WriteLine("  Атрибуты:");
                        foreach (var attr in classAttributes)
                        {
                            Console.WriteLine($"    - {attr.GetType().Name}");
                        }
                    }

                    Console.WriteLine("  Конструкторы:");
                    foreach (var ctor in type.GetConstructors())
                    {
                        var parameters = string.Join(", ", ctor.GetParameters()
                            .Select(p => $"{p.ParameterType.Name} {p.Name}"));
                        Console.WriteLine($"    - {type.Name}({parameters})");
                    }

                    Console.WriteLine("  Методы:");
                    var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
                    foreach (var method in methods)
                    {
                        if (method.IsSpecialName) continue;

                        var parameters = string.Join(", ", method.GetParameters()
                            .Select(p => $"{p.ParameterType.Name} {p.Name}"));
                        Console.WriteLine($"    - {method.ReturnType.Name} {method.Name}({parameters})");
                    }
                    
                    Console.WriteLine(new string('-', 40));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка при анализе библиотеки: {ex.Message}");
            }
        }
    }
}