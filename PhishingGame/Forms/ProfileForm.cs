using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PhishingGame.Data;
using PhishingGame.Helpers;
using PhishingGame.Models;

namespace PhishingGame.Forms
{
    public partial class ProfileForm : Form
    {
        public ProfileForm(User user)
        {
            InitializeComponent();
            PlayerSummary summary = ScoreRepository.GetSummary(user.Id);

            lblUsername.Text = user.Username;
            lblCreatedAt.Text = user.CreatedAt.ToString("dd.MM.yyyy");
            lblGameCount.Text = summary.GameCount.ToString();
            lblBestScore.Text = summary.BestScore.ToString();
            lblUnlockedLevel.Text = user.UnlockedLevel.ToString();
            ShowBadges(user.Id);
        }

        // Kazanılan rozetler resmi ve tarihiyle, kazanılmayanlar gri ve kilitli görünür
        private void ShowBadges(int userId)
        {
            Dictionary<string, DateTime> earned = BadgeRepository.GetAll(userId);
            PictureBox[] pictures = { picBadge1, picBadge2, picBadge3, picBadge4, picBadge5, picBadge6 };
            int total = BadgeRules.All.GetLength(0);
            for (int i = 0; i < total; i++)
            {
                string name = BadgeRules.All[i, 0];
                bool has = earned.ContainsKey(name);
                // rozet1.png, rozet2.png... BadgeRules.All ile aynı sırada
                pictures[i].Image = Images.Get(has ? "rozet" + (i + 1) + ".png" : "rozet_kilitli.png");
                int row = dgvBadges.Rows.Add(name, BadgeRules.All[i, 1],
                    has ? earned[name].ToString("dd.MM.yyyy") : "Kilitli");
                Color color = has ? Color.FromArgb(217, 119, 6) : Color.FromArgb(148, 163, 184);
                dgvBadges.Rows[row].DefaultCellStyle.ForeColor = color;
                dgvBadges.Rows[row].DefaultCellStyle.SelectionForeColor = color;
            }
            lblBadgesTitle.Text = "Rozetler (" + earned.Count + " / " + total + ")";
        }
    }
}
