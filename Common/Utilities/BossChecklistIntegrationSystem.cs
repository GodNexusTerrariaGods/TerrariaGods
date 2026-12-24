using System;
using System.Collections.Generic;
using Terraria.Localization;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Consumables;
using TerrariaGods.Content.NPCs.Bosses;
using TerrariaGods.Content.NPCs.Bosses.CosmicMechs;
using TerrariaGods.Content.NPCs.Bosses.DevourerOfCosmos;
using TerrariaGods.Content.NPCs.Bosses.ElectricWeaver;
using TerrariaGods.Content.NPCs.Bosses.ThunderWeaver;

namespace TerrariaGods.Common.Systems
{
    public class BossChecklistIntegrationSystem : ModSystem
    {
        public override void PostSetupContent()
        {
            if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
                return;

            // 1. Hellfire Warden (6.5f)
            TryLogBoss(bossChecklist, nameof(HellfireWarden), 6.5f,
                () => DownedBossSystem.downedHellfireWarden,
                new List<int> { ModContent.NPCType<HellfireWarden>() },
                ModContent.ItemType<CinderIdol>(),
                "Use a Cinder Idol in The Underworld.");

            // 2. Thunder Weaver (12.5f)
            TryLogBoss(bossChecklist, nameof(ThunderWeaverHead), 12.5f,
                () => DownedBossSystem.downedThunderWeaver,
                new List<int>
                {
                    ModContent.NPCType<ThunderWeaverHead>(),
                    ModContent.NPCType<ThunderWeaverBody>(),
                    ModContent.NPCType<ThunderWeaverTail>()
                },
                ModContent.ItemType<ThunderCore>(),
                "Use a Thunder Core anytime in Hardmode.");

            // 3. Electric Weaver (18.2f)
            TryLogBoss(bossChecklist, nameof(ElectricWeaverHead), 18.2f,
                () => DownedBossSystem.downedElectricWeaver,
                new List<int>
                {
                    ModContent.NPCType<ElectricWeaverHead>(),
                    ModContent.NPCType<ElectricWeaverBody>(),
                    ModContent.NPCType<ElectricWeaverTail>()
                },
                ModContent.ItemType<ElectricArcWorm>(),
                "Use an Electric Arc Worm after defeating Moon Lord.");

            // 4. Cosmos Harbinger (23.5f)
            TryLogBoss(bossChecklist, nameof(CosmosHarbinger), 23.5f,
                () => DownedBossSystem.downedCosmosHarbinger,
                new List<int> { ModContent.NPCType<CosmosHarbinger>() },
                ModContent.ItemType<CosmicAbyssalCrown>(),
                "Use a Cosmic Abyssal Crown after defeating Electric Weaver.");

            // 5. Devourer of Cosmos (24.0f)
            TryLogBoss(bossChecklist, nameof(DevourerOfCosmosHead), 24.0f,
                () => DownedBossSystem.downedDevourerOfCosmos,
                new List<int>
                {
                    ModContent.NPCType<DevourerOfCosmosHead>(),
                    ModContent.NPCType<DevourerOfCosmosBody>(),
                    ModContent.NPCType<DevourerOfCosmosTail>()
                },
                ModContent.ItemType<CosmicVoidCore>(),
                "Use a Cosmic Void Core after defeating Cosmos Harbinger.");

            // 6. Yharon, Blazing Dragon (24.5f)
            TryLogBoss(bossChecklist, nameof(YharonBlazingDragon), 24.5f,
                () => DownedBossSystem.downedYharonBlazingDragon,
                new List<int> { ModContent.NPCType<YharonBlazingDragon>() },
                ModContent.ItemType<BlazingDragonEgg>(),
                "Use a Blazing Dragon Egg after defeating Devourer of Cosmos.");

            // 7. Cosmic Mechs Trio (25.0f)
            TryLogBoss(bossChecklist, nameof(CosmicAres), 25.0f,
                () => DownedBossSystem.downedCosmicMechs,
                new List<int>
                {
                    ModContent.NPCType<CosmicAres>(),
                    ModContent.NPCType<CosmicArtemis>(),
                    ModContent.NPCType<CosmicApollo>()
                },
                ModContent.ItemType<CosmicExoPrism>(),
                "Use a Cosmic Exo Prism after defeating Yharon, Blazing Dragon.");

            // 8. Brimstone Goddess Calamitas (25.5f)
            TryLogBoss(bossChecklist, nameof(BrimstoneGoddessCalamitas), 25.5f,
                () => DownedBossSystem.downedBrimstoneGoddessCalamitas,
                new List<int> { ModContent.NPCType<BrimstoneGoddessCalamitas>() },
                ModContent.ItemType<BrimstoneGoddessChalice>(),
                "Use a Brimstone Goddess Chalice after defeating the Cosmic Mechs.");
        }

        private void TryLogBoss(Mod bossChecklist, string internalName, float weight, Func<bool> downed, List<int> npcIDs, int spawnItem, string spawnText)
        {
            try
            {
                LocalizedText spawnInfo = Language.GetOrRegister($"Mods.TerrariaGods.BossChecklist.{internalName}.SpawnInfo", () => spawnText);

                bossChecklist.Call(
                    "LogBoss",
                    Mod,
                    internalName,
                    weight,
                    downed,
                    npcIDs,
                    new Dictionary<string, object>
                    {
                        ["spawnItems"] = spawnItem,
                        ["spawnInfo"] = spawnInfo
                    }
                );
            }
            catch (Exception ex)
            {
                Mod.Logger.Warn($"[BossChecklist] Failed to register {internalName}: {ex.Message}");
            }
        }
    }
}
