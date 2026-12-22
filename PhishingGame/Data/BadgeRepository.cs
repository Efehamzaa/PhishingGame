using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;

namespace PhishingGame.Data
{
    public static class BadgeRepository
    {
        // Rozeti ekler. Oyuncuda zaten varsa eklemez ve false döner.
        public static bool Add(int userId, string name)
        {
            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(
                "INSERT OR IGNORE INTO Badges(UserId, Name, EarnedAt) VALUES(@u, @n, @d)", connection))
            {
                command.Parameters.AddWithValue("@u", userId);
                command.Parameters.AddWithValue("@n", name);
                command.Parameters.AddWithValue("@d",
                    DateTime.Now.ToString(Database.DateFormat, CultureInfo.InvariantCulture));
                return command.ExecuteNonQuery() == 1;
            }
        }

        // Rozet adı -> kazanıldığı tarih
        public static Dictionary<string, DateTime> GetAll(int userId)
        {
            var badges = new Dictionary<string, DateTime>();
            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(
                "SELECT Name, EarnedAt FROM Badges WHERE UserId = @u", connection))
            {
                command.Parameters.AddWithValue("@u", userId);
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                        badges[reader["Name"].ToString()] = DateTime.ParseExact(reader["EarnedAt"].ToString(),
                            Database.DateFormat, CultureInfo.InvariantCulture);
            }
            return badges;
        }
    }
}
