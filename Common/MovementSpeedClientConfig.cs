using System.ComponentModel;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace GroundRunLimiter.Common
{
    public class GroundRunClientConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        [DefaultValue(75)]
        [Range(10, 200)]
        [Increment(1)]
        [Slider]
        public int GroundSpeedPercent;

        [DefaultValue(75)]
        [Range(10, 200)]
        [Increment(5)]
        [Slider]
        public int GroundAccelerationPercent;

        public override void OnChanged()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                GroundRunLimiterMod.SendLocalSettings();
        }
    }
}