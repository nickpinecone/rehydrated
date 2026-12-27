using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Rehydrated.Global.Items;

public class BottledWaterAsAmmo : GlobalItem
{
    public override bool AppliesToEntity(Item entity, bool lateInstantiation)
    {
        return entity.type == ItemID.BottledWater;
    }

    public override void SetDefaults(Item entity)
    {
        entity.ammo = ItemID.BottledWater;
    }
}