using Microsoft.Xna.Framework;

namespace Rehydrated.Systems.WaterTrailSystem;

public struct WaterTrailDrop
{
    public Vector2 Position = Vector2.Zero;
    public float Rotation = 0f;
    public float Scale = 1f;
    public Color Color = Color.White;
    public Rectangle SourceRect = Rectangle.Empty;

    public float Age = 0f;
    public float Lifetime = 0f;

    public WaterTrailDrop()
    {
    }
}