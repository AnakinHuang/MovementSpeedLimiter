using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using GroundRunLimiter.Players;

namespace GroundRunLimiter
{
    public class GroundRunLimiterMod : Mod
    {
        internal static GroundRunLimiterMod Instance;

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

            var config = ModContent.GetInstance<
                Common.GroundRunClientConfig>();

            ModPacket packet = Instance.GetPacket();
            packet.Write((byte)PacketType.SyncLocalSettings);
            packet.Write(config.GroundSpeedPercent);
            packet.Write(config.GroundAccelerationPercent);
            packet.Send();
        }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            PacketType type = (PacketType)reader.ReadByte();

            if (type != PacketType.SyncLocalSettings)
                return;

            int speed = reader.ReadInt32();
            int acceleration = reader.ReadInt32();

            // Only accept settings from an active multiplayer player.
            if (Main.netMode != NetmodeID.Server ||
                whoAmI < 0 || whoAmI >= Main.maxPlayers)
                return;

            Player player = Main.player[whoAmI];

            if (player == null || !player.active)
                return;

            player.GetModPlayer<GroundRunPlayer>()
                .SetLocalSettings(speed, acceleration);
        }
    }
}