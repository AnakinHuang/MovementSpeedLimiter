using System.ComponentModel;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common;

[BackgroundColor(32, 61, 57, 216)]
public class MovementSpeedClientConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("General")]
    [DefaultValue(true)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool ShowWelcomeMessage = true;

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

    [Header("StatusDisplay")]
    [DefaultValue(true)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool ShowStatusBuff = true;

    [Header("Diagnostics")]
    [DefaultValue(false)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool DebugMode;

    public override void OnChanged()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
            MovementSpeedLimiterMod.SendLocalSettings();
    }
}
