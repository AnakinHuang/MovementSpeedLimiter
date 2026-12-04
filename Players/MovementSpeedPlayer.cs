using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common;

namespace MovementSpeedLimiter.Players
{
    public class MovementSpeedPlayer : ModPlayer
    {
        private MovementAdjustments localSettings;

        internal void SetLocalAdjustments(MovementAdjustments settings) => localSettings = settings;

        public override void Initialize() => localSettings = default;
        public override void PlayerDisconnect() => localSettings = default;

        public override void OnEnterWorld()
        {
            MovementSpeedLimiterMod.SendLocalSettings();
        }

        internal MovementAdjustments GetAdjustments()
        {
            MovementSpeedServerConfig server = ModContent.GetInstance<MovementSpeedServerConfig>();
            if (server.ControlMode == MovementSpeedControlMode.Server)
                return MovementAdjustments.From(server);

            if (Main.netMode == NetmodeID.Server)
            {
                // Preserve the v1 host path; remote player settings are received by packet.
                if (Main.myPlayer >= 0 && Main.myPlayer < Main.maxPlayers &&
                    Player.whoAmI == Main.myPlayer)
                    return MovementAdjustments.From(ModContent.GetInstance<MovementSpeedClientConfig>());
                return localSettings;
            }

            if (Main.netMode == NetmodeID.MultiplayerClient && Player.whoAmI != Main.myPlayer)
                return default;

            return MovementAdjustments.From(ModContent.GetInstance<MovementSpeedClientConfig>());
        }

        public override void PostUpdateEquips()
        {
            // Keep v1 behavior exactly: an additive native movement multiplier offset.
            Player.moveSpeed += GetAdjustments().Speed;
        }

        public override void PostUpdateMiscEffects()
        {
            float adjustment = GetAdjustments().FlightHeight;
            if (adjustment == 0f || Player.mount.Active || Player.wingTimeMax <= 0)
                return;

            Player.wingTimeMax = MovementAdjustments.ScalePositiveCount(Player.wingTimeMax, adjustment);
            // Do not refill while airborne. Native landing/refill behavior still applies.
            if (Player.wingTime > Player.wingTimeMax)
                Player.wingTime = Player.wingTimeMax;
        }

        public override void PostUpdateRunSpeeds()
        {
            float adjustment = GetAdjustments().Acceleration;
            if (adjustment != 0f && !Player.mount.Active)
                Player.runAcceleration *= 1f + adjustment;
        }
    }
}
