using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TerrariaGods.Content.Buffs;

namespace TerrariaGods.Content.Mounts
{
    public class AbyssalHellhoundMount : ModMount
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/Mounts/BrimroseMount"))
                    return "CalamityMod/Mounts/BrimroseMount";

                if (ModContent.HasAsset("ThoriumMod/Mounts/InfernalWarhorseMount"))
                    return "ThoriumMod/Mounts/InfernalWarhorseMount";

                return "Terraria/Images/Mount_" + MountID.Basilisk;
            }
        }

        public override void SetStaticDefaults()
        {
            MountData.buff = ModContent.BuffType<AbyssalSteedBuff>();
            MountData.heightBoost = 20;
            MountData.fallDamage = 0f;
            MountData.runSpeed = 13f;
            MountData.dashSpeed = 16f;
            MountData.flightTimeMax = 120; // Can hover/fly briefly
            MountData.fatigueMax = 0;
            MountData.jumpHeight = 14;
            MountData.acceleration = 0.35f;
            MountData.jumpSpeed = 8.5f;
            MountData.blockExtraJumps = false;
            MountData.totalFrames = 1;
            MountData.constantJump = true;

            int[] array = new int[MountData.totalFrames];
            for (int i = 0; i < array.Length; i++)
                array[i] = 20;

            MountData.playerYOffsets = array;
            MountData.xOffset = 0;
            MountData.yOffset = 6;
            MountData.bodyFrame = 3;
            MountData.playerHeadOffset = 22;
            MountData.standingFrameCount = 1;
            MountData.standingFrameDelay = 12;
            MountData.standingFrameStart = 0;
            MountData.runningFrameCount = 1;
            MountData.runningFrameDelay = 12;
            MountData.runningFrameStart = 0;
            MountData.flyingFrameCount = 1;
            MountData.flyingFrameDelay = 0;
            MountData.flyingFrameStart = 0;
            MountData.inAirFrameCount = 1;
            MountData.inAirFrameDelay = 12;
            MountData.inAirFrameStart = 0;
            MountData.idleFrameCount = 1;
            MountData.idleFrameDelay = 12;
            MountData.idleFrameStart = 0;
            MountData.swimFrameCount = MountData.inAirFrameCount;
            MountData.swimFrameDelay = MountData.inAirFrameDelay;
            MountData.swimFrameStart = MountData.inAirFrameStart;

            if (!Main.dedServ)
            {
                MountData.textureWidth = MountData.backTexture.Width();
                MountData.textureHeight = MountData.backTexture.Height();
            }
        }

        public override void UpdateEffects(Player player)
        {
            player.lavaImmune = true;
            player.fireWalk = true;

            if (Math.Abs(player.velocity.X) > 3f && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(player.BottomLeft, player.width, 8, DustID.Shadowflame, 0f, 0f, 100, default, 1.4f);
                d.noGravity = true;
            }
        }
    }
}
