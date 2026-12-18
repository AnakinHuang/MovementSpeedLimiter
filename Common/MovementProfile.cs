using System.ComponentModel;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Terraria.ModLoader.Config;

namespace MovementSpeedLimiter.Common;

public enum MovementProfileId
{
    Default,
    Profile2,
    Profile3,
    Profile4,
    Profile5
}

// Value storage keeps native pending clones independent. The editor is a view,
// never the choice used by the player's movement hooks.
public abstract class MovementProfileConfig : ModConfig
{
    private MovementProfile primary = new();
    [JsonProperty("Profile2", DefaultValueHandling = DefaultValueHandling.Include)] private MovementProfile second = new();
    [JsonProperty("Profile3", DefaultValueHandling = DefaultValueHandling.Include)] private MovementProfile third = new();
    [JsonProperty("Profile4", DefaultValueHandling = DefaultValueHandling.Include)] private MovementProfile fourth = new();
    [JsonProperty("Profile5", DefaultValueHandling = DefaultValueHandling.Include)] private MovementProfile fifth = new();
    private MovementProfileId editor;
    private bool readingOrWriting;
    private bool pending;

    public override ModConfig Clone()
    {
        var copy = (MovementProfileConfig)base.Clone();
        copy.pending = true;
        return copy;
    }

    protected MovementProfileId Editor
    {
        get => editor;
        set => editor = value is >= MovementProfileId.Default and <= MovementProfileId.Profile5
            ? value : MovementProfileId.Default;
    }

    // Keep the original public names and ordering in both tML and Live Mod Config.
    // On disk the v4 flat fields always describe Default, even when editing another tab.
    internal ref MovementProfile Edited => ref Resolve(readingOrWriting ? MovementProfileId.Default : editor);

    internal ref MovementProfile Resolve(MovementProfileId id)
    {
        switch (id)
        {
            case MovementProfileId.Profile2: return ref second;
            case MovementProfileId.Profile3: return ref third;
            case MovementProfileId.Profile4: return ref fourth;
            case MovementProfileId.Profile5: return ref fifth;
            default: return ref primary;
        }
    }

    [OnSerializing]
    private void BeginWrite(StreamingContext _) => readingOrWriting = true;

    [OnSerialized]
    private void EndWrite(StreamingContext _) => readingOrWriting = false;

    [OnDeserializing]
    private void BeginRead(StreamingContext context)
    {
        readingOrWriting = true;
        // LMC creates defaults by populating {} on a clone. Keep its editor
        // pointing at the visible preset, or Reset would overwrite Default.
        // Full saves include the editor even at zero. A legacy file loaded
        // over an active config, however, should always open on Default.
        if (!pending) editor = MovementProfileId.Default;
        primary = second = third = fourth = fifth = new MovementProfile();
        primary.BeginPopulate(context);
    }

    [OnDeserialized]
    private void EndRead(StreamingContext context)
    {
        primary.EndPopulate(context);
        readingOrWriting = false;
    }
}

internal struct MovementProfile
{
    public MovementProfile() { }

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

    public float GlobalMovementAdjustment
    {
        get => globalMovementAdjustment;
        set
        {
            globalMovementAdjustment = MovementAdjustments.Normalize(value, GlobalMovementPolicy.Min, GlobalMovementPolicy.Max);
            if (!populating && syncGlobalMovement) SynchronizeMovement();
        }
    }

    public bool ScaleGlobalMovement { get; set; }

    [DefaultValue(100f)]
    public float GlobalMovementScale
    {
        get => globalMovementScale;
        set => globalMovementScale = GlobalMovementPolicy.NormalizeScale(value);
    }

    public float SpeedAdjustment { get => speedAdjustment; set => SetBase(ref speedAdjustment, value, GlobalMovementPolicy.SpeedMin, GlobalMovementPolicy.SpeedMax); }

    public float AccelerationAdjustment { get => accelerationAdjustment; set => SetBase(ref accelerationAdjustment, value, GlobalMovementPolicy.AccelerationMin, GlobalMovementPolicy.AccelerationMax); }

    public float JumpHeightAdjustment { get => jumpHeightAdjustment; set => SetBase(ref jumpHeightAdjustment, value, GlobalMovementPolicy.JumpHeightMin, GlobalMovementPolicy.JumpHeightMax); }

