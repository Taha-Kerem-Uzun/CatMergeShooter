> Güncel yol, HD UI, kutlama ve baskı ayarları: SCROLL_CELEBRATION_POLISH.md. Aşağıdaki eski baskı değerleri bu güncellemeyle değiştirilmiştir.

# CatMergeShooter — cozy physics cat puzzle

Unity 6000.6.5f1. Continue the existing project in place. Source art in Desktop/cat_images is read-only: all 14 PNG copies remain byte-for-byte identical. No paid assets, third-party plugins, network analytics or new economy were added. Official bundled uGUI, 2D Sprite and ImageConversion modules are used.

## Play

Open MainMenu and enter Play Mode. PLAY continues at the highest unlocked level; LEVELS opens the existing 40-chapter/400-level flow; SETTINGS exposes independent Sound/Music toggles plus Home/Close. Native Canvas/Image/Button views use a 720x1280 safe-area design, aspect-preserving sprites and cover-cropped room art. Buttons press to .94, release through 1.02 and return to 1.

MainMenu and LevelSelect scenes have CozyFrontEnd components. UIManager still owns the gameplay HUD, pause and legacy fallback. The native victory owner/score/trophy/save logic is preserved. Next Level dispatches once, keeps the card visible during its short fade, then uses a persistent cozy cover until the next Game is initialized; raw shooting input stays locked during that cover.

## Art and alpha

ArtReports/SourceInventory.json records filenames, resolution, alpha, aspect, content, copy paths and usage. SourceManifest.tsv records all 14 source/copy SHA-256 hashes. MenuReactionSlices.tsv records 58 reaction rectangles and 14 menu rectangles. There are no extracted/cropped duplicate PNGs.

- Main cats: Cat_Level_01_Cream, 02_Peach, 03_Lavender, 04_Mint, 05_HeartPink, 06_CrownGold in Assets/Art/Cats; CatData references live in Assets/Resources/Cats.
- Reactions: five valid sheets are imported Multiple. Active cream/peach uses Sevimli Kedi Tepki Sprite’ları-1; lavender uses row 3 of Pastel Kedi İkonları Sprite Sayfası-2; mint/pink uses İki Sıralı Kawaii Kedi Çıkartmaları-1. Two valid variant sheets remain available but are not active mappings.
- Pastel Kedi İfadeleri Seti-2 has an opaque baked checkerboard. It is an inactive reference, not a transparent asset.
- Pastel Kedi Birleştirme Oyun Paketi is fully opaque with a black matte. The original pixels remain unchanged. Thirteen SpriteExteriorMesh assets describe only the exterior silhouette; SpriteExteriorClip applies them through a native uGUI mesh effect. Interior black text/lines remain. These assets are not falsely declared to have alpha. When manually placing one of these menu/icon sprites in a new Image, use CozyUI.Image or attach SpriteExteriorClip. The room crop is a regular opaque background.
- Existing transparent result banners/card/next/retry/pause are retained. New pack trophy, coin, home and settings icons are connected. Heart/paw decorate the front end; Sound On/Off also serve the labeled Music toggle because no separate music icon was supplied.

Menu/Buttons/Icons/Results/Backgrounds folders contain native sprite metadata sharing source textures. Main cats are Single, centered, PPU1024, max1024, bilinear, alpha enabled, mipmaps/read-write off and normal compression. Reaction sheets preserve native 1774x887 at max2048; their individual cells are roughly 300-355 pixels wide. The shared menu texture is max2048; its icon regions are roughly 170-200 pixels. Runtime read/write is disabled.

## Cat expressions and physics

CatData supports idleSprite, surprisedSprite, squishSprite, dizzySprite, happySprite and comboSprite. Missing states fall back to Idle. L6 has no supplied reaction sheet and explicitly uses idle for all five expressions; its visual squash still works. Five real expression mappings per level exist for L1-L5. ReactionSpriteFit data normalizes body centers/radii per frame.

CatVisualController changes only the Cat Visual child. Rigidbody2D/CircleCollider2D stay on the existing PhysicsCat root. All levels retain diameter .92 (radius .46), masses 1/1.1/1.22/1.36/1.52/1.7 and the existing shooter/contact solver. Idle collider-to-visual-body fit is .90. Small impacts squash only, medium impacts show surprised, strong impacts dizzy; reserved merge cats show happy, upgrades in x2+ show combo. CatReactionBalance.asset controls thresholds 3/9, times .22/.15/.35/.22/.4 seconds and squash .085. Root/collider/mass do not change during reactions.

Same-level circle-contact BFS, compact BestThree and .20-second low-speed contact confirmation remain. Exactly three are reserved, physics-disabled during the .14-second merge animation and upgraded at center of mass; unrelated bodies keep simulating. EntireContactGroup remains an explicit alternative. Local attraction closes only tiny gaps, never grid positions. The legacy hex/grid code is retained but bypassed by active physical levels.

## Final pressure rule

Only ineffective shots advance PressureCounter. A successful merge neither increments nor resets an accumulated counter. At threshold: input lock -> .45-second warning/NEXT ROW pulse -> controlled board descent -> top insertion -> physics/chain settle -> confirmed danger -> goal/shot-budget check -> next turn. Counter resets only when the pressure event starts. Per-level pressureShotsThreshold is authoritative; the old missesPerPressureEvent API is a compatibility alias.

- Level 1: pressure disabled (threshold 4 if enabled for a special override).
- Levels 2-180: threshold 3 (81-180 intentionally uses the gentler permitted value).
- Levels 181-400: threshold 2.
- Default partial counts: 1-30 add 2, 31-120 add 3, 121-220 add 4, 221-400 add 5, clamped to the 40-body cap.

