using System;
using System.Collections.Generic;
using System.IO;
using Task13;

namespace Task13Console
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Демонстрация сериализации JSON ===");
            
            var manager = new StudentJsonManager();
            string filePath = "student.json";

            var student = new Student
            {
                FirstName = "Иван",
                LastName = "Иванов",
                BirthDate = new DateTime(2005, 5, 15),
                Grades = null 
            };

            manager.SaveToFile(student, filePath);
            Console.WriteLine($"\nСтудент успешно сохранен в файл: {filePath}");
            Console.WriteLine("Содержимое файла:");
            Console.WriteLine(File.ReadAllText(filePath));

            var loadedStudent = manager.LoadFromFile(filePath);
            Console.WriteLine("\nСтудент успешно загружен из файла!");
            Console.WriteLine($"Имя: {loadedStudent.FirstName}");
            Console.WriteLine($"Фамилия: {loadedStudent.LastName}");
            Console.WriteLine($"Дата рождения: {loadedStudent.BirthDate:yyyy-MM-dd}");
        }
    }
}