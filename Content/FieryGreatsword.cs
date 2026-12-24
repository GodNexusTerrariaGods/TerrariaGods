using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;

namespace TerrariaGods.Content.Items.Weapons
{
    public class FieryGreatsword : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Weapons/Melee/HellfireFlamberge"))
                    return "CalamityMod/Items/Weapons/Melee/HellfireFlamberge";

                if (ModContent.HasAsset("ThoriumMod/Items/Magma/MagmaBoundBlade"))
                    return "ThoriumMod/Items/Magma/MagmaBoundBlade";

                return "Terraria/Images/Item_" + ItemID.FieryGreatsword;
            }
        }

        public override void SetDefaults()
        {
            Item.damage = 64;
            Item.DamageType = DamageClass.Melee;
            Item.width = 62;
            Item.height = 62;
            Item.scale = 1.25f;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7.2f;
            Item.value = Item.sellPrice(gold: 3, silver: 50);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.color = new Color(255, 95, 45);

            Item.shoot = ProjectileID.Flamelash;
            Item.shootSpeed = 12f;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity) && calamity.TryFind("HellfireFlambergeProj", out ModProjectile flambergeProj))
            {
                type = flambergeProj.Type;
            }
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            // Sharp fire jets along the blade
            for (int i = 0; i < 2; i++)
            {
                Vector2 outwardVel = (player.itemRotation - MathHelper.PiOver4 * player.direction).ToRotationVector2() * Main.rand.NextFloat(4f, 8f);
                Dust bladeFire = Dust.NewDustDirect(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, DustID.Torch, outwardVel.X, outwardVel.Y, 100, default, 1.55f);
                bladeFire.noGravity = true;
                bladeFire.fadeIn = 1.1f;
            }

            // Tight sparks at the player's hand/hilt
            Vector2 handPos = player.RotatedRelativePoint(player.MountedCenter);
            Dust hiltSpark = Dust.NewDustPerfect(handPos, DustID.SolarFlare, Main.rand.NextVector2Circular(2.5f, 2.5f), 0, new Color(255, 140, 50), 1.1f);
            hiltSpark.noGravity = true;
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D texture = TextureAssets.Item[Type].Value;
            Vector2 drawPos = Item.Center - Main.screenPosition;
            Vector2 origin = texture.Size() * 0.5f;

            spriteBatch.Draw(texture, drawPos, null, new Color(255, 70, 20, 0) * 0.65f, rotation, origin, scale * 1.12f, SpriteEffects.None, 0f);
            return true;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 240);
            target.AddBuff(BuffID.Daybreak, 120);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 18)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 8)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}
