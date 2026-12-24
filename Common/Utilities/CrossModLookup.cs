using Terraria.ModLoader;

namespace TerrariaGods.Common.Utilities
{
    public static class CrossModLookup
    {
        public static bool HasCalamity => ModLoader.HasMod("CalamityMod");
        public static bool HasThorium => ModLoader.HasMod("ThoriumMod");
        public static bool HasFargoSouls => ModLoader.HasMod("FargowiltasSouls");

        public static bool TryFindItem(string modName, string internalName, out int itemType)
        {
            itemType = 0;
            if (ModLoader.TryGetMod(modName, out Mod mod) && mod.TryFind(internalName, out ModItem item))
            {
                itemType = item.Type;
                return true;
            }
            return false;
        }

        public static bool TryFindProjectile(string modName, string internalName, out int projType)
        {
            projType = 0;
            if (ModLoader.TryGetMod(modName, out Mod mod) && mod.TryFind(internalName, out ModProjectile proj))
            {
                projType = proj.Type;
                return true;
            }
            return false;
        }
    }
}
