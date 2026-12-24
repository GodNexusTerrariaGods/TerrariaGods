using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Mounts;

namespace TerrariaGods.Content.Buffs
{
    public class AbyssalSteedBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.ShadowFlame;

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<Content.Mounts.AbyssalHellhoundMount>(), player);
            player.buffTime[buffIndex] = 10;
        }
    }
}
