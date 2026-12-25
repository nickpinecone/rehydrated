using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Rehydrated.Weapons.WoodenWaterGun;

public class WoodenWaterProjectile : ModProjectile
{
    public override string Texture => Assets.Terraria.Images.MagicPixel;

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailingMode[Type] = 0;
        ProjectileID.Sets.TrailCacheLength[Type] = 96;
    }

    private const int WaterProjectileDustWidth = 8;
    private const int WaterProjectileDustHeight = 8;

    private static Asset<Texture2D> _dustTexture = null!;

    public override void Load()
    {
        _dustTexture = ModContent.Request<Texture2D>(Assets.Sprites.Weapons.water_projectile_dust);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        for (var i = Projectile.oldPos.Length - 1; i >= 0; i--)
        {
            var oldPos = Projectile.oldPos[i];
            oldPos = new Vector2(oldPos.X, oldPos.Y + Projectile.gfxOffY);
            oldPos = oldPos + Projectile.Size / 2f - Main.screenPosition;

            var sourceRect = new Rectangle(0, WaterProjectileDustHeight * Main.rand.Next(0, 3),
                WaterProjectileDustWidth, WaterProjectileDustHeight);

            var gradient = 1f - (i + 1) / (float)Projectile.oldPos.Length;

            Main.EntitySpriteDraw(_dustTexture.Value, oldPos, sourceRect,
                Color.Aqua with { A = (byte)(255 * gradient) },
                Main.rand.NextFloat(0, MathHelper.TwoPi),
                new Vector2(WaterProjectileDustWidth / 2f, WaterProjectileDustHeight / 2f),
                gradient, SpriteEffects.None);
        }

        return false;
    }
}