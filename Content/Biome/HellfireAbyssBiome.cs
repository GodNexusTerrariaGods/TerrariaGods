using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.Biomes
{
    public class HellfireAbyssBiome : ModBiome
    {
        // Borrows Calamity Brimstone Crag / Thorium music -> falls back to vanilla Otherworldly Underworld
        public override int Music
        {
            get
            {
                if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/BrimstoneCrags"))
                    return MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/BrimstoneCrags");

                if (MusicLoader.MusicExists("ThoriumMod/Sounds/Music/Depths"))
                    return MusicLoader.GetMusicSlot("ThoriumMod/Sounds/Music/Depths");

                return MusicID.OtherworldlyUnderworld;
            }
        }

        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;

        public override string BestiaryIcon => "Terraria/Images/UI/Bestiary/Icon_Rank_Light";
        public override string BackgroundPath => "Terraria/Images/MapBG11";
        public override Color? BackgroundColor => new Color(180, 40, 110);

        // Active in the outer thirds of The Underworld (left or right abyssal edges)
        public override bool IsBiomeActive(Player player)
        {
            if (!player.ZoneUnderworldHeight)
                return false;

            int tileX = (int)(player.Center.X / 16f);
            int outerEdge = Main.maxTilesX / 3;

            return tileX < outerEdge || tileX > Main.maxTilesX - outerEdge;
        }

        public override void OnInBiome(Player player)
        {
            // Ambient abyssal embers floating in the air around the player
            if (Main.rand.NextBool(3))
            {
                Vector2 spawnPos = player.Center + Main.rand.NextVector2Circular(600f, 400f);
                int dustType = Main.rand.NextBool() ? DustID.Shadowflame : DustID.Torch;
                Dust ember = Dust.NewDustPerfect(spawnPos, dustType, new Vector2(0f, -1.5f), 100, default, 1.3f);
                ember.noGravity = true;
            }
        }
    }
}
