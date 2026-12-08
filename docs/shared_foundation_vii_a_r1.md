# VII-A-r1 — shared series foundation (candidate)

2026-12-08. Scoped source candidate on IV-E/VI-D2-r2f baseline; no release or target runtime sign-off.

- Default-on local ShowWelcomeMessage, native OnEnterWorld, actual version, dynamic keyboard/gamepad bindings, enabled Status Buff hint, native settings fallback. One local chat entry; no Debug dependency.
- Default-on ServerSide RestrictServerConfigChanges. Active server config, active sender and recognized host determine acceptance; guests may change ordinary values only when current restriction is off, never the restriction itself. Native reload and SaveChanges remain authoritative. Offline dedicated-server configuration remains operator-controlled.
- GetServerConfigGuestEditV1(configName) is a read-only, exact-name capability for LMC UI discovery; not a permission grant. Unknown names return no capability. No movement/packet/statistics changes.
- Pending: scoped source checks, target builds, bilingual native serialization, solo/host/guest/reconnect/dedicated-server scenarios and LMC discovery/reset/safety regression. No evidence claimed for this candidate yet.
