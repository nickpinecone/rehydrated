using Microsoft.Xna.Framework;
using Rehydrated.Systems.WaterTrail;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Rehydrated.Weapons.WoodenWater;

public class WoodenWaterProjectile : ModProjectile
{
    public override string Texture => Assets.Terraria.Images.MagicPixel;

    private ref float AIGravityTimer => ref Projectile.ai[0];
    private ref float AIGravityFactor => ref Projectile.ai[1];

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
        AIGravityTimer = 0f;
        AIGravityFactor = Main.rand.NextFloat(1f, 3f);
    }

    public override void OnKill(int timeLeft)
    {
        WaterTrailEffects.KillBurst(_previousCenter ?? Projectile.Center, Projectile.oldVelocity);
    }

    public override void AI()
    {
        AIGravityTimer += AIGravityFactor;
        if (AIGravityTimer > 15f)
            Projectile.velocity.Y += 0.1f;

        WaterTrailSystem.EmitTrail(Projectile.Center, _previousCenter, Assets.Colors.WaterColor,
            Projectile.velocity);

        _previousCenter = Projectile.Center;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        return false;
    }
}