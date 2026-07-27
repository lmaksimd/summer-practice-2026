using System.IO;
using System.Linq;
using CommandLib;

namespace FileSystemCommands
{
    [DisplayName("Команда вычисления размера каталога")]
    [Version(1, 0)]
    public class DirectorySizeCommand : ICommand
    {
        private readonly string _dirPath;
        
        [DisplayName("Результат вычисления (в байтах)")]
        public long ResultSize { get; private set; }

        public DirectorySizeCommand(string dirPath)
        {
            _dirPath = dirPath;
        }

        [DisplayName("Выполнить подсчет")]
        public void Execute()
        {
            if (Directory.Exists(_dirPath))
            {
                var dirInfo = new DirectoryInfo(_dirPath);
                ResultSize = dirInfo.EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
            }
            else
            {
                ResultSize = 0;
            }
        }
    }
}