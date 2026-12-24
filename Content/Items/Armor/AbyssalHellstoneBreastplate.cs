using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Placeable;

namespace TerrariaGods.Content.Items.Armor
{
    public class AbyssalHellstoneBreastplate : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Armor/Brimflame/BrimflameRobes"))
                    return "CalamityMod/Items/Armor/Brimflame/BrimflameRobes";

                if (ModContent.HasAsset("ThoriumMod/Items/Magma/MagmaBreastplate"))
                    return "ThoriumMod/Items/Magma/MagmaBreastplate";

                return "Terraria/Images/Item_" + ItemID.MoltenBreastplate;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 24;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 16;
            Item.bodySlot = ArmorIDs.Body.MoltenBreastplate;
            Item.color = new Color(235, 65, 155);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.10f;
            player.GetAttackSpeed(DamageClass.Generic) += 0.10f;
            player.endurance += 0.05f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AbyssalHellstoneBar>(), 20)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 15)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}
