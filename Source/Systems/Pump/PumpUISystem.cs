using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace Rehydrated.Systems.Pump;

[Autoload(Side = ModSide.Client)]
public class PumpUISystem : ModSystem
{
    public static LocalizedText? PumpGaugeText { get; private set; }

    private UserInterface? _interface;
    private GameTime? _lastUpdateUI;
    private UIState? _state;

    public override void Load()
    {
        base.Load();

        PumpGaugeText ??= Mod.GetLocalization("UI.PumpGauge");

        _interface = new UserInterface();
        _state = new PumpUIState();
        _state.Activate();
        _interface.SetState(_state);
    }

    public override void Unload()
    {
        _state?.Deactivate();
        _interface = null;
        _state = null;
        _lastUpdateUI = null;

        base.Unload();
    }

    public override void UpdateUI(GameTime gameTime)
    {
        base.UpdateUI(gameTime);

        _lastUpdateUI = gameTime;
        if (_interface?.CurrentState is not null)
        {
            _interface.Update(gameTime);
        }
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        base.ModifyInterfaceLayers(layers);

        const string afterLayer = "Vanilla: Resource Bars";
        var layerIndex = layers.FindIndex(layer => layer.Name.Equals(afterLayer));
        if (layerIndex == -1)
        {
            Mod.Logger.Error($"Failed to find after layer {afterLayer}");
            return;
        }

        layers.Insert(
            layerIndex + 1,
            new LegacyGameInterfaceLayer(
                "Rehydrated: Pump UI",
                delegate
                {
                    if (_lastUpdateUI != null && _interface?.CurrentState != null)
                    {
                        _interface.Draw(Main.spriteBatch, _lastUpdateUI);
                    }

                    return true;
                },
                InterfaceScaleType.UI
            )
        );
    }
}
