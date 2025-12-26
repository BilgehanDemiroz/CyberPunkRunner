using System.Numerics;
using Raylib_cs;

namespace CyberPunkRunner
{
    public class CameraManager
    {
        public Camera2D Camera;
        private float smoothSpeed = 0.1f; // Kamera gecikmesi (daha düşük = daha yumuşak ama geç gelir)
        private Vector2 targetPosition;

        public CameraManager()
        {
            Camera = new Camera2D();
            Camera.Zoom = 1.0f;
            Camera.Rotation = 0.0f;
            Camera.Offset = new Vector2(GameConstants.ScreenWidth / 2.0f, GameConstants.ScreenHeight / 2.0f);
        }

        public void Update(Vector2 playerPosition, float deltaTime)
        {
            // Hedef: Oyuncunun konumu (belki biraz yukarısı, kafasına odaklı)
            Vector2 target = playerPosition;

            // Smooth Follow (Lerp) - Lineer İnterpolasyon
            // Mevcut hedeften yeni hedefe yavaşça git
            Camera.Target.X += (target.X - Camera.Target.X) * smoothSpeed * 60 * deltaTime;
            Camera.Target.Y += (target.Y - Camera.Target.Y) * smoothSpeed * 60 * deltaTime;

            // Kamerayı sınırla (Örn: Yerin altına çok inmesin) - Opsiyonel
            if (Camera.Target.Y > 1000) Camera.Target.Y = 1000;
        }

        public void BeginMode()
        {
            Raylib.BeginMode2D(Camera);
        }

        public void EndMode()
        {
            Raylib.EndMode2D();
        }
    }
}
