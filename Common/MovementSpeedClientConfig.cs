using System.ComponentModel;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common
{
    public class MovementSpeedClientConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        [DefaultValue(0f)]
        [Range(-5f, 10f)]
        [Increment(0.1f)]
        [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
        public float SpeedAdjustment;

        [DefaultValue(0f)]
        [Range(-0.9f, 5f)]
        [Increment(0.05f)]
        [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
        public float AccelerationAdjustment;

        [DefaultValue(0f)]
        [Range(-0.9f, 5f)]
        [Increment(0.1f)]
        [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
        public float JumpHeightAdjustment;

        [DefaultValue(0f)]
        [Range(-0.9f, 5f)]
        [Increment(0.1f)]
        [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
        public float JumpSpeedAdjustment;

        [DefaultValue(0f)]
        [Range(-0.9f, 5f)]
        [Increment(0.1f)]
        [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
        public float FlightHeightAdjustment;

        [DefaultValue(0f)]
        [Range(-0.9f, 5f)]
        [Increment(0.1f)]
        [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
        public float FlightSpeedAdjustment;

        public override void OnChanged()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                MovementSpeedLimiterMod.SendLocalSettings();
        }
    }
}
