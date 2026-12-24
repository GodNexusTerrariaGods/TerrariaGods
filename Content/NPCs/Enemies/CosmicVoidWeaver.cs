using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Biomes;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Content.NPCs.Enemies.CosmicVoidWeaver
{
    public class CosmicVoidweaver : ModNPC
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/NPCs/Astral/AstralProbe"))
                    return "CalamityMod/NPCs/Astral/AstralProbe";

                if (ModContent.HasAsset("ThoriumMod/NPCs/Void/VoidWanderer"))
                    return "ThoriumMod/NPCs/Void/VoidWanderer";

                return "Terraria/Images/NPC_" + NPCID.NebulaBrain;
            }
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.NebulaBrain];
        }

        public override void SetDefaults()
        {
            NPC.width = 52;
            NPC.height = 52;
            NPC.damage = 135;
            NPC.defense = 45;
            NPC.lifeMax = 8500;
            NPC.HitSound = SoundID.NPCHit3;
            NPC.DeathSound = SoundID.NPCDeath3;
            NPC.value = 10000f;
            NPC.knockBackResist = 0.1f;
            NPC.aiStyle = NPCAIStyleID.NebulaFloater;
            AIType = NPCID.NebulaBrain;
            AnimationType = NPCID.NebulaBrain;
            NPC.lavaImmune = true;
            NPC.color = new Color(210, 60, 255);

            SpawnModBiomes = new int[] { ModContent.GetInstance<HellfireAbyssBiome>().Type };
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            // Spawns in the Hellfire Abyss biome after Moon Lord is defeated
            if (NPC.downedMoonlord && spawnInfo.Player.InModBiome<HellfireAbyssBiome>())
                return 0.30f;

            return 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 8, 16));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalInfernoStaff>(), 12));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalHellbow>(), 12));
        }
    }
}
