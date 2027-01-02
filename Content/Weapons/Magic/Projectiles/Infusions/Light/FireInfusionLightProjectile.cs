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
    public class FireInfusionLightProjectile : ModProjectile
    {

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 6;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            //Projectile.damage = 20;
            //Projectile.knockBack = 3f;
            Projectile.ignoreWater = false;
            Projectile.penetrate = 1;
            //Projectile.aiStyle = 1;
            //Projectile.spee

            AIType = ProjectileID.Bullet;
            
        }

        public override void AI()
        {
            if (Main.rand.NextBool(2))
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);

                Dust dust = Main.dust[d];

                dust.noGravity = true;
            }

            //fix the bug where on the first use of the weapon, a fireball would apper that did not move
            if (Projectile.velocity.X == 0)
            {
                Projectile.Kill();
            }
        }

        public override void PostAI()
        {
            // All projectiles have timers that help to delay certain events
            // Projectile.ai[0], Projectile.ai[1] — timers that are automatically synchronized on the client and server
            // Projectile.localAI[0], Projectile.localAI[0] — only on the client
            // In this example, a timer is used to control the fade in / out and despawn of the projectile
            Projectile.ai[0] += 1f;

            //FadeInAndOut();

            // Slow down

            // Loop through the 4 animation frames, spending 5 ticks on each
            // Projectile.frame — index of current frame
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                // Or more compactly Projectile.frame = ++Projectile.frame % Main.projFrames[Type];
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            /*// SpriteEffects helps to flip texture horizontally and vertically
            SpriteEffects spriteEffects = SpriteEffects.None;
            if (Projectile.spriteDirection == -1)
                spriteEffects = SpriteEffects.FlipHorizontally;*/

            // Getting texture of projectile
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            // Calculating frameHeight and current Y pos dependence of frame
            // If texture without animation frameHeight is always texture.Height and startY is always 0
            int frameHeight = texture.Height / Main.projFrames[Type];
            int startY = frameHeight * Projectile.frame;

            // Get this frame on texture
            Rectangle sourceRectangle = new Rectangle(0, startY, texture.Width, frameHeight);

            // Alternatively, you can skip defining frameHeight and startY and use this:
            // Rectangle sourceRectangle = texture.Frame(1, Main.projFrames[Type], frameY: Projectile.frame);

            Vector2 origin = sourceRectangle.Size() / 2f;

            // If image isn't centered or symmetrical you can specify origin of the sprite
            // (0,0) for the upper-left corner
            float offsetX = 20f;
            origin.X = (float)(Projectile.spriteDirection == 1 ? sourceRectangle.Width - offsetX : offsetX);

            // If sprite is vertical
            // float offsetY = 20f;
            // origin.Y = (float)(Projectile.spriteDirection == 1 ? sourceRectangle.Height - offsetY : offsetY);


            // Applying lighting and draw current frame
            Color drawColor = Projectile.GetAlpha(lightColor);
            Main.EntitySpriteDraw(texture,
                Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY),
                sourceRectangle, drawColor, Projectile.rotation, origin, Projectile.scale, default, 0);

            // It's important to return false, otherwise we also draw the original texture.
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item73 with { Volume = 1f }, Projectile.Center);

            for (int i = 0; i < 4; i++)
            {
                Vector2 velocity = Vector2.One.RotatedByRandom(MathHelper.ToRadians(360));

                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, velocity * 2.5f, 0, default, 1.5f).noGravity = false;
            }

            target.AddBuff(BuffID.OnFire3, 300);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Item73 with { Volume = 1f }, Projectile.Center);

            for (int i = 0; i < 4; i++)
            {
                Vector2 velocity = Vector2.One.RotatedByRandom(MathHelper.ToRadians(360));

                Dust.NewDustPerfect(Projectile.Center, DustID.Torch, velocity * 2f, 0, default, 1.5f).noGravity = false;
            }

            return true;
        }

    }
}
