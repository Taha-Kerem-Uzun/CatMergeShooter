# Cozy cat home artwork

Generated with the built-in imagegen tool. Original generated files are retained under the Codex generated-images directory; Unity consumes the copied PNGs in Assets/Resources.

## Final prompt — room backdrop
Create a production game asset: a cozy kawaii cat room backdrop, wide landscape 3:2 composition. Warm hand-painted 2D mobile game illustration with crisp soft caramel outlines, peach pink curtains, cream plaster, honey wood floor, mint leaves and small pink flowers. Sunlit window at back, tiny paw fairy lights around ceiling, low shelves at far edges. Match a fluffy pastel kitten puzzle game. Room is EMPTY of all animals and purchasable furnishings: no cats, no cushion, no food bowl, no scratching tree. Keep entire central floor and foreground spacious and empty for separate interactive sprites. Slightly front-facing room view, wall upper 55%, wooden floor lower45%. Cozy warm daylight, charming polished storybook illustration, no photorealism, no writing, no logos, no UI, no black background. Full bleed scene, opaque.

## Final prompt — transparent sprite sheet
Production 2D mobile game sprite sheet, TRANSPARENT alpha background, square canvas split into precise 3 columns by 2 rows of equal square cells. One separate object centered in each cell, generous clear padding, no object crosses a cell. Top-left: plump lavender and peach gingham cat cushion with frilly cream edge and small pink bow, front 3/4 view. Top-middle: mint ceramic cat food bowl with pink paw emblem and few golden kibble pieces, front3/4. Top-right: cute honey wood cat scratching tree, sisal column, lavender padded perch and tiny hanging pink ball, full tree visible. Bottom-left: single chunky lavender yarn ball with woven strands and small loose tail, roughly circular silhouette. Bottom-middle: small pink and cream pet grooming brush with wooden handle and mint bristles, diagonal icon. Bottom-right: ornate rounded cream collectible card frame, peach piping, tiny paw ornament at top, blank open cream center with room for separate cat image at top half and text at lower half. Consistent warm hand-painted kawaii game art, soft caramel outlines, pastel lavender mint peach buttercream, polished readable silhouettes. NO animals, NO text, NO labels, NO ground plane, NO shadows outside object silhouettes, NO checkerboard baked in, NO black matte. Real transparent background all around separate sprites.

## Unity assets
- Assets/Resources/CozyCatRoom.png — room backdrop.
- Assets/Resources/CozyHomeSprites.png — six alpha-preserving sprites: Cushion, Bowl, ScratchTree, Yarn, Brush, AlbumCard. The texture is sliced through Unity sprite metadata, without modifying generated pixels.
- Assets/Scripts/UI/CozyHomeArt.cs — resource lookup.
- Album uses 3 columns / 2 rows, with live text and existing cat sprites.
- Owned room furnishings alone are displayed; purchases and saves retain existing behavior.
- Yarn obstacle collision and damage logic unchanged; only the visual is replaced.

## Verification
Unity import validates alpha and all six sprite names. In-editor screenshots verify album, empty room, decorated room, yarn and brush. Test storage is isolated from player saves and the language preference is restored.
