using Microsoft.Xna.Framework;
using Rehydrated.Common;
using Terraria.ID;
using Terraria.ModLoader;

namespace Rehydrated.Ammo;

public class BottledCryogel : BottledAmmo
{
    public override string Texture => Assets.Sprites.Ammo.bottled_cryogel;

    public override void SetDefaults()
    {
        base.SetDefaults();

        Item.damage = 2;
    }

    public override void ModifyWaterAmmoData(WaterAmmoData data)
    {
        base.ModifyWaterAmmoData(data);

        data.Color = Color.Cyan;
        data.Buff = new AmmoBuff(BuffID.Frostburn, 4 * 60, 0.15f);
    }

    public override void AddRecipes()
    {
        base.AddRecipes();

        CreateRecipe(25)
            .AddIngredient(ModContent.ItemType<BottledWater>(), 25)
            .AddIngredient(ItemID.IceBlock, 1)
            .Register();
    }
}
