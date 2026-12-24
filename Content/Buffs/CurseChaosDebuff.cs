using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Content.Buffs
{
    public class ChaosCurseDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.OnFire3;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.lifeRegen -= 60; // Deals 30 damage per second
            npc.defense = (int)(npc.defense * 0.85f);
        }
    }
}
