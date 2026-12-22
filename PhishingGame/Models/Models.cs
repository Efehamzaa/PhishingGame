using System;
using System.Collections.Generic;

namespace PhishingGame.Models
{
    // Giriş yapan oyuncu
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public int UnlockedLevel { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // sorular.json içindeki tek bir kart
    public class Question
    {
        public int Id { get; set; }
        public int Level { get; set; }
        public string Category { get; set; }   // E-posta, SMS, Link
        public string Sender { get; set; }
        public string Content { get; set; }
        public bool IsPhishing { get; set; }
        public string Explanation { get; set; }
    }

    // Bir soruya verilen cevap (kategori grafiği için saklanır)
    public class Answer
    {
        public string Category { get; set; }
        public bool IsCorrect { get; set; }
    }

    // Biten bir oyunun sonucu
    public class GameResult
    {
        public int Level { get; set; }
        public int Score { get; set; }
        public int Correct { get; set; }
        public int Wrong { get; set; }
        public DateTime PlayedAt { get; set; }
        public bool Passed { get; set; }   // Veritabanına yazılmaz, sonuç ekranında kullanılır
        public int MaxCombo { get; set; }  // Rozetler için: en uzun doğru serisi
        public int FastCount { get; set; } // Rozetler için: hız bonusu alınan cevap sayısı
        public List<string> NewBadges { get; set; } = new List<string>();
        public List<Answer> Answers { get; set; } = new List<Answer>();
    }

    // Oyuncunun en çok yanıldığı kategori
    public class CategoryStat
    {
        public string Category { get; set; }
        public int Total { get; set; }
        public int Wrong { get; set; }
    }

    // Oyuncunun tüm oyunlarının özeti
    public class PlayerSummary
    {
        public int GameCount { get; set; }
        public int BestScore { get; set; }
        public int TotalCorrect { get; set; }
        public int TotalWrong { get; set; }
    }
}
