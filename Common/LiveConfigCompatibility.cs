using System;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common
{
    // Optional, no assembly reference or dependency on Live Mod Config.
    public sealed class LiveConfigCompatibility : ModSystem
    {
        public override void PostSetupContent()
        {
            if (!ModLoader.TryGetMod("LiveModConfig", out Mod liveConfig))
                return;

            try
            {
                if (liveConfig.Call("GetScalarEditorApiVersion") is int version && version == 1 &&
                    liveConfig.Call("RegisterScalarEditor", Mod,
                        typeof(MovementSpeedAdjustmentElement), typeof(float)) is not true)
                    Mod.Logger.Warn("Live Mod Config did not accept scalar editor registration.");
            }
            catch (Exception ex)
            {
                // The optional editor must never prevent this mod from loading.
                Mod.Logger.Warn($"Live Mod Config optional registration failed: {ex.GetType().Name}");
            }
        }
    }
}
