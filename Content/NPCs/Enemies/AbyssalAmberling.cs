using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;

namespace TerrariaGods.Content.NPCs.Enemies
{
    public class AbyssalEmberling : ModNPC
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/NPCs/Crags/InfernalCongealment"))
                    return "CalamityMod/NPCs/Crags/InfernalCongealment";

                return "Terraria/Images/NPC_" + NPCID.Hellbat;
            }
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.Hellbat];
        }

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 30;
            NPC.damage = 32;
            NPC.defense = 10;
            NPC.lifeMax = 110;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 300f;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = NPCAIStyleID.Bat;
            AIType = NPCID.Hellbat;
            AnimationType = NPCID.Hellbat;
            NPC.lavaImmune = true;
            NPC.color = new Color(210, 60, 220);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            // Spawns in The Underworld at any point (including Pre-Hardmode)
            return spawnInfo.Player.ZoneUnderworldHeight ? 0.25f : 0f;
        }

        public override void AI()
        {
            if (Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Shadowflame);
                d.noGravity = true;
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 1, 3));
        }
    }
}
