# Read-only Panel API v1

MSL is an optional data provider. LMC v2.0.1 continues to use the existing scalar editor API; the read-only consumer is not yet implemented.

During PostSetupContent, negotiate `GetReadOnlyPanelApiVersion` (int 1), then call `RegisterReadOnlyPanel` with:
- Mod owner, stable panel ID ("MovementStatistics"), title localization key ("Mods.MovementSpeedLimiter.Statistics.Title")
- string[] config names (MovementSpeedClientConfig, MovementSpeedServerConfig)
- string data call name ("GetMovementStatisticsRowsV1")

The provider call takes no additional arguments and returns string[][], each row exactly five fields: stable ID, localized group, localized label, formatted value, localized tooltip (or empty string). No game objects, UI elements or write callbacks cross the boundary. N/A indicates no current sample. Consumers must bound row/field size, isolate exceptions, poll only visible panels at up to 10 Hz, clear registrations on unload, validate owner identity, and never treat rows as config values.

Jump values are observed in the current player's UpdateJumpHeight context. Wing data is available only in a tick when the corresponding MSL hook ran. Later mods may modify the ref parameters. End-of-update player fields are observations, not a guarantee of the final behavior of all movement mechanisms. The native movement packet is unchanged.

IV-A adopts the common public aliases and HUD observation; see [api_public_v1.md](api_public_v1.md). Existing LMC registration and legacy unavailable row remain compatible. Target acceptance pending.
