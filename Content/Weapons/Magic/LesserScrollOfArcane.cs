using BeefsMod.Content.Accessories;
using BeefsMod.Content.Items.Materials;
using BeefsMod.Content.Weapons.Magic.Projectiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace BeefsMod.Content.Weapons.Magic
{
    public class LesserScrollOfArcane : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;

            Item.rare = ItemRarityID.Green;
            Item.DamageType = DamageClass.Magic;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.damage = 1;
            Item.useTime = 1;
            Item.useAnimation = 1;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item60;
            Item.knockBack = 1f;
            Item.value = Item.sellPrice(gold: 8);
            Item.shootSpeed = 1f;
            Item.shoot = ProjectileID.PurificationPowder; //temp
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.mana = 1;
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
