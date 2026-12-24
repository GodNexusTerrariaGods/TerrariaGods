using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Common.Systems;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.NPCs.Bosses;
using TerrariaGods.Content.NPCs.Bosses.CosmicMechs;
using TerrariaGods.Content.NPCs.Bosses.DevourerOfCosmos;

namespace TerrariaGods.Content.Items.Consumables
{
    public class CosmicVoidCore : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/SummonItems/CosmicWorm")
            ? "CalamityMod/Items/SummonItems/CosmicWorm" : "Terraria/Images/Item_" + ItemID.CelestialSigil;

        public override void SetDefaults() { Item.width = 28; Item.height = 28; Item.maxStack = 20; Item.useTime = 30; Item.useAnimation = 30; Item.useStyle = ItemUseStyleID.HoldUp; Item.consumable = true; Item.rare = ItemRarityID.Purple; Item.color = new Color(215, 70, 255); }
        public override bool CanUseItem(Player player) => DownedBossSystem.downedCosmosHarbinger && !NPC.AnyNPCs(ModContent.NPCType<DevourerOfCosmosHead>());
        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer) { SoundEngine.PlaySound(SoundID.Roar, player.position); int t = ModContent.NPCType<DevourerOfCosmosHead>(); if (Main.netMode != NetmodeID.MultiplayerClient) NPC.SpawnOnPlayer(player.whoAmI, t); else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: t); }
            return true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ModContent.ItemType<AbyssalCinder>(), 30).AddTile(TileID.LunarCraftingStation).Register();
    }

    public class BlazingDragonEgg : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/SummonItems/BlessedPhoenixEgg")
            ? "CalamityMod/Items/SummonItems/BlessedPhoenixEgg" : "Terraria/Images/Item_" + ItemID.SolarTablet;

        public override void SetDefaults() { Item.width = 28; Item.height = 28; Item.maxStack = 20; Item.useTime = 30; Item.useAnimation = 30; Item.useStyle = ItemUseStyleID.HoldUp; Item.consumable = true; Item.rare = ItemRarityID.Purple; Item.color = new Color(255, 135, 55); }
        public override bool CanUseItem(Player player) => DownedBossSystem.downedDevourerOfCosmos && !NPC.AnyNPCs(ModContent.NPCType<YharonBlazingDragon>());
        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer) { SoundEngine.PlaySound(SoundID.Roar, player.position); int t = ModContent.NPCType<YharonBlazingDragon>(); if (Main.netMode != NetmodeID.MultiplayerClient) NPC.SpawnOnPlayer(player.whoAmI, t); else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: t); }
            return true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.FragmentSolar, 15).AddIngredient(ModContent.ItemType<AbyssalCinder>(), 35).AddTile(TileID.LunarCraftingStation).Register();
    }

    public class CosmicExoPrism : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/Materials/ExoPrism")
            ? "CalamityMod/Items/Materials/ExoPrism" : "Terraria/Images/Item_" + ItemID.MechanicalBatteryPiece;

        public override void SetDefaults() { Item.width = 28; Item.height = 28; Item.maxStack = 20; Item.useTime = 30; Item.useAnimation = 30; Item.useStyle = ItemUseStyleID.HoldUp; Item.consumable = true; Item.rare = ItemRarityID.Purple; Item.color = new Color(150, 220, 255); }
        public override bool CanUseItem(Player player) => DownedBossSystem.downedYharonBlazingDragon && !NPC.AnyNPCs(ModContent.NPCType<CosmicAres>());
        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int[] trio = { ModContent.NPCType<CosmicAres>(), ModContent.NPCType<CosmicArtemis>(), ModContent.NPCType<CosmicApollo>() };
                foreach (int bossType in trio)
                {
                    if (Main.netMode != NetmodeID.MultiplayerClient) NPC.SpawnOnPlayer(player.whoAmI, bossType);
                    else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: bossType);
                }
            }
            return true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.LunarBar, 15).AddIngredient(ModContent.ItemType<AbyssalCinder>(), 40).AddTile(TileID.LunarCraftingStation).Register();
    }

    public class BrimstoneGoddessChalice : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/SummonItems/AshesofCalamity")
            ? "CalamityMod/Items/SummonItems/AshesofCalamity" : "Terraria/Images/Item_" + ItemID.GuideVoodooDoll;

        public override void SetDefaults() { Item.width = 28; Item.height = 28; Item.maxStack = 20; Item.useTime = 30; Item.useAnimation = 30; Item.useStyle = ItemUseStyleID.HoldUp; Item.consumable = true; Item.rare = ItemRarityID.Purple; Item.color = new Color(255, 65, 95); }
        public override bool CanUseItem(Player player) => DownedBossSystem.downedCosmicMechs && !NPC.AnyNPCs(ModContent.NPCType<BrimstoneGoddessCalamitas>());
        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer) { SoundEngine.PlaySound(SoundID.Roar, player.position); int t = ModContent.NPCType<BrimstoneGoddessCalamitas>(); if (Main.netMode != NetmodeID.MultiplayerClient) NPC.SpawnOnPlayer(player.whoAmI, t); else NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: t); }
            return true;
        }
        public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.LunarBar, 20).AddIngredient(ModContent.ItemType<AbyssalCinder>(), 50).AddTile(TileID.LunarCraftingStation).Register();
    }
}
