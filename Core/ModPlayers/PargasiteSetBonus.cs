using BeefsMod.Content.Buffs;
using BeefsMod.Content.Buffs;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace BeefsMod.Core.ModPlayers
{
    public class PargasiteSetBonus : ModPlayer
    {
        public bool hasPargasite;

        public override void ResetEffects()
        {
            hasPargasite = false;
        }
    }

    public class PargasiteRangedDamageBoost : GlobalItem
    {
        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (player.GetModPlayer<PargasiteSetBonus>().hasPargasite && hit.DamageType == DamageClass.Magic)
                player.AddBuff(ModContent.BuffType<PargasiteRangedBuff>(), 300);
        }
    }

    public class PargasiteRangedDamageBoostProjectile : GlobalProjectile
    {
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.player[projectile.owner].GetModPlayer<PargasiteSetBonus>().hasPargasite && projectile.CountsAsClass(DamageClass.Magic))
            {
                Main.player[projectile.owner].AddBuff(ModContent.BuffType<PargasiteRangedBuff>(), 300);

                //create visual on hit
                for (int i = 0; i < 10; i++)
                {
                    Vector2 velocity = Vector2.One.RotatedBy(MathHelper.TwoPi * (i / 3f));

                    Dust.NewDustPerfect(target.Center, DustID.GreenMoss, velocity * 2f, 0, default, 1.5f).noGravity = true;
                }
            }
                
        }
    }

    public class PargasiteMagicDamageBoost : GlobalItem
    {
        public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (player.GetModPlayer<PargasiteSetBonus>().hasPargasite && hit.DamageType == DamageClass.Ranged)
                player.AddBuff(ModContent.BuffType<PargasiteMagicBuff>(), 300);
        }
    }

    public class PargasiteMagicDamageBoostProjectile : GlobalProjectile
    {
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.player[projectile.owner].GetModPlayer<PargasiteSetBonus>().hasPargasite && projectile.CountsAsClass(DamageClass.Ranged))
            {
                Main.player[projectile.owner].AddBuff(ModContent.BuffType<PargasiteMagicBuff>(), 300);

                //create visual on hit
                for (int i = 0; i < 10; i++)
                {
                    Vector2 velocity = Vector2.One.RotatedBy(MathHelper.TwoPi * (i / 3f));

                    Dust.NewDustPerfect(target.Center, DustID.GreenMoss, velocity * 2f, 0, default, 1.5f).noGravity = true;
                }
            }
                


        }
    }
}