pressureDropDistance=.69 world units (about .75 of a .92-diameter cat), pressureDropDuration=.32 sec. Existing BoardActive bodies use smooth Rigidbody2D.MovePosition and remain dynamic; collisions may limit the exact displacement. Merge detection is suspended only during controlled insertion. New cats start in TopSpawnZone, descend kinematically for .8 sec and become dynamic; normal physics then reacts. Separately seeded weighted bag/pity and bounded deferred draws discourage accidental triples without discarding quotas. Optional per-level row patterns include left/center/right, alternating/scattered, NearMatching and special PressureWall. Art refresh does not overwrite later hand-tuned pressure/level overrides: the initial policy migration is marked in ProjectSettings/CozyArtImportState.json.

## Danger, aim, combo and layout

Projectile role cannot fail danger. Bottom exit Y=-7.3 recycles the cat and loses the shot; a returned projectile resting below the admission line is also recycled. Only BoardActive cats can confirm danger: whole-board settling first, bottom at/below -4.6, speed <=.16, continuous .5 seconds; movement resets confirmation. Valid failures are OutOfShots and SETTLED_BOARD_CROSSED_DANGER_LINE.

Aim uses the real circle cast to its first collider. One separate post-bounce hint is capped at 1.1 cat diameters (config clamp .75-1.5), clipped earlier by a nearby collider. No second bounce or full landing path. Main opacity .65; hint .30.

Each shot increments TurnId and resets combo. All merges in that resolution, including independent clusters, count x1/x2/x3. Scores multiply source merge score by 1/1.5/2/2.5/3 cap. x2 sparkles, x3 side confetti/sparkles and gentle punch, x4 fireworks, x5+ more celebration/BIG COMBO. Eight pooled ParticleSystems reuse the existing three VFX prefab types, each capped at 32 particles. AudioManager Combo2/Combo3/ComboBig hooks remain null-safe.

Goal satisfaction never freezes an unfinished chain. Score/maximum combo and physics finish before trophy/result presentation. Current preview diameter is 1.12, Next ratio .70; physical fired cats remain .92. Gameplay camera Y offset .6 recenters the board view without changing launcher or puzzle coordinates. Compact objective text/check, readable Level/Score/Shots, transient first-use tips and pressure pips avoid covering cats.

## Levels, progression and saves

The existing 400 levels/40 chapters, unlocks, bag profiles, difficulty metadata and level generator remain. All 400 thresholds and certificates were updated/reverified under the final pressure rules; board arrangements are preserved. Only Level 9's score child was softened from 1200 to 1050. First-ten verified routes: 1/3/5/3/5/5/6/6/6/5 shots. These are demonstrated routes, not proofs of globally shortest solutions. OpeningPotential and sampled real-physics search reject obvious/sampleable one-shot normal levels. Duration/action estimates remain design heuristics, not timers or measured player data.

PhysicsBalance.asset contains existing launch/damping/mass/settle settings plus pressure/drop/danger/aim/preview/camera/combo controls. Material or physics setting changes require re-verification. Reaction timing uses its separate Resources/CatReactionBalance.asset. CatData holds all sprite mappings; runtime has no filename-based sprite mapping.

CampaignProgress keeps version-2 migration, best trophies (never downgraded), total trophies, highestUnlocked, attempts and idempotent coin entitlement ledger. Independent soundEnabled/musicEnabled fields migrate to true through audioSettingsVersion and save in the same progression file. Existing coins/unlocks/trophies are not reset. Music/SFX clips are optional; no audio files were supplied. Editor save is LocalData/progression.json; mobile uses persistentDataPath/LocalData. Test suites use isolated storage; visual QA copies to MenuPolishReports/VisualSave and must be stopped before normal play.

## Validation and limits

- MenuReactionSetup.Install: source copies, Multiple imports/mappings, native menu scenes and persistent exterior meshes. The initial pressure migration runs once; future art imports preserve customized level policy.
- MenuCampaignVerifier.Run: replay existing physical routes first, bounded re-search only where needed; save new certificates/par values.
- MenuPolishTests.Run (also TurnLoopTests.Run): 1362 checks for menus/settings/economy preservation, all expressions/timers/root physics, real collision/merge/combo hooks, 3-shot pressure/drop, projectile/settled danger, short aim, single-dispatch covered transition and 400 structural certificates.
- PhysicsTests.Run: 939 checks, all 400 real Physics2D replays, ten live Game levels, native 1/2/3-cup result/next/retry/home, input lock/pause, combo reset, pressure danger, out-of-shots, legacy migration and coin idempotence.
- MenuPolishAudit.Run: 14 source/copy hashes, six cat mappings/import settings, 13 exterior mesh payloads, all prefabs/four scenes, missing-script checks and 400 certificate hashes.
- MenuVisualQA.Run: graphical Editor only, isolated save for manual visual checks; stop Play Mode to restore normal storage. MainMenu/Settings/Sound Off/LevelSelect/gameplay/dizzy/result/covered Next Level were visually checked.

Final active cats/current/next/menu/result visuals use real assets. The old white circle remains for legacy fallback and lightweight effects; native rounded UI panels are deliberate code-generated controls, not cat placeholders. The opaque checkerboard reference and unused reaction variants are not active visuals. L6 expression art and separate music/close-icon/audio assets are absent and use the documented fallbacks/native controls. Android/device safe-area/performance and human difficulty/completion-time calibration remain to be measured; fixed timestep does not guarantee bitwise-identical physics across devices. Backups/BeforeMenuReactions-* preserves the pre-change project and real save.

