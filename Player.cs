using System.Numerics;
using System.Collections.Generic;
using Raylib_cs;

namespace CyberPunkRunner
{
    public class Player
    {
        // === Fizik ve Konum ===
        public Vector2 Position;
        public Vector2 Velocity;
        public Vector2 Size = new Vector2(32, 32);
        
        // Checkpoint
        private Vector2 CheckpointPosition;
        
        // Ayarlar
        private float Gravity = 1800.0f;
        private const float MoveSpeed = 400.0f;
        private const float JumpForce = -700.0f;
        private const float DoubleJumpForce = -600.0f;
        private const float WallSlideSpeed = 150.0f;
        private const float WallJumpForceX = 500.0f;
        private const float WallJumpForceY = -650.0f;

        // === Durumlar ===
        private bool isGrounded = false;
        private bool canDoubleJump = true;
        private bool isOnWall = false;
        private int wallDirection = 0;

        // === Grappling Hook ===
        public bool IsGrappling = false;
        public Vector2 GrapplePoint;
        private const float GrappleSpeed = 1500.0f; 
        private const float GrappleEnergyCost = 15.0f;

        // === Dash Sistemi ===
        private bool isDashing = false;
        private float dashTimer = 0.0f;
        private const float DashDuration = 0.25f;
        private const float DashSpeed = 900.0f;
        private float dashCooldownTimer = 0.0f;
        private const float DashCooldown = 1.0f;
        private const float DashCost = 20.0f;

        // === Enerji & Sağlık ===
        public float MaxEnergy = 100.0f;
        public float CurrentEnergy = 100.0f;
        private const float EnergyRegenRate = 20.0f;
        
        public int Health = 100;
        public int Score = 0; // SKOR
        private bool isDead = false;

        // === Silah Sistemi ===
        public List<Projectile> Projectiles = new List<Projectile>();
        private const float ShootCooldown = 0.25f;
        private float shootTimer = 0.0f;
        private const float ProjectileSpeed = 800.0f;

        public Player(int startX, int startY)
        {
            Position = new Vector2(startX, startY);
            CheckpointPosition = Position;
            Velocity = new Vector2(0, 0);
        }

        public void Update(float deltaTime, Rectangle[] platforms, Rectangle[] hazards, Camera2D camera)
        {
            if (isDead)
            {
                Respawn();
                return;
            }

            if (shootTimer > 0) shootTimer -= deltaTime;

            HandleInput(camera, platforms);
            ApplyPhysics(deltaTime);
            
            for (int i = Projectiles.Count - 1; i >= 0; i--)
            {
                Projectiles[i].Update(deltaTime);
                if (!Projectiles[i].Active) Projectiles.RemoveAt(i);
            }

            CheckCollisions(platforms);
            CheckHazards(hazards);
            UpdateEnergy(deltaTime);
        }

        private void HandleInput(Camera2D camera, Rectangle[] platforms)
        {
            if (Raylib.IsMouseButtonDown(MouseButton.Left) && shootTimer <= 0)
            {
                Shoot(camera);
            }

            if (Raylib.IsMouseButtonPressed(MouseButton.Right) && CurrentEnergy >= GrappleEnergyCost)
            {
                Vector2 mouseWorldPos = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), camera);
                
                bool hitPlatform = false;
                foreach(var plat in platforms)
                {
                    if (Raylib.CheckCollisionPointRec(mouseWorldPos, plat))
                    {
                        hitPlatform = true;
                        break;
                    }
                }

                if (hitPlatform)
                {
                    IsGrappling = true;
                    GrapplePoint = mouseWorldPos;
                    CurrentEnergy -= GrappleEnergyCost;
                    canDoubleJump = true;
                }
            }

            if (Raylib.IsMouseButtonReleased(MouseButton.Right))
            {
                IsGrappling = false;
            }
            
            if (isDashing) return;

