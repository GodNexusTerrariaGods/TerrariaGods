using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TGodsMod.Common.Systems;

namespace TGodsMod.Common.GlobalNPCs
{
    public class ProgressionGlobalNPC : GlobalNPC
        {
                public override void OnKill(NPC npc)
                        {
                                    if (npc.type == NPCID.MoonLordCore && !CosmicProgressionSystem.DownedMoonLordSpaceGen)
                                                {
                                                                CosmicProgressionSystem.DownedMoonLordSpaceGen = true;
                                                                                CosmicProgressionSystem.GenerateSpaceOres();
                                                                                            }

                                                                                                        // Call this inside your Cosmos Sovereign boss OnKill() method:
                                                                                                                    // if (!CosmicProgressionSystem.DownedCosmosSovereign) {
                                                                                                                                //     CosmicProgressionSystem.DownedCosmosSovereign = true;
                                                                                                                                            //     CosmicProgressionSystem.TriggerPostCosmosSovereign();
                                                                                                                                                        // }
                                                                                                                                                                }
                                                                                                                                                                    }
                                                                                                                                                                    }
                                                                                                                                                                    