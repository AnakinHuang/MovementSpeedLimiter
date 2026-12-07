using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common.Diagnostics;

namespace MovementSpeedLimiter.Common.Status;

// One local status lifetime owner, optional load-scoped SBM registration.
// No cross-mod callbacks, new hooks, custom packets or direct Buff array writes.
internal sealed class MovementStatusSystem : ModSystem
{
    private Mod sbm;
    private int buffType;
    private bool registered, addAttempted, published, panelWasOpen, wasEnabled;
    private ulong lastAdd, lastPublish;

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        buffType = ModContent.BuffType<MovementStatusBuff>();
        if (!ModLoader.TryGetMod("SummonBuffManager", out sbm)) return;
        try
        {
            if (sbm.Call("GetStatusBuffApiVersion") is not int version || version != 1)
                return;
            registered = sbm.Call("RegisterStatusBuffV1", Mod, buffType, true, 2, true) is true;
            if (registered)
                Mod.Logger.Info("[MSL][STATUS] SBM V1 registered pin=True index=2");
            else
                Mod.Logger.Warn("[MSL][STATUS] SBM rejected registration; native fallback retained");
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[MSL][STATUS] SBM registration unavailable: " + ex.GetType().Name);
        }
    }

    public override void PostUpdateEverything()
    {
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Main.gameMenu ||
            Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers || buffType <= 0) return;
        Player p = Main.LocalPlayer;
        if (p == null || !p.active || p.whoAmI != Main.myPlayer) return;

        // Use the actual loader capacity. Reject incompatible array layouts
        // rather than running a native AddBuff/DelBuff on an uncertain array.
        int length = Player.MaxBuffs;
        if (length <= 0 || p.buffType.Length != length || p.buffTime.Length != length) return;
        int own = -1, free = 0;
        for (int i = 0; i < length; i++)
        {
            int type = p.buffType[i];
            if (type == 0) free++;
            else if (type == buffType && own < 0) own = i;
        }

        bool enabled = ModContent.GetInstance<MovementSpeedClientConfig>().ShowStatusBuff;
        ulong now = Main.GameUpdateCount;
        if (enabled != wasEnabled)
        {
            addAttempted = false;
            wasEnabled = enabled;
        }
        var action = StatusBuffPolicy.Decide(enabled, !p.dead, own, free,
            own >= 0 ? p.buffTime[own] : 0,
            StatusBuffPolicy.Due(addAttempted, lastAdd, now, StatusBuffPolicy.RetryTicks));
        switch (action)
        {
            case StatusBuffAction.Remove:
                // Only the exact owned slot found in this update.
                p.DelBuff(own);
                own = -1;
                addAttempted = true;
                lastAdd = now;
                break;
            case StatusBuffAction.Add:
                p.AddBuff(buffType, StatusBuffPolicy.Duration, quiet: true);
                addAttempted = true;
                lastAdd = now;
                own = p.FindBuffIndex(buffType);
                break;
            case StatusBuffAction.Refresh:
                p.AddBuff(buffType, StatusBuffPolicy.Duration, quiet: true);
                break;
        }

        if (!enabled || p.dead || own < 0 || own >= length ||
            p.buffType[own] != buffType || p.buffTime[own] <= 0)
        {
            ResetPanel();
            return;
        }
        Publish(now);
    }

    private void Publish(ulong now)
    {
        if (!registered || sbm == null) return;
        try
        {
            bool open = sbm.Call("IsStatusBuffPanelOpenV1", Mod, buffType) is true;
            if (!open)
            {
                ResetPanel();
                return;
            }

            if (!panelWasOpen) published = false;
            panelWasOpen = true;
            if (!StatusBuffPolicy.Due(published, lastPublish, now, StatusBuffPolicy.PublishTicks)) return;

            // Closed panels never request the expanded data. The first
            // open update can legitimately contain N/A until the next sample.
            string[][] rows = MovementDiagnostics.GetRows(legacyUnavailable: false);
            bool accepted = sbm.Call("PublishStatusBuffRowsV1", Mod, buffType, rows) is true;
            published = true;
            lastPublish = now;
            if (!accepted)
            {
                DisableIntegration("SBM rejected status rows");
            }
        }
        catch (Exception ex)
        {
            DisableIntegration("SBM status publication unavailable: " + ex.GetType().Name);
        }
    }

    // If publishing fails, stop using the optional panel for this load.
    // Unregistering restores normal native classification and RightClick.
    private void DisableIntegration(string reason)
    {
        Unregister();
        ResetPanel();
        Mod.Logger.Warn("[MSL][STATUS] " + reason + "; native statistics remains available");
    }

    private void Unregister()
    {
        if (!registered || sbm == null) return;
        registered = false;
        try { sbm.Call("UnregisterStatusBuffV1", Mod, buffType); }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[MSL][STATUS] SBM unregister unavailable: " + ex.GetType().Name);
        }
    }

    private void ResetPanel()
    {
        published = panelWasOpen = false;
        lastPublish = 0;
    }

    private void ResetWorld()
    {
        ResetPanel();
        addAttempted = wasEnabled = false;
        lastAdd = 0;
    }

    public override void OnWorldLoad() => ResetWorld();
    public override void OnWorldUnload() => ResetWorld();

    public override void Unload()
    {
        Unregister();
        sbm = null;
        buffType = 0;
        ResetWorld();
    }
}
