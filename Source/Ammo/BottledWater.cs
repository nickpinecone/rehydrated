using Rehydrated.Common;
using Terraria;
using Terraria.ModLoader;

namespace Rehydrated.Ammo;

public class BottledWater : BottledAmmo
{
    public override string Texture => Assets.Sprites.Ammo.bottled_water;

    public override void SetDefaults()
    {
        base.SetDefaults();

        Item.damage = 1;
    }

    public override void ModifyWaterAmmoData(WaterAmmoData data)
    {
        base.ModifyWaterAmmoData(data);

        data.Color = Assets.Colors.WaterColor;
    }

    public override void AddRecipes()
    {
        base.AddRecipes();

        CreateRecipe(25)
            .AddIngredient(ModContent.ItemType<EmptyBottle>(), 25)
            .AddCondition(Condition.NearWater)
            .Register();
    }
}
