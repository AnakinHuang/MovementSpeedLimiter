using Terraria;
using Terraria.ModLoader;
using MovementSpeedLimiter.Players;

namespace MovementSpeedLimiter.Common
{
    // Use the native wing hooks rather than overriding player velocity.
    public sealed class WingAdjustmentItem : GlobalItem
    {
        public override void HorizontalWingSpeeds(Item item, Player player, ref float speed, ref float acceleration)
        {
            if (player.mount.Active)
                return;
            float adjustment = player.GetModPlayer<MovementSpeedPlayer>().GetAdjustments().FlightSpeed;
            if (adjustment == 0f)
                return;
            float factor = MovementAdjustments.Factor(adjustment);
            speed *= factor;
            acceleration *= factor;
        }

        public override void VerticalWingSpeeds(Item item, Player player, ref float ascentWhenFalling,
            ref float ascentWhenRising, ref float maxCanAscendMultiplier, ref float maxAscentMultiplier,
            ref float constantAscend)
        {
            if (player.mount.Active)
                return;
            float adjustment = player.GetModPlayer<MovementSpeedPlayer>().GetAdjustments().FlightSpeed;
            if (adjustment == 0f)
                return;
            float factor = MovementAdjustments.Factor(adjustment);
            ascentWhenFalling *= factor;
            ascentWhenRising *= factor;
            maxCanAscendMultiplier *= factor;
            maxAscentMultiplier *= factor;
            constantAscend *= factor;
        }
    }
}
