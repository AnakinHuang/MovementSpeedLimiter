using Terraria;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common.Diagnostics;
using MovementSpeedLimiter.Players;

namespace MovementSpeedLimiter.Common;

// Native wing hooks; observed values describe this hook stage, not later mods.
public sealed class WingAdjustmentItem : GlobalItem
{
    public override void HorizontalWingSpeeds(Item item, Player player, ref float speed, ref float acceleration)
    {
        if (player.mount.Active)
            return;

        float adjustment = player.GetModPlayer<MovementSpeedPlayer>().GetAdjustments().FlightSpeed;
        if (adjustment != 0f)
        {
            float factor = MovementAdjustments.Factor(adjustment);
            speed *= factor;
            acceleration *= factor;
        }

        if (MovementDiagnostics.IsLocal(player))
            MovementDiagnostics.CaptureHorizontalWing(speed, acceleration);
    }

    public override void VerticalWingSpeeds(Item item, Player player, ref float ascentWhenFalling,
        ref float ascentWhenRising, ref float maxCanAscendMultiplier, ref float maxAscentMultiplier,
        ref float constantAscend)
    {
        if (player.mount.Active)
            return;

        float adjustment = player.GetModPlayer<MovementSpeedPlayer>().GetAdjustments().FlightSpeed;
        if (adjustment != 0f)
        {
            float factor = MovementAdjustments.Factor(adjustment);
            ascentWhenFalling *= factor;
            ascentWhenRising *= factor;
            maxCanAscendMultiplier *= factor;
            maxAscentMultiplier *= factor;
            constantAscend *= factor;
        }

        if (MovementDiagnostics.IsLocal(player))
            MovementDiagnostics.CaptureVerticalWing(ascentWhenFalling, ascentWhenRising,
                maxCanAscendMultiplier, maxAscentMultiplier, constantAscend);
    }
}
