using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace GroundRunLimiter.Common
{
    public enum GroundRunControlMode
    {
        Server,
        Local
    }

    public class GroundRunServerConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [DefaultValue(GroundRunControlMode.Server)]
        public GroundRunControlMode ControlMode;

        [DefaultValue(75)]
        [Range(10, 200)]
        [Increment(1)]
        [Slider]
        public int ServerGroundSpeedPercent;

        [DefaultValue(75)]
        [Range(10, 200)]
        [Increment(5)]
        [Slider]
        public int ServerGroundAccelerationPercent;
    }
}