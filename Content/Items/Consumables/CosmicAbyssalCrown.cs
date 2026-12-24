using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.NPCs.Bosses;

namespace TerrariaGods.Content.Items.Consumables
{
    public class CosmicAbyssalCrown : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("ThoriumMod/Items/BossThePrimordials/DoomSayersCoin"))
                    return "ThoriumMod/Items/BossThePrimordials/DoomSayersCoin";

                if (ModContent.HasAsset("CalamityMod/Items/SummonItems/CosmicWorm"))
                    return "CalamityMod/Items/SummonItems/CosmicWorm";

                return "Terraria/Images/Item_" + ItemID.CelestialSigil;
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
            Item.color = new Color(210, 60, 255);
        }

        public override bool CanUseItem(Player player)
        {
            return !NPC.AnyNPCs(ModContent.NPCType<CosmosHarbinger>());
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<CosmosHarbinger>();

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
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentNebula, 10)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 25)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
