using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;

namespace TerrariaGods.Content.Items.Accessories
{
    [AutoloadEquip(EquipType.Wings)]
    public class AbyssalSeraphWings : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Accessories/Wings/DrewsWings"))
                    return "CalamityMod/Items/Accessories/Wings/DrewsWings";

                if (ModContent.HasAsset("CalamityMod/Items/Accessories/Wings/TarragonWings"))
                    return "CalamityMod/Items/Accessories/Wings/TarragonWings";

                return "Terraria/Images/Item_" + ItemID.DemonWings;
            }
        }

        public override void SetStaticDefaults()
        {
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(210, 9.5f, 2.6f);
        }

        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 32;
            Item.value = Item.sellPrice(gold: 12);
            Item.rare = ItemRarityID.Yellow;
            Item.accessory = true;
            Item.color = new Color(235, 65, 150);
        }

        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising, ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            ascentWhenFalling = 0.95f;
            ascentWhenRising = 0.18f;
            maxCanAscendMultiplier = 1.1f;
            maxAscentMultiplier = 3.2f;
            constantAscend = 0.15f;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.moveSpeed += 0.20f;
            player.lavaImmune = true;
            player.fireWalk = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SoulofFlight, 20)
                .AddIngredient(ItemID.SoulofNight, 15)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 25)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
