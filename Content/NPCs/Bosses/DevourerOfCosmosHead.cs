using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.NPCs.Bosses.DevourerOfCosmos
{
    public class DevourerOfCosmosBody : ModNPC
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/NPCs/DevourerofGods/DevourerofGodsBody")
            ? "CalamityMod/NPCs/DevourerofGods/DevourerofGodsBody"
            : "Terraria/Images/NPC_" + NPCID.TheDestroyerBody;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 56;
            NPC.height = 56;
            NPC.damage = 135;
            NPC.defense = 85;
            NPC.lifeMax = 750000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = NPCAIStyleID.Worm;
            AIType = NPCID.TheDestroyerBody;
            NPC.dontCountMe = true;
            NPC.color = new Color(215, 70, 255);
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;

        public override void AI()
        {
            if (!Main.npc[(int)NPC.ai[1]].active) { NPC.life = 0; NPC.active = false; }
        }
    }

    public class DevourerOfCosmosTail : ModNPC
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/NPCs/DevourerofGods/DevourerofGodsTail")
            ? "CalamityMod/NPCs/DevourerofGods/DevourerofGodsTail"
            : "Terraria/Images/NPC_" + NPCID.TheDestroyerTail;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 56;
            NPC.height = 56;
            NPC.damage = 120;
            NPC.defense = 70;
            NPC.lifeMax = 750000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = NPCAIStyleID.Worm;
            AIType = NPCID.TheDestroyerTail;
            NPC.dontCountMe = true;
            NPC.color = new Color(215, 70, 255);
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;

        public override void AI()
        {
            if (!Main.npc[(int)NPC.ai[1]].active) { NPC.life = 0; NPC.active = false; }
        }
    }
}
