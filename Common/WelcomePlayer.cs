using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common.Diagnostics;
using MovementSpeedLimiter.Common.Status;
using Terraria.GameInput;

namespace MovementSpeedLimiter.Common;

internal sealed class WelcomePlayer : ModPlayer
{
    private static string L(string key, params object[] args) =>
        Language.GetTextValue("Mods.MovementSpeedLimiter.Welcome." + key, args);

    private static void AddBinding(List<string> hints, ModKeybind binding, string key)
    {
        if (binding == null)
            return;
        string[] keys = binding.GetAssignedKeys().Concat(binding.GetAssignedKeys(InputMode.XBoxGamepad))
            .Where(value => !string.IsNullOrWhiteSpace(value)).Distinct().ToArray();
        if (keys.Length > 0)
            hints.Add(L(key, string.Join(" / ", keys)));
    }

    private const int WelcomeDelayTicks = 30;
    private int pendingTicks;
    private static WelcomePlayer pendingOwner;

    internal static void ClearPending()
    {
        if (pendingOwner != null) pendingOwner.pendingTicks = 0;
        pendingOwner = null;
    }

    public override void OnEnterWorld()
    {
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Player.whoAmI != Main.myPlayer)
            return;
        ClearPending();
        if (!ModContent.GetInstance<MovementSpeedClientConfig>().ShowWelcomeMessage) return;
        pendingOwner = this;
        pendingTicks = WelcomeDelayTicks;
    }

    public override void PlayerDisconnect()
    {
        if (ReferenceEquals(pendingOwner, this)) ClearPending();
    }

    public override void PostUpdate()
    {
        if (pendingTicks <= 0 || !ReferenceEquals(pendingOwner, this)) return;
        if (Main.dedServ || Main.gameMenu || Main.netMode == NetmodeID.Server ||
            Player.whoAmI != Main.myPlayer || !Player.active || !ReferenceEquals(Player, Main.LocalPlayer) ||
            !ModContent.GetInstance<MovementSpeedClientConfig>().ShowWelcomeMessage)
        {
            ClearPending();
            return;
        }
        if (--pendingTicks != 0) return;
        ClearPending();
        var settings = ModContent.GetInstance<MovementSpeedClientConfig>();
        var hints = new List<string>();
        int status = Player.FindBuffIndex(ModContent.BuffType<MovementStatusBuff>());
        if (settings.ShowStatusBuff && !Player.dead && status >= 0 &&
            status < Player.buffTime.Length && Player.buffTime[status] > 0)
            hints.Add(L("Status"));
        AddBinding(hints, MovementStatisticsUISystem.ToggleKey, "Toggle");
        AddBinding(hints, MovementStatisticsUISystem.PrintKey, "Print");
        hints.Add(L("Settings"));
        Main.NewText($"{L("Title")} [c/AAAAAA:- v{Mod.Version}]\n[c/E3C989:{L("Greeting")}]\n{string.Join("\n", hints)}",
            new Color(110, 215, 180));
    }
}

internal sealed class WelcomeLifecycle : ModSystem
{
    public override void OnWorldUnload() => WelcomePlayer.ClearPending();
    public override void Unload() => WelcomePlayer.ClearPending();
}
