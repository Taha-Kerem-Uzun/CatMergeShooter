# Country prices and dual cosmetic purchases

## Implemented in the game

All three helper packs and six cosmetic products use one price resolver.
An initialized `CozyStoreProvider` supplies its exact storefront-formatted
price string. UI language never selects the currency or converts the price.
Changing language preserves the store quote. Price labels refresh while the
shop is open. An unavailable live product never gets an example price as a
replacement, and a missing/blank store price cannot start checkout.

Cosmetics keep the original earned-coin option. Each unowned item also has
a cash price and a separate store confirmation button in its large preview.
Coin amounts are formatted with the chosen UI language. Money price strings
are shown exactly as delivered by the store. Owned cosmetics show selection
controls; they cannot trigger another cash checkout.

One pending cash request blocks competing coin purchases and repeat checkout
requests. Cancellation, duplicate completion callbacks and provider exceptions
release the UI. A price/click/completion message does not grant ownership.
Only `CozyCatalog.FulfillVerifiedOrder(product, transaction)` may grant a cash
purchase after production receipt validation. Grants persist before platform
acknowledgement; failed saves roll back receipts and ownership. Existing
bundle fulfillment and coin rewards remain unchanged.

## Proposed product IDs and pricing

`Assets/Resources/Commerce/RegionalPricePlan.json` is an EDITABLE PREVIEW PLAN,
not an uploaded store catalog and not a live quote. It includes nine products
in TRY, USD, EUR, GBP, JPY, CNY, KRW, CAD and AUD. For example, Mini Paw and
Strawberry Bubble use TRY 49.99 and USD 4.99 as separate regional price points.
These numbers are independent price tiers, not currency conversion results.
Existing cosmetic coin prices remain unchanged.

Helper packs are consumables. The six IDs starting with `catmerge.cosmetic.`
are non-consumables. Use the same IDs in Google Play and App Store Connect.
The delivered `StoreProductPlan.csv` is a human-review worksheet, not a claimed
Google/Apple import format. Select valid price points in each console.

When no store is ready, the game shows regional examples with the existing
"example prices / purchasing not open" label and cash checkout disabled.
Device regional settings select ONLY this offline preview, never a live
checkout country. Unsupported preview countries use the USD example. The
real store's country/currency overrides all offline examples.

Editor menu: **Cat Merge > Price Preview > Turkey - TRY / USA - USD /
Germany - EUR / Japan - JPY**. This changes the preview for that Play session
only, without changing game language, player data or a production storefront.

## Still needed before real-money release

There is no concrete Google Play/App Store adapter, Unity IAP package,
receipt-verification server, or connected store account in this project.
This change does not activate real charging or upload/edit store listings.
The provider contract and tested UI/fulfillment routes are ready for that
integration; local editor examples must not be presented as live store prices.

1. Create the nine products with these IDs in both consoles; choose consumable
   packs and non-consumable cosmetics.
2. Set Turkey and US prices explicitly (e.g. TRY 49.99 / USD 4.99). Choose
   regional overrides or store-managed prices for other supported storefronts.
3. Implement `CozyStoreProvider` with the production IAP SDK: return actual
   product metadata from `LocalizedPrice`, track per-product availability in
   `CanPurchaseProduct`, and set Ready only after store products are fetched.
4. Validate receipts on the server; then persist the exact verified entitlement
   via `FulfillVerifiedOrder` before confirming/consuming the platform order.
   Do not grant anything solely from the client UI callback. Handle restored
   non-consumables through the same verified path and acknowledge already
   fulfilled transactions without granting again.
5. Test both storefronts with regional sandbox accounts, cancellation,
   pending/deferred orders, restore, disconnection and price changes. A real
   transaction must always use the store's purchase confirmation and price.

## Verification

`CozyRegionalPriceTests.Run` uses an isolated save and an Editor-only provider
test double excluded from Android/iOS builds. It covers nine currencies,
every product, country/language independence, SDK metadata precedence,
coin/cash UI paths, missing prices, cancellation, duplicate callbacks,
verified grant replay, persistence rollback and unchanged helper rewards.
Graphical runs write screenshots to `PriceReports`.

## Official references

- Apple: storefront determines the display price locale:
  https://developer.apple.com/documentation/storekit/product/displayprice
- Apple: set prices for in-app purchases by country/region:
  https://developer.apple.com/help/app-store-connect/manage-in-app-purchases/set-a-price-for-an-in-app-purchase
- Google: manage country prices:
  https://support.google.com/googleplay/android-developer/answer/6334373?hl=en
- Google: customers see supported local currencies:
  https://support.google.com/googleplay/android-developer/answer/1169947
