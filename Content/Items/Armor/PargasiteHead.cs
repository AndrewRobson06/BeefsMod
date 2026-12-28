using BeefsMod.Core.ModPlayers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static BeefsMod.Content.Tiles.PargasiteStoneBlock;
using BeefsMod.Core.ModPlayers;

namespace BeefsMod.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Head)]
    public class PargasiteHead : ModItem
    {
        //public override string Texture => "BeefsMod/Content/Placeholder";
        public static readonly int DamageBonus = 14;
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 10, silver: 40);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 11;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<PargasiteChest>() && legs.type == ModContent.ItemType<PargasiteLegs>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Dealing damage with ranged weapons boosts magic damage by 20% for 5 seconds. Magic damage boosts branged damage by 20% for 5 seconds";
            player.GetModPlayer<PargasiteSetBonus>().hasPargasite = true;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += DamageBonus / 100f; //14% increase damage
            player.GetDamage(DamageClass.Magic) += DamageBonus / 100f; //14% increase damage

        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AdamantiteBar, 10)
                .AddIngredient(ModContent.ItemType<PargasiteItem>(), 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.TitaniumBar, 10)
                .AddIngredient(ModContent.ItemType<PargasiteItem>(), 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
