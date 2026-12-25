using System;
using static MovementSpeedLimiter.Common.MovementAdjustments;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common;
using MovementSpeedLimiter.Common.Diagnostics;
using MovementSpeedLimiter.Common.Items;

namespace MovementSpeedLimiter.Players;

public class MovementSpeedPlayer : ModPlayer
{
    private MovementAdjustments localSettings;
    private bool zeroWingTime;
    private float[] sharedRates;
    private bool sharedReady;

    public override void ResetEffects() => sharedReady = false;

    internal float AdjustSharedRate(int index, float total)
    {
        if (!sharedReady || (uint)index >= (uint)sharedRates.Length) return total;
        float adjusted = total + sharedRates[index];
        return adjusted > 0f && float.IsFinite(adjusted) ? adjusted : total;
    }

    internal void SetLocalAdjustments(MovementAdjustments settings) => localSettings = settings;

    internal MovementProfileId ActiveProfile { get; private set; }

    internal void SetRemoteProfile(MovementProfileId id) => ActiveProfile = id;

    public override void Initialize()
    {
        ActiveProfile = MovementProfileId.Default;
        localSettings = default;
        zeroWingTime = false;
        sharedReady = false;
        sharedRates = null;
    }

    public override void PlayerDisconnect() => Initialize();

    public override void OnEnterWorld()
    {
        ActiveProfile = RecyclerSelection.Find(Player).Id;
        MovementSpeedLimiterMod.SendLocalSettings(force: true);
    }

    // Scan once before equipment effects. tML syncs the physical slots to the
    // server. Peers joining later may not have the contents of a player's vault.
    public override void PreUpdate()
    {
        if (Main.netMode == NetmodeID.MultiplayerClient && Player.whoAmI != Main.myPlayer)
            return;
        MovementProfileId next = RecyclerSelection.Find(Player).Id;
        if (next == ActiveProfile) return;
        ActiveProfile = next;
        if (Main.netMode == NetmodeID.Server)
            MovementSpeedLimiterMod.SendProfile(Player.whoAmI, next, -1);
        else if (Main.netMode == NetmodeID.MultiplayerClient)
            MovementSpeedLimiterMod.SendLocalSettings();
    }

    public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
    {
        if (Main.netMode == NetmodeID.Server && toWho != Player.whoAmI)
            MovementSpeedLimiterMod.SendProfile(Player.whoAmI, RecyclerSelection.Find(Player).Id, toWho);
    }

    internal MovementAdjustments GetAdjustments()
    {
        MovementSpeedServerConfig server = ModContent.GetInstance<MovementSpeedServerConfig>();
        if (server.ControlMode != MovementSpeedControlMode.Local)
            return MovementAdjustments.From(server, ActiveProfile);

        if (Main.netMode == NetmodeID.Server)
        {
            // Preserve the v1 host path; remote player settings are received by packet.
            if (Main.myPlayer >= 0 && Main.myPlayer < Main.maxPlayers &&
                Player.whoAmI == Main.myPlayer)
                return MovementAdjustments.From(ModContent.GetInstance<MovementSpeedClientConfig>(), ActiveProfile);
            return localSettings;
        }

        if (Main.netMode == NetmodeID.MultiplayerClient && Player.whoAmI != Main.myPlayer)
            return default;

        return MovementAdjustments.From(ModContent.GetInstance<MovementSpeedClientConfig>(), ActiveProfile);
    }

    public override void PostUpdateEquips()
    {
        // Keep v1 behavior exactly: an additive native movement multiplier offset.
        MovementAdjustments settings = GetAdjustments();
        Player.moveSpeed += settings.Speed;

        // Use the native per-player boost, like jump accessories.
        // Unlike the shared static jumpSpeed, this is visible to meters
        // that report jumpSpeedBoost. Vanilla incorporates it later.
        // Scale the current base plus equipment boost at this stage;
        // subsequent native and mod effects still apply.
        if (settings.JumpSpeed != 0f && !Player.mount.Active)
        {
            float speed = Terraria.Player.jumpSpeed + Player.jumpSpeedBoost;
            if (float.IsFinite(speed) && speed > 0f)
            {
                float delta = speed * (MovementAdjustments.Factor(settings.JumpSpeed) - 1f);
                if (float.IsFinite(delta) && float.IsFinite(Player.jumpSpeedBoost + delta))
                    Player.jumpSpeedBoost += delta;
            }
        }
    }

