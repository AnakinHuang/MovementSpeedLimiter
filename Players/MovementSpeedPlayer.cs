using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GroundRunLimiter.Common;

namespace GroundRunLimiter.Players
{
    public class GroundRunPlayer : ModPlayer
    {
        private int localSpeedPercent = 75;
        private int localAccelerationPercent = 75;

        public void SetLocalSettings(int speed, int acceleration)
        {
            localSpeedPercent = Math.Clamp(speed, 10, 200);
            localAccelerationPercent =
                Math.Clamp(acceleration, 10, 200);
        }

        public override void OnEnterWorld()
        {
            GroundRunLimiterMod.SendLocalSettings();
        }

        public override void PostUpdateRunSpeeds()
        {
            var serverConfig =
                ModContent.GetInstance<GroundRunServerConfig>();

            int speed;
            int acceleration;

            if (serverConfig.ControlMode == GroundRunControlMode.Server)
            {
                speed = serverConfig.ServerGroundSpeedPercent;
                acceleration =
                    serverConfig.ServerGroundAccelerationPercent;
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                // Server applies the individual settings received
                // from this player.
                speed = localSpeedPercent;
                acceleration = localAccelerationPercent;
            }
            else
            {
                // In Local mode, only modify the local player on clients.
                if (Main.netMode == NetmodeID.MultiplayerClient &&
                    Player.whoAmI != Main.myPlayer)
                    return;

                var clientConfig =
                    ModContent.GetInstance<GroundRunClientConfig>();

                speed = clientConfig.GroundSpeedPercent;
                acceleration =
                    clientConfig.GroundAccelerationPercent;
            }

            speed = Math.Clamp(speed, 10, 200);
            acceleration = Math.Clamp(acceleration, 10, 200);

            // Grounded movement only. Skip mounts and airborne movement.
            bool grounded =
                Player.velocity.Y == 0f &&
                Collision.SolidCollision(
                    Player.Bottom,
                    Player.width,
                    1
                );

            if (!grounded || Player.mount.Active)
                return;

            float speedMultiplier = speed / 100f;
            float accelerationMultiplier = acceleration / 100f;

            Player.maxRunSpeed *= speedMultiplier;
            Player.accRunSpeed *= speedMultiplier;
            Player.runAcceleration *= accelerationMultiplier;
        }
    }
}
