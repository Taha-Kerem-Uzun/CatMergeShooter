# Cozy gameplay refresh — 7 November 2026

## Changes
- Normal aim stops at 2.25 cat diameters (about 2.07 world units), revealing direction rather than the target. No normal bounce preview. Timed aim assistance retains the long cast and bounce hint.
- All 400 campaign layouts regenerated with a 30–34 cat target, keeping the eight layout families, upper targets, deterministic queues and certified solution routes.
- Board moved down by 0.65 units to keep the pressure display clear of cat faces.
- Merge fireworks use inner/outer particle rings: 22–64 particles, 0.82–1.6 second lifetime, brighter/larger sparks and wider spread. Side effects scale with combo. Hard caps remain 64 particles per pooled system and 96 UI pieces.
- New repeatable paw streak: three consecutive shots that each produce at least one merge grant one free turbo. A miss resets unfinished charge. Earned turbo is retained until fired. Consuming it resets charge; successful turbo shots can start the next streak. No paid inventory is consumed and no progress/save schema changes.
- Paw meter positioned above the launcher previews. Existing turbo button toggles the earned shot.

## Validation
- Generated layouts must pass PhysicsPuzzleVerifier plus PhysicsLevelValidator for every level. Certificate fingerprints regenerated with each arrangement.
- CozyRefreshChecks runs actual game-winning routes on levels 1–8, 13, 40, 90, 121, 210, 360 and 400. Checks normal/helper aim lengths, streak reset/reward retention/recharge, runtime grants and enlarged fireworks.
- In-editor game screenshots used to inspect density and HUD placement.
- Existing VFX/aim test expectations updated for the requested larger bursts and shorter aim.
- Phone frame rate is not measured in this change. No new APK requested or produced.
