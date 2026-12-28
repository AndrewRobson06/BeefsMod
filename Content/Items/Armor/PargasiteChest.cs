using BeefsMod.Content.Tiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static BeefsMod.Content.Tiles.PargasiteStoneBlock;

namespace BeefsMod.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Body)]
    public class PargasiteChest : ModItem
    {
        //public override string Texture => "BeefsMod/Content/Placeholder";
        public static readonly int ManaReductionBonus = 15; //15%

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 17, silver: 20);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 14;
        }

        public override void UpdateEquip(Player player)
        {
            player.manaCost -= ManaReductionBonus / 100f;
            player.huntressAmmoCost90 = true; //10%

        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AdamantiteBar, 20)
                .AddIngredient(ModContent.ItemType<PargasiteItem>(), 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.TitaniumBar, 20)
                .AddIngredient(ModContent.ItemType<PargasiteItem>(), 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
