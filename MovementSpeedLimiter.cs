using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MovementSpeedLimiter.Players;
using MovementSpeedLimiter.Common;
using MovementSpeedLimiter.Common.Diagnostics;

namespace MovementSpeedLimiter;

public sealed class MovementSpeedLimiterMod : Mod
{
    internal static MovementSpeedLimiterMod Instance;
    private static MovementAdjustments? lastSent;

    private enum PacketType : byte
    {
        // IDs 0 and 1 belong to the old packet formats.
        SyncLocalSettingsV3 = 2,
        ActiveServerProfile = 3
    }

    public override void Load()
    {
        Instance = this;
    }

    public override void Unload()
    {
        Instance = null;
        lastSent = null;
    }

    internal static void ResetLocalSync() => lastSent = null;

    internal static void SendLocalSettings(bool force = false)
    {
        if (Main.netMode != NetmodeID.MultiplayerClient ||
            (!force && Main.gameMenu) || Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers || Instance == null)
            return;

        MovementAdjustments settings = MovementAdjustments.From(
            ModContent.GetInstance<MovementSpeedClientConfig>(),
            Main.LocalPlayer.GetModPlayer<MovementSpeedPlayer>().ActiveProfile);
        if (!force && lastSent is MovementAdjustments previous && previous.SameAs(settings))
            return;
        ModPacket packet = Instance.GetPacket();
        packet.Write((byte)PacketType.SyncLocalSettingsV3);
        settings.Write(packet);
        packet.Send();
        lastSent = settings;
    }

    public override object Call(params object[] args)
    {
        // Read-only capability for the series editor; never grants server authority.
        if (args is { Length: 2 } && args[0] is "GetServerConfigGuestEditV1" &&
            args[1] is nameof(MovementSpeedServerConfig))
            return MovementSpeedServerConfig.GuestEditsAllowed;
        if (args is { Length: 1 } && args[0] is string call)
        {
            return call switch
            {
                "GetStatisticsApiVersion" or "GetMovementStatisticsApiVersion" or "GetHudApiVersion" => 1,
                "GetStatisticsApiVersionV2" => 2,
                "GetStatisticsRowsV2" => MovementDiagnostics.GetRowsV2(),
                "GetStatisticsRowsV1" => MovementDiagnostics.GetRows(legacyUnavailable: false),
                "GetMovementStatisticsRowsV1" => MovementDiagnostics.GetRows(),
                "GetHudSurfaceIdsV1" => new[] { "Statistics" },
                _ => null
            };
        }
        if (args is { Length: 2 } && args[0] is "GetHudStateV1" && args[1] is "Statistics")
            return MovementDiagnostics.TryLocalPlayer(out _)
                ? ModContent.GetInstance<MovementStatisticsUISystem>().PublicState : "Unavailable";
        return null;
    }

    internal static void SendProfile(int owner, MovementProfileId id, int toWho)
    {
        if (owner < 0 || owner >= Main.maxPlayers) return;
        ModPacket packet = Instance.GetPacket();
        packet.Write((byte)PacketType.ActiveServerProfile);
        packet.Write((byte)owner);
        packet.Write((byte)id);
        packet.Send(toWho, owner);
    }

    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        // tML passes a shared receive buffer. Its unused tail is not part of
        // this message. Read the same envelope for 1- and 2-byte mod IDs.
        Stream stream = reader.BaseStream;
        int header = 3 + (ModNet.NetModCount < 256 ? 1 : 2);
        long start = stream.Position;
        if (!stream.CanSeek || start < header) return;
        stream.Position = start - header;
        int size = reader.ReadUInt16() - header;
        int message = reader.ReadByte();
        stream.Position = start;
        if (message != MessageID.ModPacket || size < 1 || size > stream.Length - start)
            return;

        try
        {
            PacketType type = (PacketType)reader.ReadByte();
            if (Main.netMode == NetmodeID.MultiplayerClient &&
                type == PacketType.ActiveServerProfile && size == 3)
            {
                int owner = reader.ReadByte();
                int index = reader.ReadByte();
                if (owner < Main.maxPlayers && owner != Main.myPlayer && index <= (int)MovementProfileId.Profile5)
                    Main.player[owner].GetModPlayer<MovementSpeedPlayer>().SetRemoteProfile((MovementProfileId)index);
                return;
            }
            if (Main.netMode != NetmodeID.Server || type != PacketType.SyncLocalSettingsV3 ||
                size != 1 + MovementAdjustments.WireSize || whoAmI < 0 || whoAmI >= Main.maxPlayers ||
                Main.player[whoAmI] is not { active: true } player)
                return;

            // Cache only the sender's Local values. Server mode always reads
            // the server's own profile, even when both presets have equal values.
            using var payload = new BinaryReader(new MemoryStream(reader.ReadBytes(MovementAdjustments.WireSize)));
            if (MovementAdjustments.TryRead(payload, out MovementAdjustments settings))
                player.GetModPlayer<MovementSpeedPlayer>().SetLocalAdjustments(settings);
        }
        finally
        {
            stream.Position = start + size;
        }
    }
}
