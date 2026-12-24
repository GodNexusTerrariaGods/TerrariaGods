using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TerrariaGods.Content.Tiles
{
    public class AbyssalHellstoneTile : ModTile
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.Hellstone;

        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 680;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 975;
            Main.tileMergeDirt[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(210, 45, 145), name);

            DustType = DustID.Shadowflame;
            HitSound = SoundID.Tink;
            MineResist = 2.5f;
            MinPick = 100; // Requires Molten Pickaxe or higher
        }
    }
}
