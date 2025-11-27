using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheOldGreyMod.Content.Projectiles.Weapons
{
    internal class OldBladeSwing : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;

            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;

            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            Projectile.timeLeft = 30;

            Main.projFrames[Projectile.type] = 6;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            HandleAnimation();
            HandleSwingMotion(player);
            UpdatePlayerVisuals(player);
            CreateDustTrail();
        }
        // Animation

        private void HandleAnimation()
        {
            const int TicksPerFrame = 5;

            Projectile.frameCounter++;
            if (Projectile.frameCounter >= TicksPerFrame)
            {
                Projectile.frameCounter = 0;

                if (Projectile.frame < 5)
                    Projectile.frame++;
            }
        }

        // Swing motion around player
        private void HandleSwingMotion(Player player)
        {
            Projectile.ai[0]++;
            if (Projectile.ai[0] >= 30)
                Projectile.Kill();

            Vector2 dir = Main.MouseWorld - player.Center;
            if (dir == Vector2.Zero)
                dir = Vector2.UnitX;

            dir.Normalize();

            float slashRadius = 44f;
            Projectile.Center = player.MountedCenter + dir * slashRadius;

            Projectile.rotation = dir.ToRotation();
            Projectile.spriteDirection = 1;
            player.direction = dir.X > 0 ? 1 : -1;
        }

        // Player arm visuals
        private void UpdatePlayerVisuals(Player player)
        {
            player.itemTime = 2;
            player.itemAnimation = 2;
            player.itemRotation = Projectile.rotation * player.direction;
        }

        // Dust trail
        private void CreateDustTrail()
        {
            if (Projectile.frame == 1 || Projectile.frame == 4)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 pos = Projectile.Center
                                  + Main.rand.NextVector2Circular(20, 20);

                    int dust = Dust.NewDust(
                        pos, 0, 0,
                        DustID.SilverFlame,
                        0f, 0f, 0,
                        default, 0.7f
                    );

                    Main.dust[dust].velocity *= 0.1f;
                    Main.dust[dust].noGravity = true;
                }
            }
        }

        // Draw with sprite scale

        public override bool PreDraw(ref Color lightColor)
        {
            // Scale visually without breaking hitbox
            Projectile.scale = 4f;
            return true;
        }
    }
}

