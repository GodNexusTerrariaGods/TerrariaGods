using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Common.Configs;
using TerrariaGods.Content.Items.Material;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Common.GlobalNPCs
{
    public class BossDifficultyGlobalNPC : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.boss;
        }

        public override void SetDefaults(NPC entity)
        {
            var config = TerrariaGodsConfig.Instance;
            if (config == null || !config.ChaosDifficulty)
                return;

            entity.lifeMax = (int)(entity.lifeMax * config.ChaosBossHealthMultiplier);
            entity.damage = (int)(entity.damage * 1.25f);
            entity.defense += 8;
        }

        public override void AI(NPC npc)
        {
            var config = TerrariaGodsConfig.Instance;
            if (config == null || !config.ChaosDifficulty)
                return;

            // Chaos Mode Enrage below 50% HP
            if (npc.life < npc.lifeMax * 0.5f)
            {
                npc.position += npc.velocity * 0.16f;

                if (config.ChaosEnrageProjectiles && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    // Aimed fireball every 120 ticks
                    if (Main.GameUpdateCount % 120 == 0)
                    {
                        Player target = Main.player[npc.target];
                        if (target.active && !target.dead)
                        {
                            Vector2 shootVel = npc.DirectionTo(target.Center) * 11f;
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, shootVel, ProjectileID.CultistBossFireBall, npc.damage / 4, 1f, Main.myPlayer);
                        }
                    }

                    // 6-way Chaos radial ring every 300 ticks (5 seconds)
                    if (Main.GameUpdateCount % 300 == 0)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            Vector2 ringVel = (MathHelper.TwoPi / 6f * i).ToRotationVector2() * 7.5f;
                            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, ringVel, ProjectileID.GreekFire1, npc.damage / 5, 1f, Main.myPlayer);
                        }
                    }
                }
            }
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            // Base cinder drop + bonus Chaos Mode cinder drop
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 8, 18));

            if (npc.type == NPCID.WallofFlesh)
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalSoulCore>(), 3));
            else if (npc.type == NPCID.Plantera)
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalHellbow>(), 3));
            else if (npc.type == NPCID.Golem)
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalInfernoStaff>(), 3));
        }
    }
}
