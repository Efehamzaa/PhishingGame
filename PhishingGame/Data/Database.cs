using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace PhishingGame.Data
{
    public static class Database
    {
        // Tarihler veritabanında bu biçimde metin olarak tutulur
        public const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        // Açık bir bağlantı döndürür; çağıran yer using ile kapatır
        public static SQLiteConnection Open()
        {
            string path = Path.Combine(Application.StartupPath, "phishing.db");
            var connection = new SQLiteConnection("Data Source=" + path + ";Foreign Keys=True;");
            connection.Open();
            return connection;
        }

        // Program açılırken çağrılır, tablolar yoksa oluşturur
        public static void Initialize()
        {
            const string sql = @"
CREATE TABLE IF NOT EXISTS Users(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash TEXT NOT NULL,
    Salt TEXT NOT NULL,
    UnlockedLevel INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL);

CREATE TABLE IF NOT EXISTS Scores(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL REFERENCES Users(Id),
    Level INTEGER NOT NULL,
    Score INTEGER NOT NULL,
    Correct INTEGER NOT NULL,
    Wrong INTEGER NOT NULL,
    PlayedAt TEXT NOT NULL);

CREATE TABLE IF NOT EXISTS Answers(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ScoreId INTEGER NOT NULL REFERENCES Scores(Id),
    Category TEXT NOT NULL,
    IsCorrect INTEGER NOT NULL);

CREATE TABLE IF NOT EXISTS Badges(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL REFERENCES Users(Id),
    Name TEXT NOT NULL,
    EarnedAt TEXT NOT NULL,
    UNIQUE(UserId, Name));";

            using (var connection = Open())
            using (var command = new SQLiteCommand(sql, connection))
                command.ExecuteNonQuery();
        }
    }
}
