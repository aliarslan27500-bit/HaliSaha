using System.Drawing;

namespace HaliSahaYonetim.Helpers
{
    /// <summary>
    /// UYGULAMANIN RENK PALETİ
    /// Designer dosyalarında da aynı renkler Color.FromArgb(...) ile kullanılmıştır.
    /// Renk değiştirmek isterseniz önce buradan, sonra Designer'dan değiştirin.
    /// </summary>
    public static class UiTheme
    {
        // Ana renkler
        public static readonly Color Navy = Color.FromArgb(15, 23, 42);          // Sidebar
        public static readonly Color NavyLight = Color.FromArgb(30, 41, 59);     // Sidebar hover / seçili
        public static readonly Color DarkGray = Color.FromArgb(31, 41, 55);      // Başlık yazıları
        public static readonly Color Muted = Color.FromArgb(107, 114, 128);      // Açıklama yazıları
        public static readonly Color Background = Color.FromArgb(243, 244, 246); // İçerik arka planı
        public static readonly Color Border = Color.FromArgb(229, 231, 235);
        public static readonly Color TableHeader = Color.FromArgb(249, 250, 251);

        // Durum renkleri (yazı rengi + açık arka plan)
        public static readonly Color Green = Color.FromArgb(22, 163, 74);
        public static readonly Color GreenDark = Color.FromArgb(21, 128, 61);
        public static readonly Color GreenLight = Color.FromArgb(220, 252, 231);

        public static readonly Color Red = Color.FromArgb(220, 38, 38);
        public static readonly Color RedDark = Color.FromArgb(185, 28, 28);
        public static readonly Color RedLight = Color.FromArgb(254, 226, 226);

        public static readonly Color Yellow = Color.FromArgb(234, 179, 8);
        public static readonly Color YellowDark = Color.FromArgb(161, 98, 7);
        public static readonly Color YellowLight = Color.FromArgb(254, 249, 195);

        public static readonly Color Blue = Color.FromArgb(37, 99, 235);
        public static readonly Color BlueDark = Color.FromArgb(29, 78, 216);
        public static readonly Color BlueLight = Color.FromArgb(219, 234, 254);

        public static readonly Color Purple = Color.FromArgb(147, 51, 234);
        public static readonly Color PurpleLight = Color.FromArgb(243, 232, 255);

        public static readonly Color GrayLight = Color.FromArgb(243, 244, 246);
        public static readonly Color RowHover = Color.FromArgb(240, 253, 244);
    }
}
