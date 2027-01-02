using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;


namespace BeefsMod.Content.Weapons.Magic.Projectiles.Infusions.Light
{
    public class IceInfusionLightProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            //Projectile.damage = 20;
            //Projectile.knockBack = 3f;
            Projectile.ignoreWater = false;
            Projectile.penetrate = 1;
            //Projectile.aiStyle = 1;
            Projectile.timeLeft = 30;
            Projectile.aiStyle = ProjAIStyleID.Arrow;

            AIType = ProjectileID.Bullet;
        }

        public override void AI()
        {
            if (Projectile.timeLeft <= 1)
            {
                SoundEngine.PlaySound(SoundID.Item50);

                for (int i = 0; i < 8; i++)
                {
                    Vector2 velocity = Vector2.One.RotatedBy(MathHelper.TwoPi * (i / 8f));

                    Dust.NewDustPerfect(Projectile.Center, DustID.SnowflakeIce, velocity * 1.3f, 0, default, 1.5f).noGravity = true;
                }
            }

            if (Main.rand.NextBool(2))
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SnowflakeIce);

                Dust dust = Main.dust[d];

                dust.noGravity = true;
            }

            if (Projectile.velocity.X == 0)
            {
                Projectile.Kill();
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item50);

            for (int i = 0; i < 2; i++)
            {
                Vector2 velocity = Vector2.One.RotatedBy(MathHelper.TwoPi * (i / 2f));

                Dust.NewDustPerfect(Projectile.Center, DustID.SnowflakeIce, velocity * 1.3f, 0, default, 1.5f).noGravity = true;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Item50);

            for (int i = 0; i < 2; i++)
            {
                Vector2 velocity = Vector2.One.RotatedBy(MathHelper.TwoPi * (i / 2f));

                Dust.NewDustPerfect(Projectile.Center, DustID.SnowflakeIce, velocity * 1.3f, 0, default, 1.5f).noGravity = true;
            }

            return true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            return base.PreDraw(ref lightColor);
        }
    }
}
