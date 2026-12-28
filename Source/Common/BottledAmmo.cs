using Rehydrated.Ammo;
using Terraria;
using Terraria.ModLoader;

namespace Rehydrated.Common;

/// <summary>
/// Base class for ammo that affect <see cref="WaterProjectile"/>
/// </summary>
/// <remarks>
/// Override the <see cref="ModifyWaterAmmoData"/> to define the effects this ammo has
/// </remarks>
public abstract class BottledAmmo : ModItem
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();

        Item.ResearchUnlockCount = 50;
    }

    public override void SetDefaults()
    {
        base.SetDefaults();

        Item.width = 14;
        Item.height = 28;
        Item.consumable = true;
        Item.maxStack = Item.CommonMaxStack;
        Item.ammo = ModContent.ItemType<BottledWater>();
        Item.DamageType = DamageClass.Ranged;
    }

    public virtual void ModifyWaterAmmoData(WaterAmmoData data) { }
}
