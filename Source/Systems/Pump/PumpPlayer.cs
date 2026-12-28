using System.Collections.Generic;
using System.Linq;
using Rehydrated.Common;
using Terraria;
using Terraria.GameInput;
using Terraria.Graphics.Capture;
using Terraria.ModLoader;

namespace Rehydrated.Systems.Pump;

public class PumpPlayer : ModPlayer
{
    private readonly Dictionary<int, PumpState> _states = new();

    public override void OnEnterWorld()
    {
        base.OnEnterWorld();

        _states.Clear();
    }

    public override void OnRespawn()
    {
        base.OnRespawn();

        _states.Clear();
    }

    public override void PostUpdate()
    {
        base.PostUpdate();

        if (Player.whoAmI != Main.myPlayer)
            return;

        if (
            PlayerInput.Triggers.JustPressed.MouseRight
            && Player.controlUseTile
            && !Player.tileInteractionHappened
            && !Player.mouseInterface
            && !CaptureManager.Instance.Active
            && !Main.HoveringOverAnNPC
            && !Player
                .GetListOfProjectilesToInteractWithHack()
                .Any(projId =>
                    Main.projectile[projId].Hitbox.Contains(Main.MouseWorld.ToPoint())
                    || Main.SmartInteractProj == projId
                )
            && !Main.SmartInteractShowingGenuine
            && Player.HeldItem.ModItem is PumpWeapon weapon
        )
        {
            weapon.TryUsePump(Player, GetPump(weapon.Type, weapon.PumpMaxTicks));
        }
    }

    public PumpState GetPump(int itemType, float max)
    {
        if (!_states.TryGetValue(itemType, out var value))
        {
            value = new PumpState(max);
            _states[itemType] = value;
        }

        return value;
    }
}
