using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MovieOption
{
    public static class DatabaseHelper
    {
        public static bool RegisterUser(string username, string password)
        {
            try
            {
                Console.WriteLine("DatabaseHelper.RegisterUser - начало");

                using (var context = new CinemaEntities1())
                {
                    Console.WriteLine("Контекст создан");
                    Console.WriteLine($"Проверяем пользователя: {username}");
                    bool userExists = context.Users.Any(u => u.Username == username);
                    Console.WriteLine($"Пользователь существует: {userExists}");

                    if (userExists)
                    {
                        return false;
                    }

                    string userId = "USER" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    Console.WriteLine($"Создаем пользователя с ID: {userId}");

                    var newUser = new Users
                    {
                        UserId = userId,
                        Username = username,
                        UserPassword = password,
                        PasswordHash = HashPassword(password)
                    };

                    Console.WriteLine("Добавляем пользователя в контекст");
                    context.Users.Add(newUser);

                    Console.WriteLine("Сохраняем изменения");
                    int result = context.SaveChanges();
                    Console.WriteLine($"Сохранено записей: {result}");

                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ОШИБКА В DatabaseHelper: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        public static bool ValidateUser(string username, string password)
        {
            try
            {
                using (var context = new CinemaEntities1())
                {
                    var user = context.Users.FirstOrDefault(u => u.Username == username);
                    if (user != null && user.PasswordHash != null)
                    {
                        byte[] inputHash = HashPassword(password);
                        return CompareHashes(user.PasswordHash, inputHash);
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка авторизации: {ex.Message}");
                return false;
            }
        }

        private static byte[] HashPassword(string password)
        {
            using (System.Security.Cryptography.SHA256 sha256 = System.Security.Cryptography.SHA256.Create())
            {
                return sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }

        private static bool CompareHashes(byte[] hash1, byte[] hash2)
        {
            if (hash1.Length != hash2.Length) return false;
            for (int i = 0; i < hash1.Length; i++)
            {
                if (hash1[i] != hash2[i]) return false;
            }
            return true;
        }

    }
}
