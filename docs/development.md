# Development and release

Use tModLoader 1.4.4 ModSources and its generated targets. Build + Reload locally. Keep runtime code frozen unless a reproducible defect is found. Run `python docs/check-release.py` and `python docs/check-release.py --final`; inspect the actual .tmod separately. See [review](review-v2.0.1.md), [development history](v2-development.md) and [feature freeze](v2.0.1-feature-freeze.md). Publish the matching tested tag and binary, update the existing Workshop item, then verify subscription. Collection links are finalized after all three releases.

We accepted Movement Speed Limiter v2.0.1 on 41870b3 (27/27). Use the [historical release-note archive](releases/README.md) for metadata maintenance; never move a published tag or replace a historical binary to change its notes.
