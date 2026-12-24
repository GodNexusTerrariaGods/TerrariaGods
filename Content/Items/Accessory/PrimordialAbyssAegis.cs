using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Material;
using TerrariaGods.Content.Items.Materials;

namespace TerrariaGods.Content.Items.Accessories
{
    public class PrimordialAbyssAegis : ModItem
    {
        public override string Texture
        {
            get
            {
                // 1. Thorium Mod shields
                if (ModContent.HasAsset("ThoriumMod/Items/Terrarium/TerrariumDefender"))
                    return "ThoriumMod/Items/Terrarium/TerrariumDefender";

                if (ModContent.HasAsset("ThoriumMod/Items/Magma/MagmaShield"))
                    return "ThoriumMod/Items/Magma/MagmaShield";

                // 2. Calamity shield fallback
                if (ModContent.HasAsset("CalamityMod/Items/Accessories/AsgardianAegis"))
                    return "CalamityMod/Items/Accessories/AsgardianAegis";

                // 3. Vanilla Ankh Shield fallback
                return "Terraria/Images/Item_" + ItemID.AnkhShield;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 38;
            Item.accessory = true;
            Item.defense = 10;
            Item.value = Item.sellPrice(gold: 16);
            Item.rare = ItemRarityID.Cyan;
            Item.color = new Color(235, 70, 120);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.noKnockback = true;
            player.fireWalk = true;
            player.lavaImmune = true;
            player.buffImmune[BuffID.OnFire] = true;
            player.buffImmune[BuffID.OnFire3] = true;
            player.buffImmune[BuffID.ShadowFlame] = true;
            player.GetDamage(DamageClass.Generic) += 0.10f;
        }

        public override void AddRecipes()
        {
            _ = CreateRecipe()
                .AddIngredient(ItemID.ObsidianShield)
                .AddIngredient(itemID: ModContent.ItemType<AbyssalSoulCore>())
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 25)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }

}