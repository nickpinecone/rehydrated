using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Rehydrated.Common;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace Rehydrated.Systems.WaterTrail;

/// <summary>
/// Custom water trail renderer for <see cref="WaterProjectile"/> based projectiles.
/// Introduced to bypass the <see cref="Dust"/> hard-coded amount capacity
/// </summary>
[Autoload(Side = ModSide.Client)]
public class WaterTrailSystem : ModSystem
{
    private const int MaxCapacity = 6000;
    private const int MinCapacity = 1000;

    private static WaterTrailSystem? _instance;
    private Asset<Texture2D> _dropTexture = null!;
    private List<WaterTrailDrop> _drops = [];

    public override void Load()
    {
        base.Load();

        _instance = this;
        _dropTexture = ModContent.Request<Texture2D>(Assets.Sprites.Dusts.water_projectile_dust);
    }

    public override void Unload()
    {
        _instance = null;
        _drops.Clear();

        base.Unload();
    }

    public override void ClearWorld()
    {
        _drops.Clear();

        base.ClearWorld();
    }

    /// <summary>
    /// Emit interpolated drops from <see cref="position"/> to <see cref="previousPosition"/>
    /// </summary>
    public static void EmitTrail(
        Vector2 position,
        Vector2? previousPosition,
        Color color,
        Vector2 velocity
    )
    {
        if (_instance is null)
            return;

        var maxDrops = (int)Math.Clamp(MaxCapacity * Main.gfxQuality, MinCapacity, MaxCapacity);

        if (_instance._drops.Count >= maxDrops)
            return;

        var dropsLeft = maxDrops - _instance._drops.Count;
        if (previousPosition is not null)
        {
            var direction = position.DirectionTo(previousPosition.Value);
            var distance = position.Distance(previousPosition.Value);

            if (distance >= WaterTrailDrop.FrameRadius)
            {
                var dropsAmount = (int)
                    Math.Clamp(
                        distance / WaterTrailDrop.FrameRadius,
                        0,
                        Math.Min(dropsLeft - 1, 100)
                    );
                var step = distance / (dropsAmount + 1);

                for (var i = 0; i < dropsAmount; i++)
                {
                    _instance._drops.Add(
                        new WaterTrailDrop(position + step * (i + 1) * direction, color, velocity)
                    );
                }
            }
        }

        _instance._drops.Add(new WaterTrailDrop(position, color, velocity));
    }

    public override void PostUpdateProjectiles()
    {
        base.PostUpdateProjectiles();

        var i = 0;
        while (i < _drops.Count)
        {
            var drop = _drops[i];

            var isDropExpired = drop.Step();

            if (isDropExpired)
            {
                _drops[i] = _drops[^1];
                _drops.RemoveAt(_drops.Count - 1);
            }
            else
            {
                i++;
            }
        }
    }

    public override void PostDrawTiles()
    {
        base.PostDrawTiles();

        if (_drops.Count <= 0)
            return;

        Main.spriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            Main.DefaultSamplerState,
            DepthStencilState.None,
            Main.Rasterizer,
            null,
            Main.GameViewMatrix.TransformationMatrix
        );

        var viewRect = new Rectangle(
            (int)Main.ViewPosition.X,
            (int)Main.ViewPosition.Y,
            (int)Main.ViewSize.X,
            (int)Main.ViewSize.Y
        );
        viewRect.Inflate(WaterTrailDrop.MaxFrameRadius, WaterTrailDrop.MaxFrameRadius);

        foreach (var drop in _drops)
        {
            if (!viewRect.Contains(drop.Position.ToPoint()))
                continue;

            Main.EntitySpriteDraw(
                _dropTexture.Value,
                drop.Position - Main.screenPosition,
                drop.Frame,
                drop.Color.MultiplyRGBA(Lighting.GetColor(drop.Position.ToTileCoordinates())),
                drop.Rotation,
                new Vector2(WaterTrailDrop.FrameWidth / 2f, WaterTrailDrop.FrameHeight / 2f),
                drop.Scale,
                SpriteEffects.None
            );
        }

        Main.spriteBatch.End();
    }
}
