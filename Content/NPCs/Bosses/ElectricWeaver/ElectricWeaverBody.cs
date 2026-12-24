using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.NPCs.Bosses.ElectricWeaver
{
    public class ElectricWeaverBody : ModNPC
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/NPCs/DevourerofGods/DevourerofGodsBody"))
                    return "CalamityMod/NPCs/DevourerofGods/DevourerofGodsBody";

                return "Terraria/Images/NPC_" + NPCID.TheDestroyerBody;
            }
        }

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 40;
            NPC.height = 40;
            NPC.scale = 0.72f;
            NPC.damage = 90;
            NPC.defense = 60;
            NPC.lifeMax = 260000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = NPCAIStyleID.Worm;
            AIType = NPCID.TheDestroyerBody;
            NPC.dontCountMe = true;
            NPC.color = new Color(130, 175, 255);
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
