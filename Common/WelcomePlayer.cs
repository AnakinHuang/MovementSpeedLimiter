using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common.Diagnostics;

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

    public override void OnEnterWorld()
    {
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Player.whoAmI != Main.myPlayer)
            return;
        var settings = ModContent.GetInstance<MovementSpeedClientConfig>();
        if (!settings.ShowWelcomeMessage)
            return;
        var hints = new List<string>();
        if (settings.ShowStatusBuff)
            hints.Add(L("Status"));
        AddBinding(hints, MovementStatisticsUISystem.ToggleKey, "Toggle");
        AddBinding(hints, MovementStatisticsUISystem.PrintKey, "Print");
        hints.Add(L("Settings"));
        Main.NewText($"{L("Title")} v{Mod.Version} · {L("Greeting")}{string.Join(L("Separator"), hints)}{L("End")}", Color.White);
    }
}
