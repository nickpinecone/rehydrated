using Microsoft.Xna.Framework;
using Terraria;

namespace Rehydrated.Common;

/// <summary>
/// Data-carrier contract for <see cref="BottledAmmo"/> and <see cref="WaterProjectile"/> 
/// </summary>
public class WaterAmmoData
{
    public int Id { get; set; }
    public Color Color { get; set; } = Assets.Colors.WaterColor;
    public AmmoBuff? Buff { get; set; }

    public void Reset()
    {
        Id = 0;
        Color = Assets.Colors.WaterColor;
        Buff = null;
    }

    public void ApplyBuff(NPC target)
    {
        if (Buff is { } buff && Main.rand.NextFloat() < buff.Chance)
        {
            target.AddBuff(buff.Type, buff.DurationTicks);
        }
    }
}

public record AmmoBuff(int Type, int DurationTicks, float Chance);