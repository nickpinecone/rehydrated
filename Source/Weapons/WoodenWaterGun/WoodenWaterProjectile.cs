using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Rehydrated.Weapons.WoodenWaterGun;

public class WoodenWaterProjectile : ModProjectile
{
    public override string Texture => Assets.Terraria.Images.MagicPixel;

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
}