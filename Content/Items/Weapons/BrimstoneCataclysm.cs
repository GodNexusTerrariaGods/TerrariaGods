using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.Items.Weapons
{
    public class BrimstoneCataclysm : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Weapons/Melee/ArkofTheAncients"))
                    return "CalamityMod/Items/Weapons/Melee/ArkofTheAncients";

                if (ModContent.HasAsset("CalamityMod/Items/Weapons/Melee/SolsticeClaymore"))
                    return "CalamityMod/Items/Weapons/Melee/SolsticeClaymore";

                return "Terraria/Images/Item_" + ItemID.InfluxWaver;
            }
        }

        public override void SetDefaults()
        {
            Item.damage = 165;
            Item.DamageType = DamageClass.Melee;
            Item.width = 68;
            Item.height = 68;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8f;
            Item.value = Item.sellPrice(gold: 18);
            Item.rare = ItemRarityID.Cyan;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.color = new Color(255, 70, 90);

            Item.shoot = ProjectileID.TerraBeam;
            Item.shootSpeed = 16f;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity) && calamity.TryFind("BrimlashProj", out ModProjectile brimProj))
            {
                type = brimProj.Type;
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int count = 3;
            float rotation = MathHelper.ToRadians(12);

            for (int i = 0; i < count; i++)
            {
                Vector2 perturbedSpeed = velocity.RotatedBy(MathHelper.Lerp(-rotation, rotation, i / (float)(count - 1)));
                Projectile.NewProjectile(source, position, perturbedSpeed, type, damage, knockback, player.whoAmI);
            }
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<HellfireGreatsword>())
                .AddIngredient(ItemID.BrokenHeroSword)
                .AddIngredient(ItemID.BeetleHusk, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
