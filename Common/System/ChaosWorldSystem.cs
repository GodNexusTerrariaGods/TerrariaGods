using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using TerrariaGods.Common.Configs;

namespace TerrariaGods.Common.Systems
{
    public class ChaosWorldSystem : ModSystem
    {
        private bool announcedThisSession = false;

        public override void OnWorldLoad()
        {
            announcedThisSession = false;
        }

        public override void PostUpdatePlayers()
        {
            if (announcedThisSession)
                return;

            var config = TerrariaGodsConfig.Instance;
            if (config != null && config.ChaosDifficulty && config.ChaosChatAnnouncement)
            {
                string msg = "[Hellfire Abyssal Terraria] Chaos Difficulty is ACTIVE! Bosses have " +
                             $"{config.ChaosBossHealthMultiplier}x HP and enhanced enrage attacks.";

                if (Main.netMode == NetmodeID.SinglePlayer)
                    Main.NewText(msg, new Color(255, 70, 130));
                else if (Main.netMode == NetmodeID.Server)
                    ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(msg), new Color(255, 70, 130));
            }

            announcedThisSession = true;
        }
    }
}
