using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;   // Referans: System.Web.Extensions
using System.Windows.Forms;
using PhishingGame.Models;

namespace PhishingGame.Data
{
    public static class QuestionLoader
    {
        // Secilen seviyeden rastgele ve tekrarsiz soru getirir
        public static List<Question> Load(int level, int count)
        {
            string path = Path.Combine(Application.StartupPath, "Content", "sorular.json");
            var all = new JavaScriptSerializer()
                .Deserialize<List<Question>>(File.ReadAllText(path, Encoding.UTF8));
            var rnd = new Random();
            return all.Where(q => q.Level == level)
                      .OrderBy(q => rnd.Next())
                      .Take(count).ToList();
        }
    }
}
