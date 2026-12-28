using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Rehydrated.Dusts;

public class WaterProjectileDust : ModDust
{
    public override string Texture => Assets.Sprites.Dusts.water_projectile_dust;

    public override Color? GetAlpha(Dust dust, Color lightColor) =>
        dust.customData is Color color ? color.MultiplyRGBA(lightColor) : null;
}
