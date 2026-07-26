using System;
using System.Reflection;

namespace task07
{
    public static class ReflectionHelper
    {
        public static void PrintTypeInfo(Type type)
        {
            var classDisplayAttr = type.GetCustomAttribute<DisplayNameAttribute>();
            if (classDisplayAttr != null)
            {
                Console.WriteLine($"Отображаемое имя класса: {classDisplayAttr.DisplayName}");
            }

            var versionAttr = type.GetCustomAttribute<VersionAttribute>();
            if (versionAttr != null)
            {
                Console.WriteLine($"Версия класса: {versionAttr.Major}.{versionAttr.Minor}");
            }

            foreach (var prop in type.GetProperties())
            {
                var propAttr = prop.GetCustomAttribute<DisplayNameAttribute>();
                if (propAttr != null)
                {
                    Console.WriteLine($"- Свойство '{prop.Name}': {propAttr.DisplayName}");
                }
            }

            foreach (var method in type.GetMethods())
            {
                var methodAttr = method.GetCustomAttribute<DisplayNameAttribute>();
                if (methodAttr != null)
                {
                    Console.WriteLine($"- Метод '{method.Name}': {methodAttr.DisplayName}");
                }
            }
        }
    }
}