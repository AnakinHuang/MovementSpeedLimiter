using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.UI;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common.Diagnostics;

internal sealed class MovementStatisticsUISystem : ModSystem
{
    internal static ModKeybind PrintKey { get; private set; }
    internal static ModKeybind ToggleKey { get; private set; }

    private UserInterface ui;
    private GameTime lastUpdate = new();
    private bool escapeWasDown, consumeEscape;

    public override void Load()
    {
        if (Main.dedServ)
            return;
        PrintKey = KeybindLoader.RegisterKeybind(Mod, "PrintMovementStatistics", Keys.None);
        ToggleKey = KeybindLoader.RegisterKeybind(Mod, "ToggleMovementStatistics", Keys.None);
        ui = new UserInterface();
    }

    internal static bool CanUseKeys() =>
        !Main.dedServ && Main.hasFocus && !Main.gameMenu && !Main.drawingPlayerChat &&
        !Main.editSign && !Main.editChest && !Main.inFancyUI && !Main.mapFullscreen &&
        !PlayerInput.WritingText && Main.CurrentInputTextTakerOverride == null;

    internal void Toggle()
    {
        if (ui == null || !CanUseKeys())
            return;
        if (ui.CurrentState != null)
            Close();
        else
        {
            try
            {
                ui.SetState(new MovementStatisticsUIState(Mod, Close, () => ui.MousePosition));
            }
            catch (Exception ex)
            {
                Mod.Logger.Warn($"Statistics window could not open: {ex.GetType().Name}");
                Close();
            }
        }
    }

    private void Close()
    {
        if (ui?.CurrentState is MovementStatisticsUIState state)
            state.Persist();
        ui?.SetState(null);
    }

    public override void PostUpdateInput()
    {
        if (Main.dedServ)
            return;
        bool down = Main.hasFocus && Keyboard.GetState().IsKeyDown(Keys.Escape);
        if (!down)
            consumeEscape = false;
        // Only consume Escape when our panel owns the pointer. LMC or native
        // inventory must remain usable if the pointer is outside this window.
        if (down && !escapeWasDown && CanUseKeys() &&
            ui?.CurrentState is MovementStatisticsUIState state && state.OwnsPointer)
        {
            Close();
            consumeEscape = true;
        }
        escapeWasDown = down;
        if (consumeEscape)
        {
            PlayerInput.Triggers.Current.Inventory = false;
            PlayerInput.Triggers.JustPressed.Inventory = false;
        }
    }

    public override void UpdateUI(GameTime gameTime)
    {
        lastUpdate = gameTime;
        if (ui?.CurrentState == null)
            return;
        if (Main.gameMenu || Main.inFancyUI || Main.mapFullscreen)
        {
            Close();
            return;
        }
        ui.Update(gameTime);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (ui?.CurrentState == null)
            return;
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (index < 0)
        {
            Close();
            return;
        }
        layers.Insert(index, new LegacyGameInterfaceLayer("MovementSpeedLimiter: Statistics", () =>
        {
            ui?.Draw(Main.spriteBatch, lastUpdate);
            return true;
        }, InterfaceScaleType.UI));
    }

    public override void OnWorldUnload()
    {
        Close();
        escapeWasDown = consumeEscape = false;
    }

    public override void Unload()
    {
        OnWorldUnload();
        PrintKey = ToggleKey = null;
        ui = null;
    }
}

internal sealed class MovementStatisticsKeyPlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (!MovementStatisticsUISystem.CanUseKeys() || !MovementDiagnostics.IsLocal(Player))
            return;
        if (MovementStatisticsUISystem.PrintKey?.JustPressed == true)
            MovementDiagnostics.RequestPrint();
        if (MovementStatisticsUISystem.ToggleKey?.JustPressed == true)
            ModContent.GetInstance<MovementStatisticsUISystem>().Toggle();
    }
}
