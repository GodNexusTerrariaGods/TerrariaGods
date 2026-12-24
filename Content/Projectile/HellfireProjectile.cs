using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.Projectiles
{
    public class HellfireProjectile : ModProjectile
    {
        // Borrows Calamity fire projectile texture if active -> falls back to vanilla TerraBeam
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Projectiles/Melee/BrimlashProj"))
                    return "CalamityMod/Projectiles/Melee/BrimlashProj";

                if (ModContent.HasAsset("CalamityMod/Projectiles/Melee/HellfireFlambergeProj"))
                    return "CalamityMod/Projectiles/Melee/HellfireFlambergeProj";

                return "Terraria/Images/Projectile_" + ProjectileID.TerraBeam;
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.aiStyle = -1; // Custom straight-flight + rotation AI
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 180;
            Projectile.light = 0.9f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1; // Smooth, fast-moving projectile
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 85, 50, 220);
        }

        public override void AI()
        {
            // Point sprite forward in the direction of movement
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

            // Sharp fire + abyssal spark trail
            if (Main.rand.NextBool(2))
            {
                int dustType = Main.rand.NextBool(3) ? DustID.Shadowflame : DustID.Torch;
                Dust trail = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustType, -Projectile.velocity.X * 0.2f, -Projectile.velocity.Y * 0.2f, 100, default, 1.35f);
                trail.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 240);      // Hellfire
            target.AddBuff(BuffID.ShadowFlame, 180);  // Abyssal Shadowflame
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);

            // Small fiery burst on expiration
            for (int i = 0; i < 10; i++)
            {
                Dust burst = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                burst.velocity = Main.rand.NextVector2Circular(4f, 4f);
                burst.noGravity = true;
            }
        }
    }
}
