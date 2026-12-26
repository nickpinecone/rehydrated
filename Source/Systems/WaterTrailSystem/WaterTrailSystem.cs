using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Rehydrated.Systems.WaterTrailSystem;

[Autoload(Side = ModSide.Client)]
public class WaterTrailSystem : ModSystem
{
    public const int MaxDrops = 6000;
    public const int MinDrops = 1000;

    private Asset<Texture2D> _dustTexture = null!;
    private List<WaterTrailDrop> _waterTrailDrops = [];

    public override void Load()
    {
        _dustTexture = ModContent.Request<Texture2D>(Assets.Sprites.Weapons.water_projectile_dust);
    }

    public override void ClearWorld()
    {
        _waterTrailDrops.Clear();
    }

    public static void AddDrop(WaterTrailDrop drop)
    {
        if (Main.netMode == NetmodeID.Server)
            return;

        var maxDrops = (int)Math.Clamp(MaxDrops * Main.gfxQuality, MinDrops, MaxDrops);
        var system = ModContent.GetInstance<WaterTrailSystem>();

        if (system._waterTrailDrops.Count >= maxDrops)
            return;

        system._waterTrailDrops.Add(drop.Randomized());
    }

    public static void AddInterpolatedDrops(WaterTrailDrop drop, Vector2? previousPosition = null)
    {
        if (Main.netMode == NetmodeID.Server)
            return;

        var maxDrops = (int)Math.Clamp(MaxDrops * Main.gfxQuality, MinDrops, MaxDrops);
        var system = ModContent.GetInstance<WaterTrailSystem>();

        if (system._waterTrailDrops.Count >= maxDrops)
            return;

        if (previousPosition is not null)
        {
            var direction = drop.Position.DirectionTo(previousPosition.Value);
            var distance = drop.Position.Distance(previousPosition.Value);

            if (distance >= WaterTrailDrop.TextureRadius)
            {
                var dropsAmount = (int)(distance / WaterTrailDrop.TextureRadius);
                var step = distance / (dropsAmount + 1);

                for (var i = 0; i < dropsAmount; i++)
                {
                    system._waterTrailDrops.Add(
                        new WaterTrailDrop(drop.Position + step * (i + 1) * direction, drop.Color,
                            drop.Velocity).Randomized());
                }
            }
        }

        system._waterTrailDrops.Add(new WaterTrailDrop(drop.Position, drop.Color, drop.Velocity)
            .Randomized());
    }

    public override void PostUpdateProjectiles()
    {
        var i = 0;
        while (i < _waterTrailDrops.Count)
        {
            var drop = _waterTrailDrops[i];

            drop.IncreaseAge();
            drop.Position += drop.Velocity;
            drop.Velocity *= 0.9f;

            if (drop.Age >= drop.Lifetime)
            {
                _waterTrailDrops[i] = _waterTrailDrops.Last();
                _waterTrailDrops.RemoveAt(_waterTrailDrops.Count - 1);
            }
            else
            {
                _waterTrailDrops[i] = drop;
                i++;
            }
        }
    }

    public override void PostDrawTiles()
    {
        if (_waterTrailDrops.Count <= 0)
            return;

        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend,
            Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null,
            Main.GameViewMatrix.TransformationMatrix);

        var viewRect = new Rectangle((int)Main.ViewPosition.X, (int)Main.ViewPosition.Y,
            (int)Main.ViewSize.X, (int)Main.ViewSize.Y);

        foreach (var drop in _waterTrailDrops)
        {
            var dropRadius = (int)MathF.Ceiling(WaterTrailDrop.TextureRadius * drop.Scale);

            var paddedViewRect = viewRect;
            paddedViewRect.Inflate(dropRadius, dropRadius);
            if (!paddedViewRect.Contains(drop.Position.ToPoint()))
                continue;

            Main.EntitySpriteDraw(_dustTexture.Value, drop.Position - Main.screenPosition,
                drop.SourceRect,
                drop.Color.MultiplyRGBA(Lighting.GetColor(drop.Position.ToTileCoordinates())),
                drop.Rotation,
                new Vector2(WaterTrailDrop.TextureWidth / 2f, WaterTrailDrop.TextureHeight / 2f),
                drop.Scale, SpriteEffects.None);
        }

        Main.spriteBatch.End();
    }
}