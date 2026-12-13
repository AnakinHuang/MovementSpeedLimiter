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
        Speed = Normalize(speed, GlobalMovementPolicy.SpeedMin, GlobalMovementPolicy.SpeedMax);
        Acceleration = Normalize(acceleration, GlobalMovementPolicy.AccelerationMin, GlobalMovementPolicy.AccelerationMax);
        JumpHeight = Normalize(jumpHeight, GlobalMovementPolicy.JumpHeightMin, GlobalMovementPolicy.JumpHeightMax);
        JumpSpeed = Normalize(jumpSpeed, GlobalMovementPolicy.JumpSpeedMin, GlobalMovementPolicy.JumpSpeedMax);
        FlightHeight = Normalize(flightHeight, GlobalMovementPolicy.FlightHeightMin, GlobalMovementPolicy.FlightHeightMax);
        FlightSpeed = Normalize(flightSpeed, GlobalMovementPolicy.FlightSpeedMin, GlobalMovementPolicy.FlightSpeedMax);
    }

    // The public controls use tenths. Normalize effective values from old JSON,
    // manual edits and network packets the same way without changing field names.
    internal static float Normalize(float value, float min, float max)
    {
        if (!float.IsFinite(value))
            return 0f;

        // Multiply in Single before rounding. Widening 0.35f first turns
        // the intended half step into 3.49999994 instead of 3.5.
        float tenths = Math.Clamp(value, min, max) * 10f;
        return Math.Clamp(MathF.Round(tenths, MidpointRounding.AwayFromZero) / 10f, min, max);
    }

    internal static MovementAdjustments From(MovementSpeedClientConfig c) =>
        new(c.EffectiveAdjustment(c.SpeedAdjustment, GlobalMovementPolicy.SpeedMin, GlobalMovementPolicy.SpeedMax),
            c.EffectiveAdjustment(c.AccelerationAdjustment, GlobalMovementPolicy.AccelerationMin, GlobalMovementPolicy.AccelerationMax),
            c.EffectiveAdjustment(c.JumpHeightAdjustment, GlobalMovementPolicy.JumpHeightMin, GlobalMovementPolicy.JumpHeightMax),
            c.EffectiveAdjustment(c.JumpSpeedAdjustment, GlobalMovementPolicy.JumpSpeedMin, GlobalMovementPolicy.JumpSpeedMax),
            c.EffectiveAdjustment(c.FlightHeightAdjustment, GlobalMovementPolicy.FlightHeightMin, GlobalMovementPolicy.FlightHeightMax),
            c.EffectiveAdjustment(c.FlightSpeedAdjustment, GlobalMovementPolicy.FlightSpeedMin, GlobalMovementPolicy.FlightSpeedMax));

    internal static MovementAdjustments From(MovementSpeedServerConfig c) =>
        new(c.EffectiveAdjustment(c.SpeedAdjustment, GlobalMovementPolicy.SpeedMin, GlobalMovementPolicy.SpeedMax),
            c.EffectiveAdjustment(c.AccelerationAdjustment, GlobalMovementPolicy.AccelerationMin, GlobalMovementPolicy.AccelerationMax),
            c.EffectiveAdjustment(c.JumpHeightAdjustment, GlobalMovementPolicy.JumpHeightMin, GlobalMovementPolicy.JumpHeightMax),
            c.EffectiveAdjustment(c.JumpSpeedAdjustment, GlobalMovementPolicy.JumpSpeedMin, GlobalMovementPolicy.JumpSpeedMax),
            c.EffectiveAdjustment(c.FlightHeightAdjustment, GlobalMovementPolicy.FlightHeightMin, GlobalMovementPolicy.FlightHeightMax),
            c.EffectiveAdjustment(c.FlightSpeedAdjustment, GlobalMovementPolicy.FlightSpeedMin, GlobalMovementPolicy.FlightSpeedMax));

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
