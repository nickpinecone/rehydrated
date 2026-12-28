using Microsoft.Xna.Framework;
using Rehydrated.Common;
using Terraria;
using Terraria.UI;

namespace Rehydrated.Systems.Pump;

public class PumpUIState : UIState
{
    private PumpGaugeElement _primary = null!;

    public override void OnInitialize()
    {
        base.OnInitialize();

        _primary = new PumpGaugeElement() { HAlign = 1f };
        _primary.Top.Set(16f, 0f);
        _primary.Left.Set(-330f, 0f);

        Append(_primary);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        if (Main.LocalPlayer.HeldItem.ModItem is PumpWeapon weapon)
        {
            var pumpPlayer = Main.LocalPlayer.GetModPlayer<PumpPlayer>();
            var pump = pumpPlayer.GetPump(weapon.Type, weapon.PumpMaxTicks);

            _primary.ApplyState(pump);
            _primary.Visible = true;
        }
        else
        {
            _primary.Visible = false;
        }
    }
}
