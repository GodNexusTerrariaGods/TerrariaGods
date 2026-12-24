using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using TerrariaGods.Content.Tiles;

namespace TerrariaGods.Common.Systems
{
    public class AbyssalOreGenSystem : ModSystem
    {
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int shiniesIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Shinies"));
            if (shiniesIndex != -1)
            {
                tasks.Insert(shiniesIndex + 1, new AbyssalOrePass("Hellfire Abyssal Ores", 100f));
            }
        }
    }

    public class AbyssalOrePass : GenPass
    {
        public AbyssalOrePass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Infusing the depths with Abyssal Hellstone...";

            int tileType = ModContent.TileType<AbyssalHellstoneTile>();
            int veins = (int)(Main.maxTilesX * Main.maxTilesY * 0.00008);

            for (int k = 0; k < veins; k++)
            {
                int x = WorldGen.genRand.Next(50, Main.maxTilesX - 50);
                int y = WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 50);

                WorldGen.TileRunner(x, y, WorldGen.genRand.Next(4, 8), WorldGen.genRand.Next(3, 7), tileType);
            }
        }
    }
}
