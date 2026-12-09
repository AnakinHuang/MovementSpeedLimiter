using System;
using Terraria;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common;

// Optional integration, with no compile-time dependency on LMC.
public sealed class LiveConfigCompatibility : ModSystem
{
    public override void PostSetupContent()
    {
        if (Main.dedServ || !ModLoader.TryGetMod("LiveModConfig", out Mod liveConfig))
            return;

        Register(liveConfig, "GetScalarEditorApiVersion", () =>
            liveConfig.Call("RegisterScalarEditor", Mod, typeof(MovementSpeedAdjustmentElement), typeof(float)));
        bool v2 = false;
        try { v2 = liveConfig.Call("GetReadOnlyPanelApiVersionV2") is int typed && typed == 2; }
        catch (Exception) { /* Older consumer. */ }
        if (v2)
        {
            try
            {
                if (liveConfig.Call("RegisterReadOnlyPanelV2", Mod, "MovementStatistics",
                    "Mods.MovementSpeedLimiter.Statistics.Title",
                    new[] { nameof(MovementSpeedClientConfig), nameof(MovementSpeedServerConfig) },
                    "GetMovementStatisticsRowsV1", "GetStatisticsRowsV2") is not true)
                    Mod.Logger.Warn("[MSL] LMC V2 panel registration rejected");
            }
            catch (Exception ex) { Mod.Logger.Warn("[MSL] LMC V2 panel registration failed: " + ex.GetType().Name); }
        }
        else Register(liveConfig, "GetReadOnlyPanelApiVersion", () =>
            liveConfig.Call("RegisterReadOnlyPanel", Mod, "MovementStatistics",
                "Mods.MovementSpeedLimiter.Statistics.Title",
                new[] { nameof(MovementSpeedClientConfig), nameof(MovementSpeedServerConfig) },
                "GetMovementStatisticsRowsV1"));
    }

    private void Register(Mod liveConfig, string api, Func<object> registration)
    {
        try
        {
            if (liveConfig.Call(api) is int version && version == 1 && registration() is not true)
                Mod.Logger.Warn($"Live Mod Config did not accept {api} registration.");
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn($"Live Mod Config optional {api} registration failed: {ex.GetType().Name}");
        }
    }
}
