using AnakinsQoL.Internal;
using System;
using Terraria;
using Terraria.ModLoader;
using MovementSpeedLimiter.Common.UI;

namespace MovementSpeedLimiter.Common.Diagnostics;

// Optional observations are sampled only after the existing local Player.Update
// completes, while a read-only consumer has recently requested rows or prints.
// No inventory/projectile scan, fishing query, foreign Mod.Call or new hook.
internal static class PlayerStatistics
{
    private struct ClassSample
    {
        internal StatModifier Damage;
        internal float Crit, Speed, Penetration;
    }

    private struct Snapshot
    {
        internal int Life, LifeMax, Mana, ManaMax, Defense, LifeRegen, ManaRegen;
        internal int MaxMinions, MinionCount, MaxTurrets, FishingSkill, BlockRange, Aggro;
        internal float DefenseFactor, Endurance, ManaCost, Slots, Luck, PickSpeed, TileSpeed, WallSpeed, Stealth, WhipSpeed, SummonSpeed, ThrowingSpeed;
        internal bool NoKnockback, NoFallDamage, Invisible;
        internal ClassSample Melee, Ranged, Magic, Summon;
    }

    private static Snapshot latest;
    private static StatisticsDemand demand;
    private static bool failed;

    internal static void Request(ulong now) => demand.Request(now);
    internal static bool HasFresh(ulong now) => !failed && demand.Fresh(now);

    private static ClassSample ReadClass(Player p, DamageClass damageClass, bool standardCombat) => new()
    {
        Damage = p.GetTotalDamage(damageClass),
        Penetration = p.GetTotalArmorPenetration(damageClass),
        Crit = standardCombat ? p.GetTotalCritChance(damageClass) : float.NaN,
        Speed = standardCombat ? p.GetTotalAttackSpeed(damageClass) : float.NaN
    };

    internal static bool Observe(Player p, ulong now, bool force)
    {
        if (failed || !demand.ShouldCapture(now, force)) return false;
        try
        {
            latest = new Snapshot
            {
                Life = p.statLife, LifeMax = p.statLifeMax2, Mana = p.statMana, ManaMax = p.statManaMax2,
                Defense = (int)p.statDefense, DefenseFactor = p.DefenseEffectiveness.Value, Endurance = p.endurance,
                LifeRegen = p.lifeRegen, ManaRegen = p.manaRegen, ManaCost = p.manaCost,
                NoKnockback = p.noKnockback, NoFallDamage = p.noFallDmg,
                Melee = ReadClass(p, DamageClass.Melee, true),
                Ranged = ReadClass(p, DamageClass.Ranged, true),
                Magic = ReadClass(p, DamageClass.Magic, true),
                Summon = ReadClass(p, DamageClass.Summon, false),
                SummonSpeed = p.GetTotalAttackSpeed(DamageClass.Summon),
                ThrowingSpeed = p.GetTotalAttackSpeed(DamageClass.Throwing),
                WhipSpeed = p.GetTotalAttackSpeed(DamageClass.SummonMeleeSpeed),
                Slots = p.slotsMinions, MaxMinions = p.maxMinions, MinionCount = p.numMinions, MaxTurrets = p.maxTurrets,
                Luck = p.luck, FishingSkill = p.fishingSkill, PickSpeed = p.pickSpeed, TileSpeed = p.tileSpeed,
                WallSpeed = p.wallSpeed, BlockRange = p.blockRange, Aggro = p.aggro,
                Stealth = p.stealth, Invisible = p.invis
            };
            demand.Captured(now);
        }
        catch (Exception ex)
        {
            // Fail closed for the rest of this world; the original movement
            // sample and gameplay remain available. Never retry every update.
            failed = true;
            Invalidate();
            MovementSpeedLimiterMod.Instance?.Logger.Warn("[MSL][STATISTICS] optional player sample unavailable: " + ex.GetType().Name);
        }
        return true;
    }

    internal static void Invalidate()
    {
        latest = default;
        demand = default;
    }

    internal static void Reset()
    {
        Invalidate();
        failed = false;
    }

    internal static void AppendSpeedRows(Action<string, string, string, string, StatisticsValueState> add, ulong now)
    {
        void Speed(string key, float value)
        {
            bool valid = HasFresh(now) && float.IsFinite(value * 100f);
            add("CombatSpeed", key, valid ? MovementStatisticsPolicy.FiniteText(value * 100f) + "%" :
                MovementDiagnostics.L("Unavailable"), "ClassSpeedTip", StatisticsRows.Available(valid));
        }
        Speed("SummonSpeed", latest.SummonSpeed);
        Speed("ThrowingSpeed", latest.ThrowingSpeed);
    }

