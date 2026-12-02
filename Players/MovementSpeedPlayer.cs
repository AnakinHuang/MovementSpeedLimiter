using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common;

namespace MovementSpeedLimiter.Players
{
    public class MovementSpeedPlayer : ModPlayer
    {
        private const float MinimumAdjustment = -5f;
        private const float MaximumAdjustment = 10f;

        private float localSpeedAdjustment = 0f;

        public void SetLocalSpeedAdjustment(float adjustment)
        {
            if (float.IsNaN(adjustment) || float.IsInfinity(adjustment))
                adjustment = 0f;

            localSpeedAdjustment = Math.Clamp(
                adjustment,
                MinimumAdjustment,
                MaximumAdjustment
            );
        }

        public override void OnEnterWorld()
        {
            MovementSpeedLimiterMod.SendLocalSettings();
        }

        public override void PostUpdateEquips()
        {
            MovementSpeedServerConfig serverConfig =
                ModContent.GetInstance<MovementSpeedServerConfig>();

            float adjustment;

            if (serverConfig.ControlMode == MovementSpeedControlMode.Server)
            {
                adjustment = serverConfig.SpeedAdjustment;
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                // Host & Play: use the host's client config directly when
                // the host player is represented in this process.
                if (Main.myPlayer >= 0 &&
                    Main.myPlayer < Main.maxPlayers &&
                    Player.whoAmI == Main.myPlayer)
                {
                    adjustment = ModContent.GetInstance<MovementSpeedClientConfig>()
                        .SpeedAdjustment;
                }
                else
                {
                    // Remote players' values arrive through ModPacket.
                    adjustment = localSpeedAdjustment;
                }
            }
            else
            {
                // On multiplayer clients, only apply the local player's
                // personal setting. The server handles remote players.
                if (Main.netMode == NetmodeID.MultiplayerClient &&
                    Player.whoAmI != Main.myPlayer)
                    return;

                adjustment = ModContent.GetInstance<MovementSpeedClientConfig>()
                    .SpeedAdjustment;
            }

            if (float.IsNaN(adjustment) || float.IsInfinity(adjustment))
                adjustment = 0f;

            adjustment = Math.Clamp(
                adjustment,
                MinimumAdjustment,
                MaximumAdjustment
            );

            // Follow DragonLens' approach: offset vanilla's movement-speed
            // multiplier after equipment effects have been calculated.
            Player.moveSpeed += adjustment;
        }
    }
}
