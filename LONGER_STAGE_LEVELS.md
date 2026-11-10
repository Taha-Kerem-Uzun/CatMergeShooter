# Longer staged levels — 8 November 2026

This update supersedes the reduced 8/9-shot runtime budget in HARDER_DENSER_FASTER.md.

- Levels 1–19 have 2 target stages and 18 starting shots. Levels 20–400 have 3 target stages and 24 starting shots.
- Each stage uses a different already-certified 36–38-cat layout from the same campaign region. Later stages use nearby levels; late-campaign indexing reverses rather than wrapping to easy early levels.
- All stage goals must be completed. A stage transition keeps cumulative score, remaining shots, turbo state and the single-use brush state. It installs fresh cats, updates the queue and displayed targets, and resets stage-specific progress and pressure.
- Stage transitions have a short half-second game-time beat. No intermediate trophy, coin reward or level unlock is issued.
- Score objectives count only points earned in their own stage. The HUD shows stage position alongside the level number.
- Runtime level data is cloned. Campaign assets and certified single-stage authoring data are not mutated. Result metrics aggregate the stages actually loaded, with the complete level shot budget; rewards retain the original selected level identity.
- The recent 36–38-cat density, faster physics pacing, yarn obstacles and visual assets are retained.

Validation: complete live staged wins on levels 1, 5, 13, 20, 40, 121, 400; observed winning routes used 10–18 shots. Tests verify shared shot consumption, intermediate non-victory, zero intermediate coin awards, reset stage goals, original level identity and unchanged campaign assets. Final focused check covers stage-completing turbo charge and analytics initialization after the full shot budget is configured.

Unity source update only; existing APK does not contain this update.
