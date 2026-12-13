using AnakinsQoL.Internal;
using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using MovementSpeedLimiter.Players;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common.Diagnostics;

// One local-player sample per completed update. No UI, allocation or network traffic
// in the numeric sampling path. Shared jump fields are observed inside their hook.
internal sealed class MovementDiagnostics : ModSystem
{
    private struct Snapshot
    {
        internal bool Valid, JumpValid, HorizontalValid, VerticalValid;
        internal MovementSpeedControlMode Mode;
        internal MovementAdjustments Adjustments;
        internal bool SyncGlobalMovement, ScaleGlobalMovement;
        internal float GlobalMovementAdjustment, GlobalMovementScale;
        internal float Speed, MaxRun, AccRun, Acceleration, Slowdown;
        internal float JumpBase, JumpBoost, Gravity, GravityDirection, MaxFall;
        internal int ExtraFall, JumpHeight, JumpRemaining, WingMax, Rocket, RocketMax;
        internal float WingTime, WingSpeed, WingAcceleration;
        internal float AscentFalling, AscentRising, MaxCanAscend, MaxAscent, ConstantAscend;
        internal Vector2 Velocity;
        internal bool Mounted, Wet, Grappling, GrapplingValid, Wings;
    }

    private static Snapshot building, latest, lastLogged;
    private static bool sampling, pendingPrint, debugWasEnabled, logged;
    private static ulong lastLog, lastPrint;
    private static bool printed;
    private static string[][] cachedRows;
    private static ulong rowTick, sampleTick;
    private static string rowCulture;
    private static bool cachedPlayerSampleFresh;

    internal static bool IsLocal(Player player) =>
        !Main.dedServ && Main.netMode != NetmodeID.Server && !Main.gameMenu &&
        player != null && player.whoAmI == Main.myPlayer && player.active;

