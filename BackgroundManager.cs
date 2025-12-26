using System.Numerics;
using Raylib_cs;

namespace CyberPunkRunner
{
    public struct BackgroundLayer
    {
        public float ScrollSpeed;
        public Color Color;
        public float HeightFactor; // Ekranın ne kadarını kaplasın
        public int BuildingWidth;
        public float Offset;

        public BackgroundLayer(float speed, Color color, float heightFactor, int width)
        {
            ScrollSpeed = speed;
            Color = color;
            HeightFactor = heightFactor;
            BuildingWidth = width;
            Offset = 0;
        }
    }

    public class BackgroundManager
    {
        private BackgroundLayer[] layers;

        public BackgroundManager()
        {
            // 3 Katmanlı Derinlik
            layers = new BackgroundLayer[]
            {
                // En arkada (Çok yavaş, koyu renk)
                new BackgroundLayer(0.05f, new Color(20, 20, 40, 255), 0.6f, 150),
                
                // Ortada (Orta hız, biraz daha açık)
                new BackgroundLayer(0.2f, new Color(30, 30, 60, 255), 0.4f, 100),
                
                // Önde (Hızlı, daha belirgin)
                new BackgroundLayer(0.5f, new Color(40, 40, 80, 255), 0.2f, 80)
            };
        }

        public void Update(float playerSpeedX, float deltaTime)
        {
            for (int i = 0; i < layers.Length; i++)
            {
                // Oyuncu hızına göre kaydır
                layers[i].Offset -= playerSpeedX * layers[i].ScrollSpeed * deltaTime;
                
                // Sonsuz döngü için reset (Basit modülo mantığı yerine offset'i sarmalayalım)
                // Şimdilik sadece sürekli kayması yeterli, çizimde halledeceğiz.
            }
        }

        public void Draw(Camera2D camera)
        {
            // Gökyüzü Gradient (Sabit, kamera hareketinden etkilenmez, ekranın tamamını kaplar)
            // Raylib.DrawRectangleGradientV(0, 0, GameConstants.ScreenWidth, GameConstants.ScreenHeight, GameConstants.ColorBgDark, GameConstants.NeonMagenta);
            // Gradient yerine DrawMode dışında çizilmesi daha iyi ama burada CameraMode içindeysek koordinatlar karışır.
            // Bu yüzden binaları çizelim.
            
            float screenLeft = camera.Target.X - (GameConstants.ScreenWidth / 2);
            float screenRight = camera.Target.X + (GameConstants.ScreenWidth / 2);

            for (int i = 0; i < layers.Length; i++)
            {
                var layer = layers[i];
                float currentX = screenLeft + (layer.Offset % layer.BuildingWidth) - layer.BuildingWidth;

                // Ekranda göründüğü sürece bina çiz
                while (currentX < screenRight + layer.BuildingWidth)
                {
                    // Basit rastgelelik efekti için pozisyona bağlı yükseklik değişimi (Pseudo-random)
                    float noise = (float)System.Math.Sin(currentX * 0.05f) * 50; 
                    float height = (GameConstants.ScreenHeight * layer.HeightFactor) + noise;
                    
                    Rectangle b = new Rectangle(
                        currentX, 
                        GameConstants.ScreenHeight - height + (i * 50), // Katmanlar aşağı doğru kaysın
                        layer.BuildingWidth - 5, // Arada boşluk olsun
                        height + 500 // Ekranın altına taşsın
                    );

                    Raylib.DrawRectangleRec(b, layer.Color);
                    
                    // Binanın üstüne minik ışıklar (Pencere)
                    if (i == 2) // Sadece en ön katmanda
                    {
                        Raylib.DrawRectangle((int)b.X + 10, (int)b.Y + 20, 10, 20, GameConstants.NeonYellow);
                        Raylib.DrawRectangle((int)b.X + 40, (int)b.Y + 50, 10, 20, GameConstants.NeonCyan);
                    }

                    currentX += layer.BuildingWidth;
                }
            }
        }
    }
}
