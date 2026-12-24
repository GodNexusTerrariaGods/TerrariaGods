using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using TerrariaGods.Common.Systems;
using TerrariaGods.Content.Items.Consumables;
using TerrariaGods.Content.Items.Materials;
using TerrariaGods.Content.Items.Mounts;
using TerrariaGods.Content.Items.Placeable;

namespace TerrariaGods.Content.NPCs.Town
{
    [AutoloadHead]
    public class AbyssalScholar : ModNPC
    {
        public override string Texture
        {
            get
            {
                if (ModContent.HasAsset("CalamityMod/NPCs/TownNPCs/BrimstoneWitch"))
                    return "CalamityMod/NPCs/TownNPCs/BrimstoneWitch";

                if (ModContent.HasAsset("Fargowiltas/NPCs/Abominationn"))
                    return "Fargowiltas/NPCs/Abominationn";

                if (ModContent.HasAsset("ThoriumMod/NPCs/Town/Spiritualist"))
                    return "ThoriumMod/NPCs/Town/Spiritualist";

                return "Terraria/Images/NPC_" + NPCID.Wizard;
            }
        }

        public override string HeadTexture => "Terraria/Images/NPC_Head_" + NPCID.Wizard;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = Main.npcFrameCount[NPCID.Wizard];
            NPCID.Sets.ExtraFramesCount[Type] = NPCID.Sets.ExtraFramesCount[NPCID.Wizard];
            NPCID.Sets.AttackFrameCount[Type] = NPCID.Sets.AttackFrameCount[NPCID.Wizard];
            NPCID.Sets.DangerDetectRange[Type] = 700;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 60;
            NPCID.Sets.AttackAverageChance[Type] = 20;
            NPCID.Sets.HatOffsetY[Type] = 4;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 35;
            NPC.defense = 25;
            NPC.lifeMax = 500;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Wizard;
            NPC.color = new Color(245, 160, 210);
        }

        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            // Moves in once Hellfire Warden is defeated or any player holds Abyssal Cinder
            if (DownedBossSystem.downedHellfireWarden)
                return true;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active && player.HasItem(ModContent.ItemType<AbyssalCinder>()))
                    return true;
            }
            return false;
        }

        public override List<string> SetNPCNameList()
        {
            return new List<string> { "Malakor", "Vespera", "Aetherius", "Azazel", "Ignis" };
        }

        public override string GetChat()
        {
            WeightedRandom<string> chat = new WeightedRandom<string>();
            chat.Add("The Hellfire Abyss stirs beneath the outer crust... bring me cinders if you wish to survive it.");
            chat.Add("Even the Primordials and Cosmic Devourers fear what sleeps in Chaos Difficulty.");
            chat.Add("My ores burn hotter than Hellstone—forge them wisely at a Hellforge.");
            return chat;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Lang.inter[28].Value; // "Shop"
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shop)
        {
            if (firstButton)
                shop = "Shop";
        }

        public override void AddShops()
        {
            var npcShop = new NPCShop(Type, "Shop")
                .Add<AbyssalCinder>()
                .Add<AbyssalHellstoneOre>()
                .Add<CinderIdol>()
                .Add<AbyssalWarhorn>()
                .Add<CosmicAbyssalCrown>(Condition.DownedMoonLord);

            npcShop.Register();
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 45;
            knockback = 4f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 30;
            randExtraCooldown = 20;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ProjectileID.ShadowBeamFriendly;
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 12f;
        }
    }
}
