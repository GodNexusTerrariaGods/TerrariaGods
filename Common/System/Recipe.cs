using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using TerrariaGods.Common.Utilities;
using TerrariaGods.Content.Items.Accessories;
using TerrariaGods.Content.Items.Weapons;

namespace TerrariaGods.Common.Systems
{
    public class RecipeSystem : ModSystem
    {
        public override void AddRecipeGroups()
        {
            RecipeGroup evilBars = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} Evil Bar",
                ItemID.DemoniteBar,
                ItemID.CrimtaneBar
            );
            RecipeGroup.RegisterGroup("TerrariaGods:EvilBars", evilBars);
        }

        public override void PostAddRecipes()
        {
            foreach (Recipe recipe in Main.recipe)
            {
                // Add Calamity Essence of Havoc to BrimstoneCataclysm if Calamity is enabled
                if (recipe.HasResult(ModContent.ItemType<BrimstoneCataclysm>()))
                {
                    if (CrossModLookup.TryFindItem("CalamityMod", "EssenceofHavoc", out int havoc))
                        recipe.AddIngredient(havoc, 6);
                }

                // Add Thorium Terrarium Core to PrimordialAbyssAegis if Thorium is enabled
                if (recipe.HasResult(ModContent.ItemType<PrimordialAbyssAegis>()))
                {
                    if (CrossModLookup.TryFindItem("ThoriumMod", "TerrariumCore", out int terrariumCore))
                        recipe.AddIngredient(terrariumCore, 4);
                }
            }
        }
    }
}
