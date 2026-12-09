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
        lastSent = null;
    }

    internal static void ResetLocalSync() => lastSent = null;

    internal static void SendLocalSettings(bool force = false)
    {
        if (Main.netMode != NetmodeID.MultiplayerClient ||
            (!force && Main.gameMenu) || Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers || Instance == null)
            return;

        MovementAdjustments settings = MovementAdjustments.From(
            ModContent.GetInstance<MovementSpeedClientConfig>());
        if (!force && lastSent is MovementAdjustments previous && previous.SameAs(settings))
            return;
        ModPacket packet = Instance.GetPacket();
        packet.Write((byte)PacketType.SyncLocalSettingsV2);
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
