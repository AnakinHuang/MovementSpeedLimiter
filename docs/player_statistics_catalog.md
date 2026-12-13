# IV-B player observations - source and validation

The v4.2.0 catalog contains 76 rows. This table covers the 37 player observations added in IV-B after the original 35 movement rows. The final four global settings are listed in the [statistics API](api_public_v1.md). Match by ID, since a displayed value can be unavailable.

v4.2.0 共 76 项。下表列出原有 35 项之后新增的 37 项角色属性，最后四项全局设置见统计接口。请按 ID 读取，暂时无法取得的数据不能当作零。

| Stable ID | English label | Source/meaning |
| --- | --- | --- |
| Survival.Health | Life (current / max) | Current and effective maximum after equipment and Buffs. |
| Survival.Mana | Mana (current / max) | Current and effective maximum after equipment and Buffs. |
| Survival.Defense | Defense | Native defense value at the end of the local player update. |
| Survival.DefenseFactor | Defense effectiveness | Native defense factor for incoming damage; not a damage reduction percentage. |
| Survival.DamageReduction | Damage reduction (endurance) | Native endurance field; other hit modifiers may change actual damage. |
| Survival.LifeRegen | Life regeneration (nominal) | Nominal lifeRegen / 2 HP per second at 60 updates per second; not measured healing. |
| Survival.ManaRegen | Mana regeneration parameter | Native manaRegen parameter, not measured mana restored per second. |
| Survival.ManaCost | Mana cost multiplier | Native mana cost multiplier; item-specific modifiers may differ. |
| Survival.KnockbackImmune | Knockback immunity flag | Observed native flag only; special modded mechanics may differ. |
| Survival.FallDamageImmune | Fall damage immunity flag | Observed native flag only; special modded mechanics may differ. |
| CombatDamage.MeleeDamage | Melee damage | Class modifier: (weapon base + Base) x multiplier + Flat. Excludes item and hit-specific effects. |
| CombatDamage.RangedDamage | Ranged damage | Class modifier: (weapon base + Base) x multiplier + Flat. Excludes item and hit-specific effects. |
| CombatDamage.MagicDamage | Magic damage | Class modifier: (weapon base + Base) x multiplier + Flat. Excludes item and hit-specific effects. |
| CombatDamage.SummonDamage | Summon damage | Class modifier: (weapon base + Base) x multiplier + Flat. Excludes item and hit-specific effects. |
| CombatCrit.MeleeCrit | Melee critical chance | Inherited class critical chance, before item and hit-specific modifiers. |
| CombatCrit.RangedCrit | Ranged critical chance | Inherited class critical chance, before item and hit-specific modifiers. |
| CombatCrit.MagicCrit | Magic critical chance | Inherited class critical chance, before item and hit-specific modifiers. |
| CombatSpeed.MeleeAttackSpeed | Melee attack speed | Inherited class attack speed multiplier, not a weapon's actual use time. |
| CombatSpeed.RangedAttackSpeed | Ranged attack speed | Inherited class attack speed multiplier, not a weapon's actual use time. |
| CombatSpeed.MagicAttackSpeed | Magic attack speed | Inherited class attack speed multiplier, not a weapon's actual use time. |
| CombatSpeed.WhipAttackSpeed | Whip attack speed | Inherited class attack speed multiplier, not a weapon's actual use time. |
| CombatPenetration.MeleeArmorPen | Melee armor penetration | Inherited class armor penetration, excluding item and hit-specific bonuses. |
| CombatPenetration.RangedArmorPen | Ranged armor penetration | Inherited class armor penetration, excluding item and hit-specific bonuses. |
| CombatPenetration.MagicArmorPen | Magic armor penetration | Inherited class armor penetration, excluding item and hit-specific bonuses. |
| CombatPenetration.SummonArmorPen | Summon armor penetration | Inherited class armor penetration, excluding item and hit-specific bonuses. |
| Summoning.MinionSlots | Minion slots (used / max) | Native occupied slot value / capacity; fractional slots are possible. |
| Summoning.NativeMinionCount | Native minion count | Native numMinions counter; not a logical summon count or slot total. |
| Summoning.SentryCapacity | Maximum sentries | Native maximum sentries; no active sentry scan is performed. |
| Utility.Luck | Luck | Native luck observation, not a universal probability bonus. |
| Utility.FishingSkill | Fishing skill bonus | Native fishingSkill bonus only; excludes pole, bait, environment and fishing hooks. |
| Utility.MiningTiming | Mining timing multiplier | Native mining timing multiplier; lower normally means faster. |
| Utility.TilePlacementTiming | Tile placement timing factor | Observed post-update native placement timing factor; not measured blocks per second. |
| Utility.WallPlacementTiming | Wall placement timing factor | Observed post-update native placement timing factor; not measured blocks per second. |
| Utility.ExtraBlockRange | Extra block placement range | Extra block placement range, not total reach; item and base ranges excluded. |
| Utility.Aggro | Aggro offset | Native aggro offset, not a fixed targeting probability. |
| Utility.NativeStealth | Native stealth field | Native stealth field (1 = ordinary visibility baseline); not Calamity Rogue stealth. |
| Utility.Invisibility | Native invisibility flag | Observed native flag only; special modded mechanics may differ. |

See development_v4.md for pinned tML source and limitations. All new rows are localized and observational. Do not infer actual hit damage, final fishing power or mod-specific stealth. Runtime acceptance: verify native values after equipping/unequipping, buffs/debuffs, class gear, fractional minion slots, fishing gear bonus, mining/building modifiers and respawn/world reload; compare both aliases and LMC provider. First query can show optional N/A before the next sample, later updates refresh. Confirm closing consumers stops class queries after lease expiration; explicit print includes schema and MVID. Native serializer and actual build required.

D.1 appends four global settings observations after the previous 72 rows (76 total): Mode.SyncGlobalMovement, Mode.GlobalMovementAdjustment, Mode.ScaleGlobalMovement, Mode.GlobalMovementScale. Values describe the selected configuration source, not a measurement of final native speed. The six adjustment rows retain their IDs and use the effective scaled adjustments.

## v4.4.0

The first 76 IDs keep their order. The five appended IDs are CombatSpeed.SummonSpeed, CombatSpeed.ThrowingSpeed, Jumping.ExtraFall (tiles), Adjustments.HookPull and Adjustments.HookReturn. The last two show configured adjustments, not measured projectile velocity.
