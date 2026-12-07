# MSL public statistics and HUD V1

IV-A candidate; target compilation and runtime validation pending.

| Call | Return |
| --- | --- |
| GetStatisticsApiVersion / GetMovementStatisticsApiVersion | int 1 |
| GetStatisticsRowsV1 | string[][] five-column rows, empty when unavailable |
| GetMovementStatisticsRowsV1 | same valid rows; preserve legacy single N/A status row when unavailable |
| GetHudApiVersion | int 1 |
| GetHudSurfaceIdsV1 | fresh string[] containing Statistics |
| GetHudStateV1, string surfaceId | Unavailable, Hidden, Suspended or Visible; unknown ID null |

Exact arity and case-sensitive IDs. Unknown/malformed calls null. No game or configuration mutation. Game thread, local alive player, fresh completed sample; rows have stable ID, localized section, label, formatted value and tooltip. Existing 35 row IDs and relative order unchanged. Each returned row is a fresh copy, six-tick formatted cache with culture invalidation. Visible requires recent actual committed draw and current context, not merely an open UI state. Window is not a gameplay setting; no fake Disabled state or StatusBuff surface until implemented. Retain unbound keybind IDs, saved layout path and legacy LMC registration. No public command to open another mod's window. Domain numeric API, extra observations and status consumer addressed in later scoped commits.
