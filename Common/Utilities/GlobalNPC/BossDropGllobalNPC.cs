using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Items.Materials;

namespace TerrariaGods.Common.GlobalNPCs
{
    public class BossDropGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.WallofFlesh)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 10, 18));
            }
            else if (npc.type == NPCID.MoonLordCore)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AbyssalCinder>(), 1, 25, 40));
            }
        }
    }
}
