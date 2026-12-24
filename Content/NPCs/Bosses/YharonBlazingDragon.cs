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

namespace TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class YharonBlazingDragon : ModNPC
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/NPCs/Yharon/Yharon")
            ? "CalamityMod/NPCs/Yharon/Yharon"
            : "Terraria/Images/NPC_" + NPCID.DukeFishron;

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.DukeFishron;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 140;
            NPC.height = 140;
            NPC.damage = 210;
            NPC.defense = 85;
            NPC.lifeMax = 1100000;
            NPC.HitSound = SoundID.NPCHit56;
            NPC.DeathSound = SoundID.NPCDeath60;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(platinum: 4);
            NPC.color = new Color(255, 135, 55);

            if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/Yharon"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/Yharon");
            else if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/RoarOfTheJungleDragon"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/RoarOfTheJungleDragon");
            else
                Music = MusicID.OtherworldlyBoss2;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement>
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle,
                new FlavorTextBestiaryInfoElement("Reborn in eternal solar hellfire, the Blazing Dragon incinerates any challenger who dares ascend past the Cosmos.")
            });
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead) { NPC.velocity.Y -= 0.8f; NPC.EncourageDespawn(10); return; }

            bool phase2 = BossAIHelper.IsBelowLifeRatio(NPC, 0.5f);
            NPC.ai[0]++;

            BossAIHelper.HoverTo(NPC, player.Center + new Vector2(0f, -250f), phase2 ? 22f : 17f, 14f);
            NPC.spriteDirection = NPC.direction = (player.Center.X > NPC.Center.X) ? 1 : -1;

            // Blazing Dash + Inferno Ring
            if (NPC.ai[0] % (phase2 ? 120 : 160) == 0)
            {
                BossAIHelper.DashAt(NPC, player.Center, phase2 ? 30f : 24f);
                BossAIHelper.FireRadialRing(NPC.GetSource_FromAI(), NPC.Center, ProjectileID.InfernoHostileBolt, phase2 ? 16 : 10, 11f, 70, NPC.ai[0] * 0.05f);
            }

            // Solar Fireball Fan
            if (NPC.ai[0] % 55 == 0)
            {
                BossAIHelper.FireAimedFan(NPC.GetSource_FromAI(), NPC.Center, player.Center, ProjectileID.CultistBossFireBall, phase2 ? 7 : 5, 45f, 15f, 68);
            }
        }

        public override void OnKill() => DownedBossSystem.downedYharonBlazingDragon = true;

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 60, 100));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalInfernoStaff>(), 2));
        }
    }
}
