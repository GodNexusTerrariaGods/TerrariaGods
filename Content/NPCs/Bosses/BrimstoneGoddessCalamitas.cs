using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Common.Systems;
using TerrariaGods.Common.Utilities;
using TerrariaGods.Content.Items.Accessories;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class BrimstoneGoddessCalamitas : ModNPC
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/NPCs/SupremeCalamitas/SupremeCalamitas")
            ? "CalamityMod/NPCs/SupremeCalamitas/SupremeCalamitas"
            : "Terraria/Images/NPC_" + NPCID.CultistBoss;

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.CultistBoss;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 90;
            NPC.height = 90;
            NPC.damage = 260;
            NPC.defense = 110;
            NPC.lifeMax = 1600000; // True Final Superboss HP
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(platinum: 10);
            NPC.color = new Color(255, 65, 95);

            if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/StainedBrutalCalamity"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/StainedBrutalCalamity");
            else if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/Calamitas"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/Calamitas");
            else
                Music = MusicID.OtherworldlyLunarBoss;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement("Ascended to absolute divine brimstone power—the ultimate judge of Hellfire Abyssal Terraria.")
            });
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead) { NPC.velocity.Y -= 0.9f; NPC.EncourageDespawn(10); return; }

            bool phase2 = BossAIHelper.IsBelowLifeRatio(NPC, 0.50f);
            bool phase3 = BossAIHelper.IsBelowLifeRatio(NPC, 0.20f);
            NPC.ai[0]++;
            NPC.ai[1] += 0.04f;

            // Aggressive circular weave around the player
            Vector2 offset = new Vector2((float)System.Math.Cos(NPC.ai[0] * 0.035f) * 340f, (float)System.Math.Sin(NPC.ai[0] * 0.035f) * 240f);
            BossAIHelper.HoverTo(NPC, player.Center + offset, phase3 ? 25f : 20f, 12f);

            // Attack 1: Dense Brimstone Fireball Fan
            if (NPC.ai[0] % (phase3 ? 35 : 50) == 0)
            {
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.CultistBossFireBall, phase2 ? 7 : 5, 48f, 16f, 82);
            }

            // Attack 2: Bullet-Hell Spiral Ring
            if (NPC.ai[0] % (phase2 ? 120 : 160) == 0)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.InfernoHostileBolt, phase3 ? 20 : 14, 11f, 80, NPC.ai[1]);
            }

            // Attack 3: Cosmic Brimstone Teleport + Dash
            if (phase2 && NPC.ai[0] % 240 == 0)
            {
                BossAIHelper.TeleportNear(NPC, player.Center, 350f);
                BossAIHelper.DashAt(NPC, player.Center, 28f);
            }

            if (Main.rand.NextBool())
            {
                Dust fire = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Torch, 0f, 0f, 100, default, 1.9f);
                fire.noGravity = true;
            }
        }

        public override void OnKill() => DownedBossSystem.downedBrimstoneGoddessCalamitas = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 100, 150));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalGodslayer>(), 1));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrimordialAbyssAegis>(), 1));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalSeraphWings>(), 1));
        }
    }
}
