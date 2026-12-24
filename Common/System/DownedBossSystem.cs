using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace TerrariaGods.Common.Systems
{
    public class DownedBossSystem : ModSystem
    {
        public static bool downedHellfireWarden = false;
        public static bool downedThunderWeaver = false;
        public static bool downedElectricWeaver = false;
        public static bool downedCosmosHarbinger = false;
        public static bool downedDevourerOfCosmos = false;
        public static bool downedYharonBlazingDragon = false;
        public static bool downedCosmicMechs = false;
        public static bool downedBrimstoneGoddessCalamitas = false;

        public override void ClearWorld()
        {
            downedHellfireWarden = downedThunderWeaver = downedElectricWeaver = downedCosmosHarbinger = false;
            downedDevourerOfCosmos = downedYharonBlazingDragon = downedCosmicMechs = downedBrimstoneGoddessCalamitas = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (downedHellfireWarden) tag["downedHellfireWarden"] = true;
            if (downedThunderWeaver) tag["downedThunderWeaver"] = true;
            if (downedElectricWeaver) tag["downedElectricWeaver"] = true;
            if (downedCosmosHarbinger) tag["downedCosmosHarbinger"] = true;
            if (downedDevourerOfCosmos) tag["downedDevourerOfCosmos"] = true;
            if (downedYharonBlazingDragon) tag["downedYharonBlazingDragon"] = true;
            if (downedCosmicMechs) tag["downedCosmicMechs"] = true;
            if (downedBrimstoneGoddessCalamitas) tag["downedBrimstoneGoddessCalamitas"] = true;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedHellfireWarden = tag.ContainsKey("downedHellfireWarden");
            downedThunderWeaver = tag.ContainsKey("downedThunderWeaver");
            downedElectricWeaver = tag.ContainsKey("downedElectricWeaver");
            downedCosmosHarbinger = tag.ContainsKey("downedCosmosHarbinger");
            downedDevourerOfCosmos = tag.ContainsKey("downedDevourerOfCosmos");
            downedYharonBlazingDragon = tag.ContainsKey("downedYharonBlazingDragon");
            downedCosmicMechs = tag.ContainsKey("downedCosmicMechs");
            downedBrimstoneGoddessCalamitas = tag.ContainsKey("downedBrimstoneGoddessCalamitas");
        }

        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = downedHellfireWarden;
            flags[1] = downedThunderWeaver;
            flags[2] = downedElectricWeaver;
            flags[3] = downedCosmosHarbinger;
            flags[4] = downedDevourerOfCosmos;
            flags[5] = downedYharonBlazingDragon;
            flags[6] = downedCosmicMechs;
            flags[7] = downedBrimstoneGoddessCalamitas;
            writer.Write(flags);
        }

        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            downedHellfireWarden = flags[0];
            downedThunderWeaver = flags[1];
            downedElectricWeaver = flags[2];
            downedCosmosHarbinger = flags[3];
            downedDevourerOfCosmos = flags[4];
            downedYharonBlazingDragon = flags[5];
            downedCosmicMechs = flags[6];
            downedBrimstoneGoddessCalamitas = flags[7];
        }
    }
}
