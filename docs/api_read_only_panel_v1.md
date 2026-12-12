# Read-only Panel API v1

MSL can show its 76 stats in LMC. Register a read-only panel to display them. Use the separate scalar editor API to edit settings. LMC has supported V1 since v3.0.0. Current versions negotiate V2 when available.

MSL 可把 76 项统计显示在 LMC 的只读面板中。面板不修改配置。需要编辑设置时，请使用单独的标量控件接口。

In `PostSetupContent`, check that `GetReadOnlyPanelApiVersion` returns 1. Pass these arguments to `RegisterReadOnlyPanel` in order.

- Mod owner, stable panel ID ("MovementStatistics"), title localization key ("Mods.MovementSpeedLimiter.Statistics.Title")
- string[] config names (MovementSpeedClientConfig, MovementSpeedServerConfig)
- string data call name ("GetMovementStatisticsRowsV1")

The provider call takes no additional arguments and returns string[][], each row exactly five fields: stable ID, localized group, localized label, formatted value, localized tooltip (or empty string). No game objects, UI elements or write callbacks cross the boundary. N/A indicates no current sample. Consumers must bound row/field size, isolate exceptions, poll only visible panels at up to 10 Hz, clear registrations on unload, validate owner identity, and never treat rows as config values.

Jump values are observed in the current player's UpdateJumpHeight context. Wing data is available only in a tick when the corresponding MSL hook ran. Later mods may modify the ref parameters. End-of-update player fields are observations, not a guarantee of the final behavior of all movement mechanisms. The native movement packet is unchanged.

See [V1 aliases and HUD state](api_public_v1.md) for the IV-A calls. Existing LMC registrations and the original unavailable row are supported. See [Statistics V2](api_statistics_v2.md) and [release notes](../RELEASE_NOTES.md) for the current contract and acceptance scope.
