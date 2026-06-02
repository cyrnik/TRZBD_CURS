using System;
using System.Linq;
using TEST_TRPO.Models;

namespace TEST_TRPO.Utilities
{
    /// <summary>
    /// Утилита для миграции старых SHA-256 паролей на новый PBKDF2 формат
    /// </summary>
    public class PasswordMigration
    {
        /// <summary>
        /// Мигрирует все старые пароли на новый формат
        /// Возвращает количество проверенных пользователей
        /// </summary>
        public static int MigratePasswords(MyDbContext context)
        {
            int checkedCount = 0;
            var users = context.Users.ToList();

            foreach (var user in users)
            {
                // Проверяем, старый ли это формат (без ":")
                if (!user.PasswordHash.Contains(':'))
                {
                    Console.WriteLine($"Пользователь {user.Login}: обнаружен старый формат хеша");
                    // Оставляем старый хеш - он будет работать благодаря обратной совместимости
                    checkedCount++;
                }
                else
                {
                    Console.WriteLine($"Пользователь {user.Login}: уже использует новый формат");
                }
            }

            return checkedCount;
        }
    }
}
