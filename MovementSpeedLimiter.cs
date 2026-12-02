using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MovementSpeedLimiter.Players;

namespace MovementSpeedLimiter
{
    public class MovementSpeedLimiterMod : Mod
    {
        internal static MovementSpeedLimiterMod Instance;

        private enum PacketType : byte
        {
            SyncLocalSettings
        }

        public override void Load()
        {
            Instance = this;
        }

        public override void Unload()
        {
            Instance = null;
        }

        internal static void SendLocalSettings()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient ||
                Main.myPlayer < 0 || Instance == null)
                return;

            MovementSpeedClientConfig config =
                ModContent.GetInstance<Common.MovementSpeedClientConfig>();

            ModPacket packet = Instance.GetPacket();
            packet.Write((byte)PacketType.SyncLocalSettings);
            packet.Write(config.SpeedAdjustment);
            packet.Send();
        }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            PacketType type = (PacketType)reader.ReadByte();

            if (type != PacketType.SyncLocalSettings)
                return;

            float adjustment = reader.ReadSingle();

            if (Main.netMode != NetmodeID.Server ||
                whoAmI < 0 || whoAmI >= Main.maxPlayers ||
                float.IsNaN(adjustment) || float.IsInfinity(adjustment))
                return;

            MovementSpeedServerConfig serverConfig =
                ModContent.GetInstance<Common.MovementSpeedServerConfig>();

            if (serverConfig.ControlMode != Common.MovementSpeedControlMode.Local)
                return;

            Player player = Main.player[whoAmI];
            if (player == null || !player.active)
                return;

            player.GetModPlayer<MovementSpeedPlayer>()
                .SetLocalSpeedAdjustment(adjustment);
        }
    }
}
