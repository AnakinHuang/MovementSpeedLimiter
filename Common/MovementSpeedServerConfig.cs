using System.ComponentModel;
using System.Runtime.Serialization;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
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

    [Header("ServerSettings")]
    [DefaultValue(true)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool RestrictServerConfigChanges { get; set; } = true;

    [DefaultValue(MovementSpeedControlMode.Server)]
    [BackgroundColor(49, 89, 79, 224)]
    public MovementSpeedControlMode ControlMode { get; set; }

    [Header("General")]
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

    internal ActionAdjustments Actions;

    [Header("ExtraGround")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float RunLimitAdjustment { get => Actions.RunLimit; set => Actions.RunLimit = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float SprintAdjustment { get => Actions.Sprint; set => Actions.Sprint = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float BrakingAdjustment { get => Actions.Braking; set => Actions.Braking = ActionAdjustments.Normalize(value); }

    [Header("Falling")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float GravityAdjustment { get => Actions.Gravity; set => Actions.Gravity = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float FallAdjustment { get => Actions.Fall; set => Actions.Fall = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float SafeFallAdjustment { get => Actions.SafeFall; set => Actions.SafeFall = ActionAdjustments.Normalize(value); }

    [Header("WingDetails")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WingHorizontalAdjustment { get => Actions.WingHorizontal; set => Actions.WingHorizontal = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WingAccelerationAdjustment { get => Actions.WingAcceleration; set => Actions.WingAcceleration = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WingRiseAdjustment { get => Actions.WingRise; set => Actions.WingRise = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WingLiftAdjustment { get => Actions.WingLift; set => Actions.WingLift = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float RocketAdjustment { get => Actions.Rocket; set => Actions.Rocket = ActionAdjustments.Normalize(value); }

    [Header("Water")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WaterSpeedAdjustment { get => Actions.WaterSpeed; set => Actions.WaterSpeed = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WaterAccelerationAdjustment { get => Actions.WaterAcceleration; set => Actions.WaterAcceleration = ActionAdjustments.Normalize(value); }

    [Header("Combat")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float MeleeAdjustment { get => Actions.Melee; set => Actions.Melee = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float RangedAdjustment { get => Actions.Ranged; set => Actions.Ranged = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float MagicAdjustment { get => Actions.Magic; set => Actions.Magic = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float SummonAdjustment { get => Actions.Summon; set => Actions.Summon = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WhipAdjustment { get => Actions.Whip; set => Actions.Whip = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float ThrowingAdjustment { get => Actions.Throwing; set => Actions.Throwing = ActionAdjustments.Normalize(value); }

    [Header("Building")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float MiningAdjustment { get => Actions.Mining; set => Actions.Mining = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float TileAdjustment { get => Actions.Tile; set => Actions.Tile = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WallAdjustment { get => Actions.Wall; set => Actions.Wall = ActionAdjustments.Normalize(value); }

    [Header("Hooks")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float PullAdjustment { get => Actions.Pull; set => Actions.Pull = ActionAdjustments.Normalize(value); }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float RetreatAdjustment { get => Actions.Retreat; set => Actions.Retreat = ActionAdjustments.Normalize(value); }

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

    internal static bool GuestEditsAllowed =>
        ModContent.GetInstance<MovementSpeedServerConfig>()?.RestrictServerConfigChanges == false;

    public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message)
    {
        if (Main.netMode == NetmodeID.Server && pendingConfig is MovementSpeedServerConfig pending &&
            whoAmI >= 0 && whoAmI < Main.maxPlayers && whoAmI < Main.player.Length &&
            Main.player[whoAmI].active)
        {
            bool host = whoAmI < Main.countsAsHostForGameplay.Length && Main.countsAsHostForGameplay[whoAmI];
            var current = ModContent.GetInstance<MovementSpeedServerConfig>();
            if (current != null && (host || (!current.RestrictServerConfigChanges &&
                pending.RestrictServerConfigChanges == current.RestrictServerConfigChanges)))
                return base.AcceptClientChanges(pendingConfig, whoAmI, ref message);
        }
        message = NetworkText.FromKey("Mods.MovementSpeedLimiter.Authority.HostOnly");
        return false;
    }
}
