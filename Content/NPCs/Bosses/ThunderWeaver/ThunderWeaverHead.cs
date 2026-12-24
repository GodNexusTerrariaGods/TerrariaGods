using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Common.Systems;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Content.NPCs.Bosses.ThunderWeaver
{
    [AutoloadBossHead]
    public class ThunderWeaverHead : ModNPC
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/NPCs/StormWeaver/StormWeaverHead"))
                    return "CalamityMod/NPCs/StormWeaver/StormWeaverHead";

                if (ModContent.HasAsset("ThoriumMod/NPCs/BossTheGrandThunderBird/TheGrandThunderBird"))
                    return "ThoriumMod/NPCs/BossTheGrandThunderBird/TheGrandThunderBird";

                return "Terraria/Images/NPC_" + NPCID.WyvernHead;
            }
        }

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.CultistBoss;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 36;
            NPC.height = 36;
            NPC.scale = 0.85f; // Compact, agile worm scale
            NPC.damage = 78;
            NPC.defense = 28;
            NPC.lifeMax = 48000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = NPCAIStyleID.Worm;
            AIType = NPCID.WyvernHead;
            NPC.value = Item.buyPrice(gold: 18);
            NPC.color = new Color(90, 210, 255);

            if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/StormWeaver"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/StormWeaver");
            else
                Music = MusicID.Boss3;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
                new FlavorTextBestiaryInfoElement("A storm-forged sky serpent that hunts in the upper atmosphere, discharging condensed lightning bolts.")
            });
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            // Spawn 14 body segments + 1 tail on first tick
            if (NPC.localAI[0] == 0f && Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.localAI[0] = 1f;
                int previous = NPC.whoAmI;
                int bodyType = ModContent.NPCType<ThunderWeaverBody>();
                int tailType = ModContent.NPCType<ThunderWeaverTail>();

                for (int i = 0; i < 14; i++)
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

            // Fires compact lightning bolts every 80 ticks
            NPC.ai[2]++;
            if (NPC.ai[2] % 80 == 0 && player.active && !player.dead && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 vel = NPC.DirectionTo(player.Center) * 12f;
                int proj = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel, ProjectileID.MartianTurretBolt, 28, 1f, Main.myPlayer);
                Main.projectile[proj].scale = 0.75f; // Smaller, crisp projectile scale
            }
        }

        public override void OnKill()
        {
            DownedBossSystem.downedThunderWeaver = true;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 18, 30));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BrimstoneCataclysm>(), 3));
        }
    }
}
