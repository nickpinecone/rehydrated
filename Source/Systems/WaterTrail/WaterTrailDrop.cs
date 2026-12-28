using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Rehydrated.Systems.WaterTrail;

/// <summary>
/// Individual drop used by <see cref="WaterTrailSystem"/> to track and render in the trail
/// </summary>
public class WaterTrailDrop
{
    private const float MaxScale = 1.1f;
    public const int FrameWidth = 8;
    public const int FrameHeight = 8;
    private const int FrameStride = 10;

    public static readonly float FrameRadius =
        MathF.Sqrt(FrameWidth * FrameWidth + FrameHeight * FrameHeight) * 0.5f;

    public static readonly int MaxFrameRadius = (int)MathF.Ceiling(FrameRadius * MaxScale);

    public Vector2 Position { get; private set; }
    private Vector2 Velocity { get; set; }
    public Color Color { get; private set; }

    public float Rotation { get; private set; }
    public float Scale { get; private set; }
    public Rectangle Frame { get; private set; }

    private int AgeTicks { get; set; }
    private int LifetimeTicks { get; }

    private readonly float _baseScale;

    public WaterTrailDrop(Vector2 position, Color color, Vector2 velocity, int lifetimeTicks = 30)
    {
        if (lifetimeTicks <= 0)
        {
            throw new ArgumentException("lifetimeTicks must be > 0", nameof(lifetimeTicks));
        }

        Position = position;
        Color = color;
        Velocity = velocity.SafeNormalize(Vector2.Zero) * Main.rand.NextFloat(0.9f, 1.2f);
        LifetimeTicks =
            lifetimeTicks
            + Main.rand.Next((int)(-lifetimeTicks * 0.1f), (int)(lifetimeTicks * 0.1f));
        Rotation = Main.rand.NextFloat(0f, MathHelper.PiOver2);
        Frame = new Rectangle(0, FrameStride * Main.rand.Next(0, 3), FrameWidth, FrameHeight);
        Scale = Main.rand.NextFloat(0.8f, MaxScale);

        _baseScale = Scale;
    }

    /// <summary>
    /// Advance the drop one tick
    /// </summary>
    /// <returns><c>true</c> if the drop expired</returns>
    public bool Step()
    {
        AgeTicks += 1;

        var halfLifetime = LifetimeTicks / 2f;

        if (AgeTicks >= halfLifetime)
        {
            Scale = Math.Clamp(
                _baseScale * (LifetimeTicks - AgeTicks) / (LifetimeTicks - halfLifetime),
                0f,
                _baseScale
            );
        }

        Position += Velocity;
        Velocity *= 0.9f;

        return AgeTicks >= LifetimeTicks;
    }
}
