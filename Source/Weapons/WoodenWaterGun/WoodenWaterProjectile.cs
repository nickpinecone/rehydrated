using Microsoft.Xna.Framework;
using Rehydrated.Systems.WaterTrailSystem;
using Terraria;
using Terraria.ModLoader;

namespace Rehydrated.Weapons.WoodenWaterGun;

public class WoodenWaterProjectile : ModProjectile
{
    public override string Texture => Assets.Terraria.Images.MagicPixel;

    private Vector2? _previousCenter;

    public override void SetDefaults()
    {
        Projectile.timeLeft = 35;
    }

    public override void AI()
    {
        WaterTrailSystem.AddInterpolatedDrops(
            new WaterTrailDrop(Projectile.Center, Color.Aqua, Projectile.velocity * 0.1f),
            _previousCenter);

        _previousCenter = Projectile.Center;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
}