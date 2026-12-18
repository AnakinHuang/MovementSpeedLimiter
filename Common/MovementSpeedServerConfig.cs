using System.ComponentModel;
using Newtonsoft.Json;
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
public class MovementSpeedServerConfig : MovementProfileConfig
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
    [DefaultValue(MovementProfileId.Default)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    [BackgroundColor(49, 89, 79, 224)]
    public MovementProfileId EditingProfile { get => Editor; set => Editor = value; }

    [DefaultValue(false)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool SyncGlobalMovement { get => Edited.SyncGlobalMovement; set => Edited.SyncGlobalMovement = value; }

    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.Min, GlobalMovementPolicy.Max)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float GlobalMovementAdjustment { get => Edited.GlobalMovementAdjustment; set => Edited.GlobalMovementAdjustment = value; }

    [DefaultValue(false)]
    [BackgroundColor(49, 89, 79, 224)]
    public bool ScaleGlobalMovement { get => Edited.ScaleGlobalMovement; set => Edited.ScaleGlobalMovement = value; }

    [DefaultValue(100f)]
    [Range(0f, 200f)]
    [Increment(1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float GlobalMovementScale { get => Edited.GlobalMovementScale; set => Edited.GlobalMovementScale = value; }

    [Header("GroundMovement")]
    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.SpeedMin, GlobalMovementPolicy.SpeedMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float SpeedAdjustment { get => Edited.SpeedAdjustment; set => Edited.SpeedAdjustment = value; }

    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.AccelerationMin, GlobalMovementPolicy.AccelerationMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float AccelerationAdjustment { get => Edited.AccelerationAdjustment; set => Edited.AccelerationAdjustment = value; }

    [Header("Jumping")]
    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.JumpHeightMin, GlobalMovementPolicy.JumpHeightMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float JumpHeightAdjustment { get => Edited.JumpHeightAdjustment; set => Edited.JumpHeightAdjustment = value; }

    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.JumpSpeedMin, GlobalMovementPolicy.JumpSpeedMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float JumpSpeedAdjustment { get => Edited.JumpSpeedAdjustment; set => Edited.JumpSpeedAdjustment = value; }

    [Header("Flight")]
    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.FlightHeightMin, GlobalMovementPolicy.FlightHeightMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float FlightHeightAdjustment { get => Edited.FlightHeightAdjustment; set => Edited.FlightHeightAdjustment = value; }

    [DefaultValue(0f)]
    [Range(GlobalMovementPolicy.FlightSpeedMin, GlobalMovementPolicy.FlightSpeedMax)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float FlightSpeedAdjustment { get => Edited.FlightSpeedAdjustment; set => Edited.FlightSpeedAdjustment = value; }

    [Header("ExtraGround")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float RunLimitAdjustment { get => Edited.RunLimitAdjustment; set => Edited.RunLimitAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float SprintAdjustment { get => Edited.SprintAdjustment; set => Edited.SprintAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float BrakingAdjustment { get => Edited.BrakingAdjustment; set => Edited.BrakingAdjustment = value; }

    [Header("Falling")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float GravityAdjustment { get => Edited.GravityAdjustment; set => Edited.GravityAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float FallAdjustment { get => Edited.FallAdjustment; set => Edited.FallAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float SafeFallAdjustment { get => Edited.SafeFallAdjustment; set => Edited.SafeFallAdjustment = value; }

    [Header("WingDetails")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WingHorizontalAdjustment { get => Edited.WingHorizontalAdjustment; set => Edited.WingHorizontalAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WingAccelerationAdjustment { get => Edited.WingAccelerationAdjustment; set => Edited.WingAccelerationAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WingRiseAdjustment { get => Edited.WingRiseAdjustment; set => Edited.WingRiseAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WingLiftAdjustment { get => Edited.WingLiftAdjustment; set => Edited.WingLiftAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float RocketAdjustment { get => Edited.RocketAdjustment; set => Edited.RocketAdjustment = value; }

    [Header("Water")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WaterSpeedAdjustment { get => Edited.WaterSpeedAdjustment; set => Edited.WaterSpeedAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WaterAccelerationAdjustment { get => Edited.WaterAccelerationAdjustment; set => Edited.WaterAccelerationAdjustment = value; }

    [Header("Combat")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float MeleeAdjustment { get => Edited.MeleeAdjustment; set => Edited.MeleeAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float RangedAdjustment { get => Edited.RangedAdjustment; set => Edited.RangedAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float MagicAdjustment { get => Edited.MagicAdjustment; set => Edited.MagicAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float SummonAdjustment { get => Edited.SummonAdjustment; set => Edited.SummonAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WhipAdjustment { get => Edited.WhipAdjustment; set => Edited.WhipAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float ThrowingAdjustment { get => Edited.ThrowingAdjustment; set => Edited.ThrowingAdjustment = value; }

    [Header("Building")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float MiningAdjustment { get => Edited.MiningAdjustment; set => Edited.MiningAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float TileAdjustment { get => Edited.TileAdjustment; set => Edited.TileAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float WallAdjustment { get => Edited.WallAdjustment; set => Edited.WallAdjustment = value; }

    [Header("Hooks")]
    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float PullAdjustment { get => Edited.PullAdjustment; set => Edited.PullAdjustment = value; }

    [DefaultValue(0f)]
    [Range(-2f, 2f)]
    [Increment(0.1f)]
    [CustomModConfigItem(typeof(MovementSpeedAdjustmentElement))]
    [BackgroundColor(49, 89, 79, 224)]
    [SliderColor(110, 215, 180)]
    public float RetreatAdjustment { get => Edited.RetreatAdjustment; set => Edited.RetreatAdjustment = value; }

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
