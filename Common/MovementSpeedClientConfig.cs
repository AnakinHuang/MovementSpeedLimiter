using System.ComponentModel;
using System.Runtime.Serialization;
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
    public bool ShowWelcomeMessage { get; set; } = true;

    [DefaultValue(false)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool SyncGlobalMovement
    {
        get => syncGlobalMovement;
        set
        {
            bool changed = syncGlobalMovement != value;
            syncGlobalMovement = value;
            if (!populating && changed && value) SynchronizeMovement();
        }
    }

    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.Min, GlobalMovementPolicy.Max)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float GlobalMovementAdjustment
    {
        get => globalMovementAdjustment;
        set
        {
            globalMovementAdjustment = MovementAdjustments.Normalize(value, GlobalMovementPolicy.Min, GlobalMovementPolicy.Max);
            if (!populating && syncGlobalMovement) SynchronizeMovement();
        }
    }

    [DefaultValue(false)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool ScaleGlobalMovement { get; set; }

    [DefaultValue(100f)]
    [Range(0f, 200f)]
    [Increment(1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float GlobalMovementScale
    {
        get => globalMovementScale;
        set => globalMovementScale = GlobalMovementPolicy.NormalizeScale(value);
    }

    [Header("GroundMovement")]
    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.SpeedMin, GlobalMovementPolicy.SpeedMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float SpeedAdjustment { get => speedAdjustment; set => SetBase(ref speedAdjustment, value, GlobalMovementPolicy.SpeedMin, GlobalMovementPolicy.SpeedMax); }

    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.AccelerationMin, GlobalMovementPolicy.AccelerationMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float AccelerationAdjustment { get => accelerationAdjustment; set => SetBase(ref accelerationAdjustment, value, GlobalMovementPolicy.AccelerationMin, GlobalMovementPolicy.AccelerationMax); }

    [Header("Jumping")]
    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.JumpHeightMin, GlobalMovementPolicy.JumpHeightMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float JumpHeightAdjustment { get => jumpHeightAdjustment; set => SetBase(ref jumpHeightAdjustment, value, GlobalMovementPolicy.JumpHeightMin, GlobalMovementPolicy.JumpHeightMax); }

    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.JumpSpeedMin, GlobalMovementPolicy.JumpSpeedMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float JumpSpeedAdjustment { get => jumpSpeedAdjustment; set => SetBase(ref jumpSpeedAdjustment, value, GlobalMovementPolicy.JumpSpeedMin, GlobalMovementPolicy.JumpSpeedMax); }

    [Header("Flight")]
    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.FlightHeightMin, GlobalMovementPolicy.FlightHeightMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float FlightHeightAdjustment { get => flightHeightAdjustment; set => SetBase(ref flightHeightAdjustment, value, GlobalMovementPolicy.FlightHeightMin, GlobalMovementPolicy.FlightHeightMax); }

    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.FlightSpeedMin, GlobalMovementPolicy.FlightSpeedMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float FlightSpeedAdjustment { get => flightSpeedAdjustment; set => SetBase(ref flightSpeedAdjustment, value, GlobalMovementPolicy.FlightSpeedMin, GlobalMovementPolicy.FlightSpeedMax); }

    [Header("StatusDisplay")]
    [DefaultValue(true)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool ShowStatusBuff { get; set; } = true;

    [Header("Diagnostics")]
    [DefaultValue(false)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool DebugMode { get; set; }

    // Scalar backing state is copied by value in pending clones.
    private bool populating, syncGlobalMovement;
    private float globalMovementAdjustment, globalMovementScale = 100f;
    private float speedAdjustment, accelerationAdjustment, jumpHeightAdjustment, jumpSpeedAdjustment, flightHeightAdjustment, flightSpeedAdjustment;

    private void SetBase(ref float field, float value, float min, float max)
    {
        value = MovementAdjustments.Normalize(value, min, max);
        if (!populating && field != value) syncGlobalMovement = false;
        field = value;
    }

    private void SynchronizeMovement()
    {
        speedAdjustment = MovementAdjustments.Normalize(globalMovementAdjustment, GlobalMovementPolicy.SpeedMin, GlobalMovementPolicy.SpeedMax);
        accelerationAdjustment = MovementAdjustments.Normalize(globalMovementAdjustment, GlobalMovementPolicy.AccelerationMin, GlobalMovementPolicy.AccelerationMax);
        jumpHeightAdjustment = MovementAdjustments.Normalize(globalMovementAdjustment, GlobalMovementPolicy.JumpHeightMin, GlobalMovementPolicy.JumpHeightMax);
        jumpSpeedAdjustment = MovementAdjustments.Normalize(globalMovementAdjustment, GlobalMovementPolicy.JumpSpeedMin, GlobalMovementPolicy.JumpSpeedMax);
        flightHeightAdjustment = MovementAdjustments.Normalize(globalMovementAdjustment, GlobalMovementPolicy.FlightHeightMin, GlobalMovementPolicy.FlightHeightMax);
        flightSpeedAdjustment = MovementAdjustments.Normalize(globalMovementAdjustment, GlobalMovementPolicy.FlightSpeedMin, GlobalMovementPolicy.FlightSpeedMax);
    }

    [OnDeserializing]
    private void BeginPopulate(StreamingContext _) => populating = true;

    [OnDeserialized]
    private void EndPopulate(StreamingContext _)
    {
        populating = false;
        if (syncGlobalMovement) SynchronizeMovement();
    }

    internal float EffectiveAdjustment(float value, float min, float max) =>
        GlobalMovementPolicy.Scale(value, ScaleGlobalMovement, globalMovementScale, min, max);

    public override void OnChanged()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
            MovementSpeedLimiterMod.SendLocalSettings();
    }
}
