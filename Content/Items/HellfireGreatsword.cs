using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;

namespace TerrariaGods.Content.Items.Weapons
{
    public class HellfireGreatsword : ModItem
    {
        // Directly borrows Calamity's sword sprite without needing SpriteHelper
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Weapons/Melee/Brimlash"))
                    return "CalamityMod/Items/Weapons/Melee/Brimlash";

                if (ModContent.HasAsset("CalamityMod/Items/Weapons/Melee/HellfireFlamberge"))
                    return "CalamityMod/Items/Weapons/Melee/HellfireFlamberge";

                return "Terraria/Images/Item_" + ItemID.FieryGreatsword;
            }
        }

        public override void SetDefaults()
        {
            Item.damage = 72;
            Item.DamageType = DamageClass.Melee;
            Item.width = 60;
            Item.height = 60;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7f;
            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.color = new Color(255, 85, 60);

            Item.shoot = ProjectileID.TerraBeam;
            Item.shootSpeed = 13f;
        }

        // Directly borrows Calamity's projectile at runtime without extra helper classes
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (ModLoader.TryGetMod("CalamityMod", out Mod calamity))
            {
                if (calamity.TryFind("BrimlashProj", out ModProjectile brimProj))
                    type = brimProj.Type;
                else if (calamity.TryFind("HellfireFlambergeProj", out ModProjectile flambergeProj))
                    type = flambergeProj.Type;
            }
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 240);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<FieryGreatsword>())
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 12)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}
