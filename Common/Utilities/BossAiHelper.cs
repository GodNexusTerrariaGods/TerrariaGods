using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;

namespace TerrariaGods.Common.Utilities
{
    public static class BossAIHelper
    {
        public static void HoverTo(NPC npc, Vector2 destination, float maxSpeed = 14f, float inertia = 18f)
        {
            Vector2 direction = destination - npc.Center;
            if (direction.Length() > 0f)
            {
                direction.Normalize();
                direction *= maxSpeed;
            }
            npc.velocity = (npc.velocity * (inertia - 1f) + direction) / inertia;
        }

        public static void DashAt(NPC npc, Vector2 targetCenter, float dashSpeed = 20f, bool playSound = true)
        {
            npc.velocity = npc.DirectionTo(targetCenter) * dashSpeed;
            npc.netUpdate = true;

            if (playSound)
                SoundEngine.PlaySound(SoundID.Roar, npc.Center);
        }

        public static void TeleportNear(NPC npc, Vector2 targetCenter, float radius = 380f)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Vector2 offset = Main.rand.NextVector2CircularEdge(radius, radius);
            npc.Center = targetCenter + offset;
            npc.velocity = Vector2.Zero;
            npc.netUpdate = true;

            for (int i = 0; i < 20; i++)
            {
                Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Shadowflame, 0f, 0f, 100, default, 1.8f);
                d.noGravity = true;
            }
        }

        public static void FireRadialRing(IEntitySource source, Vector2 origin, int projType, int count, float speed, int damage, float angleOffset = 0f)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            float step = MathHelper.TwoPi / count;
            for (int i = 0; i < count; i++)
            {
                Vector2 vel = (step * i + angleOffset).ToRotationVector2() * speed;
                Projectile.NewProjectile(source, origin, vel, projType, damage, 1f, Main.myPlayer);
            }
        }

        public static void FireAimedFan(IEntitySource source, Vector2 origin, Vector2 targetCenter, int projType, int count, float totalSpreadDegrees, float speed, int damage)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            Vector2 baseVel = origin.DirectionTo(targetCenter) * speed;
            float totalRad = MathHelper.ToRadians(totalSpreadDegrees);

            for (int i = 0; i < count; i++)
            {
                float lerp = count == 1 ? 0.5f : i / (float)(count - 1);
                Vector2 vel = baseVel.RotatedBy(MathHelper.Lerp(-totalRad * 0.5f, totalRad * 0.5f, lerp));
                Projectile.NewProjectile(source, origin, vel, projType, damage, 1f, Main.myPlayer);
            }
        }

        public static bool IsBelowLifeRatio(NPC npc, float ratio) => npc.life <= npc.lifeMax * ratio;
    }
}
