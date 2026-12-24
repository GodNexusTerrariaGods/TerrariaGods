using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Accessories;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class CosmosHarbinger : ModNPC
    {
        public override string Texture
        {
            get
            {
                // 1. Thorium Primordials boss sprite
                if (ModContent.HasAsset("ThoriumMod/NPCs/BossThePrimordials/SlagFury"))
                    return "ThoriumMod/NPCs/BossThePrimordials/SlagFury";

                if (ModContent.HasAsset("ThoriumMod/NPCs/BossThePrimordials/Omnicide"))
                    return "ThoriumMod/NPCs/BossThePrimordials/Omnicide";

                // 2. Calamity endgame boss sprite
                if (ModContent.HasAsset("CalamityMod/NPCs/SupremeCalamitas/SupremeCalamitas"))
                    return "CalamityMod/NPCs/SupremeCalamitas/SupremeCalamitas";

                // 3. Vanilla fallback
                return "Terraria/Images/NPC_" + NPCID.CultistBoss;
            }
        }

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.CultistBoss;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 110;
            NPC.height = 110;
            NPC.damage = 140;
            NPC.defense = 55;
            NPC.lifeMax = 380000; // Post-Moon Lord Endgame Boss HP
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(platinum: 2);
            NPC.color = new Color(220, 75, 255);

            if (MusicLoader.MusicExists("ThoriumMod/Sounds/Music/Primordials"))
                Music = MusicLoader.GetMusicSlot("ThoriumMod/Sounds/Music/Primordials");
            else if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/DevourerOfGods"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/DevourerOfGods");
            else
                Music = MusicID.OtherworldlyLunarBoss;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.Y -= 0.6f;
                NPC.EncourageDespawn(10);
                return;
            }

            bool phase2 = NPC.life <= NPC.lifeMax * 0.5f;
            ref float timer = ref NPC.ai[0];
            timer++;

            // Fast cosmic hovering around the player
            Vector2 hoverTarget = player.Center + new Vector2(0f, -250f);
            Vector2 moveDir = hoverTarget - NPC.Center;
            float speed = phase2 ? 18f : 14f;

            if (moveDir.Length() > 0f)
            {
                moveDir.Normalize();
                moveDir *= speed;
            }
            NPC.velocity = (NPC.velocity * 15f + moveDir) / 16f;
            NPC.rotation = NPC.velocity.X * 0.025f;

            // Attack 1: Targeted 5-way cosmic fireball spread
            int fireInterval = phase2 ? 45 : 65;
            if (timer % fireInterval == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 aimVel = NPC.DirectionTo(player.Center) * (phase2 ? 15f : 12f);
                for (int i = -2; i <= 2; i++)
                {
                    Vector2 spread = aimVel.RotatedBy(MathHelper.ToRadians(8 * i));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, spread, ProjectileID.NebulaSphere, 48, 1f, Main.myPlayer);
                }
            }

            // Attack 2: Teleport/Dash + 12-way radial bullet ring every 200 ticks
            if (timer % 200 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                NPC.velocity = NPC.DirectionTo(player.Center) * (phase2 ? 25f : 20f);
                NPC.netUpdate = true;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    int ringCount = phase2 ? 16 : 12;
                    for (int i = 0; i < ringCount; i++)
                    {
                        Vector2 ringVel = (MathHelper.TwoPi / ringCount * i).ToRotationVector2() * 10f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, ringVel, ProjectileID.CultistBossFireBall, 45, 1f, Main.myPlayer);
                    }
                }
            }

            // Cosmic purple-crimson dust trail
            if (Main.rand.NextBool(2))
            {
                int dustId = Main.rand.NextBool() ? DustID.Shadowflame : DustID.SolarFlare;
                Dust aura = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, dustId, 0f, 0f, 100, default, 1.7f);
                aura.noGravity = true;
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 35, 60));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalGodslayer>(), 3));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrimordialAbyssAegis>(), 3));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalSeraphWings>(), 3));
        }
    }
}
