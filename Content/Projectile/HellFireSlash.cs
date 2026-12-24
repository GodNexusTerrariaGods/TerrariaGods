using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.Projectiles
{
    public class HellfireAbyssSlash : ModProjectile
    {
        // Reuses vanilla Terra Beam sprite tinted crimson-abyssal
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.TerraBeam;

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = ProjAIStyleID.Beam;
            AIType = ProjectileID.TerraBeam;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 180;
            Projectile.light = 0.85f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 55, 110, 210);
        }

        public override void AI()
        {
            // Spawns fiery abyssal dust trail as the slash travels
            if (Main.rand.NextBool(2))
            {
                int dustType = Main.rand.NextBool() ? DustID.Torch : DustID.Shadowflame;
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustType);
                dust.noGravity = true;
                dust.scale = 1.2f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 300);
            target.AddBuff(BuffID.ShadowFlame, 300);
        }
    }
}
