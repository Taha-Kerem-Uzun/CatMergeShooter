# Illustrated hub assets

The approved three-screen Cat Merge concept is the style reference. The first geometric hub implementation has been replaced with actual generated illustrated PNG art, not a screenshot overlay. Dynamic buttons, scores, level numbers, unlocks, inventory and existing functionality remain native Unity UI.

## Files and slices

- Assets/Art/UI/IllustratedHub/CozyAtlas.png — 16 sprites: Title, Play, Price, Tab, MiniCard, CozyCard, BigCard, RankRow, CurrentNode, DoneNode, LockedNode, Mascot, Shop, Trophy, Coins, ExtraShot.
- Assets/Art/UI/IllustratedHub/CozyIcons.png — 4 sprites: AimIcon, SwapIcon, NavPaw, Gear.
- Assets/Art/UI/IllustratedHub/CozyGarden.png — full portrait illustrated background.
- Assets/Resources/CozyHubArt.asset — shared bindings.
- ArtReports/IllustratedSlices.json and IllustratedIcons.json — reviewed source pixel bounds. Editor/IllustratedHubSetup.cs installs Sprite Multiple metadata, borders and resource bindings.
- Assets/Resources/Fonts/FredokaCozy.ttf — fixed weight 650 instance of Fredoka from the official Google Fonts repository. Original variable font and SIL OFL retained alongside. UI uses the actual font weight, without artificial bold.

Generated PNG bytes and alpha are preserved. Cropping is Unity sprite metadata only. Menu atlases retain full source resolution, read/write off, mipmaps off, alpha transparency on. There is no black-matte masking or destructive removal of source pixels. All original Desktop/cat_images artwork remains unchanged.

## Generation prompt set

Built-in image_gen was used in three generation calls. Reference for each: ArtReports/CozyHubConcept.png. Production specifications:

1. Transparent 4×4 UI sprite atlas. Exact cozy reference direction: warm cocoa outlines, cream peach pink, puffy beveled edges, handpainted kawaii game art. No text or numbers. Row 1: leaf-edged blank peach title plaque, coral Play button, green price button, cream navigation panel. Row 2: gold/cream card with cream cat, lavender card with orange cat, mint card with lavender cat, cream pink-bordered rank row with cat avatar. Row 3: current pink paw node with orange cat, completed mint paw with trophy, locked lavender paw with padlock, sleeping tabby cloud mascot. Row 4: cat shopping bag, gold trophy, coin stack, pink paw with blue plus badge. Isolated sprites with transparent gutters; crisp reusable artwork, no UI screenshot.
2. Portrait 9:16 background plate. Same illustrated cozy cat world; blush/peach conservatory, warm window, sage plants around edges, quiet cream-pink central 75% for native UI, warm wooden floor, soft cloud cushions, sleeping orange kitten lower left and lavender kitten lower right, yarn balls. No panels, text, buttons or numbers. No all-over translucent pink filter, photo or 3D render.
3. Transparent 2×2 helper/navigation atlas. Same outlined glossy 2D style. Top left pink dotted paw trajectory ending at crosshair; top right cream-orange cat with blue/lavender circular swap arrows; bottom left simple pink navigation paw without plus badge; bottom right cream gear button with cocoa cog. Four isolated icons, no words/numbers/checkerboard.

## Runtime binding

CozyFrontEnd / CozyHub now use generated frames, nodes, icons and background. Shop cards retain their cat corner proportions through sliced borders; labels and localized product prices are native text. Rank rows preserve avatar proportions. Curved cream path is native UI geometry beneath separately clickable illustrated level nodes. Gameplay helper buttons use the same artwork. The original gameplay cats, physics, campaign balance and currencies were not changed by this visual pass.

## Verification

- IllustratedHubTests validates 20 sprite bindings/import flags, the background and rounded font, then runs all 25 isolated CozyHubTests.
- CozyHubVisuals captures actual 720×1280 Unity frames under CozyHubReports: Map.png, Shop.png, Records.png, Helpers.png. Visual review includes live level numbers, card content placement, avatar ratio and bottom HUD.
- Source asset hashes and the real progression save remain unchanged. Backups are under Backups/BeforeIllustratedHub-*.
- Existing payment/online-service limitations are unchanged; see COZY_HUB.md.

Font upstream: https://github.com/google/fonts/tree/main/ofl/fredoka
