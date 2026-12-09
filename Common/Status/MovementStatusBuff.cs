using Terraria;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common.Diagnostics;

namespace MovementSpeedLimiter.Common.Status;

// Real native, presentation-only Buff. The texture is an exact copy of
// the series small icon, packaged as a normal tML asset.
public sealed class MovementStatusBuff : ModBuff
{
    // Local presentation capability, not a public Mod.Call API version.
    internal const int SeriesTooltipContract = 1;

    public override void SetStaticDefaults()
    {
        Main.buffNoSave[Type] = true;
        Main.buffNoTimeDisplay[Type] = true;
        Main.debuff[Type] = false;
        Main.vanityPet[Type] = false;
        Main.lightPet[Type] = false;
    }

    public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
    {
        if (!MovementDiagnostics.TryLocalPlayer(out _)) return;
        tip = MovementDiagnostics.StatusSummary() + (string.IsNullOrEmpty(tip) ? "" : "\n[c/AAAAAA:" + tip + "]");
    }

    // Keep native drawing inherited: SBM rejects unreviewed PreDraw/PostDraw
    // overrides even if they are passive diagnostics or disabled at runtime.

    public override bool RightClick(int buffIndex)
    {
        // SBM handles its own committed status cells; native RightClick is
        // the standalone/fallback path. Do not guess from global HUD state.
        if (MovementStatisticsUISystem.CanUseKeys() &&
            MovementDiagnostics.TryLocalPlayer(out Player p) &&
            ModContent.GetInstance<MovementSpeedClientConfig>().ShowStatusBuff &&
            buffIndex >= 0 && buffIndex < p.buffType.Length && buffIndex < p.buffTime.Length &&
            p.buffType[buffIndex] == Type && p.buffTime[buffIndex] > 0)
            ModContent.GetInstance<MovementStatisticsUISystem>().Toggle();
        return false;
    }
}
