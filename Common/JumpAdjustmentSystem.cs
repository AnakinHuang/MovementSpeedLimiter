using System;
using Terraria;
using Terraria.ModLoader;
using MovementSpeedLimiter.Players;

namespace MovementSpeedLimiter.Common
{
    // Vanilla recalculates two shared static jump fields for the current player.
    // Scope our changes to that player's Update call and restore on every exit.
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
            try
            {
                orig(self, i);
            }
            finally
            {
                // Nested updates must also restore the enclosing player's values.
                if (adjusted || previousPlayer != null)
                {
                    Player.jumpHeight = oldHeight;
                    Player.jumpSpeed = oldSpeed;
                }
                updatingPlayer = previousPlayer;
                adjusted = previousAdjusted;
            }
        }

        private static void AfterJumpCalculation(On_Player.orig_UpdateJumpHeight orig, Player self)
        {
            orig(self);
            if (!ReferenceEquals(updatingPlayer, self) || !self.active || self.dead || self.mount.Active)
                return;

            MovementAdjustments settings = self.GetModPlayer<MovementSpeedPlayer>().GetAdjustments();
            if (settings.JumpHeight != 0f && Player.jumpHeight > 0)
            {
                adjusted = true;
                Player.jumpHeight = MovementAdjustments.ScalePositiveCount(Player.jumpHeight, settings.JumpHeight);
            }
            if (settings.JumpSpeed != 0f && float.IsFinite(Player.jumpSpeed) && Player.jumpSpeed > 0f)
            {
                adjusted = true;
                Player.jumpSpeed *= 1f + settings.JumpSpeed;
            }
        }
    }
}
