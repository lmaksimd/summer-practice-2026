using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CommandLib;

namespace CommandRunner
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Демонстрация динамической загрузки ===");

            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var projectDir = Path.GetFullPath(Path.Combine(basePath, "..", "..", "..", "..", "FileSystemCommands", "bin", "Debug"));
            
            if (!Directory.Exists(projectDir))
            {
                Console.WriteLine("Ошибка: Папка скомпилированного проекта не найдена. Убедитесь, что вы сделали 'dotnet build'.");
                return;
            }

            var dllPath = Directory.GetFiles(projectDir, "FileSystemCommands.dll", SearchOption.AllDirectories).FirstOrDefault();

            if (dllPath == null)
            {
                Console.WriteLine("Библиотека FileSystemCommands.dll не найдена.");
                return;
            }

            Console.WriteLine($"Загружаем библиотеку из: {dllPath}\n");
            Assembly assembly = Assembly.LoadFrom(dllPath);

            Type dirSizeCmdType = assembly.GetType("FileSystemCommands.DirectorySizeCommand");
            if (dirSizeCmdType != null)
            {
                object cmdObj = Activator.CreateInstance(dirSizeCmdType, basePath);
                if (cmdObj is ICommand command)
                {
                    command.Execute();
                    var resultSize = dirSizeCmdType.GetProperty("ResultSize")?.GetValue(cmdObj);
                    Console.WriteLine($"[DirectorySizeCommand] Размер каталога сборки: {resultSize} байт.");
                }
            }

            Type findFilesCmdType = assembly.GetType("FileSystemCommands.FindFilesCommand");
            if (findFilesCmdType != null)
            {
                object cmdObj = Activator.CreateInstance(findFilesCmdType, basePath, "*.dll");
                if (cmdObj is ICommand command)
                {
                    command.Execute();
                    var foundFiles = findFilesCmdType.GetProperty("FoundFiles")?.GetValue(cmdObj) as System.Collections.Generic.IEnumerable<string>;
                    Console.WriteLine($"[FindFilesCommand] Найдено .dll файлов в каталоге: {foundFiles?.Count()} шт.");
                }
            }
        }
    }
}