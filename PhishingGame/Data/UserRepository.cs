using System;
using System.Data.SQLite;
using System.Globalization;
using PhishingGame.Helpers;
using PhishingGame.Models;

namespace PhishingGame.Data
{
    public static class UserRepository
    {
        // Yeni kullanıcı ekler. Kullanıcı adı daha önce alınmışsa false döner.
        public static bool Register(string username, string password)
        {
            string salt = PasswordHasher.NewSalt();
            string hash = PasswordHasher.Hash(password, salt);

            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(
                "INSERT INTO Users(Username, PasswordHash, Salt, CreatedAt) VALUES(@u, @h, @s, @d)", connection))
            {
                command.Parameters.AddWithValue("@u", username);
                command.Parameters.AddWithValue("@h", hash);
                command.Parameters.AddWithValue("@s", salt);
                command.Parameters.AddWithValue("@d",
                    DateTime.Now.ToString(Database.DateFormat, CultureInfo.InvariantCulture));
                try
                {
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (SQLiteException ex) when (ex.ResultCode == SQLiteErrorCode.Constraint)
                {
                    return false;   // UNIQUE kuralı: bu kullanıcı adı zaten var
                }
            }
        }

        // Bilgiler doğruysa kullanıcıyı, yanlışsa null döndürür.
        // Kullanıcı adı ve şifrede büyük/küçük harf fark eder: Efe ile EFE ayrı kişilerdir.
        public static User Login(string username, string password)
        {
            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(
                "SELECT Id, Username, PasswordHash, Salt, UnlockedLevel, CreatedAt FROM Users WHERE Username = @u", connection))
            {
                command.Parameters.AddWithValue("@u", username);
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    // Girilen şifre aynı salt ile hash'lenip kayıtlı hash ile karşılaştırılır
                    string hash = PasswordHasher.Hash(password, reader["Salt"].ToString());
                    if (hash != reader["PasswordHash"].ToString()) return null;

                    return new User
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Username = reader["Username"].ToString(),
                        UnlockedLevel = Convert.ToInt32(reader["UnlockedLevel"]),
                        CreatedAt = DateTime.ParseExact(reader["CreatedAt"].ToString(),
                            Database.DateFormat, CultureInfo.InvariantCulture)
                    };
                }
            }
        }

        public static void UnlockLevel(int userId, int level)
        {
            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(
                "UPDATE Users SET UnlockedLevel = @l WHERE Id = @id AND UnlockedLevel < @l", connection))
            {
                command.Parameters.AddWithValue("@l", level);
                command.Parameters.AddWithValue("@id", userId);
                command.ExecuteNonQuery();
            }
        }
    }
}
