using System.ComponentModel;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace MovementSpeedLimiter.Common
{
    public class MovementSpeedClientConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        [DefaultValue(0f)]
        [Range(-5f, 10f)]
        [Increment(0.1f)]
        public float SpeedAdjustment;

        public override void OnChanged()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                MovementSpeedLimiterMod.SendLocalSettings();
        }
    }
}
