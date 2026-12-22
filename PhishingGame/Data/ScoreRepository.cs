using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using PhishingGame.Models;

namespace PhishingGame.Data
{
    public static class ScoreRepository
    {
        // Skoru ve cevapları birlikte kaydeder. Transaction sayesinde ya hepsi yazılır ya hiçbiri.
        public static void Save(int userId, GameResult result)
        {
            using (var connection = Database.Open())
            using (var transaction = connection.BeginTransaction())
            {
                long scoreId;
                using (var command = new SQLiteCommand(
                    "INSERT INTO Scores(UserId, Level, Score, Correct, Wrong, PlayedAt) VALUES(@u, @l, @s, @c, @w, @d)",
                    connection, transaction))
                {
                    command.Parameters.AddWithValue("@u", userId);
                    command.Parameters.AddWithValue("@l", result.Level);
                    command.Parameters.AddWithValue("@s", result.Score);
                    command.Parameters.AddWithValue("@c", result.Correct);
                    command.Parameters.AddWithValue("@w", result.Wrong);
                    command.Parameters.AddWithValue("@d",
                        result.PlayedAt.ToString(Database.DateFormat, CultureInfo.InvariantCulture));
                    command.ExecuteNonQuery();
                }

                // Az önce eklenen skorun Id'si, cevapları ona bağlamak için gerekli
                using (var command = new SQLiteCommand("SELECT last_insert_rowid()", connection, transaction))
                    scoreId = Convert.ToInt64(command.ExecuteScalar());

                foreach (Answer answer in result.Answers)
                {
                    using (var command = new SQLiteCommand(
                        "INSERT INTO Answers(ScoreId, Category, IsCorrect) VALUES(@s, @k, @c)", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@s", scoreId);
                        command.Parameters.AddWithValue("@k", answer.Category);
                        command.Parameters.AddWithValue("@c", answer.IsCorrect ? 1 : 0);
                        command.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
            }
        }

        // Oyun sayısı, en yüksek skor, toplam doğru ve yanlış
        public static PlayerSummary GetSummary(int userId)
        {
            // COALESCE: hiç oynamamış kullanıcıda NULL yerine 0 döner
            const string sql = @"SELECT COUNT(*) AS Oyun,
                                        COALESCE(MAX(Score), 0) AS EnIyi,
                                        COALESCE(SUM(Correct), 0) AS Dogru,
                                        COALESCE(SUM(Wrong), 0) AS Yanlis
                                 FROM Scores WHERE UserId = @u";
            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@u", userId);
                using (var reader = command.ExecuteReader())
                {
                    reader.Read();
                    return new PlayerSummary
                    {
                        GameCount = Convert.ToInt32(reader["Oyun"]),
                        BestScore = Convert.ToInt32(reader["EnIyi"]),
                        TotalCorrect = Convert.ToInt32(reader["Dogru"]),
                        TotalWrong = Convert.ToInt32(reader["Yanlis"])
                    };
                }
            }
        }

        // Oyuncunun tüm oyunları, en yenisi en başta
        public static List<GameResult> GetHistory(int userId)
        {
            var list = new List<GameResult>();
            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(
                "SELECT Level, Score, Correct, Wrong, PlayedAt FROM Scores WHERE UserId = @u ORDER BY Id DESC", connection))
            {
                command.Parameters.AddWithValue("@u", userId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new GameResult
                        {
                            Level = Convert.ToInt32(reader["Level"]),
                            Score = Convert.ToInt32(reader["Score"]),
                            Correct = Convert.ToInt32(reader["Correct"]),
                            Wrong = Convert.ToInt32(reader["Wrong"]),
                            PlayedAt = DateTime.ParseExact(reader["PlayedAt"].ToString(),
                                Database.DateFormat, CultureInfo.InvariantCulture)
                        });
                    }
                }
            }
            return list;
        }

        // Kategori adı -> yanlış sayısı
        public static Dictionary<string, int> GetErrorsByCategory(int userId)
        {
            const string sql = @"SELECT a.Category, COALESCE(SUM(1 - a.IsCorrect), 0) AS Hata
                                 FROM Answers a
                                 JOIN Scores s ON s.Id = a.ScoreId
                                 WHERE s.UserId = @u
                                 GROUP BY a.Category
                                 ORDER BY a.Category";
            var errors = new Dictionary<string, int>();
            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@u", userId);
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                        errors[reader["Category"].ToString()] = Convert.ToInt32(reader["Hata"]);
            }
            return errors;
        }

        // Hata oranı en yüksek kategori. Hiç yanlış yoksa null döner.
        public static CategoryStat GetWeakestCategory(int userId)
        {
            // 1.0 ile çarpmak ondalıklı bölme yaptırır
            const string sql = @"SELECT a.Category, COUNT(*) AS Toplam, SUM(1 - a.IsCorrect) AS Hata
                                 FROM Answers a
                                 JOIN Scores s ON s.Id = a.ScoreId
                                 WHERE s.UserId = @u
                                 GROUP BY a.Category
                                 HAVING SUM(1 - a.IsCorrect) > 0
                                 ORDER BY 1.0 * SUM(1 - a.IsCorrect) / COUNT(*) DESC, Hata DESC
                                 LIMIT 1";
            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@u", userId);
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new CategoryStat
                    {
                        Category = reader["Category"].ToString(),
                        Total = Convert.ToInt32(reader["Toplam"]),
                        Wrong = Convert.ToInt32(reader["Hata"])
                    };
                }
            }
        }

        // Seçilen seviyede her oyuncunun en iyi skoru, ilk 10 kişi
        public static DataTable GetLeaderboard(int level)
        {
            const string sql = @"SELECT u.Username AS Oyuncu, MAX(s.Score) AS EnIyi, COUNT(*) AS Oyun
                                 FROM Scores s
                                 JOIN Users u ON u.Id = s.UserId
                                 WHERE s.Level = @l
                                 GROUP BY u.Id, u.Username
                                 ORDER BY EnIyi DESC, u.Username
                                 LIMIT 10";
            var table = new DataTable();
            using (var connection = Database.Open())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@l", level);
                using (var reader = command.ExecuteReader())
                    table.Load(reader);
            }
            return table;
        }
    }
}
