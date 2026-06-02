using System;
using TEST_TRPO.Utilities;

namespace TEST_TRPO.PasswordGenerator
{
    /// <summary>
    /// Утилита для генерации PBKDF2 хешей паролей
    /// Использование: dotnet run --project PasswordGenerator "ВашПароль123"
    /// </summary>
    class PasswordGeneratorProgram
    {
        static void RunGenerator(string[] args)
        {
            Console.WriteLine("=== Генератор PBKDF2 хешей для TEST_TRPO ===\n");

            if (args.Length == 0)
            {
                Console.WriteLine("Использование: dotnet run -- \"ВашПароль\"");
                Console.WriteLine("\nПримеры常见 паролей:");
                
                string[] commonPasswords = { "admin", "Admin123!", "user", "User123!", "test", "Test123!" };
                foreach (var pwd in commonPasswords)
                {
                    var hash = PasswordHasher.HashPassword(pwd);
                    Console.WriteLine($"\nПароль: {pwd}");
                    Console.WriteLine($"Хеш: {hash}");
                }
            }
            else
            {
                string password = args[0];
                string hash = PasswordHasher.HashPassword(password);
                
                Console.WriteLine($"Пароль: {password}");
                Console.WriteLine($"Хеш: {hash}");
                Console.WriteLine($"\nSQL для обновления:");
                Console.WriteLine($"UPDATE Users SET PASSWORD = '{hash}' WHERE LOGIN = '<LOGIN>';");
            }

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Скопируйте хеш и вставьте в БД");
        }
    }
}
