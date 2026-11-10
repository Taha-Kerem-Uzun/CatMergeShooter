# Harder, denser and faster campaign — 8 November 2026

- All 400 initial boards contain 36–38 cats (mean 37), up from 30–34.
- Total simulation capacity increases from 40 to 48 so pressure waves have headroom; initial-layout validator still caps starting cats at 40.
- Runtime shot allowance: 9 shots for levels 1–19, 8 shots from level 20; certified route stored in each level has 6 directions. A certificate is a winning route, not a proof of the globally shortest route.
- Miss threshold is two in the first five levels, then one. Existing first-level safeguard in PressureInsertion remains authoritative. Pressure is still driven by ineffective shots.
- Pressure warning .45 -> .32 seconds, drop .32 -> .25, insert .8 -> .6. Requested early/mid/late spawn counts 4/6/7 (the existing 31–120 band still uses 4).
- Game speed 1.2 -> 1.32, a 10% increase. Merge contact .2 -> .16, merge animation .14 -> .11, minimum resolve .3 -> .25, projectile flight timeout 1.6 -> 1.35.
- All level certificates regenerated against the new config. Yarn obstacles restored only on routes that still win in simulation.
- Album, room, currency and helper behavior unchanged.

Validation: all 400 generated routes and certificate fingerprints; yarn-route replay; actual gameplay wins sampled across early, middle and late campaign with tighter shot counts and at least four shots used. Device frame rate has not been measured in this change. APK is not rebuilt by this source update.
