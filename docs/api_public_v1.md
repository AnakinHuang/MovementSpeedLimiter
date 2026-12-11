# MSL public statistics and HUD V1

Current released contract (v4.1.1 series, retained for v4.1.3). See [Core Freeze evidence](https://github.com/AnakinHuang/SummonBuffManager/blob/5c032bc99497c95d462da96e9368b3db2d48c607/docs/core_freeze_v4.1.0_20261210.md) and [current release notes](../RELEASE_NOTES.md) for version-specific validation and publication status. Historical development stages below describe the evolution of this contract, not new changes.

Historical V1 development acceptance at IV-D-r1-r2 runtime f2653db9167d5b32bd76cba77678c8c03d147517. Maintainer accepted IV-D and r2; see final_global_audit.md. The Core Freeze receipt records historical acceptance, not current package publication.

| Call | Return |
| --- | --- |
| GetStatisticsApiVersion / GetMovementStatisticsApiVersion | int 1 |
| GetStatisticsRowsV1 | string[][] five-column rows, empty when unavailable |
| GetMovementStatisticsRowsV1 | same valid rows; preserve legacy single N/A status row when unavailable |
| GetHudApiVersion | int 1 |
| GetHudSurfaceIdsV1 | fresh string[] containing Statistics |
| GetHudStateV1, string surfaceId | Unavailable, Hidden, Suspended or Visible; unknown ID null |

Exact arity and case-sensitive IDs. Unknown/malformed calls null. No game or configuration mutation. Game thread, local alive player, fresh completed sample; rows have stable ID, localized section, label, formatted value and tooltip. Existing 35 row IDs and relative order unchanged. Each returned row is a fresh copy, six-tick formatted cache with culture invalidation. Visible requires recent actual committed draw and current context, not merely an open UI state. Window is not a gameplay setting; no fake Disabled state or StatusBuff surface. Retain unbound keybind IDs, saved layout path and legacy LMC registration. No public command to open another mod's window. IV-B appends 37 read-only player observations (72 total) to both aliases; existing 35 IDs and order unchanged. New sections: Survival, CombatDamage, CombatCrit, CombatSpeed, CombatPenetration, Summoning, Utility. Requesting either API leases demand for 12 update ticks; the optional sample is captured after the next completed local Player.Update and no faster than every six ticks (explicit print can force capture). First query or expired/unavailable optional sample retains stable rows with localized N/A. Legacy base sample unavailable behavior is unchanged. An optional sampling exception disables the expansion until world reset and logs once; base movement remains available. No separate numeric domain API; use the documented display schema rather than parsing values. IV-C subsequently introduced the native status consumer.
Optional sample freshness is tracked separately from formatted rows; expiration or first availability invalidates that cache even within its six-tick interval. Large finite numeric observations use scientific notation.

IV-C adds a native status Buff and optional SBM V1 data provider (see status_buff_consumer.md). No new HUD surface is advertised without per-cell presentation evidence; Statistics remains the only surface. Both statistics aliases continue to serve the same 72 rows.

D.1 appends four rows to both existing V1 aliases (76 total), after all 72 existing rows: `Mode.SyncGlobalMovement`, `Mode.GlobalMovementAdjustment`, `Mode.ScaleGlobalMovement`, `Mode.GlobalMovementScale`. These report the completed local sample's selected configuration, including retained inactive values. The six existing effective adjustment rows include scaling. Existing row IDs, schema, order and unavailable semantics are unchanged. The 24-byte local settings payload still carries only six effective normalized floats; no extra network fields or API version change.

## Joint II
V1 aliases, the legacy unavailable status row and all 76 stable IDs remain unchanged. See [Statistics V2](api_statistics_v2.md). Both generations share the same cached native movement/player sample and demand lifecycle; V2 uses actual availability, not translated text. The V2 contract shipped in the v4.1.1 series.
