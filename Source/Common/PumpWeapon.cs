using Rehydrated.Systems.Pump;
using Terraria;
using Terraria.ModLoader;

namespace Rehydrated.Common;

/// <summary>
/// Base class for weapons using <see cref="PumpPlayer"/>
/// </summary>
/// <remarks>
/// Does not apply any effects automatically.
/// Weapons should manually call <see cref="UpdatePump"/> for updates
/// </remarks>
public abstract class PumpWeapon : ModItem
{
    public abstract float PumpMaxTicks { get; }
    protected virtual float PumpChargePerTick { get; } = 1f;

    protected void UpdatePump(Player player)
    {
        if (player.whoAmI != Main.myPlayer)
            return;

        var pumpPlayer = player.GetModPlayer<PumpPlayer>();
        var pump = pumpPlayer.GetPump(Item.type, PumpMaxTicks);

        pump.Step(PumpChargePerTick);
    }

    /// <returns><c>true</c> if the pump was handled</returns>
    public virtual bool TryUsePump(Player player, PumpState state)
    {
        return false;
    }
}
