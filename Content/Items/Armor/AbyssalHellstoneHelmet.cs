using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Buffs;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Placeable;

namespace TerrariaGods.Content.Items.Armor
{
    public class AbyssalHellstoneHelmet : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/Armor/Brimflame/BrimflameScowl"))
                    return "CalamityMod/Items/Armor/Brimflame/BrimflameScowl";

                if (ModContent.HasAsset("ThoriumMod/Items/Magma/MagmaHelmet"))
                    return "ThoriumMod/Items/Magma/MagmaHelmet";

                return "Terraria/Images/Item_" + ItemID.MoltenHelmet;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.value = Item.sellPrice(gold: 4);
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 12;
            Item.headSlot = ArmorIDs.Head.MoltenHelmet;
            Item.color = new Color(235, 65, 155);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.12f;
            player.GetCritChance(DamageClass.Generic) += 8f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<AbyssalHellstoneBreastplate>() &&
                   legs.type == ModContent.ItemType<AbyssalHellstoneGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Infuses attacks with Hellfire, grants Lava Immunity, +15% Damage, and Hellfire Wrath";
            player.GetDamage(DamageClass.Generic) += 0.15f;
            player.magmaStone = true;
            player.lavaImmune = true;
            player.fireWalk = true;
            player.AddBuff(ModContent.BuffType<HellfireWrathBuff>(), 2);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AbyssalHellstoneBar>(), 12)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 10)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}
