# Cozy active-gameplay art integration

The cat-launching screen now shares the hub's cream, peach, blush, lavender and cocoa palette. The old white IMGUI status bar and raw pause/retry panels are replaced by actual illustrated sprites and live native uGUI. Existing cat visuals, collision shapes, launch positions, level data and economy are preserved.

## Art and generation

Built-in image_gen generated two project-bound images, using ArtReports/CozyHubConcept.png and the illustrated hub art as references:

- Assets/Art/UI/GameplayCozy/GameplayNook.png: portrait shooting nook, warm ivory quiet central playfield, peach wood rails, edge greenery, string fairy lights and soft plush cushions/carpet at the bottom. Prompt constraints: no cats, no UI/text, no big furniture behind pieces, no busy central patterns, no photographic/3D style and no pink wash overlay. The central 80% stays clear for cat silhouettes and the live aim trajectory.
- Assets/Art/UI/GameplayCozy/GameplayAtlas.png: transparent illustrated sheet with nine isolated text-free assets: Counter, Goal, Pause, LaunchNest, NextNest, PressureStrip, HelperTray, Sparkle and Modal. Prompt style: matching handpainted glossy 2D cream/peach/blush, cocoa outlines, plump sculpted highlights, transparent gutters, reusable sprites. Counters/goal/pressure/tray are blank for live native text; pink/lavender nests are empty for the existing live cat previews; modal has cat ears.

Original generated PNG bytes/alpha are preserved. Sprite extraction uses inspected rectangles in ArtReports/GameplaySlices.json, not raster edits. GameplayArtSetup.Run installs Sprite Multiple metadata, nine resource bindings, the background and the theme. Goal plaque uses a sliced border and scale derived from its height, so the heart keeps its aspect. Importers use 2048 maximum resolution, no mipmaps, read/write off and genuine source alpha for the atlas.

Assets/Resources/CozyPlayArt.asset contains the new bindings. Assets/Resources/CozyVisualTheme.asset references the new playfield at full opacity. The menus keep their own garden background.

## Runtime behavior

- CozyGameHUD shows real level number, score, shots, objective/progress, objective completion, pressure threshold/counter, transient guidance and resolving state. It follows the safe area and uses the existing Fredoka font.
- Native Pause/Resume preserves state and time scale; retry/home use existing scene transitions. Wins continue through the existing AssetVictoryCanvas and chain-finish logic.
- CozyPlayStage places the generated pink/lavender nests behind the existing current/next cat previews. Labels follow their world position. The decorative objects have no colliders or Rigidbody2D components.
- Original debug wall rectangles are hidden for active gameplay. Warm thin edge markers, a subtle stitched danger marker and two tiny corner sparkles replace them. Physical wall colliders remain unchanged.
- CozyHelperHUD uses the generated tray art and existing inventory/helper icons. Consuming helpers and pointer guards use the existing implementation.
- Raw IMGUI gameplay decoration is suppressed only when the native HUD has successfully initialized; existing result fallback remains available.

PressureStrip is retained as a reusable art option. Live pressure indicators are generated per actual threshold (2/3/4) so the UI does not incorrectly imply a fixed three-shot rule.

## Verification and previews

- GameplayArtTests.Run validates the nine sprites, import flags and theme, then runs the isolated hub/helper suite with additional native HUD initialization, nest binding, Pause/Resume and unchanged physics-scale checks.
- PhysicsTests.Run replays all 400 physics routes and ten live game levels using isolated saves.
- GameplayArtVisuals.Run creates actual 720×1280 Unity captures: CozyHubReports/GameplayReady.png, GameplayShot.png, GameplayPressure.png, GameplayPause.png and GameplayRetry.png. It copies the real save to GameplayVisualSave and does not modify the real save.
- Backup: Backups/BeforeGameplayArt-* contains scripts, resource assets and LocalData from before this pass. Original Desktop/cat_images files are unchanged.

This is a visual pass. Online rankings and real store checkout retain their previous integration status documented in COZY_HUB.md.
