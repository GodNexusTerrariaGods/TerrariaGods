using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaGods.Common.Menu
{
    public class HellfireAbyssMenu : ModMenu
    {
        public override string DisplayName => "Hellfire Abyssal";

        // Uses Calamity's Title/Boss music if active -> falls back to vanilla Otherworldly Lunar Boss
        public override int Music
        {
            get
            {
                if (MusicLoader.MusicExists("CalamityModMusic/Sounds/Music/Calamitas"))
                    return MusicLoader.GetMusicSlot("CalamityModMusic/Sounds/Music/Calamitas");

                if (MusicLoader.MusicExists("ThoriumMod/Sounds/Music/Primordials"))
                    return MusicLoader.GetMusicSlot("ThoriumMod/Sounds/Music/Primordials");

                return MusicID.OtherworldlyLunarBoss;
            }
        }

        // Reuses a built-in vanilla icon and logo texture so no custom PNGs are required
        public override Asset<Texture2D> SunTexture => TextureAssets.Sun3;
        public override Asset<Texture2D> MoonTexture => TextureAssets.Moon[2];

        public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation, ref float logoScale, ref Color drawColor)
        {
            // Tints the title background and logo in deep Hellfire Abyssal crimson-violet
            drawColor = new Color(255, 110, 175);

            // Draws a subtle glowing cosmic aura behind the Terraria logo using vanilla glow texture
            Texture2D glow = TextureAssets.Extra[ExtrasID.ScreenObfuscation].Value;
            Vector2 origin = glow.Size() * 0.5f;
            float pulse = 1.6f + (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 2f) * 0.15f;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.UIScaleMatrix);

            spriteBatch.Draw(glow, logoDrawCenter, null, new Color(210, 35, 110, 140), Main.GlobalTimeWrappedHourly * 0.25f, origin, pulse, SpriteEffects.None, 0f);
            spriteBatch.Draw(glow, logoDrawCenter, null, new Color(130, 30, 220, 120), -Main.GlobalTimeWrappedHourly * 0.18f, origin, pulse * 1.25f, SpriteEffects.None, 0f);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.UIScaleMatrix);

            return true;
        }
    }
}
