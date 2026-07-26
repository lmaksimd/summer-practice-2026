using System.IO;
using System.Linq;
using CommandLib;

namespace FileSystemCommands
{
    public class DirectorySizeCommand : ICommand
    {
        private readonly string _dirPath;
        
        public long ResultSize { get; private set; }

        public DirectorySizeCommand(string dirPath)
        {
            _dirPath = dirPath;
        }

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