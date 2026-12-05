# Movement Speed Limiter v2.0.1 final source audit and release gate

Reviewed integration baseline 6077e943ea6e00a7cab9ef77acd6eb9d8b1f6df6; accepted runtime baseline 174eaaf. All nine C# files, both HJSON files and project/launch settings inspected. We reported Movement Speed Limiter 12/12 plus three common checks in joint 27/27, [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) safety 19/19, [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) 33/33, [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) reset and final UI accepted. No independent compilation or profiling performed here.

| Area | Finding / disposition |
| --- | --- |
| Config and migration | Both scopes declare six float fields, identical bounds/steps/defaults. Existing SpeedAdjustment preserved; effective off-grid values rounded. Nonfinite local values neutralized; wire nonfinite rejected. |
| Native physics | Additive moveSpeed unchanged; signed positive factors for five new attributes. Jump speed native per-player boost; held-jump static scope uses finally and unload detaches both hooks. No IL patch or velocity overwrite. |
| Compatibility | Static jump values may interact with other hooks, jump boost depends on update order, non-native wings may bypass hooks. Keep accepted behavior; test dedicated server and differing player equipment/jump settings. No promise of independent final ratios. |
| Networking | Exact 25-byte payload, type and sender/active-player checks, six finite floats clamped; cache reset on initialize/disconnect. No per-tick packets. Local remote clients do not receive peers' settings; cooperative not anti-cheat. Native server config authorization is separate. Verify malformed packets and slot reuse in controlled test if not already covered. |
| UI | One pending member for text/buttons/native slider; invariant/current-culture parsing; finite check, bounds and tenths. Text formatting in update/draw allocates strings, but only in settings UI. Focus interactions and long drafts merit regression, not speculative rewrite. |
| Performance | Value-type snapshots, no explicit heap allocations on ordinary movement paths, repeated config lookups and six normalizations per hook; no profiler measurement. Do not introduce caching without evidence, as config updates must remain live. |
| Dependencies | Optional Mod.Call registration once at PostSetupContent; exceptions isolated, no modReferences/weakReferences. |
| Licensing | MIT retained; [DragonLens](https://steamcommunity.com/sharedfiles/filedetails/?id=2939737748) and [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) references document inspiration, no copied implementation claimed. |
| Resources | Ten PNG paths referenced; we corrected the duplicate demo_zh_2.png at 41870b3 and accepted all visual/resource checks. No images modified by this documentation pass. |

No demonstrated release-blocking runtime defect from static inspection; retain the accepted runtime code. Open verification items are not reported as passed. See historical [development notes](development_v2.md) and [feature freeze](validation_feature_freeze_v2.0.1.md).

## Final acceptance (our reported 27/27)

- [x] python docs/check_release.py and --final; duplicate screenshot resolved and screenshot language/content/clarity accepted.
- [x] Build + Reload v2.0.1; no warnings or unexpected HJSON changes; actual package metadata, files and exclusions inspected.
- [x] Six neutral/negative/positive values, endpoints, text/slider/step, old JSON, native and [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) restore defaults; both scopes.
- [x] Host and dedicated server, independent local settings, mode switch, reconnect/slot reuse; controlled malformed/nonfinite packet checks; peers upgraded together.
- [x] [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) jump meter, held-jump independence, wings, mounts, combined effects; large modpack showed no noticeable new performance problem; no measured frame-time benchmark claimed.
- [x] Clean Git at accepted source baseline. Tag/release and Workshop publication remain pending series integration.

## Accepted release-candidate baseline

Our final validation: **27/27**, after the corrected screenshots were pushed at `41870b3dc483bec6535365b3477518918a39dbb5` (8/8 repository and release resources; 6/6 build and package; 13/13 compatibility regression). Both Python checks, Build + Reload, v2.0.1 package/exclusions, old config migration, both [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) filter modes and reset, server/local modes, dedicated-server/reconnect/slot reuse, controlled invalid packets, [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) movement, large modpack observations, clean logs and Git were accepted. Subsequent changes are documentation/typography only. No measured profiling or independent runtime tests were performed in this review. Rebuild the final package after the text resource update so its changelog matches the release text. Final publication remains on hold.

## Series link and joint regression gate

We confirmed all individual RC checks including the previously unchecked Movement Speed Limiter integration item in [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384). Final combined gate remains pending; see [joint regression](validation_joint_release.md). This pass changes documentation and packaged text resources only. Rebuild the packages before final publication.

## Final text and tooltip acceptance

We completed 31/31 joint checks and 14/14 tooltip/publication checks at `f5937c56a6b25125495bbf914fc14d9bbe8678f6`. The subsequent document-only pass leaves all accepted C# and HJSON unchanged. See [joint release validation](validation_joint_release.md). Rebuild the package for final text and retain the tested runtime baseline.