    public float JumpSpeedAdjustment { get => jumpSpeedAdjustment; set => SetBase(ref jumpSpeedAdjustment, value, GlobalMovementPolicy.JumpSpeedMin, GlobalMovementPolicy.JumpSpeedMax); }

    public float FlightHeightAdjustment { get => flightHeightAdjustment; set => SetBase(ref flightHeightAdjustment, value, GlobalMovementPolicy.FlightHeightMin, GlobalMovementPolicy.FlightHeightMax); }

    public float FlightSpeedAdjustment { get => flightSpeedAdjustment; set => SetBase(ref flightSpeedAdjustment, value, GlobalMovementPolicy.FlightSpeedMin, GlobalMovementPolicy.FlightSpeedMax); }

    internal ActionAdjustments Actions;

    public float RunLimitAdjustment { get => Actions.RunLimit; set => Actions.RunLimit = ActionAdjustments.Normalize(value); }

    public float SprintAdjustment { get => Actions.Sprint; set => Actions.Sprint = ActionAdjustments.Normalize(value); }

    public float BrakingAdjustment { get => Actions.Braking; set => Actions.Braking = ActionAdjustments.Normalize(value); }

    public float GravityAdjustment { get => Actions.Gravity; set => Actions.Gravity = ActionAdjustments.Normalize(value); }

    public float FallAdjustment { get => Actions.Fall; set => Actions.Fall = ActionAdjustments.Normalize(value); }

    public float SafeFallAdjustment { get => Actions.SafeFall; set => Actions.SafeFall = ActionAdjustments.Normalize(value); }

    public float WingHorizontalAdjustment { get => Actions.WingHorizontal; set => Actions.WingHorizontal = ActionAdjustments.Normalize(value); }

    public float WingAccelerationAdjustment { get => Actions.WingAcceleration; set => Actions.WingAcceleration = ActionAdjustments.Normalize(value); }

    public float WingRiseAdjustment { get => Actions.WingRise; set => Actions.WingRise = ActionAdjustments.Normalize(value); }

    public float WingLiftAdjustment { get => Actions.WingLift; set => Actions.WingLift = ActionAdjustments.Normalize(value); }

    public float RocketAdjustment { get => Actions.Rocket; set => Actions.Rocket = ActionAdjustments.Normalize(value); }

    public float WaterSpeedAdjustment { get => Actions.WaterSpeed; set => Actions.WaterSpeed = ActionAdjustments.Normalize(value); }

    public float WaterAccelerationAdjustment { get => Actions.WaterAcceleration; set => Actions.WaterAcceleration = ActionAdjustments.Normalize(value); }

    public float MeleeAdjustment { get => Actions.Melee; set => Actions.Melee = ActionAdjustments.Normalize(value); }

    public float RangedAdjustment { get => Actions.Ranged; set => Actions.Ranged = ActionAdjustments.Normalize(value); }

    public float MagicAdjustment { get => Actions.Magic; set => Actions.Magic = ActionAdjustments.Normalize(value); }

    public float SummonAdjustment { get => Actions.Summon; set => Actions.Summon = ActionAdjustments.Normalize(value); }

    public float WhipAdjustment { get => Actions.Whip; set => Actions.Whip = ActionAdjustments.Normalize(value); }

    public float ThrowingAdjustment { get => Actions.Throwing; set => Actions.Throwing = ActionAdjustments.Normalize(value); }

    public float MiningAdjustment { get => Actions.Mining; set => Actions.Mining = ActionAdjustments.Normalize(value); }

    public float TileAdjustment { get => Actions.Tile; set => Actions.Tile = ActionAdjustments.Normalize(value); }

    public float WallAdjustment { get => Actions.Wall; set => Actions.Wall = ActionAdjustments.Normalize(value); }

    public float PullAdjustment { get => Actions.Pull; set => Actions.Pull = ActionAdjustments.Normalize(value); }

    public float RetreatAdjustment { get => Actions.Retreat; set => Actions.Retreat = ActionAdjustments.Normalize(value); }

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
    internal void BeginPopulate(StreamingContext _) => populating = true;

    [OnDeserialized]
    internal void EndPopulate(StreamingContext _)
    {
        populating = false;
        if (syncGlobalMovement) SynchronizeMovement();
    }

    internal float EffectiveAdjustment(float value, float min, float max) =>
        GlobalMovementPolicy.Scale(value, ScaleGlobalMovement, globalMovementScale, min, max);
}
