using System.IO;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Rehydrated.Common;

/// <summary>
/// Base class for projectiles affected by <see cref="BottledAmmo"/>
/// </summary>
/// <remarks>
/// Does not apply any effects automatically.
/// Projectiles decide how to use <see cref="AmmoData"/> themselves
/// </remarks>
public abstract class WaterProjectile : ModProjectile
{
    protected WaterAmmoData AmmoData = new();

    public override void OnSpawn(IEntitySource source)
    {
        base.OnSpawn(source);

        if (source is EntitySource_ItemUse_WithAmmo { AmmoItemIdUsed: var ammoId })
        {
            ApplyWaterAmmoDataFromId(ammoId);
        }
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);

        writer.Write(AmmoData.Id);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);

        var ammoId = reader.ReadInt32();
        ApplyWaterAmmoDataFromId(ammoId);
    }

    private void ApplyWaterAmmoDataFromId(int ammoId)
    {
        AmmoData.Reset();

        if (ammoId <= 0)
            return;
        if (ModContent.GetModItem(ammoId) is not BottledAmmo bottledAmmo)
            return;

        bottledAmmo.ModifyWaterAmmoData(AmmoData);
        AmmoData.Id = ammoId;
    }
}
