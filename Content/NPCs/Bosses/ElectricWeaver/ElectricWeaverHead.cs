using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Common.Systems;
using TerrariaGods.Content.Items.Accessories;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Content.NPCs.Bosses.ElectricWeaver
{
    [AutoloadBossHead]
    public class ElectricWeaverHead : ModNPC
    {
        public override string Texture
        {
            get
            {
                // Borrows Devourer of Gods head sprite at a smaller, sleeker scale
                if (ModContent.HasAsset("CalamityMod/NPCs/DevourerofGods/DevourerofGodsHead"))
                    return "CalamityMod/NPCs/DevourerofGods/DevourerofGodsHead";

                return "Terraria/Images/NPC_" + NPCID.TheDestroyer;
            }
        }

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.TheDestroyer;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 44;
            NPC.height = 44;
            NPC.scale = 0.72f; // Smaller Devourer of Gods scale
            NPC.damage = 130;
            NPC.defense = 50;
            NPC.lifeMax = 260000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = NPCAIStyleID.Worm;
            AIType = NPCID.TheDestroyer;
            NPC.value = Item.buyPrice(gold: 65);
            NPC.color = new Color(130, 175, 255);

            if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/DevourerOfGods"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/DevourerOfGods");
            else
                Music = MusicID.OtherworldlyLunarBoss;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("A compact, hyper-charged cosmic serpent modeled after the Devourer, weaving high-voltage void arcs.")
            });
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            // Spawn 18 body segments + 1 tail on first tick
            if (NPC.localAI[0] == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.localAI[0] = 1f;
                int previous = NPC.whoAmI;
                int bodyType = ModContent.NPCType<ElectricWeaverBody>();
                int tailType = ModContent.NPCType<ElectricWeaverTail>();

                for (int i = 0; i < 18; i++)
                {
                    int next = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, bodyType, NPC.whoAmI);
                    Main.npc[next].ai[1] = previous;
                    Main.npc[next].realLife = NPC.whoAmI;
                    previous = next;
                }

                int tail = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, tailType, NPC.whoAmI);
                Main.npc[tail].ai[1] = previous;
                Main.npc[tail].realLife = NPC.whoAmI;
            }

            // Fires a compact 3-way electric cosmic spread every 65 ticks
            NPC.ai[2]++;
            if (NPC.ai[2] % 65 == 0 && player.active && !player.dead && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 baseVel = NPC.DirectionTo(player.Center) * 14f;
                for (int i = -1; i <= 1; i++)
                {
                    int proj = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, baseVel.RotatedBy(MathHelper.ToRadians(12 * i)), ProjectileID.NebulaLaser, 42, 1f, Main.myPlayer);
                    Main.projectile[proj].scale = 0.70f; // Small, sharp electric bolt scale
                }
            }
        }

        public override void OnKill()
        {
            DownedBossSystem.downedElectricWeaver = true;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 30, 50));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalGodslayer>(), 3));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalSeraphWings>(), 3));
        }
    }
}