            float moveDir = 0;
            if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) moveDir = 1;
            else if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) moveDir = -1;

            float currentMoveSpeed = IsGrappling ? MoveSpeed * 0.5f : MoveSpeed;
            
            if (moveDir != 0)
                Velocity.X = moveDir * currentMoveSpeed;
            else if (!IsGrappling && isGrounded)
                Velocity.X = 0;

            if (Raylib.IsKeyPressed(KeyboardKey.Space))
            {
                if (IsGrappling)
                {
                    IsGrappling = false;
                    Jump(JumpForce);
                }
                else if (isGrounded)
                {
                    Jump(JumpForce);
                }
                else if (isOnWall)
                {
                    Velocity.X = -wallDirection * WallJumpForceX; 
                    Velocity.Y = WallJumpForceY;
                    canDoubleJump = true;
                }
                else if (canDoubleJump)
                {
                    Jump(DoubleJumpForce);
                    canDoubleJump = false;
                }
            }

            if (Raylib.IsKeyPressed(KeyboardKey.LeftShift) && !isDashing && dashCooldownTimer <= 0)
            {
                if (CurrentEnergy >= DashCost)
                {
                    IsGrappling = false;
                    StartDash();
                }
            }
        }

        private void Shoot(Camera2D camera)
        {
            Vector2 mouseWorldPos = Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), camera);
            Vector2 direction = Vector2.Normalize(mouseWorldPos - Position);
            Projectile p = new Projectile(Position + Size / 2, direction * ProjectileSpeed);
            Projectiles.Add(p);
            shootTimer = ShootCooldown;
        }

        private void Jump(float force)
        {
            Velocity.Y = force;
            isGrounded = false;
        }

        private void StartDash()
        {
            isDashing = true;
            dashTimer = DashDuration;
            dashCooldownTimer = DashCooldown;
            CurrentEnergy -= DashCost;
            
            float dashDir = Velocity.X != 0 ? System.Math.Sign(Velocity.X) : 1.0f;
            Velocity.X = dashDir * DashSpeed;
            Velocity.Y = 0;
        }

        private void ApplyPhysics(float deltaTime)
        {
            if (dashCooldownTimer > 0) dashCooldownTimer -= deltaTime;

            if (isDashing)
            {
                dashTimer -= deltaTime;
                if (dashTimer <= 0)
                {
                    isDashing = false;
                    Velocity.X = 0; 
                }
            }
            else if (IsGrappling)
            {
                Vector2 direction = GrapplePoint - Position;
                direction = Vector2.Normalize(direction);
                Velocity += direction * 1500.0f * deltaTime;
                if (Velocity.Length() > 1000) Velocity = Vector2.Normalize(Velocity) * 1000;
            }
            else
            {
                Velocity.Y += Gravity * deltaTime;
                if (isOnWall && Velocity.Y > 0)
                {
                    if (Velocity.Y > WallSlideSpeed) Velocity.Y = WallSlideSpeed;
                }
            }

            Position += Velocity * deltaTime;
        }

        private void CheckCollisions(Rectangle[] platforms)
        {
            isGrounded = false;
            isOnWall = false;
            wallDirection = 0;

            if (IsGrappling) return;

            Rectangle playerRect = new Rectangle(Position.X, Position.Y, Size.X, Size.Y);

            foreach (var platform in platforms)
            {
                if (Raylib.CheckCollisionRecs(playerRect, platform))
                {
                    Rectangle collision = Raylib.GetCollisionRec(playerRect, platform);

                    if (collision.Width > collision.Height)
                    {
                        if (Velocity.Y > 0 && Position.Y < platform.Y) 
                        {
                            Position.Y = platform.Y - Size.Y;
                            Velocity.Y = 0;
                            isGrounded = true;
                            canDoubleJump = true;
                        }
                        else if (Velocity.Y < 0 && Position.Y > platform.Y)
                        {
                            Position.Y = platform.Y + platform.Height;
                            Velocity.Y = 0;
                        }
                    }
                    else 
                    {
                        if (Velocity.X > 0) 
                        {
                            Position.X = platform.X - Size.X;
                            isOnWall = true;
                            wallDirection = 1;
                        }
                        else if (Velocity.X < 0)
                        {
                            Position.X = platform.X + platform.Width;
                            isOnWall = true;
                            wallDirection = -1;
                        }
                        Velocity.X = 0;
                    }
                }
            }
        }

        private void CheckHazards(Rectangle[] hazards)
        {
            Rectangle playerRect = new Rectangle(Position.X, Position.Y, Size.X, Size.Y);
            foreach (var hazard in hazards)
            {
                if (Raylib.CheckCollisionRecs(playerRect, hazard))
                {
                    Die();
                }
            }
            if (Position.Y > 2000) Die();
        }

        public void Die()
        {
            isDead = true;
            // Ölüm efekti için belki buraya ses eklenebilir ama şimdilik logic yeterli
        }

        private void Respawn()
        {
            Position = CheckpointPosition;
            Velocity = Vector2.Zero;
            CurrentEnergy = MaxEnergy;
            isDead = false;
            IsGrappling = false;
        }

        private void UpdateEnergy(float deltaTime)
        {
            if (CurrentEnergy < MaxEnergy)
            {
                CurrentEnergy += EnergyRegenRate * deltaTime;
                if (CurrentEnergy > MaxEnergy) CurrentEnergy = MaxEnergy;
            }
        }

        public void Draw()
        {
            if (IsGrappling)
            {
                Raylib.DrawLineEx(
                    new Vector2(Position.X + Size.X/2, Position.Y + Size.Y/2),
                    GrapplePoint,
                    3.0f,
                    GameConstants.NeonCyan
                );
                Raylib.DrawCircleV(GrapplePoint, 5, GameConstants.NeonYellow);
            }

            foreach (var p in Projectiles)
            {
                p.Draw();
            }

            Color bodyColor = GameConstants.PlayerColor;
            if (isDashing) bodyColor = GameConstants.NeonYellow;
            else if (isOnWall) bodyColor = GameConstants.NeonMagenta;

            Raylib.DrawRectangleV(Position, Size, bodyColor);
            Raylib.DrawRectangle((int)Position.X + (Velocity.X >= 0 ? 20 : 4), (int)Position.Y + 8, 8, 8, Color.White);
        }

        public void DrawUI(Camera2D camera)
        {
            Raylib.DrawRectangle(20, 50, 200, 20, Color.DarkGray);
            Raylib.DrawRectangle(20, 50, (int)(200 * (CurrentEnergy / MaxEnergy)), 20, GameConstants.NeonCyan);
            Raylib.DrawRectangleLines(20, 50, 200, 20, Color.White);
            Raylib.DrawText("ENERGY", 20, 30, 20, Color.White);
            
            // SKOR GÖSTERGESİ
            Raylib.DrawText($"SCORE: {Score}", 20, 80, 20, GameConstants.NeonYellow);

            Vector2 mousePos = Raylib.GetMousePosition();
            Raylib.DrawCircleLines((int)mousePos.X, (int)mousePos.Y, 10, GameConstants.NeonMagenta);
            Raylib.DrawCircleV(mousePos, 2, GameConstants.NeonCyan);
        }
    }
}