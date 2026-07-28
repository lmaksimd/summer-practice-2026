using System.Collections.Generic;
using System.IO;
using System.Linq;
using CommandLib;

namespace FileSystemCommands
{
    public class FindFilesCommand : ICommand
    {
        private readonly string _dirPath;
        private readonly string _searchPattern;
        
        public IEnumerable<string> FoundFiles { get; private set; } = Enumerable.Empty<string>();

        public FindFilesCommand(string dirPath, string searchPattern)
        {
            _dirPath = dirPath;
            _searchPattern = searchPattern;
        }

        public void Execute()
        {
            if (Directory.Exists(_dirPath))
            {
                FoundFiles = Directory.EnumerateFiles(_dirPath, _searchPattern, SearchOption.AllDirectories).ToList();
            }
        }
    }
}