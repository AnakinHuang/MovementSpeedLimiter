using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using MovementSpeedLimiter.Players;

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
        internal float Speed, MaxRun, AccRun, Acceleration, Slowdown;
        internal float JumpBase, JumpBoost, Gravity, GravityDirection, MaxFall;
        internal int JumpHeight, JumpRemaining, WingMax, Rocket, RocketMax;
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
    private static ulong rowTick;

    internal static bool IsLocal(Player player) =>
        !Main.dedServ && Main.netMode != NetmodeID.Server && !Main.gameMenu &&
        player.whoAmI == Main.myPlayer && player.active;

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
            if (pendingPrint)
                Chat(L("Unavailable"));
            pendingPrint = false;
            return;
        }

        building.Valid = true;
        building.Mode = ModContent.GetInstance<MovementSpeedServerConfig>().ControlMode == MovementSpeedControlMode.Local
            ? MovementSpeedControlMode.Local : MovementSpeedControlMode.Server;
        building.Adjustments = p.GetModPlayer<MovementSpeedPlayer>().GetAdjustments();
        building.Speed = p.moveSpeed;
        building.MaxRun = p.maxRunSpeed;
        building.AccRun = p.accRunSpeed;
        building.Acceleration = p.runAcceleration;
        building.Slowdown = p.runSlowdown;
        building.JumpBoost = p.jumpSpeedBoost;
        building.JumpRemaining = p.jump;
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
        float.IsFinite(value) ? value.ToString(format, CultureInfo.InvariantCulture) : L("Unavailable");

    private static string YesNo(bool value) => L(value ? "Yes" : "No");
    private static string Mode(MovementSpeedControlMode value) =>
        L(value == MovementSpeedControlMode.Local ? "Local" : "Server");

    private static void UpdateDebug()
    {
        bool enabled = ModContent.GetInstance<MovementSpeedClientConfig>().DebugMode;
        if (!enabled)
        {
            if (debugWasEnabled)
                Chat(L("DebugDisabled"));
            debugWasEnabled = logged = false;
            return;
        }

        bool justEnabled = !debugWasEnabled;
        if (justEnabled)
        {
            Chat(L("DebugEnabled"));
            debugWasEnabled = true;
        }

        ulong now = Main.GameUpdateCount;
        if (logged && (now - lastLog < 30 ||
            (latest.Mode == lastLogged.Mode && latest.Adjustments.SameAs(lastLogged.Adjustments))))
            return;

        lastLog = now;
        lastLogged = latest;
        logged = true;
        var a = latest.Adjustments;
        Chat(L("Mode") + ": " + Mode(latest.Mode), header: !justEnabled);
        Chat(L("SpeedAdjustment") + ": " + Number(a.Speed) + " | " +
            L("AccelerationAdjustment") + ": " + Number(a.Acceleration) + " | " +
            L("JumpHeightAdjustment") + ": " + Number(a.JumpHeight), header: false);
        Chat(L("JumpSpeedAdjustment") + ": " + Number(a.JumpSpeed) + " | " +
            L("FlightHeightAdjustment") + ": " + Number(a.FlightHeight) + " | " +
            L("FlightSpeedAdjustment") + ": " + Number(a.FlightSpeed), header: false);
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
        Chat(L("Title"));
        string group = null;
        var line = new System.Text.StringBuilder();
        foreach (string[] row in BuildRows())
        {
            if (group != row[1] || line.Length > 120)
            {
                if (line.Length > 0)
                    Chat(line.ToString(), header: false);
                line.Clear();
                group = row[1];
                line.Append(group).Append(": ");
            }
            else
                line.Append(" | ");
            line.Append(row[2]).Append(' ').Append(row[3]);
        }
        if (line.Length > 0)
            Chat(line.ToString(), header: false);
    }

    // Public Mod.Call returns fresh row arrays so an external consumer cannot
    // mutate the cached UI data. Formatting is throttled, not game simulation.
    internal static string[][] GetRows()
    {
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Main.gameMenu || !latest.Valid)
            return new[] { new[] { "status", L("State"), L("Status"), L("Unavailable"), "" } };
        ulong now = Main.GameUpdateCount;
        if (cachedRows == null || now - rowTick >= 6)
        {
            cachedRows = BuildRows();
            rowTick = now;
        }
        var copy = new string[cachedRows.Length][];
        for (int i = 0; i < copy.Length; i++)
            copy[i] = (string[])cachedRows[i].Clone();
        return copy;
    }

    private static string[][] BuildRows()
    {
        var s = latest;
        var rows = new List<string[]>();
        void Add(string group, string key, string value, string tip = "") =>
            rows.Add(new[] { group + "." + key, L(group), L(key), value, tip.Length == 0 ? "" : L(tip) });
        string F(float v) => Number(v);
        string Speed(float v) => F(v) + " px/t";
        string Tick(float v) => F(v) + " t";
        string Observed(bool valid, float v, string unit = "") =>
            valid && float.IsFinite(v) ? F(v) + unit : L("Unavailable");
        string Adjustment(float v, bool additive = false) =>
            Number(v, "+0.0;-0.0;0.0") + (additive ? "" : " (×" + F(MovementAdjustments.Factor(v)) + ")");

        Add("State", "Mode", Mode(s.Mode));
        Add("State", "Mounted", YesNo(s.Mounted));
        Add("State", "Wet", YesNo(s.Wet));
        Add("State", "Grappling", s.GrapplingValid ? YesNo(s.Grappling) : L("Unavailable"));
        Add("State", "Wings", YesNo(s.Wings));
        Add("Motion", "VelocityX", Speed(s.Velocity.X));
        Add("Motion", "VelocityY", Speed(s.Velocity.Y));
        Add("Motion", "VelocityTotal", Speed(s.Velocity.Length()));
        Add("Ground", "MoveSpeed", Number(s.Speed * 100f, "0.0") + "%");
        Add("Ground", "MaxRun", Speed(s.MaxRun));
        Add("Ground", "AccRun", Speed(s.AccRun));
        Add("Ground", "RunAcceleration", F(s.Acceleration));
        Add("Ground", "RunSlowdown", F(s.Slowdown));
        Add("Jumping", "JumpHeight", Observed(s.JumpValid, s.JumpHeight, " t"), "JumpTip");
        Add("Jumping", "JumpBase", Observed(s.JumpValid, s.JumpBase, " px/t"), "JumpTip");
        Add("Jumping", "JumpBoost", Speed(s.JumpBoost));
        Add("Jumping", "JumpRemaining", Tick(s.JumpRemaining));
        Add("Jumping", "Gravity", F(s.Gravity));
        Add("Jumping", "GravityDirection", F(s.GravityDirection));
        Add("Jumping", "MaxFall", Speed(s.MaxFall));
        Add("Flight", "WingTime", F(s.WingTime) + " / " + F(s.WingMax) + " t");
        Add("Flight", "RocketTime", F(s.Rocket) + " / " + F(s.RocketMax) + " t");
        Add("Flight", "WingSpeed", Observed(s.HorizontalValid, s.WingSpeed, " px/t"), "WingTip");
        Add("Flight", "WingAcceleration", Observed(s.HorizontalValid, s.WingAcceleration), "WingTip");
        Add("Flight", "AscentFalling", Observed(s.VerticalValid, s.AscentFalling), "WingTip");
        Add("Flight", "AscentRising", Observed(s.VerticalValid, s.AscentRising), "WingTip");
        Add("Flight", "MaxCanAscend", Observed(s.VerticalValid, s.MaxCanAscend), "WingTip");
        Add("Flight", "MaxAscent", Observed(s.VerticalValid, s.MaxAscent), "WingTip");
        Add("Flight", "ConstantAscend", Observed(s.VerticalValid, s.ConstantAscend), "WingTip");
        Add("Adjustments", "SpeedAdjustment", Adjustment(s.Adjustments.Speed, true));
        Add("Adjustments", "AccelerationAdjustment", Adjustment(s.Adjustments.Acceleration));
        Add("Adjustments", "JumpHeightAdjustment", Adjustment(s.Adjustments.JumpHeight));
        Add("Adjustments", "JumpSpeedAdjustment", Adjustment(s.Adjustments.JumpSpeed));
        Add("Adjustments", "FlightHeightAdjustment", Adjustment(s.Adjustments.FlightHeight));
        Add("Adjustments", "FlightSpeedAdjustment", Adjustment(s.Adjustments.FlightSpeed));
        return rows.ToArray();
    }

    private static void Reset()
    {
        building = latest = lastLogged = default;
        sampling = pendingPrint = debugWasEnabled = logged = printed = false;
        cachedRows = null;
        rowTick = lastLog = lastPrint = 0;
        MovementSpeedLimiterMod.ResetLocalSync();
    }

    public override void OnWorldLoad() => Reset();
    public override void OnWorldUnload() => Reset();
    public override void Unload() => Reset();
}
