using Microsoft.Xna.Framework;
using Rehydrated.Dusts;
using Terraria;
using Terraria.ModLoader;

namespace Rehydrated.Systems.WaterTrail;

public static class WaterTrailEffects
{
    public static void KillBurst(Vector2 position, Vector2 velocity, Color color)
    {
        var amount = Main.rand.Next(20, 40);
        for (var i = 0; i < amount; i++)
        {
            var scale = Main.rand.NextFloat(0.6f, 1.2f);
            var newVelocity =
                velocity.RotatedByRandom(MathHelper.ToRadians(15f))
                * Main.rand.NextFloat(0.4f, 0.8f)
                * (1.2f - scale);

            var dust = Dust.NewDustPerfect(
                position,
                ModContent.DustType<WaterProjectileDust>(),
                newVelocity,
                Scale: scale
            );

            dust.customData = color;
            dust.noGravity = scale > 0.8f;
        }
    }
}
