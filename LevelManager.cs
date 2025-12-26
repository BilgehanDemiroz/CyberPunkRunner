using System.Numerics;
using System.Collections.Generic;
using Raylib_cs;

namespace CyberPunkRunner
{
    public class Level
    {
        public string Name; // Level Adı
        public Rectangle[] Platforms;
        public Rectangle[] Hazards;
        public List<Enemy> Enemies;
        public List<Rectangle> Collectibles; // Veri Küpleri
        public Vector2 StartPosition;
        public Rectangle ExitZone;

        public Level(string name, Rectangle[] plats, Rectangle[] hazs, List<Enemy> enemies, List<Rectangle> collectibles, Vector2 start, Rectangle exit)
        {
            Name = name;
            Platforms = plats;
            Hazards = hazs;
            Enemies = enemies;
            Collectibles = collectibles;
            StartPosition = start;
            ExitZone = exit;
        }
    }

    public class LevelManager
    {
        private List<Level> levels = new List<Level>();
        private int currentLevelIndex = 0;
        public bool GameFinished = false;

        public LevelManager()
        {
            LoadLevels();
        }

        public Level GetCurrentLevel()
        {
            return levels[currentLevelIndex];
        }

        public void NextLevel()
        {
            currentLevelIndex++;
            if (currentLevelIndex >= levels.Count)
            {
                GameFinished = true;
                currentLevelIndex = levels.Count - 1;
            }
        }

        public void ResetGame()
        {
            currentLevelIndex = 0;
            GameFinished = false;
            LoadLevels();
        }

        private void LoadLevels()
        {
            levels.Clear();

            // === LEVEL 1: "The Training Grounds" ===
            levels.Add(new Level(
                "SECTOR 01: TRAINING GROUNDS",
                new Rectangle[] { 
                    new Rectangle(-200, 600, 1000, 100), 
                    new Rectangle(900, 500, 200, 20),
                    new Rectangle(1200, 400, 200, 20),
                    new Rectangle(1500, 300, 400, 20),
                    new Rectangle(2000, 600, 500, 100)
                },
                new Rectangle[] { 
                    new Rectangle(1000, 650, 800, 50) 
                },
                new List<Enemy> { 
                    new Enemy(1500, 1800, 250) 
                },
                new List<Rectangle> { // Data Cubes
                    new Rectangle(950, 450, 20, 20),
                    new Rectangle(1300, 350, 20, 20),
                    new Rectangle(1700, 250, 20, 20)
                },
                new Vector2(100, 300),
                new Rectangle(2200, 500, 100, 100)
            ));

            // === LEVEL 2: "Vertical Sector" ===
            levels.Add(new Level(
                "SECTOR 02: VERTICAL LIMIT",
                new Rectangle[] {
                    new Rectangle(0, 600, 600, 100),
                    new Rectangle(600, 400, 50, 400),
                    new Rectangle(650, 400, 200, 20),
                    new Rectangle(1000, 200, 50, 600),
                    new Rectangle(1200, 500, 200, 20),
                    new Rectangle(1600, 600, 600, 100)
                },
                new Rectangle[] {
                    new Rectangle(700, 650, 800, 50),
                    new Rectangle(950, 500, 50, 50),
                },
                new List<Enemy> {
                    new Enemy(1200, 1400, 450),
                    new Enemy(200, 500, 200)
                },
                new List<Rectangle> {
                    new Rectangle(700, 350, 20, 20), // Ara platformda
                    new Rectangle(1015, 100, 20, 20), // En tepede zor
                    new Rectangle(1300, 450, 20, 20)
                },
                new Vector2(100, 500),
                new Rectangle(1800, 500, 100, 100)
            ));

            // === LEVEL 3: "Sky High" ===
            levels.Add(new Level(
                "SECTOR 03: SKY HIGH",
                new Rectangle[] {
                    new Rectangle(0, 600, 400, 100),
                    new Rectangle(500, 100, 60, 60), 
                    new Rectangle(900, 150, 60, 60), 
                    new Rectangle(1400, 100, 60, 60),
                    new Rectangle(1800, 500, 50, 300),
                    new Rectangle(2000, 600, 800, 100)
                },
                new Rectangle[] {
                    new Rectangle(400, 700, 1600, 100),
                    new Rectangle(1850, 400, 20, 200)
                },
                new List<Enemy> {
                    new Enemy(600, 1200, 300),
                    new Enemy(1500, 1900, 100)
                },
                new List<Rectangle> {
                    new Rectangle(520, 50, 20, 20), // Grapple noktasının üstünde
                    new Rectangle(920, 100, 20, 20),
                    new Rectangle(1420, 50, 20, 20)
                },
                new Vector2(100, 500),
                new Rectangle(2500, 500, 100, 100)
            ));
        }
    }
}