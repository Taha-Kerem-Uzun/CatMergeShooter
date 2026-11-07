# Tatlı koleksiyon

Six original illustrations created with built-in image_gen, in the established
blush pink, peach, cream and lavender palette. Sources are unchanged PNG files
in `Assets/Resources/Cosmetics`. The four cutouts retain generated alpha; the
two portrait backgrounds keep an open, quiet center for gameplay.

## Shop and ownership

Open **MAĞAZA → Tatlı koleksiyon**. Categories: Atış balonları, Figürler,
Arka planlar. Each has two permanent items with a large preview and an explicit
coin purchase confirmation. Owned items show SEÇ / SEÇİLİ. Defaults can be
restored separately per category. Existing helper bundles remain available.

Prices use earned game coins: Çilek Balonu 450, Ay Köpüğü 650, Fincan Patisi
550, Bulut Uykusu 700, Çiçekli Yuva 900, Lavanta Rüyası 1100.
This cosmetic catalog does not submit real-money platform transactions.

Ownership and three selections are additional CampaignSave fields. Existing
saves work without reset. Failed persistence restores the previous coins,
ownership and selection. Already-owned items cannot charge again. Unknown,
unowned, or cross-category selections are rejected. Missing art cannot charge.

## Gameplay

The selected bubble frames current and next previews, follows the actual
launched kitten, and disappears on landing to keep the board readable.
The kitten's existing color, expression and physics stay unchanged. No added
colliders, gameplay advantage, or altered launch/merge balance.

The selected figurine sits at the lower-right margin, above helper buttons;
it never intercepts aim input. It hides when results appear. The selected
background replaces the game camera's existing background, preserving cover
scaling and the default fallback. All selections apply on the next game load.

## Validation

`CozyCosmeticTests.Run` exercises all purchases, insufficient funds,
duplicate charges, persistence failure rollback, reload, category validation,
the actual confirmation UI, both gameplay themes, preview/launch/landing,
unchanged cat physics, and returning to defaults. It uses an isolated save.
Graphical runs save screenshots in `CosmeticReports`.

Prompt set and a duplicate of all six final PNGs are delivered under the
Codex workspace's `outputs/Cozy_Cosmetic_Collection`.

New cosmetic strings use an additive localization resource: Turkish, English,
Chinese, Spanish, German, Japanese and Uzbek translations. The other 39
languages use English fallback for these new strings; their existing game
translations are preserved. No saved language preference is changed.
