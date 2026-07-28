using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task13
{
    public class StudentJsonManager
    {
        private readonly JsonSerializerOptions _options;

        public StudentJsonManager()
        {
            _options = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true
            };
            _options.Converters.Add(new CustomDateConverter());
        }

        public void SaveToFile(Student student, string filePath)
        {
            string json = JsonSerializer.Serialize(student, _options);
            File.WriteAllText(filePath, json);
        }

        public Student LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл JSON не найден.");

            string json = File.ReadAllText(filePath);
            var student = JsonSerializer.Deserialize<Student>(json, _options);

            ValidateStudent(student);
            return student!;
        }

        private void ValidateStudent(Student? student)
        {
            if (student == null)
                throw new InvalidOperationException("Ошибка десериализации: объект пуст.");

            if (string.IsNullOrWhiteSpace(student.FirstName))
                throw new InvalidDataException("Некорректные данные: Имя студента не может быть пустым.");

            if (string.IsNullOrWhiteSpace(student.LastName))
                throw new InvalidDataException("Некорректные данные: Фамилия студента не может быть пустой.");

            if (student.Grades != null)
            {
                foreach (var subject in student.Grades)
                {
                    if (subject.Grade < 2 || subject.Grade > 5)
                        throw new InvalidDataException($"Некорректная оценка по предмету {subject.Name}. Оценка должна быть от 2 до 5.");
                }
            }
        }
    }
}