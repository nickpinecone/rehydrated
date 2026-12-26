using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Rehydrated.Weapons.WoodenWaterGun;

public class WoodenWaterGun : ModItem
{
    public override string Texture => Assets.Sprites.Weapons.WoodenWaterGun.wooden_water_gun;

    public override void SetDefaults()
    {
        Item.damage = 4;
        Item.knockBack = 1f;

        Item.DefaultToRangedWeapon(ModContent.ProjectileType<WoodenWaterProjectile>(),
            ItemID.BottledWater, singleShotTime: 20, shotVelocity: 12f, hasAutoReuse: true);
    }

    public override Vector2? HoldoutOffset()
    {
        return new Vector2(-2, 2);
    }
}