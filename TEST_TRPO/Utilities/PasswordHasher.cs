using System.Text;
using System.Security.Cryptography;

namespace TEST_TRPO.Utilities
{
    public class PasswordHasher
    {
        // Константы для PBKDF2
        private const int SaltSize = 16; // 128 бит
        private const int HashSize = 32; // 256 бит
        private const int Iterations = 10000; // Количество итераций

        /// <summary>
        /// Хеширует пароль с помощью PBKDF2 с случайной солью
        /// Формат результата: salt:hash (в hex)
        /// </summary>
        public static string HashPassword(string password)
        {
            // Генерируем случайную соль
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Создаём хеш с помощью PBKDF2 (Rfc2898DeriveBytes)
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                // Объединяем соль и хеш в одну строку: salt:hash
                return $"{BitConverter.ToString(salt).Replace("-", "").ToLower()}:{BitConverter.ToString(hash).Replace("-", "").ToLower()}";
            }
        }

        /// <summary>
        /// Проверяет пароль, извлекая соль из сохранённого хеша
        /// </summary>
        public static bool VerifyPassword(string inputPassword, string storedHash)
        {
            try
            {
                // Проверяем, что формат хеша правильный (соль:хеш)
                string[] parts = storedHash.Split(':');
                if (parts.Length != 2)
                {
                    // Старый формат (чистый SHA-256) - для обратной совместимости
                    string hashOfInput = ComputeSha256Hash(inputPassword);
                    return hashOfInput.Equals(storedHash, StringComparison.OrdinalIgnoreCase);
                }

                // Извлекаем соль и хеш
                byte[] salt = HexStringToBytes(parts[0]);
                byte[] storedHashBytes = HexStringToBytes(parts[1]);

                // Создаём хеш из введённого пароля с той же солью
                using (var pbkdf2 = new Rfc2898DeriveBytes(inputPassword, salt, Iterations, HashAlgorithmName.SHA256))
                {
                    byte[] hashBytes = pbkdf2.GetBytes(HashSize);

                    // Сравниваем хеши
                    return CryptographicOperations.FixedTimeEquals(hashBytes, storedHashBytes);
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Вычисляет SHA-256 хеш (для обратной совместимости со старыми паролями)
        /// </summary>
        private static string ComputeSha256Hash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashedBytes = sha256.ComputeHash(passwordBytes);
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }

        /// <summary>
        /// Преобразует hex-строку в массив байтов
        /// </summary>
        private static byte[] HexStringToBytes(string hex)
        {
            if (hex.Length % 2 != 0)
                throw new ArgumentException("Неверный формат hex-строки");

            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }
    }
}
