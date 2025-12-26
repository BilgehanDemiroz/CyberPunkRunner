using System.Numerics;
using Raylib_cs;

namespace CyberPunkRunner
{
    public class Enemy
    {
        public Vector2 Position;
        public Vector2 Size = new Vector2(30, 30);
        public bool Active = true;
        
        private float startX;
        private float endX;
        private float speed = 150.0f;
        private int direction = 1; // 1: Sağa, -1: Sola

        // Görsel efekt için
        private float hoverOffset = 0.0f; 

        public Enemy(float startX, float endX, float y)
        {
            this.startX = startX;
            this.endX = endX;
            this.Position = new Vector2(startX, y);
        }

        public void Update(float deltaTime)
        {
            if (!Active) return;

            // Devriye Hareketi
            Position.X += speed * direction * deltaTime;

            if (Position.X >= endX)
            {
                Position.X = endX;
                direction = -1;
            }
            else if (Position.X <= startX)
            {
                Position.X = startX;
                direction = 1;
            }

            // Hover Efekti (Hafif yukarı aşağı sallanma)
            hoverOffset += deltaTime * 5.0f;
        }

        public void Draw()
        {
            if (!Active) return;

            float yPos = Position.Y + (float)System.Math.Sin(hoverOffset) * 5.0f;

            // Drone Gövdesi
            Rectangle rect = new Rectangle(Position.X, yPos, Size.X, Size.Y);
            Raylib.DrawRectangleRec(rect, Color.DarkGray);
            Raylib.DrawRectangleLinesEx(rect, 2, Color.Red);

            // Göz (Kırmızı)
            float eyeX = direction == 1 ? Position.X + 20 : Position.X + 4;
            Raylib.DrawRectangle((int)eyeX, (int)yPos + 8, 6, 6, GameConstants.NeonMagenta);
        }

        public Rectangle GetRect()
        {
            return new Rectangle(Position.X, Position.Y, Size.X, Size.Y);
        }
    }
}
