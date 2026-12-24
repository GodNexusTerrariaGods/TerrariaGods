using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.NPCs.Bosses.ElectricWeaver;

namespace TerrariaGods.Content.Items.Consumables
{
    public class ElectricArcWorm : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/SummonItems/CosmicWorm"))
                    return "CalamityMod/Items/SummonItems/CosmicWorm";

                return "Terraria/Images/Item_" + ItemID.MechanicalWorm;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Red;
            Item.color = new Color(130, 175, 255);
        }

        public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<ElectricWeaverHead>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<ElectricWeaverHead>();

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 8)
                .AddIngredient(ItemID.FragmentVortex, 10)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 20)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
