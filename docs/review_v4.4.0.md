# MSL v4.4.0 release review / 发行审查

2026-12-14. Scope: MovementSpeedLimiter only. Baselines: RC1 b5dd9fe (author's 15/15 gameplay acceptance), RC2 8834d3a (footwear wording). The release candidate keeps the runtime C# sources unchanged. The checks below do not constitute another interactive playthrough or a new dedicated-server session.

## Code and behavior / 代码与行为

- Reviewed config loading and cloning, independent adjustments, the local packet reader and server control mode. The v3 payload contains the six effective adjustments and 24 signed tenths. Invalid size, opcode or independent value rejects the update. The server uses the sending player's index.
- Reviewed jump state restoration, wing time and rocket time, run speed, ordinary water, grappling hooks and the attack speed hooks. The rocket timer is scoped to the update. The wing cutoff clears transferred time after the update. Mounts and custom timers can bypass the ordinary movement paths.
- Reviewed whip inheritance, summon casting, attack-speed floors and building time conversion. Whip speed retains equipment bonuses and removes the MSL melee and summon contributions before applying the whip adjustment.
- Reviewed stats order and optional LMC/SBM integration. The first 76 IDs remain in order. Rows 77-81 include two class speeds, extra safe fall distance and two configured hook adjustments. The hook rows do not measure projectile velocity.

## Corrections / 修订

- Corrected both config scopes in both languages. Global sync and scaling apply to the six basic settings. A saved wing setting of -6.0 keeps wing time at zero even at 0% scale. The other 24 settings remain independent. Added three regression cases per scope.
- Updated the current bilingual catalog and consumer docs. Cross-checked the sibling v4.3.1 sources for LMC (24), OTC (44 including armor set effects and player layer rules), SBM (15) and EVS (47). With MSL (81), the total is 211. Earlier acceptance records retain their historical counts.
- Updated the README, Workshop, in-game text, compatibility page, release notes and both changelogs. Retained the original author introduction, links, art and bilingual section layout. Only the MSL entry changed in the collection listing.

## Evidence / 验证

| Check | Result |
| --- | --- |
| python docs/test_config_lifecycle.py | 89/89 |
| python docs/test_statistics_policy.py | 15 + 17 + 15 passed |
| python docs/test_normalize_text.py | 12/12 |
| python docs/check_release.py --final | PASS. A separate copy with a stale English catalog total failed as expected. |
| Workshop and collection UTF-8 sizes (LF) | 7318 and 7850 bytes |
| tModLoader build | 0 errors. Six existing CS1701 warnings for Newtonsoft.Json and System.Runtime 6/8. |
| Package inspection using tModLoader | 27 checks including checksum, identity, assets, bilingual HJSON, rich text, config round trips and LMC precision |
| Precision comparisons | 161 tenths and 160 half steps, plus 6104 LMC integer range and increment cases |
| Compiled class speed probes | Melee, ranged, magic, summon, whip and throwing passed |
| Mono.Cecil method comparison | 462 signatures and instruction sequences match RC1 and RC2. Package hashes can vary between builds. |

Candidate MovementSpeedLimiter.tmod SHA-256 (this build only)

    2d30d2c90effd701913a01240d04b36f4f7694a31303506ae6ce86a47b9a6dcb

The package and source checks are complete. GitHub release creation, Workshop publication and installation from the public listing are separate operations.
