using System;
using System.Numerics;
using System.Collections.Generic;
using Raylib_cs;

namespace CyberPunkRunner
{
    public class Particle
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public Color Color;
        public float Life;
        public float MaxLife;
        public float Size;

        public Particle(Vector2 pos, Vector2 vel, Color col, float life, float size)
        {
            Position = pos;
            Velocity = vel;
            Color = col;
            Life = life;
            MaxLife = life;
            Size = size;
        }

        public bool Update(float dt)
        {
            Position += Velocity * dt;
            Life -= dt;
            return Life > 0;
        }

        public void Draw()
        {
            // Zamanla şeffaflaşma (Fade Out)
            float alpha = Life / MaxLife;
            Color fadeColor = Raylib.Fade(Color, alpha);
            Raylib.DrawRectangleV(Position, new Vector2(Size, Size), fadeColor);
        }
    }

    public class ParticleSystem
    {
        private List<Particle> particles = new List<Particle>();
        private Random rng = new Random();

        // Patlama Efekti Oluştur
        public void EmitExplosion(Vector2 position, int count, Color color)
        {
            for (int i = 0; i < count; i++)
            {
                // Rastgele açı ve hız
                float angle = (float)rng.NextDouble() * 360.0f; // Radyan çevrimi gerekli değil Raylib.SinCos için ama Math için gerekli
                float radians = angle * (float)(Math.PI / 180.0f);
                float speed = 100.0f + (float)rng.NextDouble() * 200.0f; // 100-300 arası hız

                Vector2 velocity = new Vector2(
                    (float)Math.Cos(radians) * speed,
                    (float)Math.Sin(radians) * speed
                );

                // Rastgele ömür (0.3 - 0.8 saniye)
                float life = 0.3f + (float)rng.NextDouble() * 0.5f;
                
                // Rastgele boyut (2 - 5 piksel)
                float size = 2.0f + (float)rng.NextDouble() * 3.0f;

                particles.Add(new Particle(position, velocity, color, life, size));
            }
        }

        public void Update(float dt)
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                if (!particles[i].Update(dt))
                {
                    particles.RemoveAt(i);
                }
            }
        }

        public void Draw()
        {
            foreach (var p in particles)
            {
                p.Draw();
            }
        }
    }
}
