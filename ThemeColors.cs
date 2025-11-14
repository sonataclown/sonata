using System.Drawing;

namespace PolesSUHealthManager.Themes
{
    public static class ThemeColors
    {
        // Основные цвета
        public static Color PrimaryColor = Color.FromArgb(41, 128, 185);     // Синий
        public static Color SecondaryColor = Color.FromArgb(52, 152, 219);   // Светло-синий
        public static Color AccentColor = Color.FromArgb(46, 204, 113);      // Зеленый
        public static Color WarningColor = Color.FromArgb(231, 76, 60);      // Красный
        public static Color BackgroundColor = Color.FromArgb(248, 249, 250); // Светло-серый
        public static Color TextColor = Color.FromArgb(52, 73, 94);          // Темно-синий
        public static Color BorderColor = Color.FromArgb(206, 212, 218);     // Серый бордер

        // Градиенты
        public static Color[] PrimaryGradient = new[]
        {
            Color.FromArgb(41, 128, 185),
            Color.FromArgb(52, 152, 219)
        };

        public static Color[] SuccessGradient = new[]
        {
            Color.FromArgb(46, 204, 113),
            Color.FromArgb(39, 174, 96)
        };
    }

    public static class Fonts
    {
        public static Font TitleFont = new Font("Segoe UI", 14, FontStyle.Bold);
        public static Font HeaderFont = new Font("Segoe UI", 11, FontStyle.Bold);
        public static Font NormalFont = new Font("Segoe UI", 9);
        public static Font SmallFont = new Font("Segoe UI", 8);
    }
}