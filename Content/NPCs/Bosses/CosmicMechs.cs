using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Common.Systems;
using TerrariaGods.Common.Utilities;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Content.NPCs.Bosses.CosmicMechs
{
    [AutoloadBossHead]
    public class CosmicAres : ModNPC
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/NPCs/ExoMechs/Ares/AresBody")
            ? "CalamityMod/NPCs/ExoMechs/Ares/AresBody"
            : "Terraria/Images/NPC_" + NPCID.SkeletronPrime;

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.SkeletronPrime;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 130;
            NPC.height = 130;
            NPC.damage = 225;
            NPC.defense = 95;
            NPC.lifeMax = 900000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(platinum: 5);
            NPC.color = new Color(180, 120, 255);

            if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/ExoMechs"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/ExoMechs");
            else if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/InfernalCatharsis"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/InfernalCatharsis");
            else
                Music = MusicID.Boss3;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
                new FlavorTextBestiaryInfoElement("The central war-chassis of the Cosmic Mechs, commanding Artemis and Apollo in synchronized orbital annihilation.")
            });
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead) { NPC.velocity.Y -= 0.8f; NPC.EncourageDespawn(10); return; }

            NPC.ai[0]++;
            BossAIHelper.HoverTo(NPC, player.Center + new Vector2(0f, -310f), 16f, 16f);

            if (NPC.ai[0] % 70 == 0)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.MartianTurretBolt, 6, 40f, 16f, 75);

            if (NPC.ai[0] % 210 == 0)
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.DeathLaser, 14, 12f, 72, 0f);
        }

        public override void OnKill() => DownedBossSystem.downedCosmicMechs = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 70, 110));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalHellbow>(), 2));
        }
    }

    [AutoloadBossHead]
    public class CosmicArtemis : ModNPC
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/NPCs/ExoMechs/Artemis/Artemis")
            ? "CalamityMod/NPCs/ExoMechs/Artemis/Artemis"
            : "Terraria/Images/NPC_" + NPCID.Retinazer;

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.Retinazer;

        public override void SetDefaults()
        {
            NPC.width = 95;
            NPC.height = 95;
            NPC.damage = 200;
            NPC.defense = 80;
            NPC.lifeMax = 750000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.color = new Color(255, 130, 60);
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead) { NPC.velocity.Y -= 0.8f; NPC.EncourageDespawn(10); return; }

            NPC.ai[0]++;
            BossAIHelper.HoverTo(NPC, player.Center + new Vector2(-380f, -120f), 19f, 14f);
            NPC.rotation = NPC.DirectionTo(player.Center).ToRotation() - MathHelper.PiOver2;

            if (NPC.ai[0] % 55 == 0)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.DeathLaser, 3, 18f, 18f, 70);
        }
    }

    [AutoloadBossHead]
    public class CosmicApollo : ModNPC
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/NPCs/ExoMechs/Apollo/Apollo")
            ? "CalamityMod/NPCs/ExoMechs/Apollo/Apollo"
            : "Terraria/Images/NPC_" + NPCID.Spazmatism;

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.Spazmatism;

        public override void SetDefaults()
        {
            NPC.width = 95;
            NPC.height = 95;
            NPC.damage = 205;
            NPC.defense = 80;
            NPC.lifeMax = 750000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.aiStyle = -1;
            NPC.color = new Color(110, 255, 160);
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead) { NPC.velocity.Y -= 0.8f; NPC.EncourageDespawn(10); return; }

            NPC.ai[0]++;
            BossAIHelper.HoverTo(NPC, player.Center + new Vector2(380f, -120f), 19f, 14f);
            NPC.rotation = NPC.DirectionTo(player.Center).ToRotation() - MathHelper.PiOver2;

            if (NPC.ai[0] % 65 == 0)
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.CursedFlameHostile, 3, 22f, 16f, 72);

            if (NPC.ai[0] % 190 == 0)
                BossAIHelper.DashAt(NPC, player.Center, 26f);
        }
    }
}
