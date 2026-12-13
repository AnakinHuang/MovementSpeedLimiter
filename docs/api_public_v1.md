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

The first 35 IDs keep their original order. The next [37 player observations](player_statistics_catalog.md) cover Survival, CombatDamage, CombatCrit, CombatSpeed, CombatPenetration, Summoning and Utility. The last four rows report the selected settings, including saved values while inactive.

- `Mode.SyncGlobalMovement`
- `Mode.GlobalMovementAdjustment`
- `Mode.ScaleGlobalMovement`
- `Mode.GlobalMovementScale`

Both V1 calls report all 81 rows when the sample is complete. Scaling is already included in the six effective adjustments. Packet v3 carries six effective floats and 24 signed tenths (48 bytes plus the message ID). An unavailable base sample produces an empty array on the common call and the legacy status row on the named call.

请求有效时，两套 V1 接口都能返回 81 项。前 35 项保留原顺序，接着是 37 项角色属性，再接四项全局设置，末尾新增五项。六项实际调整量已经包含整体倍率，无需再次相乘。基础采样不可用时，通用接口返回空数组，旧版专用接口保留提示行。

Requesting either call keeps optional sampling active for 12 ticks. Sampling runs after the next completed local Player.Update, at most once per six ticks unless explicitly printed. Before the first sample or after expiry, optional rows show localized N/A. An exception disables optional sampling until world reset and logs once. Base movement stays available. Formatted rows are cached for six ticks and invalidated on culture or sample availability changes. Large finite values may use scientific notation. Treat formatted values as display text.

The only HUD surface is Statistics. Visible requires a recent draw and a valid context. The open flag alone cannot confirm visibility. Window layout, unbound key IDs and the [LMC registration](api_read_only_panel_v1.md) are unchanged. The [Status Buff](status_buff_consumer.md) uses its own interaction rules.

## Version history / 版本记录

IV-B brought the total to 72, IV-C introduced the Status Buff and D.1 added the four global settings. The [IV-D review](final_global_audit.md) records acceptance at `f2653db9167d5b32bd76cba77678c8c03d147517`. V2 shipped in v4.1.1. V1 and V2 read the same sample. V2 reports availability directly, independent of the translated text.
