using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;

namespace TerrariaGods.Content.Items.Material
{
    public class AbyssalSoulCore : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModLoader.TryGetMod("FargowiltasSouls", out Mod fargo) && fargo.TryFind("BerserkerSoul", out ModItem soul))
                    return soul.Texture;

                return "Terraria/Images/Item_" + ItemID.MagmaStone;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.material = true; // Marks it as a crafting material for PrimordialAbyssAegis
            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.Yellow;
            Item.color = new Color(235, 65, 145);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += 0.15f;
            player.GetCritChance(DamageClass.Melee) += 10f;
            player.magmaStone = true;
            player.fireWalk = true;
            player.lavaImmune = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MagmaStone)
                .AddIngredient(ItemID.AvengerEmblem)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
