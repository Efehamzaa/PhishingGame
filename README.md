# Phishing Avcısı
E-posta, SMS ve linklerin tuzak olup olmadığını tahmin ettiğiniz Windows Forms oyunu (Görsel Programlama proje ödevi).

## Yapı
- Forms/   : LoginForm, MainForm, GameForm, ResultForm, StatsForm, ProfileForm
- Data/    : Database, UserRepository, ScoreRepository, BadgeRepository, QuestionLoader
- Models/  : Models.cs
- Helpers/ : PasswordHasher, ReportExporter, LevelRules, BadgeRules, HintRules, AppSettings, Sounds, Images
- Controls/: RoundedButton, ModernPanel, TimeBar
- Content/ : sorular.json, Sounds, Images

## Çalıştırma
1. `PhishingGame.slnx` dosyasını Visual Studio ile açın.
2. F5'e basın. NuGet paketleri ilk derlemede kendiliğinden iner.
3. Kayıt olup giriş yapın. `phishing.db` ilk açılışta programın yanında oluşur.

## Gereksinimler
- Visual Studio, .NET Framework 4.7.2
- NuGet: System.Data.SQLite, SourceGear.sqlite3
- Referans: System.Web.Extensions
