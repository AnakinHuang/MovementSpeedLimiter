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
        internal float DefenseFactor, Endurance, ManaCost, Slots, Luck, PickSpeed, TileSpeed, WallSpeed, Stealth, WhipSpeed;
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

    internal static void AppendRows(Action<string, string, string, string> add, ulong now)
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

        add("Survival", "Health", valid ? Pair(s.Life, s.LifeMax) : unavailable, "HealthTip");
        add("Survival", "Mana", valid ? Pair(s.Mana, s.ManaMax) : unavailable, "HealthTip");
        add("Survival", "Defense", valid ? Number(s.Defense) : unavailable, "DefenseTip");
        add("Survival", "DefenseFactor", valid ? Number(s.DefenseFactor) : unavailable, "DefenseEffectivenessTip");
        add("Survival", "DamageReduction", valid ? Percent(s.Endurance) : unavailable, "EnduranceTip");
        add("Survival", "LifeRegen", valid ? Number(s.LifeRegen / 2f, " HP/s") : unavailable, "LifeRegenTip");
        add("Survival", "ManaRegen", valid ? Number(s.ManaRegen) : unavailable, "ManaRegenTip");
        add("Survival", "ManaCost", valid ? Percent(s.ManaCost) : unavailable, "ManaCostTip");
        add("Survival", "KnockbackImmune", valid ? YesNo(s.NoKnockback) : unavailable, "NativeFlagTip");
        add("Survival", "FallDamageImmune", valid ? YesNo(s.NoFallDamage) : unavailable, "NativeFlagTip");
        add("CombatDamage", "MeleeDamage", valid ? Damage(s.Melee.Damage) : unavailable, "ClassDamageTip");
        add("CombatDamage", "RangedDamage", valid ? Damage(s.Ranged.Damage) : unavailable, "ClassDamageTip");
        add("CombatDamage", "MagicDamage", valid ? Damage(s.Magic.Damage) : unavailable, "ClassDamageTip");
        add("CombatDamage", "SummonDamage", valid ? Damage(s.Summon.Damage) : unavailable, "ClassDamageTip");
        add("CombatCrit", "MeleeCrit", valid ? Number(s.Melee.Crit, "%") : unavailable, "ClassCritTip");
        add("CombatCrit", "RangedCrit", valid ? Number(s.Ranged.Crit, "%") : unavailable, "ClassCritTip");
        add("CombatCrit", "MagicCrit", valid ? Number(s.Magic.Crit, "%") : unavailable, "ClassCritTip");
        add("CombatSpeed", "MeleeAttackSpeed", valid ? Percent(s.Melee.Speed) : unavailable, "ClassSpeedTip");
        add("CombatSpeed", "RangedAttackSpeed", valid ? Percent(s.Ranged.Speed) : unavailable, "ClassSpeedTip");
        add("CombatSpeed", "MagicAttackSpeed", valid ? Percent(s.Magic.Speed) : unavailable, "ClassSpeedTip");
        add("CombatSpeed", "WhipAttackSpeed", valid ? Percent(s.WhipSpeed) : unavailable, "ClassSpeedTip");
        add("CombatPenetration", "MeleeArmorPen", valid ? Number(s.Melee.Penetration) : unavailable, "ClassPenTip");
        add("CombatPenetration", "RangedArmorPen", valid ? Number(s.Ranged.Penetration) : unavailable, "ClassPenTip");
        add("CombatPenetration", "MagicArmorPen", valid ? Number(s.Magic.Penetration) : unavailable, "ClassPenTip");
        add("CombatPenetration", "SummonArmorPen", valid ? Number(s.Summon.Penetration) : unavailable, "ClassPenTip");
        add("Summoning", "MinionSlots", valid ? Pair(s.Slots, s.MaxMinions) : unavailable, "MinionSlotsTip");
        add("Summoning", "NativeMinionCount", valid ? Number(s.MinionCount) : unavailable, "MinionCountTip");
        add("Summoning", "SentryCapacity", valid ? Number(s.MaxTurrets) : unavailable, "SentryTip");
        add("Utility", "Luck", valid ? Number(s.Luck) : unavailable, "LuckTip");
        add("Utility", "FishingSkill", valid ? Number(s.FishingSkill) : unavailable, "FishingSkillTip");
        add("Utility", "MiningTiming", valid ? Percent(s.PickSpeed) : unavailable, "MiningTip");
        add("Utility", "TilePlacementTiming", valid ? Percent(s.TileSpeed) : unavailable, "PlacementTip");
        add("Utility", "WallPlacementTiming", valid ? Percent(s.WallSpeed) : unavailable, "PlacementTip");
        add("Utility", "ExtraBlockRange", valid ? Number(s.BlockRange, " tiles") : unavailable, "BlockRangeTip");
        add("Utility", "Aggro", valid ? Number(s.Aggro) : unavailable, "AggroTip");
        add("Utility", "NativeStealth", valid ? Number(s.Stealth) : unavailable, "StealthTip");
        add("Utility", "Invisibility", valid ? YesNo(s.Invisible) : unavailable, "NativeFlagTip");
    }
}
