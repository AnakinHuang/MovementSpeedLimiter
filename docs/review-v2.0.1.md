# MSL v2.0.1 final source audit and release gate

Reviewed integration baseline 6077e943ea6e00a7cab9ef77acd6eb9d8b1f6df6; accepted runtime baseline 174eaaf. All nine C# files, both HJSON files and project/launch settings inspected. Maintainer reported MSL 12/12 plus three common checks in joint 27/27, LMC safety 19/19, PEOC 33/33, LMC reset and final UI accepted. No independent compilation or profiling performed here.

| Area | Finding / disposition |
| --- | --- |
| Config and migration | Both scopes declare six float fields, identical bounds/steps/defaults. Existing SpeedAdjustment preserved; effective off-grid values rounded. Nonfinite local values neutralized; wire nonfinite rejected. |
| Native physics | Additive moveSpeed unchanged; signed positive factors for five new attributes. Jump speed native per-player boost; held-jump static scope uses finally and unload detaches both hooks. No IL patch or velocity overwrite. |
| Compatibility | Static jump values may interact with other hooks, jump boost depends on update order, non-native wings may bypass hooks. Keep accepted behavior; test dedicated server and differing player equipment/jump settings. No promise of independent final ratios. |
| Networking | Exact 25-byte payload, type and sender/active-player checks, six finite floats clamped; cache reset on initialize/disconnect. No per-tick packets. Local remote clients do not receive peers' settings; cooperative not anti-cheat. Native server config authorization is separate. Verify malformed packets and slot reuse in controlled test if not already covered. |
| UI | One pending member for text/buttons/native slider; invariant/current-culture parsing; finite check, bounds and tenths. Text formatting in update/draw allocates strings, but only in settings UI. Focus interactions and long drafts merit regression, not speculative rewrite. |
| Performance | Value-type snapshots, no explicit heap allocations on ordinary movement paths, repeated config lookups and six normalizations per hook; no profiler measurement. Do not introduce caching without evidence, as config updates must remain live. |
| Dependencies | Optional Mod.Call registration once at PostSetupContent; exceptions isolated, no modReferences/weakReferences. |
| Licensing | MIT retained; DragonLens and Calamity references document inspiration, no copied implementation claimed. |
| Resources | Ten PNG paths referenced; demo_2_zh and demo_3_en are identical blobs. Maintainer must confirm or replace the duplicate before final release. No images modified. |

No demonstrated release-blocking runtime defect from static inspection; retain the accepted runtime code. Open verification items are not reported as passed. See historical [development notes](v2-development.md) and [feature freeze](v2.0.1-feature-freeze.md).

## Final acceptance (pending)

- [ ] python docs/check-release.py and --final; resolve duplicate screenshot warning and visually inspect language/content/privacy.
- [ ] Build + Reload v2.0.1; no warnings or unexpected HJSON changes; actual package metadata, files and exclusions inspected.
- [ ] Six neutral/negative/positive values, endpoints, text/slider/step, old JSON, native and LMC restore defaults; both scopes.
- [ ] Host and dedicated server, independent local settings, mode switch, reconnect/slot reuse; controlled malformed/nonfinite packet checks; peers upgraded together.
- [ ] Calamity jump meter, held-jump independence, wings, mounts, combined effects; compare repeatable frame times if making performance claims.
- [ ] Clean Git and exact tested commit; tag/release and Workshop only after final acceptance.
