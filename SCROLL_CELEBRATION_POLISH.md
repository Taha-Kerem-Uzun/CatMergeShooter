# Scrollable road, HD controls and pre-result celebration

## Player-facing changes

- Kedi Yolu is one continuous, vertically scrollable road covering all 400 levels. Touch dragging and mouse wheel both work; previous levels retain their best cups and remain replayable. Future levels stay locked. A return-to-current-level button recenters the road.
- The road virtualizes its markers: only 12 reusable buttons plus one road graphic exist, rather than 400 full button hierarchies. RectMask2D clips the viewport; the road draws only the visible curve window.
- Header/Play art is now sourced from 1502px / 1401px-wide sprites. The pause card has its own 1254px PNG. Pixel-perfect canvases, uncompressed source textures, normal bilinear filtering without mipmaps, native live lettering and sliced secondary controls improve clarity.
- “MİNİK BİR MOLA” is centered horizontally inside the cream body of the card, below the ears. Its body text and controls retain separate readable spacing.
- A won level first shows a 2.6-second celebration with all six actual cat sprites, gentle hops, small rotations and warm sparkles. “BAŞARDIN!” explicitly communicates success. Cups and result navigation remain hidden until that celebration finishes, then the existing result sequence runs. Gameplay and helper input stay locked during the win phase; progress/rewards keep their existing save semantics.
- Score popups use 32px Fredoka lettering at the 720px design size, a warm cream outline and deep cocoa fill. They stay for 1.1 seconds, hold opacity before fading, and offset nearby messages to reduce overlap. Popups do not draw over pause, loss, celebration or result screens.
- Actual in-game cat drawings and their reactions are 6.5% larger through CatReactionBalance.visualSizeMultiplier=1.065. CatVisualController scales only the visual child. The original .92 physical diameter, .46 radius, masses and launcher position remain. This avoids initial collider penetration while preserving the requested larger appearance. Current/next nests and label clearance were enlarged accordingly.

## More frequent/fuller incoming rows

- Level 1: pressure disabled.
- Levels 2–5: threshold 3 ineffective shots.
- Levels 6–400: threshold 2 ineffective shots.
- Incoming count: levels 1–30 = 3, 31–120 = 4, 121–220 = 5, 221–400 = 6. Level 1 remains disabled despite the shared count function.
- Every active range therefore adds one cat per pressure event. Existing merge-holds-counter behavior, controlled drop, settle-before-fail logic and 40-cat cap remain.

The first physical-size prototype (.98 diameter) was replaced by visual-only growth after repeated contact replays exposed unstable initial overlaps. Original layouts/objectives were restored from the pre-task backup before the final policy verification. Final certificates are regenerated against the unchanged physical diameter and the new pressure policy. No goal was reduced to obtain a pass.

## Generated assets and prompt set

Built-in image_gen created two new images, using ArtReports/CozyHubConcept.png and the prior illustrated atlases as style references:

1. HDControls.png — one high-resolution transparent sheet with exactly two full-width sprites. Top: blank peach wooden header, cocoa outline, cream piping, tiny embossed paws and sage leaves at the extreme edges. Bottom: blank glossy coral/peach Play button, cocoa contour, cream double piping, restrained highlights and paw embossing. Prompt required 1250+ pixel-wide sprites, generous gutters, no lettering/numbers, no opaque background/checkerboard, crisp handpainted 2D edges and the same cozy palette.
2. HDPauseCard.png — one 1024px-or-larger transparent cream pause card with cocoa/peach contours, two small cat ears near the top and a large empty body with enough blank header space below the ears. Prompt required a front view, crisp tactile 2D edges, no words/buttons/icons/faces, no background or large glow halo.

Project files: Assets/Art/UI/HDPolish/HDControls.png, HDPauseCard.png; Assets/Resources/CozyHDArt.asset; ArtReports/HDControlsSlices.json. Original generated PNG bytes/alpha are preserved. Sprite extraction is metadata only. CozyHubArt / CozyPlayArt select HD replacements by name while retaining the older asset references as fallbacks.

## Validation and inspection

- MenuCampaignVerifier.Run verifies all 400 routes under the final pressure policy and updates certificates. MenuPolishReports/Campaign.txt records each route cost.
- PhysicsTests.Run replays all 400 real Physics2D routes plus live games, progression, input lock, cup tiers, celebration/result readiness, Next/Retry/Home and danger/out-of-shots cases. The one-column synthetic pressure fixture uses one incoming cat; actual 3/4/5/6 production counts are tested separately.
- ScrollPolishVisuals.Run verifies real ScrollRect drag/wheel events, old/future level access, the bounded marker pool, HD source density, the centered pause title, visual-size multiplier and physical radius, six-cat celebration and delayed cups, and all pressure thresholds/counts. It uses an isolated copied save.
- Captures under CozyHubReports: ScrollCurrent.png, ScrollDragged.png, ScrollPast.png, ScrollFuture.png, BiggerCats.png, CenteredPause.png, ReadablePoints.png, WinCatCelebration.png, CupsAfterCelebration.png.
- Logs: ScrollCampaignVerify.log, ScrollPhysicsRegression.log, ScrollPolishVisuals.log. Source PNG checksums and the real progression save remain unchanged. Pre-task backup: Backups/BeforeScrollCelebration-*.

The current scope remains local gameplay/UI. Real store checkout and online rankings retain their previous connection status.

Final validation: 940 physics/live-game checks, 30 hub/helper checks, and 33 scroll/visual/celebration checks passed. All 400 certificate replays passed. Actual miss-triggered row tests confirmed 3/4/5/6 incoming cats at levels 6/31/121/221; the saved player progression checksum remained unchanged.
