using System;
using System.Collections.Generic;
using System.IO;
using Task13;
using Xunit;

namespace Task13Tests
{
    public class JsonSerializationTests
    {
        [Fact]
        public void SaveAndLoad_ValidStudent_ShouldMatch()
        {
            var manager = new StudentJsonManager();
            var filePath = Path.GetTempFileName();
            var originalStudent = new Student
            {
                FirstName = "Петр",
                LastName = "Петров",
                BirthDate = new DateTime(2003, 10, 20),
                Grades = new List<Subject> { new Subject { Name = "Математика", Grade = 5 } }
            };

            try
            {
                manager.SaveToFile(originalStudent, filePath);
                var loadedStudent = manager.LoadFromFile(filePath);

                Assert.Equal(originalStudent.FirstName, loadedStudent.FirstName);
                Assert.Equal(originalStudent.BirthDate, loadedStudent.BirthDate);
                Assert.Single(loadedStudent.Grades);
                Assert.Equal(5, loadedStudent.Grades[0].Grade);
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        [Fact]
        public void LoadFromFile_InvalidGrade_ShouldThrowInvalidDataException()
        {
            var manager = new StudentJsonManager();
            var filePath = Path.GetTempFileName();
            
            string invalidJson = @"{ ""FirstName"": ""Алексей"", ""LastName"": ""Смирнов"", ""BirthDate"": ""2000-01-01"", ""Grades"": [ { ""Name"": ""Физика"", ""Grade"": 10 } ] }";
            File.WriteAllText(filePath, invalidJson);

            try
            {
                Assert.Throws<InvalidDataException>(() => manager.LoadFromFile(filePath));
            }
            finally
            {
                File.Delete(filePath);
            }
        }
    }
}