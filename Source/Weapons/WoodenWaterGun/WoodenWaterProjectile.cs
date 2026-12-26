using System;
using Microsoft.Xna.Framework;
using Rehydrated.Systems.WaterTrailSystem;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Rehydrated.Weapons.WoodenWaterGun;

public class WoodenWaterProjectile : ModProjectile
{
    public override string Texture => Assets.Terraria.Images.MagicPixel;

    private Vector2? _previousCenter;

    public override void SetDefaults()
    {
        Projectile.width = 12;
        Projectile.height = 12;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Ranged;
        Projectile.timeLeft = 60;
        Projectile.extraUpdates = 2;
    }

    public override void OnSpawn(IEntitySource source)
    {
        Projectile.ai[1] = Main.rand.NextFloat(1f, 3f);
    }

    public override void AI()
    {
        Projectile.ai[0] += Projectile.ai[1];
        if (Projectile.ai[0] > 15f)
            Projectile.velocity.Y += 0.1f;

        WaterTrailSystem.AddInterpolatedDrops(
            new WaterTrailDrop(Projectile.Center, new Color(81, 151, 237), Projectile.velocity),
            _previousCenter);

        _previousCenter = Projectile.Center;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
}