using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using MovementSpeedLimiter.Players;

namespace MovementSpeedLimiter.Common;

// Mutually inheriting damage classes also copy each other's direct modifiers.
// Correcting each raw stat would feed a second correction back into its peers.
// Keep a player-local adjustment on the final read of reviewed classes only.
internal sealed class SharedAttackSystem : ModSystem
{
    internal readonly record struct Channel(DamageClass Class, ActionAdjustments Weights);
    internal static Channel[] Channels { get; private set; } = Array.Empty<Channel>();
    private static int[] slots = Array.Empty<int>();
    private static bool installed;

    public override void PostSetupContent()
    {
        var channels = new List<Channel>();
        int max = -1;
        foreach (var dc in ModContent.GetContent<DamageClass>())
        {
            if (dc.Mod?.Code != dc.GetType().Assembly) continue;
            string type = dc.GetType().FullName;
            bool support = dc.Mod.Name == "ThoriumMod" &&
                type is "ThoriumMod.HealerDamage" or "ThoriumMod.BardDamage";
            bool universal = dc.Mod.Name == "CalamityMod" && type == "CalamityMod.AllClassDamageClass" ||
                dc.Mod.Name == "StarsAbove" && type is "StarsAbove.Systems.ArkheDamageClass" or
                    "StarsAbove.Systems.AuricDamageClass" or "StarsAbove.Systems.CelestialDamageClass" or
                    "StarsAbove.Systems.ChionicDamageClass" or "StarsAbove.Systems.IncarnationDamageClass" or
                    "StarsAbove.Systems.MysticDamageClass" or "StarsAbove.Systems.PsychomentDamageClass";
            if (!support && !universal) continue;
            float Weight(DamageClass basis) => dc.GetModifierInheritance(basis).attackSpeedInheritance;
            var weights = new ActionAdjustments {
                Melee = Weight(DamageClass.Melee), Ranged = Weight(DamageClass.Ranged),
                Magic = Weight(DamageClass.Magic), Summon = Weight(DamageClass.Summon),
                Whip = Weight(DamageClass.SummonMeleeSpeed), Throwing = Weight(DamageClass.Throwing)
            };
            if (support)
            {
                // Defer to the original class if a future version inherits a slider.
                if (!weights.Equals(default(ActionAdjustments))) continue;
                weights.Magic = 1f;
            }
            else if (!(weights.Melee > 0f && weights.Ranged > 0f && weights.Magic > 0f &&
                weights.Summon > 0f && weights.Whip > 0f && weights.Throwing > 0f)) continue;
            channels.Add(new Channel(dc, weights));
            max = Math.Max(max, dc.Type);
        }
        if (channels.Count == 0) return;
        Channels = channels.ToArray();
        slots = new int[max + 1];
        for (int i = 0; i < Channels.Length; i++) slots[Channels[i].Class.Type] = i + 1;
        On_Player.GetTotalAttackSpeed += AdjustShared;
        installed = true;
    }

    private static float AdjustShared(On_Player.orig_GetTotalAttackSpeed orig, Player self, DamageClass damageClass)
    {
        float total = orig(self, damageClass);
        int id = damageClass.Type;
        if ((uint)id >= (uint)slots.Length || slots[id] == 0 ||
            !self.TryGetModPlayer(out MovementSpeedPlayer movement)) return total;
        return movement.AdjustSharedRate(slots[id] - 1, total);
    }

    public override void Unload()
    {
        if (installed) On_Player.GetTotalAttackSpeed -= AdjustShared;
        installed = false;
        Channels = Array.Empty<Channel>();
        slots = Array.Empty<int>();
    }
}
