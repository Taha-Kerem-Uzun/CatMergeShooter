# Result clarity, visual goals and cozy merge fireworks

## Result presentation

AssetVictoryCanvas renders GREAT!, PERFECT! and the one-cup heading with the live FredokaCozy font instead of enlarging low-resolution words from the old PNG sheet. The blank illustrated title plaque remains artwork; its lettering is native text. Pixel-perfect canvas alignment and a small warm text shadow keep edges readable.

The cup row uses the clean, uncompressed, alpha Trophy sprite from CozyHubArt. Only earned cups are drawn, centered as a group, at full white tint. No dark empty slots, brown silhouettes or gray duplicate cups sit behind them. The old panel with baked trophy silhouettes is replaced by the blank cozy modal card, and the dark result backdrop is replaced by the bright gameplay nook. The coin icon also uses the clean illustrated coin sprite.

The existing 1/2/3-cup calculation, timings, rewards, animation gating and Next/Home/Replay callbacks remain. DisplayedBanner retains the legacy result-tier source identifier for existing consumers; BannerText identifies the actual live heading. No source PNG has been altered.

## Actual cat requirements

CozyGoalRow reads the current LevelGoal. Cat creation/merge requirements show the correct CatData.Idle sprite and live current/required count. MultiGoal shows every condition separately. Score, combo and blocker conditions retain their original meanings and are shown with corresponding labels/icons rather than inventing cat targets. Completing a requirement turns its count green. Campaign conditions and progress are never rewritten by this component.

## Tiny fireworks

ComboFeedback retains the existing eight pooled particle emitters and 32-particle limit per emitter. Every normal physics merge now produces a small local radial burst; combos grow gently:

- Normal: 9 particles, up to 0.42 seconds.
- x2: 14 particles, up to 0.50 seconds.
- x3: 18 particles, up to 0.55 seconds.
- x4: 22 particles, up to 0.60 seconds.
- x5+: 26 particles, up to 0.64 seconds.

Pastel gold, peach/pink, lavender and mint dots with short 0.13-second trails fade smoothly. Bursts start around the merging cat's perimeter, rather than over its eyes. Each event stays near its merge position; there are no fixed off-board or screen-wide explosions. The old expanding physics flash is skipped when ComboFeedback owns the celebration. Combo labels, points, score multipliers and sounds keep their existing rules. Camera shake is smaller and preserves the camera origin.

An independent System.Random and explicit particle seeds preserve gameplay RNG. Particle time follows game time, so pausing freezes the effects. Busy emitters are cleared/reused rather than allocating an unbounded number of systems; the hard active-particle budget is 256.

## Validation and captures

- ResultClarityVisuals.Run: actual cat/count rendering, 1/2/3 result tiers, live headings, clean cup visibility, Next dispatch and MultiGoal preservation. Captures: CozyHubReports/ResultComplete.png, ResultGreat.png, ResultPerfect.png, CatGoalSingle.png, CatGoalThree.png and CatGoalMulti.png.
- CozyFireworksVisuals.Run: normal/x2–x5 scaling, short fade, local particle position, pause, RNG preservation, stress limits and a real Physics2D contact merge. Captures: CozyHubReports/CozyFireworkX1.png through CozyFireworkX5.png. Synthetic bursts in those visual fixtures do not add score to the real save.
- PhysicsTests.Run: existing real-physics/campaign/result regression with isolated storage. Reports are under PhysicsReports; run logs are ClarityFireworksRegression.log, ResultClarity.log and CozyFireworks.log.
- Real LocalData and original Desktop/cat_images files remain intact. Backups: BeforeResultClarity-* and BeforeCozyFireworks-*.
