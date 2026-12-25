using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TGodsMod.Content.Tiles
{
    public class AuricTeslaOreTile : ModTile
        {
                public override string Texture => "Terraria/Images/Tiles_" + TileID.LunarOre;

                        public override void SetStaticDefaults()
                                {
                                            TileID.Sets.Ore[Type] = true;
                                                        Main.tileSpelunker[Type] = true;
                                                                    Main.tileOreFinderPriority[Type] = 900; // Higher than Luminite
                                                                                Main.tileShine2[Type] = true;
                                                                                            Main.tileShine[Type] = 975;
                                                                                                        Main.tileMergeDirt[Type] = true;
                                                                                                                    Main.tileSolid[Type] = true;
                                                                                                                                Main.tileBlockLight[Type] = true;

                                                                                                                                            LocalizedText name = CreateMapEntryName();
                                                                                                                                                        AddMapEntry(new Color(255, 215, 0), name);

                                                                                                                                                                    DustType = DustID.GoldFlame;
                                                                                                                                                                                HitSound = SoundID.Tink;
                                                                                                                                                                                            MineResist = 6f;
                                                                                                                                                                                                        MinPick = 250; // Requires Post-Cosmos Sovereign pickaxe
                                                                                                                                                                                                                }

                                                                                                                                                                                                                        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
                                                                                                                                                                                                                                {
                                                                                                                                                                                                                                            r = 0.85f;
                                                                                                                                                                                                                                                        g = 0.7f;
                                                                                                                                                                                                                                                                    b = 0.2f;
                                                                                                                                                                                                                                                                            }
                                                                                                                                                                                                                                                                                }
                                                                                                                                                                                                                                                                                }
                                                                                                                                                                                                                                                                                