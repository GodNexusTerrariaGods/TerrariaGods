using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Projectiles;

namespace TerrariaGods.Content.Items.Weapons
{
    // 1. Dropped by Devourer of Cosmos
    public class CosmicDevourerScythe : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/Weapons/Melee/DeathsAscension")
            ? "CalamityMod/Items/Weapons/Melee/DeathsAscension" : "Terraria/Images/Item_" + ItemID.DeathSickle;

        public override void SetDefaults()
        {
            Item.damage = 460;
            Item.DamageType = DamageClass.Melee;
            Item.width = 72;
            Item.height = 72;
            Item.useTime = 11;
            Item.useAnimation = 11;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 9f;
            Item.value = Item.sellPrice(platinum: 1);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.color = new Color(215, 70, 255);
            Item.shoot = ModContent.ProjectileType<HellfireProjectile>();
            Item.shootSpeed = 22f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -2; i <= 2; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(5 * i)), type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    // 2. Dropped by Yharon, Blazing Dragon
    public class BlazingDragonFury : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/Weapons/Melee/DragonRage")
            ? "CalamityMod/Items/Weapons/Melee/DragonRage" : "Terraria/Images/Item_" + ItemID.SolarEruption;

        public override void SetDefaults()
        {
            Item.damage = 540;
            Item.DamageType = DamageClass.Melee;
            Item.width = 76;
            Item.height = 76;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 10f;
            Item.value = Item.sellPrice(platinum: 1, gold: 50);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.color = new Color(255, 135, 55);
            Item.shoot = ProjectileID.Daybreak;
            Item.shootSpeed = 24f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -2; i <= 2; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(6 * i)), type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    // 3. Dropped by Cosmic Mechs
    public class ExoCelestialCannon : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/Weapons/Ranged/HeavenlyGale")
            ? "CalamityMod/Items/Weapons/Ranged/HeavenlyGale" : "Terraria/Images/Item_" + ItemID.Phantasm;

        public override void SetDefaults()
        {
            Item.damage = 510;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 40;
            Item.height = 68;
            Item.useTime = 9;
            Item.useAnimation = 9;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 6f;
            Item.value = Item.sellPrice(platinum: 2);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<HellfireProjectile>();
            Item.shootSpeed = 25f;
            Item.color = new Color(150, 220, 255);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -3; i <= 3; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(4 * i)), type, damage, knockback, player.whoAmI);
            return false;
        }
    }

    // 4. Dropped by Brimstone Goddess Calamitas (True Final Superboss Weapon)
    public class BrimstoneGoddessApocalypse : ModItem
    {
        public override string Texture => ModContent.HasAsset("CalamityMod/Items/Weapons/Magic/Heresy")
            ? "CalamityMod/Items/Weapons/Magic/Heresy" : "Terraria/Images/Item_" + ItemID.LastPrism;

        public override void SetDefaults()
        {
            Item.damage = 750;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 12;
            Item.width = 52;
            Item.height = 52;
            Item.useTime = 8;
            Item.useAnimation = 8;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 8f;
            Item.value = Item.sellPrice(platinum: 5);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item122;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<HellfireProjectile>();
            Item.shootSpeed = 26f;
            Item.color = new Color(255, 65, 95);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = -3; i <= 3; i++)
                Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(5 * i)), type, damage, knockback, player.whoAmI);
            return false;
        }
    }
}
