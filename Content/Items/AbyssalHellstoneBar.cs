using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Tiles;

namespace TerrariaGods.Content.Items.Placeable
{
    public class AbyssalHellstoneBar : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Materials/UnholyCore"))
                    return "CalamityMod/Items/Materials/UnholyCore";

                if (ModContent.HasAsset("ThoriumMod/Items/Valadium/ValadiumIngot"))
                    return "ThoriumMod/Items/Valadium/ValadiumIngot";

                if (ModContent.HasAsset("StarlightRiver/Content/Items/Vitric/VitricOre"))
                    return "StarlightRiver/Content/Items/Vitric/VitricOre";

                return "Terraria/Images/Item_" + ItemID.HellstoneBar;
            }
        }

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AbyssalHellstoneBarTile>());
            Item.width = 20;
            Item.height = 20;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ItemRarityID.LightRed;
            Item.color = new Color(235, 60, 160);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AbyssalHellstoneOre>(), 3)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 1)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}
