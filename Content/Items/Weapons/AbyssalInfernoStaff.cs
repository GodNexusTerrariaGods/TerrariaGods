using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Projectiles;

namespace TerrariaGods.Content.Items.Weapons
{
    public class AbyssalInfernoStaff : ModItem
    {
        public override string Texture
        {
            get
            {
                // 1. Thorium Mod fire/primordial staves
                if (ModContent.HasAsset("ThoriumMod/Items/BossThePrimordials/Slag/TheIncinerator"))
                    return "ThoriumMod/Items/BossThePrimordials/Slag/TheIncinerator";

                if (ModContent.HasAsset("ThoriumMod/Items/Magma/MagmaStaff"))
                    return "ThoriumMod/Items/Magma/MagmaStaff";

                // 2. Calamity fallback
                if (ModContent.HasAsset("CalamityMod/Items/Weapons/Magic/SanguineFlare"))
                    return "CalamityMod/Items/Weapons/Magic/SanguineFlare";

                // 3. Vanilla Inferno Fork fallback
                return "Terraria/Images/Item_" + ItemID.InfernoFork;
            }
        }

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 112;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 14;
            Item.width = 48;
            Item.height = 48;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5.5f;
            Item.value = Item.sellPrice(gold: 11);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.color = new Color(255, 90, 140);

            Item.shoot = ModContent.ProjectileType<HellfireProjectile>();
            Item.shootSpeed = 16f;
        }

        // Fires a 4-shot diamond spread at the cursor
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 offsetVel = velocity.RotatedBy(MathHelper.ToRadians(-9 + 6 * i));
                Projectile.NewProjectile(source, position, offsetVel, type, damage, knockback, player.whoAmI);
            }
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.InfernoFork)
                .AddIngredient(ItemID.SpectreBar, 10)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 18)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
