> Visual assets have been replaced by generated illustrated art; see ILLUSTRATED_ART.md.

# Cozy Hub integration — Android and iOS

MainMenu and LevelSelect now render the same live native uGUI hub. It recreates the layout and palette of ArtReports/CozyHubConcept.png using existing individually imported cat/menu sprites and native panels; the concept screenshot is reference art, not a flattened interactive screen.

## Implemented

- Kedi Yolu: all 400 existing levels in pages of six, winding path, current level, unlock gates, saved trophies, continue button. Existing settings, balances, safe area and covered scene transitions remain.
- Mağaza / Oyna / Sıralama navigation. Shop contains three consumable bundle definitions in CozyCatalog. Prices shown without a provider are clearly examples; purchase buttons are disabled.
- Rekorlarım: actual best scores recorded on future physics-level completion/failure, top five compared to each level's existing parScore. Existing saves contain no historical scores, so no old scores are invented. Friends/World explicitly show unavailable until a real provider is installed.
- Inventory is backward compatible with progression.json: extraShots, aimHelpers, rerolls, bestScores[400], fulfilledOrders. Existing currencies, cups, unlocks and audio settings remain. Existing files are not rewritten just by viewing the hub.
- In-game helpers work only in ReadyToAim and with owned inventory. Each extra-shot item grants one shot. Aim item enables a longer first-wall bounce hint for 30 game seconds; pause freezes its timer. Swap exchanges current and next cats without advancing the spawn bag. No item is consumed during flight, resolve, pause, result or covered transition. UI clicks do not fire the launcher.
- Verified order grants are transaction-id deduplicated. Failed save rolls back fulfillment; failed consumption does not apply the helper. Tests grant items only in isolated TestSave directories, never in the real save.

## Store catalog (both platforms, proposed IDs)

- catmerge.mini_paw: 500 coins, 3 shots, 2 aim items, 0 swaps. Example ₺49,99.
- catmerge.cozy_pack: 1500 coins, 10 shots, 5 aim items, 3 swaps. Example ₺129,99.
- catmerge.big_paw: 4000 coins, 25 shots, 10 aim items, 8 swaps. Example ₺249,99.

## Remaining live-service work

There is deliberately no fake checkout and no fictitious online ranking. **Unity IAP SDK is not installed, and concrete store / leaderboard SDK adapters have not been implemented.** Abstract provider contracts are supplied in CozyServices.cs. Android/iOS device builds, billing sandbox purchases and online ranking are not tested by Editor tests.

To implement production billing, first supply final Android application ID and iOS bundle ID, approved Google Play / App Store Connect consumable products, and a receipt-validation/account backend. Do not put store secrets in the client. Install Unity IAP v5, implement CozyStoreProvider in its own named MonoBehaviour file, persist it across scenes, load localized prices, and report Ready only after catalog fetch and validation service initialization. UI must refresh if readiness changes after the shop opens.

For each pending order: authenticate player, validate store receipt server-side, derive the canonical transaction identifier, securely grant on an authoritative account ledger, synchronize local inventory, then confirm the platform transaction. The supplied local FulfillVerifiedOrder is only a local prototype ledger; it does not replace server validation or protect against reinstall/tampering. It returns false both for duplicates and persistence failure: check the recorded transaction list to distinguish a previously persisted order before acknowledging. Never confirm a failed/unpersisted grant. Handle pending, deferred, cancelled, failed, resumed and duplicate callbacks. Consumables must synchronize from an account inventory on reinstall, rather than replaying all historical store orders.

For online comparison, choose a shared Android/iOS identity and leaderboard backend. Implement CozyLeaderboardProvider.Fetch and a server-validated score submission pipeline. Snapshot score/trophy metric and season rules consistently; friends need real social identity / consent. UI data must be delivered on Unity's main thread. Provider callbacks are ignored after tab/request changes.

Official IAP lifecycle references:
- https://docs.unity.com/en-us/iap/upgrade-to-iap-v5
- https://docs.unity.com/en-us/iap/purchases

## Validation

CozyHubTests.Run: isolated Play Mode tests for map locking/pagination, settings, shop, empty real scores, exact grants, duplicate rejection, persistence failure rollback, item effects/counts/guards, score storage and scene initialization. Results: CozyHubReports/Tests.PASS.txt.

CozyHubVisuals.Run: launches an isolated graphical session at 720×1280, writes Map.png / Shop.png / Records.png / Helpers.png under CozyHubReports, then exits its own Editor session. It copies the real save for preview and never changes it.

PhysicsTests.Run: existing campaign/physics regression, results under PhysicsReports. Scripts and real save backed up under Backups/BeforeCozyHub-* before changes.

