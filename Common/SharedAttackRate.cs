using System;

namespace MovementSpeedLimiter.Common;

// Some classes copy all attack-speed channels, including the independent
// whip correction. Combine only the sliders that actually changed. Partial
// inheritance keeps its weight. Zero adjustments never dilute a single slider.
internal static class SharedAttackRate
{
    internal static float Multiplier(in ActionAdjustments action, in ActionAdjustments weights)
    {
        float sum = 0f, weight = 0f;
        Add(action.Melee, weights.Melee);
        Add(action.Ranged, weights.Ranged);
        Add(action.Magic, weights.Magic);
        Add(action.Summon, weights.Summon);
        Add(action.Whip, weights.Whip);
        Add(action.Throwing, weights.Throwing);
        return 1f + sum / Math.Max(1f, weight);

        void Add(float change, float share)
        {
            if (change == 0f || share <= 0f || !float.IsFinite(share)) return;
            weight += share;
            sum += share * (MovementAdjustments.Factor(change) - 1f);
        }
    }

    internal static float Offset(float original, float inherited, float multiplier)
    {
        float desired = original * multiplier;
        float difference = desired - inherited;
        return original > 0f && desired > 0f && float.IsFinite(difference) ? difference : 0f;
    }
}
