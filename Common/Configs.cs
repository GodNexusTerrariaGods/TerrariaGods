using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace TerrariaGods.Common.Configs
{
    public class TerrariaGodsConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        // Safe singleton getter that never returns null after config registration
        public static TerrariaGodsConfig Instance => ModContent.GetInstance<TerrariaGodsConfig>();

        [Header("ChaosDifficulty")]

        [DefaultValue(true)]
        public bool ChaosDifficulty;

        [Range(1f, 5f)]
        [Increment(0.25f)]
        [DefaultValue(1.5f)]
        public float ChaosBossHealthMultiplier;

        [Range(1f, 3f)]
        [Increment(0.1f)]
        [DefaultValue(1.25f)]
        public float ChaosBossDamageMultiplier;

        [DefaultValue(true)]
        public bool ChaosEnrageProjectiles;

        [DefaultValue(true)]
        public bool ChaosChatAnnouncement;
    }
}
