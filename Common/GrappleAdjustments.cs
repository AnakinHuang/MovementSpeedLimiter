using MovementSpeedLimiter.Players;
using Terraria;
using Terraria.ModLoader;

namespace MovementSpeedLimiter.Common;

public sealed class GrappleAdjustments : GlobalProjectile
{
    public override void GrapplePullSpeed(Projectile projectile, Player player, ref float speed) =>
        speed *= MovementAdjustments.Factor(player.GetModPlayer<MovementSpeedPlayer>().GetAdjustments().Actions.Pull);

    public override void GrappleRetreatSpeed(Projectile projectile, Player player, ref float speed) =>
        speed *= MovementAdjustments.Factor(player.GetModPlayer<MovementSpeedPlayer>().GetAdjustments().Actions.Retreat);
}
