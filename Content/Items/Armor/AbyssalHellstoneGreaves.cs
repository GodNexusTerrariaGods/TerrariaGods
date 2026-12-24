using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Placeable;

namespace TerrariaGods.Content.Items.Armor
{
    public class AbyssalHellstoneGreaves : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Armor/Brimflame/BrimflameBoots"))
                    return "CalamityMod/Items/Armor/Brimflame/BrimflameBoots";

                if (ModContent.HasAsset("ThoriumMod/Items/Magma/MagmaGreaves"))
                    return "ThoriumMod/Items/Magma/MagmaGreaves";

                return "Terraria/Images/Item_" + ItemID.MoltenGreaves;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 12;
            Item.legSlot = ArmorIDs.Legs.MoltenGreaves;
            Item.color = new Color(235, 65, 155);
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.20f;
            player.GetCritChance(DamageClass.Generic) += 8f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AbyssalHellstoneBar>(), 15)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 12)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}
