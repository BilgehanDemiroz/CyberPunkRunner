using Raylib_cs;

namespace CyberPunkRunner
{
    public static class GameConstants
    {
        // === Ekran Ayarları ===
        public const int ScreenWidth = 1280;
        public const int ScreenHeight = 720;
        public const string WindowTitle = "DATA RUNNER: 2087";
        public const int TargetFPS = 60;

        // === Renk Paleti ===
        // Arka Planlar
        public static readonly Color ColorBgDark = new Color(26, 26, 46, 255);    // #1a1a2e (Derin Arka Plan)
        public static readonly Color ColorBgLight = new Color(22, 33, 62, 255);   // #16213e (Yakın Arka Plan)

        // Neon Vurgular
        public static readonly Color NeonCyan = new Color(0, 255, 245, 255);      // #00fff5
        public static readonly Color NeonMagenta = new Color(255, 0, 110, 255);   // #ff006e
        public static readonly Color NeonYellow = new Color(255, 190, 11, 255);   // #ffbe0b

        // Karakter
        public static readonly Color PlayerColor = new Color(255, 107, 53, 255);  // #ff6b35 (Turuncu/Kırmızı)

        // Yardımcı Renkler
        public static readonly Color TextColor = new Color(230, 230, 230, 255);   // Kirli Beyaz
    }
}
