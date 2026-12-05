using System.ComponentModel;
using Terraria.ModLoader.Config;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common;

public enum MovementSpeedControlMode
{
    Server,
    Local
}

[BackgroundColor(32, 61, 57, 216)]
public class MovementSpeedServerConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("General")]
    [DefaultValue(MovementSpeedControlMode.Server)]
    [BackgroundColor(49, 89, 79, 224)]
    public MovementSpeedControlMode ControlMode;

    [Header("GroundMovement")]
    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float SpeedAdjustment;

    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float AccelerationAdjustment;

    [Header("Jumping")]
    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float JumpHeightAdjustment;

    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float JumpSpeedAdjustment;

    [Header("Flight")]
    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float FlightHeightAdjustment;

    [DefaultValue(0f)]
    [Range(-5f, 10f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float FlightSpeedAdjustment;
}
