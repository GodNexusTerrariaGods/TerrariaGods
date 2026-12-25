using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TGodsMod.Content.Items.Placeables
{
    public class AuricTeslaOre : ModItem
        {
                public override string Texture => "Terraria/Images/Item_" + ItemID.LunarOre;

                        public override void SetStaticDefaults()
                                {
                                            Item.ResearchUnlockCount = 100;
                                                        ItemID.Sets.SortingPriorityMaterials[Type] = 58;
                                                                }

                                                                        public override void SetDefaults()
                                                                                {
                                                                                            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.AuricTeslaOreTile>());
                                                                                                        Item.width = 16;
                                                                                                                    Item.height = 16;
                                                                                                                                Item.value = Item.sellPrice(gold: 5);
                                                                                                                                            Item.rare = ItemRarityID.Purple;
                                                                                                                                                        Item.color = new Color(255, 225, 80); // Golden Auric tint
                                                                                                                                                                }

                                                                                                                                                                        public override void PostUpdate()
                                                                                                                                                                                {
                                                                                                                                                                                            Lighting.AddLight(Item.Center, 0.9f, 0.75f, 0.2f);
                                                                                                                                                                                                    }
                                                                                                                                                                                                        }
                                                                                                                                                                                                        }
                                                                                                                                                                                                        