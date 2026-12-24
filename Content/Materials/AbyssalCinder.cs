using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.Items.Materials
{
    public class AbyssalCinder : ModItem
    {
        // Reuses vanilla Living Fire Block sprite tinted abyssal purple
        public override string Texture => "Terraria/Images/Item_" + ItemID.LivingFireBlock;

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 25);
            Item.rare = ItemRarityID.Orange;
            Item.color = new Color(170, 45, 230);
        }

        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient(ItemID.HellstoneBar, 1)
                .AddIngredient(ItemID.Obsidian, 3)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}
