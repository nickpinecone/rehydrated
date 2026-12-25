using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Rehydrated.Systems.WaterTrailSystem;

[Autoload(Side = ModSide.Client)]
public class WaterTrailSystem : ModSystem
{
    private const int WaterProjectileDustWidth = 8;
    private const int WaterProjectileDustHeight = 8;

    private Asset<Texture2D> _dustTexture = null!;
    private LinkedList<WaterTrailDrop> _waterTrailDrops = [];

    public override void Load()
    {
        _dustTexture = ModContent.Request<Texture2D>(Assets.Sprites.Weapons.water_projectile_dust);
    }

    public static void AddDrop(WaterTrailDrop drop)
    {
        if (Main.netMode == NetmodeID.Server)
            return;

        drop = drop with
        {
            SourceRect = new Rectangle(0, WaterProjectileDustHeight * Main.rand.Next(0, 3),
                WaterProjectileDustWidth, WaterProjectileDustHeight)
        };

        var system = ModContent.GetInstance<WaterTrailSystem>();
        system._waterTrailDrops.AddLast(drop);
    }

    public override void PostUpdateProjectiles()
    {
        var drop = _waterTrailDrops.First;

        while (drop != null)
        {
            var nextDrop = drop?.Next;

            drop.Value = drop.Value with
            {
                Age = drop.Value.Age + 1
            };

            var halfLifetime = drop.Value.Lifetime / 2;

            if (drop.Value.Age >= halfLifetime)
            {
                drop.Value = drop.Value with
                {
                    Scale = 1f - (drop.Value.Age - halfLifetime) /
                    (drop.Value.Lifetime - halfLifetime)
                };
            }

            if (drop.Value.Age >= drop.Value.Lifetime)
            {
                _waterTrailDrops.Remove(drop);
            }

            drop = nextDrop;
        }
    }

    public override void PostDrawTiles()
    {
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend,
            Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null,
            Main.GameViewMatrix.TransformationMatrix);

        foreach (var drop in _waterTrailDrops)
        {
            Main.EntitySpriteDraw(_dustTexture.Value, drop.Position - Main.screenPosition,
                drop.SourceRect, drop.Color, drop.Rotation,
                new Vector2(WaterProjectileDustWidth / 2f, WaterProjectileDustHeight / 2f),
                drop.Scale, SpriteEffects.None);
        }

        Main.spriteBatch.End();
    }
}