    public override void PostUpdateMiscEffects()
    {
        var settings = GetAdjustments();
        var a = settings.Actions;
        ApplyAttackSpeeds(a);

        // Terraria has already converted placement speed to time at this hook.
        if (a.Mining != 0) Player.pickSpeed /= Factor(a.Mining);
        if (a.Tile != 0) Player.tileSpeed /= Factor(a.Tile);
        if (a.Wall != 0) Player.wallSpeed /= Factor(a.Wall);

        zeroWingTime = !Player.mount.Active && settings.FlightHeight <= GlobalMovementPolicy.FlightHeightMin;
        if (Player.mount.Active) return;
        if (a.Gravity != 0) Player.gravity *= Factor(a.Gravity);
        if (a.Fall != 0) Player.maxFallSpeed *= Factor(a.Fall);
        if (a.Rocket != 0) JumpAdjustmentSystem.ScaleRocketTime(Player, a.Rocket);

        if (zeroWingTime)
        {
            Player.wingTimeMax = 0;
            Player.wingTime = 0;
        }
        else if (settings.FlightHeight != 0f && Player.wingTimeMax > 0)
        {
            Player.wingTimeMax = WingTicks(Player.wingTimeMax, settings.FlightHeight);
            if (Player.wingTime > Player.wingTimeMax)
                Player.wingTime = Player.wingTimeMax;
        }
    }

    public override void PostUpdate()
    {
        // Vanilla can transfer rocket time into wingTime after WingMovement.
        if (zeroWingTime && !Player.mount.Active)
            Player.wingTime = 0;
    }

    private void ApplyAttackSpeeds(ActionAdjustments a)
    {
        sharedReady = false;
        if (a.Melee == 0 && a.Ranged == 0 && a.Magic == 0 && a.Summon == 0 &&
            a.Whip == 0 && a.Throwing == 0) return;

        var channels = SharedAttackSystem.Channels;
        if (channels.Length > 0)
        {
            if (sharedRates == null || sharedRates.Length != channels.Length)
                sharedRates = new float[channels.Length];
            for (int i = 0; i < channels.Length; i++)
                sharedRates[i] = Player.GetTotalAttackSpeed(channels[i].Class);
        }

        // Keep equipment inheritance. Remove only our own melee/summon deltas
        // from whips before applying the independent whip adjustment.
        float melee = AdjustClass(DamageClass.Melee, a.Melee);
        float summon = AdjustClass(DamageClass.Summon, a.Summon);
        if (melee != 0 || summon != 0)
            Player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) -= melee + summon;
        AdjustClass(DamageClass.SummonMeleeSpeed, a.Whip);
        AdjustClass(DamageClass.Ranged, a.Ranged);
        AdjustClass(DamageClass.Throwing, a.Throwing);
        float magic = AdjustClass(DamageClass.Magic, a.Magic);

        // Two inherited penalties must never make the hybrid rate nonpositive.
        if (magic + summon < 0)
        {
            var hybrid = DamageClass.MagicSummonHybrid;
            float total = Player.GetTotalAttackSpeed(hybrid);
            if (total < 0.1f && float.IsFinite(total))
                Player.GetAttackSpeed(hybrid) += 0.1f - total;
        }

        for (int i = 0; i < channels.Length; i++)
        {
            var channel = channels[i];
            sharedRates[i] = SharedAttackRate.Offset(sharedRates[i], Player.GetTotalAttackSpeed(channel.Class),
                SharedAttackRate.Multiplier(a, channel.Weights));
        }
        sharedReady = channels.Length != 0;
    }

    private float AdjustClass(DamageClass type, float adjustment)
    {
        if (adjustment == 0) return 0;
        float total = Player.GetTotalAttackSpeed(type);
        float delta = total * (Factor(adjustment) - 1f);
        if (total <= 0 || !float.IsFinite(total + delta)) return 0;
        Player.GetAttackSpeed(type) += delta;
        return delta;
    }

    public override void PostUpdateRunSpeeds()
    {
        var settings = GetAdjustments();
        var a = settings.Actions;
        if (!Player.mount.Active)
        {
            if (settings.Acceleration != 0) Player.runAcceleration *= Factor(settings.Acceleration);
            if (a.Braking != 0) Player.runSlowdown *= Factor(a.Braking);
            if (a.RunLimit != 0) Player.maxRunSpeed *= Factor(a.RunLimit);
            if (a.Sprint != 0) Player.accRunSpeed *= Factor(a.Sprint);
            if (Player.wet && !Player.honeyWet && !Player.lavaWet && !Player.shimmerWet)
            {
                float water = Factor(a.WaterSpeed);
                Player.maxRunSpeed *= water;
                Player.accRunSpeed *= water;
                Player.runAcceleration *= Factor(a.WaterAcceleration);
            }
        }
        if (MovementDiagnostics.IsLocal(Player))
            MovementDiagnostics.CaptureGrappling(Player.grapCount > 0);
    }
}
