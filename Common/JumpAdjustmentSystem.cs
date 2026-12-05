using System;
using Terraria;
using Terraria.ModLoader;
using MovementSpeedLimiter.Players;
using MovementSpeedLimiter.Common.Diagnostics;

namespace MovementSpeedLimiter.Common;

// Vanilla recalculates shared static jump fields for the current player.
// Only held-jump duration is adjusted here; speed uses the native per-player
// boost in PostUpdateEquips. Restore the duration at the update boundary.
public sealed class JumpAdjustmentSystem : ModSystem
{
    [ThreadStatic] private static Player updatingPlayer;
    [ThreadStatic] private static bool adjusted;

    public override void Load()
    {
        On_Player.Update += DuringPlayerUpdate;
        On_Player.UpdateJumpHeight += AfterJumpCalculation;
    }

    public override void Unload()
    {
        On_Player.UpdateJumpHeight -= AfterJumpCalculation;
        On_Player.Update -= DuringPlayerUpdate;
        updatingPlayer = null;
        adjusted = false;
    }

    private static void DuringPlayerUpdate(On_Player.orig_Update orig, Player self, int i)
    {
        Player previousPlayer = updatingPlayer;
        bool previousAdjusted = adjusted;
        int oldHeight = Player.jumpHeight;
        float oldSpeed = Player.jumpSpeed;
        updatingPlayer = self;
        adjusted = false;
        bool sample = previousPlayer == null && MovementDiagnostics.IsLocal(self);
        if (sample)
            MovementDiagnostics.Begin();
        try
        {
            orig(self, i);
            if (sample)
                MovementDiagnostics.Complete(self);
        }
        finally
        {
            if (sample)
                MovementDiagnostics.CancelSample();
            // Nested updates must also restore the enclosing player's values.
            if (adjusted || previousPlayer != null)
                Player.jumpHeight = oldHeight;
            if (previousPlayer != null)
                Player.jumpSpeed = oldSpeed;
            updatingPlayer = previousPlayer;
            adjusted = previousAdjusted;
        }
    }

    private static void AfterJumpCalculation(On_Player.orig_UpdateJumpHeight orig, Player self)
    {
        orig(self);
        if (!ReferenceEquals(updatingPlayer, self) || !self.active || self.dead)
            return;

        MovementAdjustments settings = self.GetModPlayer<MovementSpeedPlayer>().GetAdjustments();
        if (!self.mount.Active && settings.JumpHeight != 0f && Player.jumpHeight > 0)
        {
            adjusted = true;
            Player.jumpHeight = MovementAdjustments.ScalePositiveCount(Player.jumpHeight, settings.JumpHeight);
        }
        if (MovementDiagnostics.IsLocal(self))
            MovementDiagnostics.CaptureJump(Player.jumpHeight, Player.jumpSpeed);
    }
}
