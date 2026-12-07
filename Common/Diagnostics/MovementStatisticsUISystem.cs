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

// Local read-only window; follows the accepted SBM presentation lifecycle.
// No new native hooks or cross-mod window ownership.
internal sealed class MovementStatisticsUISystem : ModSystem
{
    internal static ModKeybind ToggleKey { get; private set; }
    internal static ModKeybind PrintKey { get; private set; }
    private UserInterface ui;
    private GameTime lastUpdate = new();
    private ulong lastCommitted;
    private bool committed, escapeWasDown, consumeEscape;

    public override void Load()
    {
        if (Main.dedServ) return;
        ToggleKey = KeybindLoader.RegisterKeybind(Mod, "ToggleMovementStatistics", Keys.None);
        PrintKey = KeybindLoader.RegisterKeybind(Mod, "PrintMovementStatistics", Keys.None);
        ui = new UserInterface();
    }

    internal static bool CanUseKeys() => MovementDiagnostics.TryLocalPlayer(out _) &&
        Main.hasFocus && !Main.drawingPlayerChat && !Main.editSign && !Main.editChest &&
        !Main.inFancyUI && !Main.mapFullscreen && !Main.ingameOptionsWindow &&
        !PlayerInput.WritingText && Main.CurrentInputTextTakerOverride == null && !PlayerInput.UsingGamepad;

    private bool CanPresent() => CanUseKeys() && ui?.CurrentState is MovementStatisticsUIState state && state.FitsViewport;

    internal string PublicState => ui == null ? "Unavailable" : ui.CurrentState == null ? "Hidden" :
        MovementStatisticsPolicy.HudState(true, CanPresent() && MovementStatisticsPolicy.Recent(committed, lastCommitted, Main.GameUpdateCount),
            !CanPresent() || !committed || !MovementStatisticsPolicy.Recent(committed, lastCommitted, Main.GameUpdateCount));

    internal void Toggle()
    {
        if (ui == null || !CanUseKeys()) return;
        if (ui.CurrentState != null) { Close(); return; }
        try { ui.SetState(new MovementStatisticsUIState(Mod, Close, () => ui.MousePosition)); }
        catch (Exception ex) { Fail(ex); }
    }

    private void Fail(Exception ex)
    {
        Mod.Logger.Warn("[MSL] Statistics window closed after " + ex.GetType().Name);
        Close();
    }

    private void Close()
    {
        committed = false;
        if (ui?.CurrentState is MovementStatisticsUIState state) state.Persist();
        ui?.SetState(null);
    }

    public override void PostUpdateInput()
    {
        if (Main.dedServ) return;
        bool down = Main.hasFocus && Keyboard.GetState().IsKeyDown(Keys.Escape);
        if (!down) consumeEscape = false;
        if (down && !escapeWasDown && CanPresent() &&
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
        if (ui?.CurrentState == null) return;
        if (!MovementDiagnostics.TryLocalPlayer(out _) || Main.inFancyUI || Main.mapFullscreen || Main.ingameOptionsWindow)
        { Close(); return; }
        if (!CanPresent())
        {
            committed = false;
            if (ui.CurrentState is MovementStatisticsUIState state) state.Suspend();
            return;
        }
        try { ui.Update(gameTime); }
        catch (Exception ex) { Fail(ex); }
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (!CanPresent()) { committed = false; return; }
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (index < 0) { committed = false; return; }
        layers.Insert(index, new LegacyGameInterfaceLayer("MovementSpeedLimiter: Statistics", () =>
        {
            committed = false;
            if (!CanPresent()) return true;
            try
            {
                ui.Draw(Main.spriteBatch, lastUpdate);
                lastCommitted = Main.GameUpdateCount;
                committed = true;
            }
            catch (Exception ex) { Fail(ex); }
            return true;
        }, InterfaceScaleType.UI));
    }

    public override void OnWorldUnload()
    {
        Close();
        HudTooltipText.Clear();
        escapeWasDown = consumeEscape = false;
    }

    public override void Unload()
    {
        OnWorldUnload();
        ToggleKey = PrintKey = null;
        ui = null;
    }
}

internal sealed class MovementStatisticsKeyPlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (!MovementStatisticsUISystem.CanUseKeys() || Player.whoAmI != Main.myPlayer) return;
        if (MovementStatisticsUISystem.PrintKey?.JustPressed == true)
            MovementDiagnostics.RequestPrint();
        if (MovementStatisticsUISystem.ToggleKey?.JustPressed == true)
            ModContent.GetInstance<MovementStatisticsUISystem>().Toggle();
    }
}
