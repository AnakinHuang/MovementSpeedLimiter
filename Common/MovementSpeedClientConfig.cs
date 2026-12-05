using System.ComponentModel;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common;

public class MovementSpeedClientConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("GroundMovement")]
    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    public float SpeedAdjustment;

    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    public float AccelerationAdjustment;

    [Header("Jumping")]
    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    public float JumpHeightAdjustment;

    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    public float JumpSpeedAdjustment;

    [Header("Flight")]
    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    public float FlightHeightAdjustment;

    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    public float FlightSpeedAdjustment;

    [Header("Diagnostics")]
    [DefaultValue(false)]
    public bool DebugMode;

    public override void OnChanged()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
            MovementSpeedLimiterMod.SendLocalSettings();
    }
}
