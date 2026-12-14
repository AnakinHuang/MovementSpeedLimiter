# MSL public statistics and HUD V1

Request up to 81 movement and player stats from the last completed local sample. For typed states, use [Statistics V2](api_statistics_v2.md). The original V1 calls below still work.

从最近一次完成的本地采样读取移动和角色属性，共 81 项。需要区分不可用、关闭和已观测等状态时，请用统计接口 V2。以下 V1 调用仍然有效。

| Call | Return |
| --- | --- |
| GetStatisticsApiVersion / GetMovementStatisticsApiVersion | int 1 |
| GetStatisticsRowsV1 | string[][] five-column rows, empty when unavailable |
| GetMovementStatisticsRowsV1 | same valid rows; preserve legacy single N/A status row when unavailable |
| GetHudApiVersion | int 1 |
| GetHudSurfaceIdsV1 | fresh string[] containing Statistics |
| GetHudStateV1, string surfaceId | Unavailable, Hidden, Suspended or Visible; unknown ID null |

## Samples and availability / 采样与可用性

Call on the game thread. Names are case-sensitive. Unknown calls and incorrect argument counts return null. Each result is a fresh copy with a stable ID, localized section, label, formatted value and tooltip. The API only reads the local living player's completed sample. It cannot change settings or open a window.

The first 35 IDs keep their original order. The next [37 player observations](player_statistics_catalog.md) cover Survival, CombatDamage, CombatCrit, CombatSpeed, CombatPenetration, Summoning and Utility. Rows 73-76 report the selected settings, including saved values while inactive.

- `Mode.SyncGlobalMovement`
- `Mode.GlobalMovementAdjustment`
- `Mode.ScaleGlobalMovement`
- `Mode.GlobalMovementScale`

Rows 77-81 are listed in the [v4.4.0 catalog](player_statistics_catalog.md#v440). Both V1 calls report all 81 rows when the sample is complete. Scaling is already included in the six effective adjustments. An unavailable base sample produces an empty array on the common call and the legacy status row on the named call.

请求有效时，两套 V1 接口都能返回 81 项。前 35 项保留原顺序，接着是 37 项角色属性，再接四项全局设置，末尾新增五项。六项实际调整量已经包含整体倍率，无需再次相乘。基础采样不可用时，通用接口返回空数组，旧版专用接口保留提示行。

Requesting either call keeps optional sampling active for 12 ticks. Sampling runs after the next completed local Player.Update, at most once per six ticks unless explicitly printed. Before the first sample or after expiry, optional rows show localized N/A. An exception disables optional sampling until world reset and logs once. Base movement stays available. Formatted rows are cached for six ticks and invalidated on culture or sample availability changes. Large finite values may use scientific notation. Treat formatted values as display text.

The only HUD surface is Statistics. Visible requires a recent draw and a valid context. The open flag alone cannot confirm visibility. Window layout, unbound key IDs and the [LMC registration](api_read_only_panel_v1.md) are unchanged. The [Status Buff](status_buff_consumer.md) uses its own interaction rules.

## Version history / 版本记录

IV-B brought the total to 72, IV-C introduced the Status Buff and D.1 added the four global settings. The [IV-D review](final_global_audit.md) records acceptance at `f2653db9167d5b32bd76cba77678c8c03d147517`. V2 shipped in v4.1.1. V1 and V2 read the same sample. V2 reports availability directly, independent of the translated text.

## v4.4.0 movement settings / 移动设置

Global sync writes the six base values. Scaling rounds the effective adjustments to tenths, with ties away from zero. Speed is additive. For the other five, the usual factor is `1 + x` for nonnegative values and `1 / (1 - x)` for negative values. Wing duration below -5 uses `(6 + x) / 6`, rounded to whole ticks. A saved wing value of -6 stays at zero time under scaling. A base of -5 or higher cannot scale below -5. The 24 independent adjustments bypass both global controls.

全局同步写入六项基础值。倍率计算后保留一位小数，正负数在中点都向远离零的方向取整。移动速度采用加法。其余五项通常按上述倍率公式计算。翅膀续航低于 -5 时改用 `(6 + x) / 6`，结果取整到游戏刻。手动设为 -6 时，无论倍率多少都保持零续航。原值不低于 -5 时，倍率也不会把它压到 -5 以下。24 项独立设置不参与同步和缩放。

### Local settings packet v3 / 本地设置同步包

The payload is 49 bytes including message ID `2`. Six little-endian `Single` values follow in `MovementAdjustments.Write` order, then 24 signed bytes in [ActionAdjustments.Write](../Common/ActionAdjustments.cs) order. Each byte encodes tenths from -20 to 20 inclusive. The server identifies the sender by `whoAmI` and caches the values even in shared mode. Only Local mode uses them for gameplay.

含消息编号 `2` 共 49 字节。前六项按 `MovementAdjustments.Write` 的顺序写入小端单精度浮点数，随后按 `ActionAdjustments.Write` 的顺序写入 24 个有符号字节，取值 -20 到 20，读取时除以 10。服务端根据 `whoAmI` 识别发送者。统一控制时也会缓存本地设置，切到本地独立控制后才生效。
