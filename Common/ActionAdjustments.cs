using System;
using System.IO;

namespace MovementSpeedLimiter.Common;

// Independent tenths. Copied by value on config clone. The six legacy settings
// remain the only targets of global sync and scaling.
internal record struct ActionAdjustments
{
    internal float RunLimit, Sprint, Braking;
    internal float Gravity, Fall, SafeFall;
    internal float WingHorizontal, WingAcceleration, WingRise, WingLift, Rocket;
    internal float WaterSpeed, WaterAcceleration;
    internal float Melee, Ranged, Magic, Summon, Whip, Throwing;
    internal float Mining, Tile, Wall;
    internal float Pull, Retreat;

    internal const int WireSize = 24;

    internal static float Normalize(float value) => MovementAdjustments.Normalize(value, -2f, 2f);

    internal readonly void Write(BinaryWriter writer)
    {
        void WriteStep(float value) => writer.Write((sbyte)MathF.Round(value * 10f));
        WriteStep(RunLimit);
        WriteStep(Sprint);
        WriteStep(Braking);
        WriteStep(Gravity);
        WriteStep(Fall);
        WriteStep(SafeFall);
        WriteStep(WingHorizontal);
        WriteStep(WingAcceleration);
        WriteStep(WingRise);
        WriteStep(WingLift);
        WriteStep(Rocket);
        WriteStep(WaterSpeed);
        WriteStep(WaterAcceleration);
        WriteStep(Melee);
        WriteStep(Ranged);
        WriteStep(Magic);
        WriteStep(Summon);
        WriteStep(Whip);
        WriteStep(Throwing);
        WriteStep(Mining);
        WriteStep(Tile);
        WriteStep(Wall);
        WriteStep(Pull);
        WriteStep(Retreat);
    }

    internal static bool TryRead(BinaryReader reader, out ActionAdjustments actions)
    {
        actions = default;
        if (reader.BaseStream.Length - reader.BaseStream.Position != WireSize)
            return false;
        Span<sbyte> steps = stackalloc sbyte[WireSize];
        for (int i = 0; i < steps.Length; i++)
        {
            steps[i] = reader.ReadSByte();
            if (steps[i] is < -20 or > 20) return false;
        }
        actions = new()
        {
            RunLimit = steps[0] / 10f,
            Sprint = steps[1] / 10f,
            Braking = steps[2] / 10f,
            Gravity = steps[3] / 10f,
            Fall = steps[4] / 10f,
            SafeFall = steps[5] / 10f,
            WingHorizontal = steps[6] / 10f,
            WingAcceleration = steps[7] / 10f,
            WingRise = steps[8] / 10f,
            WingLift = steps[9] / 10f,
            Rocket = steps[10] / 10f,
            WaterSpeed = steps[11] / 10f,
            WaterAcceleration = steps[12] / 10f,
            Melee = steps[13] / 10f,
            Ranged = steps[14] / 10f,
            Magic = steps[15] / 10f,
            Summon = steps[16] / 10f,
            Whip = steps[17] / 10f,
            Throwing = steps[18] / 10f,
            Mining = steps[19] / 10f,
            Tile = steps[20] / 10f,
            Wall = steps[21] / 10f,
            Pull = steps[22] / 10f,
            Retreat = steps[23] / 10f,
        };
        return true;
    }
}
