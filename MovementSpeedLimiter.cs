using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MovementSpeedLimiter.Players;
using MovementSpeedLimiter.Common;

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
                Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers || Instance == null)
                return;

            MovementSpeedClientConfig config =
                ModContent.GetInstance<MovementSpeedClientConfig>();

            ModPacket packet = Instance.GetPacket();
            packet.Write((byte)PacketType.SyncLocalSettings);
            packet.Write(config.SpeedAdjustment);
            packet.Send();
        }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.Server ||
                whoAmI < 0 || whoAmI >= Main.maxPlayers ||
                reader.BaseStream.Length - reader.BaseStream.Position < 5)
                return;

            PacketType type = (PacketType)reader.ReadByte();

            if (type != PacketType.SyncLocalSettings)
                return;

            float adjustment = reader.ReadSingle();

            if (float.IsNaN(adjustment) || float.IsInfinity(adjustment))
                return;

            // Store each client's personal setting even while Server mode is
            // active. This allows switching to Local mode without requiring
            // players to leave and rejoin the world.
            Player player = Main.player[whoAmI];
            if (player == null || !player.active)
                return;

            player.GetModPlayer<MovementSpeedPlayer>()
                .SetLocalSpeedAdjustment(adjustment);
        }
    }
}
