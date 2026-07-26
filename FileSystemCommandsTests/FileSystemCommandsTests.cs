using System.IO;
using System.Linq;
using Xunit;
using FileSystemCommands;

namespace FileSystemCommandsTests
{
    public class FileSystemCommandsTests
    {
        [Fact]
        public void DirectorySizeCommand_ShouldCalculateSize()
        {
            var testDir = Path.Combine(Path.GetTempPath(), "TestDirSize");
            Directory.CreateDirectory(testDir);
            
            var file1 = Path.Combine(testDir, "text1.txt");
            var file2 = Path.Combine(testDir, "text2.txt");
            
            File.WriteAllText(file1, "Hello");
            File.WriteAllText(file2, "World");
            
            long expectedSize = new FileInfo(file1).Length + new FileInfo(file2).Length;

            var command = new DirectorySizeCommand(testDir);
            
            command.Execute();

            Assert.Equal(expectedSize, command.ResultSize);

            Directory.Delete(testDir, true);
        }

        [Fact]
        public void FindFilesCommand_ShouldFindMatchingFiles()
        {
            var testDir = Path.Combine(Path.GetTempPath(), "TestDirFind");
            Directory.CreateDirectory(testDir);
            
            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "Text");
            File.WriteAllText(Path.Combine(testDir, "file2.log"), "Log");

            var command = new FindFilesCommand(testDir, "*.txt");
            
            command.Execute();

            Assert.Single(command.FoundFiles);
            Assert.Contains(Path.Combine(testDir, "file1.txt"), command.FoundFiles.ToList());

            Directory.Delete(testDir, true);
        }
    }
}