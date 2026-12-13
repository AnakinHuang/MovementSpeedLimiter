using System;

namespace MovementSpeedLimiter.Common;

// Signed adjustments, not native speed multipliers. Sync persists bases;
// scaling only computes effective values.
internal static class GlobalMovementPolicy
{
    internal const float Min = -5f, Max = 10f;
    internal const float SpeedMin = Min, SpeedMax = Max;
    internal const float AccelerationMin = Min, AccelerationMax = Max;
    internal const float JumpHeightMin = Min, JumpHeightMax = Max;
    internal const float JumpSpeedMin = Min, JumpSpeedMax = Max;
    internal const float FlightHeightMin = -6f, FlightHeightMax = Max;
    internal const float FlightSpeedMin = Min, FlightSpeedMax = Max;

    internal static float NormalizeScale(float value) =>
        float.IsFinite(value) ? (float)Math.Round(Math.Clamp(value, 0f, 200f), MidpointRounding.AwayFromZero) : 100f;

    internal static float Scale(float value, bool enabled, float percent, float min, float max)
    {
        float basis = MovementAdjustments.Normalize(value, min, max);
        if (!enabled) return basis;
        // Explicit wing-only extension. Existing saved values still saturate
        // at -5 even at 200%. The zero-time endpoint stays zero at any scale.
        if (min == FlightHeightMin)
        {
            if (basis == FlightHeightMin) return basis;
            if (basis >= Min) min = Min;
        }
        // Integer tenths and whole percentages give deterministic ties.
        double tenths = Math.Round(basis * 10d, MidpointRounding.AwayFromZero);
        double scaled = Math.Round(tenths * NormalizeScale(percent) / 100d, MidpointRounding.AwayFromZero);
        return (float)Math.Clamp(scaled / 10d, min, max);
    }

    internal static float NormalizeEditor(float value, float min, float max, float increment) =>
        increment == 1f
            ? Math.Clamp(NormalizeScale(value), min, max)
            : MovementAdjustments.Normalize(value, min, max);
}
