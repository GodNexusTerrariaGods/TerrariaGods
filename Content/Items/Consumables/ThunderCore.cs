using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.NPCs.Bosses;
using TerrariaGods.Content.NPCs.Bosses.ThunderWeaver;

namespace TerrariaGods.Content.Items.Consumables
{
    public class ThunderCore : ModItem
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Items/SummonItems/RuneofKos"))
                    return "CalamityMod/Items/SummonItems/RuneofKos";

                return "Terraria/Images/Item_" + ItemID.MechanicalWorm;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.maxStack = 20;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
            Item.rare = ItemRarityID.Yellow;
            Item.color = new Color(90, 210, 255);
        }

        public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<ThunderWeaverHead>());

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<ThunderWeaverHead>();

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                else
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
            }
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SoulofFlight, 10)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddIngredient(ModContent.ItemType<AbyssalCinder>(), 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
