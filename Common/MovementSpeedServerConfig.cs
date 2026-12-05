using System.ComponentModel;
using Terraria.ModLoader.Config;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common;

public enum MovementSpeedControlMode
{
    Server,
    Local
}

public class MovementSpeedServerConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("General")]
    [DefaultValue(MovementSpeedControlMode.Server)]
    public MovementSpeedControlMode ControlMode;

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
}
