using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Rehydrated.Systems.WaterTrailSystem;

public struct WaterTrailDrop
{
    public const int TextureWidth = 8;
    public const int TextureHeight = 8;

    public static readonly float TextureRadius =
        MathF.Sqrt(TextureWidth * TextureWidth + TextureHeight * TextureHeight) * 0.5f;

    public Vector2 Position = Vector2.Zero;
    public Vector2 Velocity = Vector2.Zero;
    public Color Color = Color.White;

    public float Rotation { get; private set; } = 0f;
    public float Scale { get; private set; } = 1f;
    public Rectangle SourceRect { get; private set; } = Rectangle.Empty;

    public int Age { get; private set; } = 0;
    public int Lifetime { get; private set; } = 30;

    private float _baseScale = 1f;

    public WaterTrailDrop() : this(Vector2.Zero, Color.White, Vector2.Zero)
    {
    }

    public WaterTrailDrop(Vector2 position, Color color, Vector2 velocity, int lifetime = 30)
    {
        if (lifetime <= 0)
        {
            throw new ArgumentException("Lifetime must be greater than 0", nameof(lifetime));
        }

        Position = position;
        Color = color;
        Velocity = velocity;
        Lifetime = lifetime;

        _baseScale = Scale;
    }

    private void Randomize()
    {
        Velocity = Velocity.SafeNormalize(Vector2.Zero) * Main.rand.NextFloat(0.9f, 1.2f);
        Lifetime += Main.rand.Next((int)(-Lifetime * 0.1f), (int)(Lifetime * 0.1f));

        Rotation = Main.rand.NextFloat(0f, MathHelper.PiOver2);
        SourceRect = new Rectangle(0, TextureHeight * Main.rand.Next(0, 3), TextureWidth,
            TextureHeight);
        Scale = Main.rand.NextFloat(0.8f, 1.1f);

        _baseScale = Scale;
    }

    public WaterTrailDrop Randomized()
    {
        var randomized = new WaterTrailDrop(Position, Color, Velocity, Lifetime);
        randomized.Randomize();
        return randomized;
    }

    public void IncreaseAge(int delta = 1)
    {
        Age += delta;

        var halfLifetime = Lifetime / 2f;

        if (Age >= halfLifetime)
        {
            Scale = Math.Clamp(_baseScale * (Lifetime - Age) / (Lifetime - halfLifetime), 0f,
                _baseScale);
        }
    }
}