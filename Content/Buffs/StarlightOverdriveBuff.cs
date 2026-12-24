using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.Buffs
{
    public class StarlightOverdriveBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Swiftness;

        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed += 0.25f;
            player.GetAttackSpeed(DamageClass.Generic) += 0.12f;
            player.manaRegenBonus += 15;
        }
    }
}
