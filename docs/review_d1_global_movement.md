# MSL Individual Review D.1 — Global movement adjustment

Base: 6d50be2fec343e9580e08ddfd4365eb21e97eac7; canonical DS 888860f948860e26efd535728479ee37fbd92fba.
Approved scope: local and server sync/scale controls, config-mode header, EN/ZH tooltip alignment, statistics and diagnostics/welcome alignment; OTC tooltip-only follow-up. No new API or packet.

- Sync writes six stored bases on enable and global-value change; editing a changed individual value exits sync; off retains bases. Scale operates on signed adjustments, never final native speed, and never mutates saved bases. Default sync/scale off; global 0.0 (−5.0 to 10.0, step 0.1); scale 100% (0–200%, step 1%). Each current member clamps to −5.0 to 10.0, with individual constants used by config, effective calculation and wire normalization. Numeric lattice rounding is half away from zero.
- Public serialized names/types preserved; properties maintain native ordering. Population callbacks reconcile sync after all saved values load. Both scopes remain independent. Actual tML/LMC cloning, cancellation and scalar resets require target tests.
- Server mode choice is under Server Settings after restriction; permission behavior unchanged.
- V1 row schema and original 72 relative order unchanged; four appended. Existing packet size/ID unchanged, transmits effective values once. Welcome is delayed local multiline; optional debug output is file-only, bounded, no extra scan.
- Test commands: python docs/check_release.py; python docs/test_statistics_policy.py; python docs/test_config_lifecycle.py. D.1 config/policy tests: 54 cases, compiled against actual config/policy and test-only tML stubs with SDK Json.NET; not an actual tML build. Existing statistics/status suite: 15 + 17 + 15 cases.
- Acceptance: both config pages and LMC range/step/defaults/order; sync enable/change/off/individual edit; scale ±/zero/cap/nonaccumulation; combined modes; save/reload/old JSON/clone/cancel/reset; host/guest/local authority; six effective rows and four new rows; no new packet; original motion, jump and wing behavior; welcome local 30 updates, actual bindings, no repeat, Debug no chat; native hover colors and statistics; OTC EN/ZH four tooltips.
- Status: implementation candidate, pending joint target build and acceptance. No automated execution or visual PASS is asserted here.
