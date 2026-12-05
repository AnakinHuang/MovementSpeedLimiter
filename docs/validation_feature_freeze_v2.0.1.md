# v2.0.1 series integration - feature freeze

2026-12-04. Accepted baseline: `174eaaf770b6fa0c534ba6e94bbc9a61554607a9`.

Movement Speed Limiter v2.0.0 174eaaf: we reported all 12 Movement Speed Limiter checks and 3 common checks in the 27/27 combined regression, including clean build, six ranges and steps, legacy speed, jump speed/meter, independent height, negative and endpoint behavior, zero defaults, multiplayer and tooltips. Earlier native UI and gameplay reported working. No new feature changes. Further review and release assets, metadata, and package verification are pending.

These are our reported results, not independent runtime/profiler tests. This integration branch preserves the accepted gameplay/UI implementation and version metadata for now. Final target is v2.0.1 across Movement Speed Limiter, [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) and [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669), at our request. Do not merge or publish until the cross-repository review, updated assets, documentation and final package checks are accepted. Any defect fix must be isolated and retested. Published main, tags and Steam IDs remain unchanged.

## Final Movement Speed Limiter release candidate

We reported 27/27 final release checks on `41870b3dc483bec6535365b3477518918a39dbb5`, after correcting the duplicate screenshot. Runtime sources, HJSON and artwork are frozen. Version 2.0.1 is accepted for series integration; only release text and typography refinements follow. Do not merge, tag or publish until coordinated series publication. See [final review](review_v2.0.1.md).

## Final acceptance

We passed the joint regression (31/31) and tooltip/publication checks (14/14). Final text-only polish follows; runtime and localization are frozen. Rebuild the final package before publication. See [joint release validation](validation_joint_release.md).
