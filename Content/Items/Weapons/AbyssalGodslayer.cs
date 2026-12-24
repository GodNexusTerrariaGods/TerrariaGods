using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;

namespace TerrariaGods.Content.Items.Weapons
{
    public class AbyssalGodslayer : ModItem
    {
        // Directly borrows a Devourer of Gods (Calamity) or Fargo's Souls weapon sprite -> falls back to Zenith
        public override string Texture
        {
            get
            {
                // 1. Calamity Devourer of Gods / Cosmic melee weapons
                if (ModLoader.TryGetMod("CalamityMod", out Mod calamity))
                {
                    string[] dogWeapons =
                    {
                        "Excelsus",        // Direct Devourer of Gods greatsword drop
						"CosmicDischarge", // Direct Devourer of Gods whip/flail drop
						"Galaxia",         // Cosmic post-DoG greatsword
						"ArkofTheCosmos"   // Endgame cosmic greatsword
					};

                    foreach (string weaponName in dogWeapons)
                    {
                        if (calamity.TryFind(weaponName, out ModItem calWeapon) && ModContent.HasAsset(calWeapon.Texture))
                            return calWeapon.Texture;
                    }
                }

                // 2. Fargo's Souls endgame weapons
                if (ModLoader.TryGetMod("FargowiltasSouls", out Mod fargo))
                {
                    string[] fargoWeapons =
                    {
                        "Penetrator",
                        "TheBiggestSting",
                        "SlimeSlingingSlasher"
                    };

                    foreach (string weaponName in fargoWeapons)
                    {
                        if (fargo.TryFind(weaponName, out ModItem fargoWeapon) && ModContent.HasAsset(fargoWeapon.Texture))
                            return fargoWeapon.Texture;
                    }
                }

                // 3. Vanilla Zenith fallback
                return "Terraria/Images/Item_" + ItemID.Zenith;
            }
        }

        public override void SetDefaults()
        {
            Item.damage = 890;
            Item.DamageType = DamageClass.Melee;
            Item.width = 76;
            Item.height = 76;
            Item.scale = 1.2f;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 9.5f;
            Item.value = Item.sellPrice(gold: 45);
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.color = new Color(215, 70, 255); // Devourer of Gods cosmic magenta-violet tint

            Item.shoot = ProjectileID.NebulaBlaze2;
            Item.shootSpeed = 20f;
        }

        // Swaps to a Devourer of Gods / Cosmic projectile at runtime
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity))
            {
                if (calamity.TryFind("ExcelsusMain", out ModProjectile excelsusProj))
                    type = excelsusProj.Type;
                else if (calamity.TryFind("NebulaShot", out ModProjectile nebulaProj))
                    type = nebulaProj.Type;
                else if (calamity.TryFind("BrimlashProj", out ModProjectile brimProj))
                    type = brimProj.Type;
            }
        }

        // Fires a 5-projectile cosmic fan on every swing
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -2; i <= 2; i++)
            {
                Vector2 spread = velocity.RotatedBy(MathHelper.ToRadians(6 * i));
                Projectile.NewProjectile(source, position, spread, type, damage, knockback, player.whoAmI);
            }
            return false;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 300);
            target.AddBuff(BuffID.ShadowFlame, 300);
            target.AddBuff(BuffID.Daybreak, 240);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe()
                .AddIngredient(ModContent.ItemType<BrimstoneCataclysm>())
                .AddIngredient(ItemID.LunarBar, 15)
                .AddIngredient(ItemID.FragmentSolar, 15)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 30)
                .AddTile(TileID.LunarCraftingStation);

            // Also adds Calamity's Cosmilite Bar (Devourer of Gods drop) if Calamity is enabled
            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity) && calamity.TryFind("CosmiliteBar", out ModItem cosmiliteBar))
            {
                recipe.AddIngredient(cosmiliteBar.Type, 10);
            }

            recipe.Register();
        }
    }
}
