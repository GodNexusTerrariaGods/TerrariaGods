using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Projectiles;

namespace TerrariaGods.Content.Items.Weapons
{
    public class AbyssalHellbow : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Weapons/Ranged/BrimstoneFury"))
                    return "CalamityMod/Items/Weapons/Ranged/BrimstoneFury";

                if (ModContent.HasAsset("ThoriumMod/Items/BossThePrimordials/Slag/TitanBow"))
                    return "ThoriumMod/Items/BossThePrimordials/Slag/TitanBow";

                return "Terraria/Images/Item_" + ItemID.HellwingBow;
            }
        }

        public override void SetDefaults()
        {
            Item.damage = 98;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 32;
            Item.height = 56;
            Item.useTime = 17;
            Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4.5f;
            Item.value = Item.sellPrice(gold: 9);
            Item.rare = ItemRarityID.LightPurple;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 16f;
            Item.useAmmo = AmmoID.Arrow;
            Item.color = new Color(255, 75, 130);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int hellProj = ModContent.ProjectileType<HellfireProjectile>();

            for (int i = -1; i <= 1; i++)
            {
                Vector2 spread = velocity.RotatedBy(MathHelper.ToRadians(7 * i));
                Projectile.NewProjectile(source, position, spread, hellProj, damage, knockback, player.whoAmI);
            }
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellwingBow)
                .AddIngredient(ItemID.SoulofFright, 10)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