    internal static void AppendRows(Action<string, string, string, string, StatisticsValueState> add, ulong now)
    {
        var s = latest;
        bool valid = HasFresh(now);
        string unavailable = MovementDiagnostics.L("Unavailable");
        string Number(float v, string suffix = "") => float.IsFinite(v)
            ? MovementStatisticsPolicy.FiniteText(v) + suffix : unavailable;
        string Percent(float v) => Number(v * 100f, "%");
        string Pair(float current, int max) => float.IsFinite(current) && max >= 0
            ? Number(current) + " / " + Number(max) : unavailable;
        string YesNo(bool value) => MovementDiagnostics.L(value ? "Yes" : "No");
        string Damage(StatModifier value) => MovementStatisticsPolicy.DamageText(
            value.Additive, value.Multiplicative, value.Base, value.Flat,
            MovementDiagnostics.L("DamageBase"), MovementDiagnostics.L("DamageFlat"), unavailable);

        add("Survival", "Health", valid ? Pair(s.Life, s.LifeMax) : unavailable, "HealthTip", StatisticsRows.Available(valid && float.IsFinite(s.Life) && s.LifeMax >= 0));
        add("Survival", "Mana", valid ? Pair(s.Mana, s.ManaMax) : unavailable, "HealthTip", StatisticsRows.Available(valid && float.IsFinite(s.Mana) && s.ManaMax >= 0));
        add("Survival", "Defense", valid ? Number(s.Defense) : unavailable, "DefenseTip", StatisticsRows.Available(valid && float.IsFinite(s.Defense)));
        add("Survival", "DefenseFactor", valid ? Number(s.DefenseFactor) : unavailable, "DefenseEffectivenessTip", StatisticsRows.Available(valid && float.IsFinite(s.DefenseFactor)));
        add("Survival", "DamageReduction", valid ? Percent(s.Endurance) : unavailable, "EnduranceTip", StatisticsRows.Available(valid && float.IsFinite(s.Endurance * 100f)));
        add("Survival", "LifeRegen", valid ? Number(s.LifeRegen / 2f, " HP/s") : unavailable, "LifeRegenTip", StatisticsRows.Available(valid && float.IsFinite(s.LifeRegen / 2f)));
        add("Survival", "ManaRegen", valid ? Number(s.ManaRegen) : unavailable, "ManaRegenTip", StatisticsRows.Available(valid && float.IsFinite(s.ManaRegen)));
        add("Survival", "ManaCost", valid ? Percent(s.ManaCost) : unavailable, "ManaCostTip", StatisticsRows.Available(valid && float.IsFinite(s.ManaCost * 100f)));
        add("Survival", "KnockbackImmune", valid ? YesNo(s.NoKnockback) : unavailable, "NativeFlagTip", StatisticsRows.Available(valid));
        add("Survival", "FallDamageImmune", valid ? YesNo(s.NoFallDamage) : unavailable, "NativeFlagTip", StatisticsRows.Available(valid));
        add("CombatDamage", "MeleeDamage", valid ? Damage(s.Melee.Damage) : unavailable, "ClassDamageTip", StatisticsRows.Available(valid && float.IsFinite(s.Melee.Damage.Additive * s.Melee.Damage.Multiplicative * 100f) && float.IsFinite(s.Melee.Damage.Base) && float.IsFinite(s.Melee.Damage.Flat)));
        add("CombatDamage", "RangedDamage", valid ? Damage(s.Ranged.Damage) : unavailable, "ClassDamageTip", StatisticsRows.Available(valid && float.IsFinite(s.Ranged.Damage.Additive * s.Ranged.Damage.Multiplicative * 100f) && float.IsFinite(s.Ranged.Damage.Base) && float.IsFinite(s.Ranged.Damage.Flat)));
        add("CombatDamage", "MagicDamage", valid ? Damage(s.Magic.Damage) : unavailable, "ClassDamageTip", StatisticsRows.Available(valid && float.IsFinite(s.Magic.Damage.Additive * s.Magic.Damage.Multiplicative * 100f) && float.IsFinite(s.Magic.Damage.Base) && float.IsFinite(s.Magic.Damage.Flat)));
        add("CombatDamage", "SummonDamage", valid ? Damage(s.Summon.Damage) : unavailable, "ClassDamageTip", StatisticsRows.Available(valid && float.IsFinite(s.Summon.Damage.Additive * s.Summon.Damage.Multiplicative * 100f) && float.IsFinite(s.Summon.Damage.Base) && float.IsFinite(s.Summon.Damage.Flat)));
        add("CombatCrit", "MeleeCrit", valid ? Number(s.Melee.Crit, "%") : unavailable, "ClassCritTip", StatisticsRows.Available(valid && float.IsFinite(s.Melee.Crit)));
        add("CombatCrit", "RangedCrit", valid ? Number(s.Ranged.Crit, "%") : unavailable, "ClassCritTip", StatisticsRows.Available(valid && float.IsFinite(s.Ranged.Crit)));
        add("CombatCrit", "MagicCrit", valid ? Number(s.Magic.Crit, "%") : unavailable, "ClassCritTip", StatisticsRows.Available(valid && float.IsFinite(s.Magic.Crit)));
        add("CombatSpeed", "MeleeAttackSpeed", valid ? Percent(s.Melee.Speed) : unavailable, "ClassSpeedTip", StatisticsRows.Available(valid && float.IsFinite(s.Melee.Speed * 100f)));
        add("CombatSpeed", "RangedAttackSpeed", valid ? Percent(s.Ranged.Speed) : unavailable, "ClassSpeedTip", StatisticsRows.Available(valid && float.IsFinite(s.Ranged.Speed * 100f)));
        add("CombatSpeed", "MagicAttackSpeed", valid ? Percent(s.Magic.Speed) : unavailable, "ClassSpeedTip", StatisticsRows.Available(valid && float.IsFinite(s.Magic.Speed * 100f)));
        add("CombatSpeed", "WhipAttackSpeed", valid ? Percent(s.WhipSpeed) : unavailable, "ClassSpeedTip", StatisticsRows.Available(valid && float.IsFinite(s.WhipSpeed * 100f)));
        add("CombatPenetration", "MeleeArmorPen", valid ? Number(s.Melee.Penetration) : unavailable, "ClassPenTip", StatisticsRows.Available(valid && float.IsFinite(s.Melee.Penetration)));
        add("CombatPenetration", "RangedArmorPen", valid ? Number(s.Ranged.Penetration) : unavailable, "ClassPenTip", StatisticsRows.Available(valid && float.IsFinite(s.Ranged.Penetration)));
        add("CombatPenetration", "MagicArmorPen", valid ? Number(s.Magic.Penetration) : unavailable, "ClassPenTip", StatisticsRows.Available(valid && float.IsFinite(s.Magic.Penetration)));
        add("CombatPenetration", "SummonArmorPen", valid ? Number(s.Summon.Penetration) : unavailable, "ClassPenTip", StatisticsRows.Available(valid && float.IsFinite(s.Summon.Penetration)));
        add("Summoning", "MinionSlots", valid ? Pair(s.Slots, s.MaxMinions) : unavailable, "MinionSlotsTip", StatisticsRows.Available(valid && float.IsFinite(s.Slots) && s.MaxMinions >= 0));
        add("Summoning", "NativeMinionCount", valid ? Number(s.MinionCount) : unavailable, "MinionCountTip", StatisticsRows.Available(valid && float.IsFinite(s.MinionCount)));
        add("Summoning", "SentryCapacity", valid ? Number(s.MaxTurrets) : unavailable, "SentryTip", StatisticsRows.Available(valid && float.IsFinite(s.MaxTurrets)));
        add("Utility", "Luck", valid ? Number(s.Luck) : unavailable, "LuckTip", StatisticsRows.Available(valid && float.IsFinite(s.Luck)));
        add("Utility", "FishingSkill", valid ? Number(s.FishingSkill) : unavailable, "FishingSkillTip", StatisticsRows.Available(valid && float.IsFinite(s.FishingSkill)));
        add("Utility", "MiningTiming", valid ? Percent(s.PickSpeed) : unavailable, "MiningTip", StatisticsRows.Available(valid && float.IsFinite(s.PickSpeed * 100f)));
        add("Utility", "TilePlacementTiming", valid ? Percent(s.TileSpeed) : unavailable, "PlacementTip", StatisticsRows.Available(valid && float.IsFinite(s.TileSpeed * 100f)));
        add("Utility", "WallPlacementTiming", valid ? Percent(s.WallSpeed) : unavailable, "PlacementTip", StatisticsRows.Available(valid && float.IsFinite(s.WallSpeed * 100f)));
        add("Utility", "ExtraBlockRange", valid ? Number(s.BlockRange, " tiles") : unavailable, "BlockRangeTip", StatisticsRows.Available(valid && float.IsFinite(s.BlockRange)));
        add("Utility", "Aggro", valid ? Number(s.Aggro) : unavailable, "AggroTip", StatisticsRows.Available(valid && float.IsFinite(s.Aggro)));
        add("Utility", "NativeStealth", valid ? Number(s.Stealth) : unavailable, "StealthTip", StatisticsRows.Available(valid && float.IsFinite(s.Stealth)));
        add("Utility", "Invisibility", valid ? YesNo(s.Invisible) : unavailable, "NativeFlagTip", StatisticsRows.Available(valid));
    }
}
