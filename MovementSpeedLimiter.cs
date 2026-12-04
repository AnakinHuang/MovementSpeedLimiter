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
            // 0 was the v1 single-float message. Never interpret it as v2.
            SyncLocalSettingsV2 = 1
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

            MovementAdjustments settings = MovementAdjustments.From(
                ModContent.GetInstance<MovementSpeedClientConfig>());
            ModPacket packet = Instance.GetPacket();
            packet.Write((byte)PacketType.SyncLocalSettingsV2);
            settings.Write(packet);
            packet.Send();
        }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.Server ||
                whoAmI < 0 || whoAmI >= Main.maxPlayers ||
                reader.BaseStream.Length - reader.BaseStream.Position != 1 + MovementAdjustments.WireSize)
                return;

            if ((PacketType)reader.ReadByte() != PacketType.SyncLocalSettingsV2 ||
                !MovementAdjustments.TryRead(reader, out MovementAdjustments settings))
                return;

            Player player = Main.player[whoAmI];
            if (player == null || !player.active)
                return;

            // Cache even in Server mode, so switching to Local is immediate.
            // Sender identity comes from tML, never from the packet payload.
            player.GetModPlayer<MovementSpeedPlayer>().SetLocalAdjustments(settings);
        }
    }
}