    internal static bool TryLocalPlayer(out Player player)
    {
        player = null;
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Main.gameMenu ||
            Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers)
            return false;
        player = Main.LocalPlayer;
        return IsLocal(player) && !player.dead;
    }

    internal static void Begin()
    {
        building = default;
        sampling = true;
    }

    internal static void CaptureJump(int height, float speed)
    {
        if (!sampling)
            return;
        building.JumpValid = true;
        building.JumpHeight = height;
        building.JumpBase = speed;
    }

    internal static void CaptureHorizontalWing(float speed, float acceleration)
    {
        if (!sampling)
            return;
        building.HorizontalValid = true;
        building.WingSpeed = speed;
        building.WingAcceleration = acceleration;
    }

    internal static void CaptureVerticalWing(float falling, float rising, float canAscend, float maxAscent, float constant)
    {
        if (!sampling)
            return;
        building.VerticalValid = true;
        building.AscentFalling = falling;
        building.AscentRising = rising;
        building.MaxCanAscend = canAscend;
        building.MaxAscent = maxAscent;
        building.ConstantAscend = constant;
    }

    // Vanilla clears grapCount near the end of Player.Update. Observe it before
    // horizontal movement instead of reporting the reset value.
    internal static void CaptureGrappling(bool grappling)
    {
        if (!sampling)
            return;
        building.GrapplingValid = true;
        building.Grappling = grappling;
    }

    internal static void Complete(Player p)
    {
        sampling = false;
        if (!IsLocal(p) || p.dead)
        {
            latest = default;
            cachedRows = null;
            PlayerStatistics.Invalidate();
            if (pendingPrint)
                Chat(L("Unavailable"));
            pendingPrint = false;
            return;
        }

        building.Valid = true;
        building.Mode = ModContent.GetInstance<MovementSpeedServerConfig>().ControlMode == MovementSpeedControlMode.Local
            ? MovementSpeedControlMode.Local : MovementSpeedControlMode.Server;
        if (building.Mode == MovementSpeedControlMode.Local)
        {
            var config = ModContent.GetInstance<MovementSpeedClientConfig>();
            building.SyncGlobalMovement = config.SyncGlobalMovement;
            building.ScaleGlobalMovement = config.ScaleGlobalMovement;
            building.GlobalMovementAdjustment = config.GlobalMovementAdjustment;
            building.GlobalMovementScale = config.GlobalMovementScale;
        }
        else
        {
            var config = ModContent.GetInstance<MovementSpeedServerConfig>();
            building.SyncGlobalMovement = config.SyncGlobalMovement;
            building.ScaleGlobalMovement = config.ScaleGlobalMovement;
            building.GlobalMovementAdjustment = config.GlobalMovementAdjustment;
            building.GlobalMovementScale = config.GlobalMovementScale;
        }
        building.Adjustments = p.GetModPlayer<MovementSpeedPlayer>().GetAdjustments();
        building.Speed = p.moveSpeed;
        building.MaxRun = p.maxRunSpeed;
        building.AccRun = p.accRunSpeed;
        building.Acceleration = p.runAcceleration;
        building.Slowdown = p.runSlowdown;
        building.JumpBoost = p.jumpSpeedBoost;
        building.JumpRemaining = p.jump;
        building.ExtraFall = p.extraFall;
        building.Gravity = p.gravity;
        building.GravityDirection = p.gravDir;
        building.MaxFall = p.maxFallSpeed;
        building.WingTime = p.wingTime;
        building.WingMax = p.wingTimeMax;
        building.Rocket = p.rocketTime;
        building.RocketMax = p.rocketTimeMax;
        building.Velocity = p.velocity;
        building.Mounted = p.mount.Active;
        building.Wet = p.wet;
        building.Wings = p.wingsLogic > 0;
        latest = building;
        sampleTick = Main.GameUpdateCount;
        if (PlayerStatistics.Observe(p, sampleTick, pendingPrint))
            cachedRows = null;

        UpdateDebug();
        if (pendingPrint)
        {
            pendingPrint = false;
            Print();
        }
    }

    internal static void CancelSample()
    {
        if (sampling)
        {
            latest = default;
            cachedRows = null;
            PlayerStatistics.Invalidate();
        }
        sampling = false;
    }

    internal static string L(string key) =>
        Language.GetTextValue("Mods.MovementSpeedLimiter.Statistics." + key);

    // Collection chat convention: the mod identifier occupies its own first line.
    private static void Chat(string message, bool header = true)
    {
        var accent = new Color(110, 215, 180);
        if (header)
            Main.NewText("[MSL]", accent);

        Main.NewText(message, accent);
    }

    private static string Number(float value, string format = "0.###") =>
        float.IsFinite(value) ? (Math.Abs(value) >= 1e9f
            ? MovementStatisticsPolicy.FiniteText(value, format.StartsWith("+", StringComparison.Ordinal))
            : value.ToString(format, CultureInfo.InvariantCulture)) : L("Unavailable");

    private static string YesNo(bool value) => L(value ? "Yes" : "No");
    private static string Mode(MovementSpeedControlMode value) =>
        L(value == MovementSpeedControlMode.Local ? "Local" : "Server");

    private static void UpdateDebug()
    {
        bool enabled = ModContent.GetInstance<MovementSpeedClientConfig>().DebugMode;
        if (!enabled)
        {
            if (debugWasEnabled)
            {
                MovementSpeedLimiterMod.Instance?.Logger.Info("[MSL][DEBUG] state=disabled");
            }
            debugWasEnabled = logged = false;
            return;
        }

        if (!debugWasEnabled)
        {
            MovementSpeedLimiterMod.Instance?.Logger.Info("[MSL][DEBUG] state=enabled");
            debugWasEnabled = true;
        }

        ulong now = Main.GameUpdateCount;
        if (logged && (now - lastLog < 30 ||
            (latest.Mode == lastLogged.Mode && latest.Adjustments.SameAs(lastLogged.Adjustments) &&
             latest.SyncGlobalMovement == lastLogged.SyncGlobalMovement &&
             latest.ScaleGlobalMovement == lastLogged.ScaleGlobalMovement &&
             latest.GlobalMovementAdjustment == lastLogged.GlobalMovementAdjustment &&
             latest.GlobalMovementScale == lastLogged.GlobalMovementScale)))
            return;

        lastLog = now;
        lastLogged = latest;
        logged = true;
        var a = latest.Adjustments;
        MovementSpeedLimiterMod.Instance?.Logger.Info(FormattableString.Invariant(
            $"[MSL][DEBUG] event=adjustments mode={latest.Mode} syncGlobal={latest.SyncGlobalMovement} globalAdjustment={latest.GlobalMovementAdjustment} scaleGlobal={latest.ScaleGlobalMovement} globalScale={latest.GlobalMovementScale} speed={a.Speed} acceleration={a.Acceleration} jumpHeight={a.JumpHeight} jumpSpeed={a.JumpSpeed} flightHeight={a.FlightHeight} flightSpeed={a.FlightSpeed}"));

    }

    internal static void RequestPrint()
    {
        ulong now = Main.GameUpdateCount;
        if (printed && now - lastPrint < 30)
            return;
        printed = true;
        lastPrint = now;
        pendingPrint = true;
    }

    private static void Print()
    {
        cachedRows = BuildRows();
        rowTick = Main.GameUpdateCount;
        rowCulture = Language.ActiveCulture.Name;
        cachedPlayerSampleFresh = PlayerStatistics.HasFresh(rowTick);
        string[][] rows = cachedRows;
        string title = L("Title");
        Chat(title);
        string group = null;
        var text = new System.Text.StringBuilder("[MSL]\n").Append(title);
        foreach (string[] row in rows)
        {
            if (group != row[1])
            {
                group = row[1];
                Chat(group, header: false);
                text.Append('\n').Append(group);
            }
            string line = row[2] + ": " + row[3];
            Main.NewText(row[2] + ": [c/" + StatisticsRows.Hex(row, "FFFFFF") + ":" + row[3] + "]", Color.White);
            text.Append('\n').Append(line);
        }
        MovementSpeedLimiterMod.Instance?.Logger.Info("[MSL][STATISTICS] schema=IV-B-v1 mvid=" +
            typeof(MovementDiagnostics).Module.ModuleVersionId + " rows=" + rows.Length + "\n" + text);
    }

    // Public Mod.Call returns fresh row arrays so an external consumer cannot
    // mutate the cached UI data. Formatting is throttled, not game simulation.
    internal static string[][] GetRows(bool legacyUnavailable = true) => StatisticsRows.V1(Rows(legacyUnavailable));

    internal static string[][] GetRowsV2(bool legacyUnavailable = false) => StatisticsRows.Copy(Rows(legacyUnavailable));

    private static string[][] Rows(bool legacyUnavailable)
    {
        ulong now = Main.GameUpdateCount;
        if (!TryLocalPlayer(out _) || !MovementStatisticsPolicy.Recent(latest.Valid, sampleTick, now))
            return legacyUnavailable
                ? new[] { StatisticsRows.Row("status", L("State"), L("Status"), L("Unavailable"), "", StatisticsValueState.Unavailable) }
                : Array.Empty<string[]>();
        PlayerStatistics.Request(now);
        string culture = Language.ActiveCulture.Name;
        bool playerSampleFresh = PlayerStatistics.HasFresh(now);
        if (MovementStatisticsPolicy.NeedsRowsRefresh(cachedRows != null, rowTick, now,
            rowCulture == culture, cachedPlayerSampleFresh, playerSampleFresh))
        {
            cachedRows = BuildRows();
            rowTick = now;
            rowCulture = culture;
            cachedPlayerSampleFresh = playerSampleFresh;
        }
        return cachedRows;
    }

    // Native hover is a compact view of the same movement sample; it does
    // not request the expanded catalog or allocate public row arrays.
    internal static string StatusSummary()
    {
        if (!TryLocalPlayer(out _) ||
            !MovementStatisticsPolicy.Recent(latest.Valid, sampleTick, Main.GameUpdateCount))
            return L("Unavailable");
        var s = latest;
        string Line(string key, string value) => "[c/E3C989:" + L(key) + ":] [c/6ED7B4:" + value + "]";
        return Line("Mode", Mode(s.Mode)) + "\n" +
            Line("MoveSpeed", Number(s.Speed * 100f, "0.0") + "%") + "\n" +
            Line("MaxRun", Number(s.MaxRun) + " px/t") + "\n" +
            Line("RunAcceleration", Number(s.Acceleration)) + "\n" +
            Line("JumpBoost", Number(s.JumpBoost) + " px/t") + "\n" +
            Line("WingTime", Number(s.WingTime) + " / " + Number(s.WingMax) + " t");
    }

    private static string[][] BuildRows()
    {
        var s = latest;
        var rows = new List<string[]>(81);
        void Add(string group, string key, string value, string tip = "", StatisticsValueState state = StatisticsValueState.Normal) =>
            rows.Add(StatisticsRows.Row(group + "." + key, L(group), L(key), value, tip.Length == 0 ? "" : L(tip), state));
        string F(float v) => Number(v);
        string Speed(float v) => F(v) + " px/t";
        string Tick(float v) => F(v) + " t";
        string Observed(bool valid, float v, string unit = "") =>
            valid && float.IsFinite(v) ? F(v) + unit : L("Unavailable");
        string Adjustment(float v, bool additive = false, bool wing = false) =>
            Number(v, "+0.0;-0.0;0.0") + (additive ? "" : " (×" + F(wing ? MovementAdjustments.WingFactor(v) : MovementAdjustments.Factor(v)) + ")");

        Add("State", "Mode", Mode(s.Mode));
        Add("State", "Mounted", YesNo(s.Mounted));
        Add("State", "Wet", YesNo(s.Wet));
        Add("State", "Grappling", s.GrapplingValid ? YesNo(s.Grappling) : L("Unavailable"), state: StatisticsRows.Available(s.GrapplingValid));
        Add("State", "Wings", YesNo(s.Wings));
        Add("Motion", "VelocityX", Speed(s.Velocity.X), state: StatisticsRows.Available(float.IsFinite(s.Velocity.X)));
        Add("Motion", "VelocityY", Speed(s.Velocity.Y), state: StatisticsRows.Available(float.IsFinite(s.Velocity.Y)));
        Add("Motion", "VelocityTotal", Speed(s.Velocity.Length()), state: StatisticsRows.Available(float.IsFinite(s.Velocity.Length())));
        Add("Ground", "MoveSpeed", Number(s.Speed * 100f, "0.0") + "%", state: StatisticsRows.Available(float.IsFinite(s.Speed * 100f)));
        Add("Ground", "MaxRun", Speed(s.MaxRun), state: StatisticsRows.Available(float.IsFinite(s.MaxRun)));
        Add("Ground", "AccRun", Speed(s.AccRun), state: StatisticsRows.Available(float.IsFinite(s.AccRun)));
        Add("Ground", "RunAcceleration", F(s.Acceleration), state: StatisticsRows.Available(float.IsFinite(s.Acceleration)));
        Add("Ground", "RunSlowdown", F(s.Slowdown), state: StatisticsRows.Available(float.IsFinite(s.Slowdown)));
        Add("Jumping", "JumpHeight", Observed(s.JumpValid, s.JumpHeight, " t"), "JumpTip", StatisticsRows.Available(s.JumpValid && float.IsFinite(s.JumpHeight)));
        Add("Jumping", "JumpBase", Observed(s.JumpValid, s.JumpBase, " px/t"), "JumpTip", StatisticsRows.Available(s.JumpValid && float.IsFinite(s.JumpBase)));
        Add("Jumping", "JumpBoost", Speed(s.JumpBoost), state: StatisticsRows.Available(float.IsFinite(s.JumpBoost)));
        Add("Jumping", "JumpRemaining", Tick(s.JumpRemaining), state: StatisticsRows.Available(float.IsFinite(s.JumpRemaining)));
        Add("Jumping", "Gravity", F(s.Gravity), state: StatisticsRows.Available(float.IsFinite(s.Gravity)));
        Add("Jumping", "GravityDirection", F(s.GravityDirection), state: StatisticsRows.Available(float.IsFinite(s.GravityDirection)));
        Add("Jumping", "MaxFall", Speed(s.MaxFall), state: StatisticsRows.Available(float.IsFinite(s.MaxFall)));
        Add("Flight", "WingTime", F(s.WingTime) + " / " + F(s.WingMax) + " t", state: StatisticsRows.Available(float.IsFinite(s.WingTime) && float.IsFinite(s.WingMax)));
        Add("Flight", "RocketTime", F(s.Rocket) + " / " + F(s.RocketMax) + " t", state: StatisticsRows.Available(float.IsFinite(s.Rocket) && float.IsFinite(s.RocketMax)));
        Add("Flight", "WingSpeed", Observed(s.HorizontalValid, s.WingSpeed, " px/t"), "WingTip", StatisticsRows.Available(s.HorizontalValid && float.IsFinite(s.WingSpeed)));
        Add("Flight", "WingAcceleration", Observed(s.HorizontalValid, s.WingAcceleration), "WingTip", StatisticsRows.Available(s.HorizontalValid && float.IsFinite(s.WingAcceleration)));
        Add("Flight", "AscentFalling", Observed(s.VerticalValid, s.AscentFalling), "WingTip", StatisticsRows.Available(s.VerticalValid && float.IsFinite(s.AscentFalling)));
        Add("Flight", "AscentRising", Observed(s.VerticalValid, s.AscentRising), "WingTip", StatisticsRows.Available(s.VerticalValid && float.IsFinite(s.AscentRising)));
        Add("Flight", "MaxCanAscend", Observed(s.VerticalValid, s.MaxCanAscend), "WingTip", StatisticsRows.Available(s.VerticalValid && float.IsFinite(s.MaxCanAscend)));
        Add("Flight", "MaxAscent", Observed(s.VerticalValid, s.MaxAscent), "WingTip", StatisticsRows.Available(s.VerticalValid && float.IsFinite(s.MaxAscent)));
        Add("Flight", "ConstantAscend", Observed(s.VerticalValid, s.ConstantAscend), "WingTip", StatisticsRows.Available(s.VerticalValid && float.IsFinite(s.ConstantAscend)));
        Add("Adjustments", "SpeedAdjustment", Adjustment(s.Adjustments.Speed, true));
        Add("Adjustments", "AccelerationAdjustment", Adjustment(s.Adjustments.Acceleration));
        Add("Adjustments", "JumpHeightAdjustment", Adjustment(s.Adjustments.JumpHeight));
        Add("Adjustments", "JumpSpeedAdjustment", Adjustment(s.Adjustments.JumpSpeed));
        Add("Adjustments", "FlightHeightAdjustment", Adjustment(s.Adjustments.FlightHeight, wing: true));
        Add("Adjustments", "FlightSpeedAdjustment", Adjustment(s.Adjustments.FlightSpeed));
        PlayerStatistics.AppendRows(Add, Main.GameUpdateCount);
        // Append without moving the accepted 72 V1 rows.
        Add("Mode", "SyncGlobalMovement", YesNo(s.SyncGlobalMovement));
        Add("Mode", "GlobalMovementAdjustment", Number(s.GlobalMovementAdjustment, "0.0"), state: StatisticsRows.Available(float.IsFinite(s.GlobalMovementAdjustment)));
        Add("Mode", "ScaleGlobalMovement", YesNo(s.ScaleGlobalMovement));
        Add("Mode", "GlobalMovementScale", Number(s.GlobalMovementScale, "0") + "%");
        PlayerStatistics.AppendSpeedRows(Add, Main.GameUpdateCount);
        Add("Jumping", "ExtraFall", F(s.ExtraFall));
        Add("Adjustments", "HookPull", Adjustment(s.Adjustments.Actions.Pull));
        Add("Adjustments", "HookReturn", Adjustment(s.Adjustments.Actions.Retreat));
        return rows.ToArray();
    }

    private static void Reset()
    {
        building = latest = lastLogged = default;
        sampling = pendingPrint = debugWasEnabled = logged = printed = false;
        cachedRows = null;
        rowTick = sampleTick = lastLog = lastPrint = 0;
        rowCulture = null;
        cachedPlayerSampleFresh = false;
        PlayerStatistics.Reset();
        MovementSpeedLimiterMod.ResetLocalSync();
    }

    public override void OnWorldLoad() => Reset();
    public override void OnWorldUnload() => Reset();
    public override void Unload() => Reset();
}
