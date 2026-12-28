using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace Rehydrated.Systems.Pump;

public class PumpGaugeElement : UIElement
{
    private enum BorderSides
    {
        Top,
        Bottom,
        Left,
        Right,
        Count,
    }

    public const int BorderWidth = 2;

    public float Progress { get; set; }
    public bool Pumped { get; set; }
    public bool Visible { get; set; } = true;

    public PumpGaugeElement()
    {
        Width = StyleDimension.FromPixels(180);
        Height = StyleDimension.FromPixels(18);
    }

    public void ApplyState(PumpState state)
    {
        Progress = state.Progress;
        Pumped = state.Pumped;
    }

    private void DrawBorder(SpriteBatch spriteBatch)
    {
        var rect = GetInnerDimensions().ToRectangle();
        var borders = new Rectangle[(int)BorderSides.Count];

        borders[(int)BorderSides.Top] = new Rectangle(rect.X, rect.Y, rect.Width, BorderWidth);

        borders[(int)BorderSides.Bottom] = new Rectangle(
            rect.X,
            rect.Y + rect.Height - BorderWidth,
            rect.Width,
            BorderWidth
        );

        borders[(int)BorderSides.Left] = new Rectangle(rect.X, rect.Y, BorderWidth, rect.Height);

        borders[(int)BorderSides.Right] = new Rectangle(
            rect.X + rect.Width - BorderWidth,
            rect.Y,
            BorderWidth,
            rect.Height
        );

        var borderColor = Pumped ? Color.Gold : Color.White;

        foreach (var border in borders)
        {
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, border, borderColor);
        }
    }

    private void DrawFill(SpriteBatch spriteBatch)
    {
        var rect = GetInnerDimensions().ToRectangle();
        rect.Inflate(-BorderWidth, -BorderWidth);

        var fill = (int)(rect.Width * Progress);

        for (var i = 0; i < fill; i += 1)
        {
            var gradient = i / (float)rect.Width;

            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                new Rectangle(rect.X + i, rect.Y, 1, rect.Height),
                Color.Lerp(Assets.Colors.WaterColor, Color.Cyan, gradient)
            );
        }
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);

        if (!Visible)
        {
            return;
        }

        if (IsMouseHovering && PumpUISystem.PumpGaugeText is { } tooltip)
        {
            var percent = (int)MathF.Round(Progress * 100f);
            Main.instance.MouseText(tooltip.Format(percent));
        }

        DrawBorder(spriteBatch);
        DrawFill(spriteBatch);
    }
}
