using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.Buffs
{
    public class AbyssalAegisBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Endurance;

        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 12;
            player.endurance += 0.08f;
            player.lavaImmune = true;
            player.fireWalk = true;
        }
    }
}
