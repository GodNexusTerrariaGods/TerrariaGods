using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TGodsMod.Common.Systems
{
    public class CrossModRecipeSystem : ModSystem
        {
                public override void AddRecipes()
                        {
                                    // Check for Calamity (Uelibloom), Thorium (Terrarium), and Fargo's Souls (Eternal Energy)
                                                bool hasCalamity = ModLoader.TryGetMod("CalamityMod", out Mod calamity);
                                                            bool hasThorium = ModLoader.TryGetMod("ThoriumMod", out Mod thorium);
                                                                        bool hasFargo = ModLoader.TryGetMod("FargowiltasSouls", out Mod fargo);

                                                                                    Recipe endgameSoulRecipe = Recipe.Create(ItemID.Zenith); // Replace with ModContent.ItemType<SoulOfInfinite>()

                                                                                                // Base TGodsMod materials (3 to 8 material rule)
                                                                                                            endgameSoulRecipe.AddIngredient(ItemID.LunarBar, 15);
                                                                                                                        // endgameSoulRecipe.AddIngredient(ModContent.ItemType<BrimstoneLavaBar>(), 20);
                                                                                                                                    // endgameSoulRecipe.AddIngredient(ModContent.ItemType<ExaticBar>(), 20);

                                                                                                                                                if (hasCalamity && calamity.TryFind("UelibloomBar", out ModItem uelibloom))
                                                                                                                                                                endgameSoulRecipe.AddIngredient(uelibloom.Type, 15);

                                                                                                                                                                            if (hasThorium && thorium.TryFind("TerrariumCore", out ModItem terrarium))
                                                                                                                                                                                            endgameSoulRecipe.AddIngredient(terrarium.Type, 15);

                                                                                                                                                                                                        if (hasFargo && fargo.TryFind("EternalEnergy", out ModItem eternalEnergy))
                                                                                                                                                                                                                        endgameSoulRecipe.AddIngredient(eternalEnergy.Type, 10);

                                                                                                                                                                                                                                    endgameSoulRecipe.AddTile(TileID.LunarCraftingStation);
                                                                                                                                                                                                                                                endgameSoulRecipe.Register();
                                                                                                                                                                                                                                                        }
                                                                                                                                                                                                                                                            }
                                                                                                                                                                                                                                                            }
                                                                                                                                                                                                                                                            