using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Tiles;

namespace TerrariaGods.Content.Items.Placeable
{
    public class AbyssalHellstoneOre : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Placeables/Ores/ExodiumCluster"))
                    return "CalamityMod/Items/Placeables/Ores/ExodiumCluster";

                if (ModContent.HasAsset("ThoriumMod/Items/Thorium/ThoriumOre"))
                    return "ThoriumMod/Items/Thorium/ThoriumOre";

                return "Terraria/Images/Item_" + ItemID.Hellstone;
            }
        }

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<AbyssalHellstoneTile>());
            Item.width = 16;
            Item.height = 16;
            Item.value = Item.sellPrice(silver: 18);
            Item.rare = ItemRarityID.Orange;
            Item.color = new Color(225, 55, 160);
        }
    }
}
