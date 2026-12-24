using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class HellfireWarden : ModNPC
    {
        // Borrows Calamity's Brimstone Elemental or Calamitas sprite -> falls back to vanilla Retinazer
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/NPCs/BrimstoneElemental/BrimstoneElemental"))
                    return "CalamityMod/NPCs/BrimstoneElemental/BrimstoneElemental";

                if (ModContent.HasAsset("CalamityMod/NPCs/Calamitas/CalamitasClone"))
                    return "CalamityMod/NPCs/Calamitas/CalamitasClone";

                return "Terraria/Images/NPC_" + NPCID.Retinazer;
            }
        }

        public override string BossHeadTexture => "Terraria/Images/NPC_Head_Boss_" + NPCID.HeadlessHorseman;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults()
        {
            NPC.width = 92;
            NPC.height = 92;
            NPC.damage = 44;
            NPC.defense = 14;
            NPC.lifeMax = 5200; // Pre-Hardmode Underworld boss HP
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.value = Item.buyPrice(gold: 5);
            NPC.color = new Color(255, 80, 100);

            // Borrows Calamity music if installed -> falls back to vanilla Boss 2
            if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/BrimstoneElemental"))
                Music = MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/BrimstoneElemental");
            else
                Music = MusicID.Boss2;
        }

        public override void AI()
        {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];

            if (!player.active || player.dead)
            {
                NPC.velocity.Y -= 0.4f;
                NPC.EncourageDespawn(10);
                return;
            }

            bool phase2 = NPC.life <= NPC.lifeMax * 0.5f;
            ref float timer = ref NPC.ai[0];
            timer++;

            // Smoothly hover above the player
            Vector2 hoverPos = player.Center + new Vector2(0f, -210f);
            Vector2 toTarget = hoverPos - NPC.Center;
            float speed = phase2 ? 12.5f : 9.5f;

            if (toTarget.Length() > 0f)
            {
                toTarget.Normalize();
                toTarget *= speed;
            }

            NPC.velocity = (NPC.velocity * 19f + toTarget) / 20f;
            NPC.rotation = NPC.velocity.X * 0.03f;

            // Attack 1: Aimed fire volley (1 shot in Phase 1, 3-way fan in Phase 2)
            int shootInterval = phase2 ? 55 : 80;
            if (timer % shootInterval == 0 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Vector2 baseVel = NPC.DirectionTo(player.Center) * (phase2 ? 11.5f : 9f);
                int shotCount = phase2 ? 3 : 1;

                for (int i = 0; i < shotCount; i++)
                {
                    float offset = shotCount == 1 ? 0f : MathHelper.Lerp(-0.26f, 0.26f, i / (float)(shotCount - 1));
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, baseVel.RotatedBy(offset), ProjectileID.CultistBossFireBall, 18, 1f, Main.myPlayer);
                }
            }

            // Attack 2: Dash + 8-way radial ring burst every 240 ticks
            if (timer % 240 == 0)
            {
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                NPC.velocity = NPC.DirectionTo(player.Center) * (phase2 ? 18f : 14f);
                NPC.netUpdate = true;

                if (phase2 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        Vector2 ringVel = (MathHelper.TwoPi / 8f * i).ToRotationVector2() * 7.5f;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, ringVel, ProjectileID.GreekFire1, 16, 1f, Main.myPlayer);
                    }
                }
            }

            // Hellfire particle aura
            if (Main.rand.NextBool(2))
            {
                Dust fire = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                fire.noGravity = true;
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 14, 24));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FieryGreatsword>(), 2));
        }
    }
}
