using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace BeefsMod.Content.Accessories
{
    public class GlassCannon : ModItem
    {
        public float DamageBonus = 50;
        public int CritBonus = 15;
        public float DamageTakenIncrease = -100;
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 44;

            Item.value = Item.sellPrice(silver: 60);

            Item.rare = ItemRarityID.Yellow;

            Item.accessory = true;
            Item.defense = -50;

        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += DamageBonus / 100; //50%
            player.GetCritChance(DamageClass.Generic) += CritBonus; //15%
            player.endurance = DamageTakenIncrease / 100; //100%
            player.AddBuff(BuffID.PotionSickness, -1, true, false);

            hideVisual = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GlassCharm>())
                .AddIngredient(ItemID.ChlorophyteBar, 25)
                .AddIngredient(ItemID.SoulofMight, 20)
                .AddIngredient(ItemID.SoulofFright, 20)
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();

        }
    }
}
