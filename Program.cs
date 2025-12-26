using System.Numerics;
using System.Collections.Generic;
using Raylib_cs;

namespace CyberPunkRunner
{
    class Program
    {
        static void Main(string[] args)
        {
            Raylib.InitWindow(GameConstants.ScreenWidth, GameConstants.ScreenHeight, GameConstants.WindowTitle);
            Raylib.SetTargetFPS(GameConstants.TargetFPS);
            Raylib.HideCursor(); 

            LevelManager levelManager = new LevelManager();
            BackgroundManager bgManager = new BackgroundManager();
            ParticleSystem particleSystem = new ParticleSystem();
            CameraManager camManager = new CameraManager();

            Level currentLevel = levelManager.GetCurrentLevel();
            Player player = new Player((int)currentLevel.StartPosition.X, (int)currentLevel.StartPosition.Y);
            player.SetCheckpoint(currentLevel.StartPosition);

            // Küp Animasyonu için zamanlayıcı
            float time = 0;

            while (!Raylib.WindowShouldClose())
            {
                float deltaTime = Raylib.GetFrameTime();
                time += deltaTime;
                currentLevel = levelManager.GetCurrentLevel(); 

                if (levelManager.GameFinished)
                {
                    Raylib.BeginDrawing();
                    Raylib.ClearBackground(GameConstants.ColorBgDark);
                    Raylib.DrawText("MISSION ACCOMPLISHED", 400, 300, 50, GameConstants.NeonCyan);
                    Raylib.DrawText($"FINAL SCORE: {player.Score}", 450, 360, 30, GameConstants.NeonYellow);
                    Raylib.DrawText("Press ENTER to Restart", 480, 500, 20, Color.White);
                    Raylib.EndDrawing();

                    if (Raylib.IsKeyPressed(KeyboardKey.Enter))
                    {
                        levelManager.ResetGame();
                        Level l = levelManager.GetCurrentLevel();
                        player = new Player((int)l.StartPosition.X, (int)l.StartPosition.Y);
                        player.SetCheckpoint(l.StartPosition);
                        player.Score = 0;
                    }
                    continue;
                }

                // === UPDATE ===
                player.Update(deltaTime, currentLevel.Platforms, currentLevel.Hazards, camManager.Camera);
                camManager.Update(player.Position, deltaTime);
                particleSystem.Update(deltaTime);
                bgManager.Update(player.Velocity.X, deltaTime);

                foreach (var enemy in currentLevel.Enemies)
                {
                    enemy.Update(deltaTime);

                    // OYUNCU VS DÜŞMAN ÇARPIŞMASI
                    if (enemy.Active && Raylib.CheckCollisionRecs(new Rectangle(player.Position.X, player.Position.Y, player.Size.X, player.Size.Y), enemy.GetRect()))
                    {
                        player.Die(); // Oyuncuyu öldür (Checkpoint'e gönder)
                        particleSystem.EmitExplosion(player.Position, 30, Color.Red); // Kan/Patlama efekti
                    }
                }

                // Collectible (Veri Küpü) Toplama
                for (int i = currentLevel.Collectibles.Count - 1; i >= 0; i--)
                {
                    Rectangle item = currentLevel.Collectibles[i];
                    if (Raylib.CheckCollisionRecs(new Rectangle(player.Position.X, player.Position.Y, player.Size.X, player.Size.Y), item))
                    {
                        // Toplandı!
                        currentLevel.Collectibles.RemoveAt(i);
                        player.Score += 100; // Puan
                        particleSystem.EmitExplosion(new Vector2(item.X + item.Width/2, item.Y + item.Height/2), 15, GameConstants.NeonYellow);
                    }
                }

                if (Raylib.CheckCollisionRecs(new Rectangle(player.Position.X, player.Position.Y, player.Size.X, player.Size.Y), currentLevel.ExitZone))
                {
                    levelManager.NextLevel();
                    if (!levelManager.GameFinished)
                    {
                        Level nextLvl = levelManager.GetCurrentLevel();
                        player.Position = nextLvl.StartPosition;
                        player.Velocity = Vector2.Zero;
                        player.Projectiles.Clear();
                        player.SetCheckpoint(nextLvl.StartPosition);
                        camManager.Camera.Target = player.Position;
                    }
                }

                foreach (var projectile in player.Projectiles)
                {
                    if (!projectile.Active) continue;

                    foreach (var enemy in currentLevel.Enemies)
                    {
                        if (enemy.Active && Raylib.CheckCollisionCircleRec(projectile.Position, projectile.Radius, enemy.GetRect()))
                        {
                            enemy.Active = false; 
                            projectile.Active = false; 
                            player.Score += 50; // Düşman Vurma Puanı
                            particleSystem.EmitExplosion(enemy.Position + enemy.Size/2, 20, Color.Orange);
                            particleSystem.EmitExplosion(enemy.Position + enemy.Size/2, 10, Color.Red);
                            break; 
                        }
                    }

                    if (projectile.Active)
                    {
                        foreach(var plat in currentLevel.Platforms)
                        {
                            if (Raylib.CheckCollisionCircleRec(projectile.Position, projectile.Radius, plat))
                            {
                                projectile.Active = false;
                                particleSystem.EmitExplosion(projectile.Position, 5, GameConstants.NeonCyan);
                                break;
                            }
                        }
                    }
                }

                // === RENDER ===
                Raylib.BeginDrawing();
                Raylib.ClearBackground(GameConstants.ColorBgDark);

                Raylib.DrawRectangleGradientV(0, 0, GameConstants.ScreenWidth, GameConstants.ScreenHeight, new Color(10, 10, 30, 255), new Color(40, 20, 60, 255));

                camManager.BeginMode();

                    bgManager.Draw(camManager.Camera);

                    foreach (var plat in currentLevel.Platforms)
                    {
                        DrawNeonRect(plat, GameConstants.ColorBgLight, GameConstants.NeonMagenta);
                    }

                    foreach (var haz in currentLevel.Hazards)
                    {
                        DrawNeonRect(haz, new Color(50, 0, 0, 255), Color.Red);
                    }

                    // Collectibles (Dönen Efekt)
                    foreach (var item in currentLevel.Collectibles)
                    {
                        // Basit bir sinüs hareketi ile yukarı aşağı sallansın
                        float offset = (float)System.Math.Sin(time * 5) * 5;
                        Rectangle drawRect = new Rectangle(item.X, item.Y + offset, item.Width, item.Height);
                        
                        Raylib.DrawRectangleRec(drawRect, GameConstants.NeonYellow);
                        Raylib.DrawRectangleLinesEx(drawRect, 1, Color.White);
                    }

                    Raylib.DrawRectangleRec(currentLevel.ExitZone, new Color(0, 255, 0, 50));
                    Raylib.DrawRectangleLinesEx(currentLevel.ExitZone, 2, Color.Green);
                    Raylib.DrawText("EXIT", (int)currentLevel.ExitZone.X + 10, (int)currentLevel.ExitZone.Y - 20, 20, Color.Green);

                    foreach (var enemy in currentLevel.Enemies)
                    {
                        enemy.Draw();
                    }

                    player.Draw();
                    particleSystem.Draw(); 

                camManager.EndMode();

                player.DrawUI(camManager.Camera);

                // LEVEL ADI (Ekranın Üstü)
                Raylib.DrawText(currentLevel.Name, GameConstants.ScreenWidth / 2 - 150, 20, 20, GameConstants.NeonCyan);
                
                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }

        static void DrawNeonRect(Rectangle rect, Color fillColor, Color glowColor)
        {
            Raylib.DrawRectangleRec(rect, fillColor);
            Raylib.DrawRectangleLinesEx(rect, 2, glowColor);
            
            Rectangle glowRect = new Rectangle(rect.X - 2, rect.Y - 2, rect.Width + 4, rect.Height + 4);
            Raylib.DrawRectangleLinesEx(glowRect, 2, Raylib.Fade(glowColor, 0.3f));
            
            Rectangle glowRect2 = new Rectangle(rect.X - 4, rect.Y - 4, rect.Width + 8, rect.Height + 8);
            Raylib.DrawRectangleLinesEx(glowRect2, 2, Raylib.Fade(glowColor, 0.1f));
        }
    }
}