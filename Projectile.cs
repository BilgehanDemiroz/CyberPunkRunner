using System.Numerics;
using Raylib_cs;

namespace CyberPunkRunner
{
    public class Projectile
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Radius = 4.0f;
        public bool Active = true;
        
        private float lifeTime = 0.0f;
        private const float MaxLifeTime = 2.0f; // 2 saniye sonra yok olur

        public Projectile(Vector2 pos, Vector2 vel)
        {
            Position = pos;
            Velocity = vel;
        }

        public void Update(float deltaTime)
        {
            Position += Velocity * deltaTime;
            
            lifeTime += deltaTime;
            if (lifeTime > MaxLifeTime) Active = false;
        }

        public void Draw()
        {
            if (!Active) return;
            Raylib.DrawCircleV(Position, Radius, GameConstants.NeonYellow);
            // Arkasında küçük bir iz
            Raylib.DrawCircleV(Position - Vector2.Normalize(Velocity) * 5, 2, Color.Orange);
        }

        public Rectangle GetRect()
        {
            return new Rectangle(Position.X - Radius, Position.Y - Radius, Radius * 2, Radius * 2);
        }
    }
}
