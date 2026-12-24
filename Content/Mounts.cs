using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Mounts;

namespace TerrariaGods.Content.Items.Mounts
{
    public class AbyssalWarhorn : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Mounts/Brimrose"))
                    return "CalamityMod/Items/Mounts/Brimrose";

                if (ModContent.HasAsset("StarlightRiver/Content/Items/Misc/StarlightPendant"))
                    return "StarlightRiver/Content/Items/Misc/StarlightPendant";

                return "Terraria/Images/Item_" + ItemID.AncientHorn;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item79;
            Item.noMelee = true;
            Item.mountType = ModContent.MountType<AbyssalHellhoundMount>();
            Item.color = new Color(235, 65, 165);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 15)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}
