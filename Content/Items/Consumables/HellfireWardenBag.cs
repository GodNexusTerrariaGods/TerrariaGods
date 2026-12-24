using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Accessories;
using TerrariaGods.Content.Items.Material;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Content.Items.Consumables
{
    public class HellfireWardenBag : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/TreasureBags/BrimstoneElementalBag"))
                    return "CalamityMod/Items/TreasureBags/BrimstoneElementalBag";

                if (ModContent.HasAsset("CalamityMod/Items/TreasureBags/CalamitasCloneBag"))
                    return "CalamityMod/Items/TreasureBags/CalamitasCloneBag";

                return "Terraria/Images/Item_" + ItemID.SkeletronBossBag;
            }
        }

        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
            Item.ResearchUnlockCount = 3;
        }

        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Expert;
            Item.expert = true;
            Item.color = new Color(255, 85, 115);
        }

        public override bool CanRightClick() => true;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 20, 35));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FieryGreatsword>(), 1));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalSoulCore>(), 2));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(NPCID.SkeletronHead));
        }
    }
}
