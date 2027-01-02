using BeefsMod.Content.Accessories;
using BeefsMod.Content.Items.Materials;
using BeefsMod.Content.Weapons.Magic.Projectiles;
using BeefsMod.Content.Weapons.Magic.Projectiles.Infusions.Light;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace BeefsMod.Content.Weapons.Magic
{
    public class LesserScrollOfArcane : ModItem
    {
        public string lightInfusion = "ice";
        public string lightInfusionToolTip = "";
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;

            Item.rare = ItemRarityID.Green;
            Item.DamageType = DamageClass.Magic;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.damage = 20;
            Item.useTime = 1;
            Item.useAnimation = 1;
            Item.useTurn = true;
            //Item.UseSound = SoundID.Item60;
            //Item.knockBack = 1f;
            Item.value = Item.sellPrice(gold: 8);
            //Item.shootSpeed = 1f;
            Item.shoot = ProjectileID.PurificationPowder; //temp
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.mana = 5;
        }

        public override bool CanShoot(Player player)
        {
            if (lightInfusion != "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (lightInfusion == "fire")
            {
                mult *= 1.4f;
            }

            if (lightInfusion == "ice")
            {
                reduce *= 0.8f;
            }
        }

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            if (lightInfusion == "fire")
            {
                damage.Base = 35;
            }

            if (lightInfusion == "ice")
            {
                
                damage.Base = 0;
            }
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (lightInfusion == "fire")
            {
                Item.useTime = 30;
                Item.useAnimation = 30;
                Item.shootSpeed = 7f;
                SoundEngine.PlaySound(SoundID.Item20);
                type = ModContent.ProjectileType<FireInfusionLightProjectile>();
                //damage += 30;

            }

            if (lightInfusion == "ice")
            {
                Item.useTime = 7;
                Item.useAnimation = 7;
                Item.shootSpeed = 10f;
                SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.6f });

                Vector2 newVelocity = velocity.RotatedByRandom(MathHelper.ToRadians(40));

                velocity = newVelocity;

                //damage -= 10;

                type = ModContent.ProjectileType<IceInfusionLightProjectile>();
            }
        }
        /*public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (lightInfusion == "fire")
            {
                Item.useTime = 30;
                Item.useAnimation = 30;
                Item.shootSpeed = 7f;
                SoundEngine.PlaySound(SoundID.Item20);
                Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<FireInfusionLightProjectile>(), damage + 20, knockback);
            }

            return false;
        }*/

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (lightInfusion == "fire")
            {
                var line = new TooltipLine(Mod, "Light Infusion", "Fire Light Infusion: shoot small fireballs")
                {
                    OverrideColor = new Color(253, 91, 3)
                };

                tooltips.Add(line);  

                
            }

            if (lightInfusion == "ice")
            {
                var line = new TooltipLine(Mod, "Light Infusion", "Ice Light Infusion: shoot a spread of short ranged icicles")
                {
                    OverrideColor = new Color(24, 93, 182)
                };

                tooltips.Add(line);
            }

            if (lightInfusion == "")
            {
                var line = new TooltipLine(Mod, "Light Infusion", "No infusions currently applied")
                {
                    OverrideColor = new Color(70, 70, 70)
                };

                tooltips.Add(line);
            }
        }


        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.DemoniteBar, 5)
                .AddIngredient(ItemID.FallenStar, 15)
                .AddIngredient(ModContent.ItemType<PaperItem>(), 10)
                .AddTile(TileID.Bookcases)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.CrimtaneBar, 5)
                .AddIngredient(ItemID.FallenStar, 15)
                .AddIngredient(ModContent.ItemType<PaperItem>(), 10)
                .AddTile(TileID.Bookcases)
                .Register();

            //recepie for books
            Recipe recipe = Recipe.Create(ItemID.Book);
            recipe.AddIngredient(ModContent.ItemType<PaperItem>(), 5);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
