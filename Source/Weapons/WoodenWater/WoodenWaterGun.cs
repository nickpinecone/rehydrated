using Microsoft.Xna.Framework;
using Rehydrated.Ammo;
using Rehydrated.Common;
using Rehydrated.Systems.Pump;
using Terraria;
using Terraria.ModLoader;

namespace Rehydrated.Weapons.WoodenWater;

public class WoodenWaterGun : PumpWeapon
{
    public override string Texture => Assets.Sprites.Weapons.WoodenWater.wooden_water_gun;
    public override float PumpMaxTicks => 8f * 60f;

    public override void SetDefaults()
    {
        base.SetDefaults();

        Item.width = 38;
        Item.height = 22;
        Item.damage = 4;
        Item.knockBack = 1f;

        Item.DefaultToRangedWeapon(
            ModContent.ProjectileType<WoodenWaterProjectile>(),
            ModContent.ItemType<BottledWater>(),
            singleShotTime: 20,
            shotVelocity: 12f,
            hasAutoReuse: true
        );
    }

    public override void HoldItem(Player player)
    {
        base.HoldItem(player);

        UpdatePump(player);
    }

    public override bool TryUsePump(Player player, PumpState state)
    {
        return state.TryConsume(state.Max);
    }

    public override void ModifyShootStats(
        Player player,
        ref Vector2 position,
        ref Vector2 velocity,
        ref int type,
        ref int damage,
        ref float knockback
    )
    {
        base.ModifyShootStats(
            player,
            ref position,
            ref velocity,
            ref type,
            ref damage,
            ref knockback
        );

        position += velocity.SafeNormalize(Vector2.Zero) * 20f;
    }

    public override Vector2? HoldoutOffset()
    {
        return new Vector2(-2, 6);
    }
}
