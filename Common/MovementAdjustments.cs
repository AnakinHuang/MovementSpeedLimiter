using System;
using System.IO;

namespace MovementSpeedLimiter.Common;

// One value snapshot for both config scopes and the wire format.
internal readonly struct MovementAdjustments
{
    internal const int WireSize = 6 * sizeof(float);
    internal readonly float Speed, Acceleration, JumpHeight, JumpSpeed, FlightHeight, FlightSpeed;

    internal MovementAdjustments(float speed, float acceleration, float jumpHeight,
        float jumpSpeed, float flightHeight, float flightSpeed)
    {
        Speed = Normalize(speed, -5f, 10f);
        Acceleration = Normalize(acceleration, -5f, 10f);
        JumpHeight = Normalize(jumpHeight, -5f, 10f);
        JumpSpeed = Normalize(jumpSpeed, -5f, 10f);
        FlightHeight = Normalize(flightHeight, -5f, 10f);
        FlightSpeed = Normalize(flightSpeed, -5f, 10f);
    }

    // The public controls use tenths. Normalize effective values from old JSON,
    // manual edits and network packets the same way without changing field names.
    internal static float Normalize(float value, float min, float max)
    {
        if (!float.IsFinite(value))
            return 0f;

        double clamped = Math.Clamp((double)value, min, max);
        return Math.Clamp((float)(Math.Round(clamped * 10d, MidpointRounding.AwayFromZero) / 10d),
            min, max);
    }

    internal static MovementAdjustments From(MovementSpeedClientConfig c) =>
        new(c.SpeedAdjustment, c.AccelerationAdjustment, c.JumpHeightAdjustment,
            c.JumpSpeedAdjustment, c.FlightHeightAdjustment, c.FlightSpeedAdjustment);

    internal static MovementAdjustments From(MovementSpeedServerConfig c) =>
        new(c.SpeedAdjustment, c.AccelerationAdjustment, c.JumpHeightAdjustment,
            c.JumpSpeedAdjustment, c.FlightHeightAdjustment, c.FlightSpeedAdjustment);

    internal bool SameAs(MovementAdjustments other) =>
        Speed == other.Speed && Acceleration == other.Acceleration &&
        JumpHeight == other.JumpHeight && JumpSpeed == other.JumpSpeed &&
        FlightHeight == other.FlightHeight && FlightSpeed == other.FlightSpeed;

    internal void Write(BinaryWriter writer)
    {
        writer.Write(Speed);
        writer.Write(Acceleration);
        writer.Write(JumpHeight);
        writer.Write(JumpSpeed);
        writer.Write(FlightHeight);
        writer.Write(FlightSpeed);
    }

    internal static bool TryRead(BinaryReader reader, out MovementAdjustments value)
    {
        value = default;
        if (reader.BaseStream.Length - reader.BaseStream.Position != WireSize)
            return false;
        float speed = reader.ReadSingle(), acceleration = reader.ReadSingle();
        float jumpHeight = reader.ReadSingle(), jumpSpeed = reader.ReadSingle();
        float flightHeight = reader.ReadSingle(), flightSpeed = reader.ReadSingle();
        if (!float.IsFinite(speed) || !float.IsFinite(acceleration) ||
            !float.IsFinite(jumpHeight) || !float.IsFinite(jumpSpeed) ||
            !float.IsFinite(flightHeight) || !float.IsFinite(flightSpeed))
            return false;
        value = new(speed, acceleration, jumpHeight, jumpSpeed, flightHeight, flightSpeed);
        return true;
    }

    // Signed adjustment with a positive multiplier on the entire range.
    // Positive values keep the previous 1+x behavior; negative values
    // use its reciprocal, avoiding a zero or reversed movement factor.
    internal static float Factor(float adjustment) =>
        adjustment >= 0f ? 1f + adjustment : 1f / (1f - adjustment);

    internal static int ScalePositiveCount(int count, float adjustment)
    {
        if (count <= 0 || adjustment == 0f)
            return count;
        double scaled = Math.Round(count * (double)Factor(adjustment), MidpointRounding.AwayFromZero);
        return (int)Math.Clamp(scaled, 1d, int.MaxValue);
    }
}
