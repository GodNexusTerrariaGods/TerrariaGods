using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.NPCs.Bosses.ThunderWeaver
{
    public class ThunderWeaverBody : ModNPC
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/NPCs/StormWeaver/StormWeaverBody"))
                    return "CalamityMod/NPCs/StormWeaver/StormWeaverBody";

                return "Terraria/Images/NPC_" + NPCID.WyvernBody;
            }
        }

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 32;
            NPC.scale = 0.85f;
            NPC.damage = 55;
            NPC.defense = 34;
            NPC.lifeMax = 48000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = NPCAIStyleID.Worm;
            AIType = NPCID.WyvernBody;
            NPC.dontCountMe = true;
            NPC.color = new Color(90, 210, 255);
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;

        public override void AI()
        {
            if (!Main.npc[(int)NPC.ai[1]].active)
            {
                NPC.life = 0;
                NPC.HitEffect();
                NPC.active = false;
            }
        }
    }
}
