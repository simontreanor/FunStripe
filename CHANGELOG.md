# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

Version numbers follow the `FunStripeLite` package from v1.0.0 onward. Where the same change was released for `FunStripe`, the equivalent version is noted in brackets, e.g. `[FunStripe 0.9.2]`. Entries marked `FunStripe only` have no `FunStripeLite` equivalent.

## [3.4.0] - 2026-12-21

### Upgrade notes
- Requests send the library's API version as their `Stripe-Version` header (see Changed). Where your account's default version is the library's, nothing changes. Where it differs, Stripe now handles each request under the library's version. The API version sets behaviour as well as the shape of responses: default parameters, payment flows and validation can change, and the compiler can't show you where. Read Stripe's upgrade notes for the versions between your account's default and the library's. To keep the account's version, set `StripeVersion = None` on the settings.
- Some generated types change shape with the new spec:
  - `Balance.Available` is a list of `BalanceAmountAvailable` (was `BalanceAmount`)
  - a confirmation token preview's `Card` and `Link` are `ConfirmationTokenPaymentMethodPreviewCard` and `ConfirmationTokenPaymentMethodPreviewLink` (were `PaymentMethodCard` and `PaymentMethodLink`)
  - `PaymentIntentNextActionPixDisplayQrCode`'s `Data`, `ExpiresAt`, `HostedInstructionsUrl`, `ImageUrlPng` and `ImageUrlSvg` are no longer options
  - `PaymentLink.ManagedPayments` is a `SmorResourceManagedPayments`, and the account session's `NotificationBanner` a `ConnectEmbeddedNotificationBannerConfig`
  - a subscription's UPI payment method options have their own type, `SubscriptionPaymentMethodOptionsUpi`, in place of the invoice one
  - some nested request types are renamed to match, in capturing payment intents, payment links, subscriptions and Treasury outbound transfers
- A call whose answer can't be read returns an `Error` where it threw (see Fixed). Code that caught an exception around a request (a `JsonException`, or a plain `Exception` for an enum value the models don't list) now finds the failure in the `Error`, by its `Code`: `funstripe_unreadable_success` for a 2xx, `funstripe_unreadable_error` otherwise. Don't send a request again after `funstripe_unreadable_success`: Stripe has done the work.
- `Util.deserialise` and `Util.deserialiseRaw` (webhook events) fail with a `JsonException` for JSON the converters can't read, where they failed with a plain `Exception`. Code that catches `Exception` is unaffected.
- This ships as a minor release. The hand-written API's signatures don't change.

### Changed
- Regenerated against Stripe OpenAPI spec `2026-12-16.endive` (was `2026-10-28.endive`)
- **Requests send the API version the models were generated from.** `StripeApiSettings.New` sets `StripeVersion` to `Config.DefaultStripeApiVersion` unless given another `stripeVersion`. Without the header Stripe answered in the account's default version, whose responses can differ in shape from the models and fail to read. Webhook events still follow each endpoint's API version: the README shows how to set it.

### Added
- **Terminal app deployment**: `/v1/terminal/device_assets`, `device_asset_versions`, `device_deploy_groups` and `deploy_plans`, with readers' `Software` and `DeploymentDetails` and the matching webhook events
- **Wero** as a payment method, and the `vipps_payments` account capability
- **Lodging and car rental data** in payment details
- Funding sources on Link payments, `CollectionDetails` on subscriptions, bot and card testing signals on Radar payment evaluations, and Spain's IGIC in tax registrations

### Fixed
- **The generator keeps namespaces where they are when a spec adds references to shared schemas.** `address` and `networks` went to whichever module referenced them most, so this spec would have moved them and merged `Stripe.Price`, `Stripe.Product`, `Stripe.Tax`, `Stripe.IssuingCard` and five others into `Stripe.PaymentMethod`. Both are now pinned.
- **An answer that can't be read is an `Error`, not an exception** ([#66](https://github.com/simontreanor/FunStripe/pull/66), thanks [Thorium](https://github.com/Thorium)). The request functions return a `Result`, but a body that isn't JSON (a proxy's HTML page, an empty body), an error body without an `error`, or an enum value the models don't list threw from the deserialiser. The `Error` has a fixed `Code`, `StripeError.UnreadableSuccessCode` (`funstripe_unreadable_success`) for a 2xx and `StripeError.UnreadableErrorCode` (`funstripe_unreadable_error`) for a 4xx or 5xx, and its `Metadata` has the `http_status` and, when Stripe sent one, the `request_id`. A 2xx has no `Type`, as Stripe has done the work and the request must not be sent again; a 4xx or 5xx is an `api_error`.
- **Stripe's own error survives a value the models don't list.** An error embeds a payment intent, payment method, setup intent and source, and one unknown value in any of them failed the whole error, so a decline could not be told from a server error. Its `type`, `code`, `decline_code`, `message`, `param`, `doc_url`, `charge` and `payment_method_type` are then read on their own, without the embedded objects.
- **The JSON converters fail with a `JsonException`**, as the serialiser's own failures do, where they failed with a plain `Exception`, a `FormatException` or an `ArgumentNullException`: an unknown enum value, an expanded object without an `id`, a date that can't be read, an `object` that is null. Any other exception from a request is a fault in the library.
- **`WebhookSigning.verifySignature` refuses an empty secret.** An HMAC keyed with nothing is one anyone can compute, so a header signed that way verified. It is now a `SignatureMismatch`.
- **`WebhookSigning.verifySignature` no longer throws on a missing header.** A null `Stripe-Signature` header gave a `NullReferenceException`; it is now an `InvalidHeader`, from `parseHeader` too.
- **`WebhookSigning.verifySignature` no longer throws on a timestamp at the far end of its range.** A `t` such as now + `Int64.MinValue` overflowed the age calculation with an `OverflowException`; it is now `TimestampOutOfTolerance`.

## [3.3.0] - 2026-11-05

### Upgrade notes
- The seven `Search` functions (charges, customers, invoices, payment intents, prices, products and subscriptions) return `StripeSearchResult<'T>` where they returned `StripeList<'T>` (see Fixed). `Data`, `HasMore` and `Url` are as before, so code that only reads them compiles unchanged; code that names the type now names `StripeSearchResult<Customer>` and so on. Read every page with `RestApi.searchAllAsync`: `RestApi.listAllAsync` can't page a search, which ignores `starting_after`.
- As with 3.2.0, this ships as a minor release. Generated types change; the hand-written API only gains `searchAllAsync`.

### Added
- **`RestApi.searchAllAsync`** reads every page of a search, following each answer's `next_page` until `has_more` is false ([#64](https://github.com/simontreanor/FunStripe/pull/64), thanks [Thorium](https://github.com/Thorium)).
- `StripeSearchResult` has the search's `NextPage`, and its `TotalCount` when the search expands `total_count`.

### Fixed
- **A search's later pages can be read** ([#64](https://github.com/simontreanor/FunStripe/pull/64)). A search continues from the `next_page` its answer gives, passed as the search's `Page`, not from the last item's id as a list does. `StripeList` had no `next_page`, so only a search's first page could be read. Lists were unaffected.
- **Requests don't follow redirects** ([#63](https://github.com/simontreanor/FunStripe/pull/63), thanks [Thorium](https://github.com/Thorium)). A redirect could take headers such as `Stripe-Account` and `Idempotency-Key`, and on a 307 the form body, to another host. A 3xx answer is now an `Error`.

## [3.2.1] - 2026-11-03

### Added
- **Printing on a Terminal reader**: `TerminalReadersPrintContent.PrintContent` (`/v1/terminal/readers/{reader}/print_content`) sends a PNG or JPEG image to the reader's embedded printer, as a multipart upload to the files host. Stripe documents the endpoint but leaves it out of its spec

### Fixed
- **A Terminal reader that Stripe has seen can be deserialised.** Its `last_seen_at` is in milliseconds, unlike Stripe's other timestamps, though the spec gives it the same `unix-time` format, so reading it overflowed. A timestamp too large to be in seconds is now read as milliseconds

## [3.2.0] - 2026-11-03

### Upgrade notes
- About 110 response fields that were constants are now read from the response (see Fixed). Each changes from a `string` member, or a `let` in the type's module, to an option of a one-case union: for example `CheckoutAffirmPaymentMethodOptions.CaptureMethod` is now `CheckoutAffirmPaymentMethodOptionsCaptureMethod option`. The `New` of the records that gain a field takes it. Match on the option: `Some Manual` where Stripe sent the value, `None` where it left it out.
- As with 2.3.0 and 3.1.0, this ships as a minor release. It changes only the types of generated models, not the hand-written API, and the old members never reflected what Stripe sent, so no code reading them got correct values.

### Fixed
- **Optional one-value enums are read from the response** ([#57](https://github.com/simontreanor/FunStripe/pull/57)). A response field whose enum has a single value was a constant that ignored the JSON, so a field Stripe left out or sent as null still reported its one value. Every Checkout Session and payment method's options read `CaptureMethod = "manual"` and `SetupFutureUsage = "none"`, whether or not those were set. Where the field is optional or nullable it is now read, and is `None` when Stripe leaves it out. This affects mostly `capture_method` and `setup_future_usage` on payment method options in `Stripe.Checkout` and `Stripe.PaymentMethod`, plus `Mandate` `collection_method`, subscription schedule phases' automatic tax `disabled_reason` and Treasury initiating payment method `balance`. One-value fields Stripe always sends, such as `object`, stay constants
- **A Checkout Session's Cash App `setup_future_usage` reads `off_session` and `on_session`.** Its create request accepts them, but the spec allows only `none` in the answer, so now that the field is read, a session created with them could not have been deserialised

## [3.1.2] - 2026-11-03

### Added
- **Issuing funding instructions and test funding** ([#52](https://github.com/simontreanor/FunStripe/pull/52)): `IssuingFundingInstructions.Create` and `.List` (`/v1/issuing/funding_instructions`) and `TestHelpersIssuingFundBalance.FundBalance` (`/v1/test_helpers/issuing/fund_balance`), which Stripe documents but leaves out of its spec

### Fixed
- **Funding instructions read `gb_bank_transfer`, `mx_bank_transfer` and `us_bank_transfer`.** The object's bank transfer type knew only `eu_bank_transfer` and `jp_bank_transfer`, so funding instructions for a UK, Mexican or US balance failed to deserialise. This hit customer cash balance funding instructions as well as Issuing ([#52](https://github.com/simontreanor/FunStripe/pull/52), reported upstream as [stripe/openapi#209](https://github.com/stripe/openapi/issues/209))

## [3.1.1] - 2026-11-03

### Fixed
- **Request fields with embedded digits use Stripe's names** ([#49](https://github.com/simontreanor/FunStripe/issues/49)). Form fields were snake-cased from the member name, so `Line1` went out as `line_1` and Stripe rejected the request as an unknown parameter. This hit every request with an address (customers, Issuing cardholders, shipping, ...) and fields such as `p24`, `address_line1` and the terminal `verifone_p400`. The generator now puts `[<JsonPropertyName>]` on these request fields, as it already did on the response models. The bug dates from before 2.0: 1.x applied the same snake-casing to these fields

## [3.1.0] - 2026-11-02

### Upgrade notes
- `StripeApiSettings` has a new `FilesBaseUrl: string option` field (and `filesBaseUrl` parameter on `New`). Uploads go to `EffectiveFilesBaseUrl`: `FilesBaseUrl` when set, otherwise `https://files.stripe.com` while `BaseUrl` is Stripe's API host and `BaseUrl` itself for any other host, so a mock or proxy serves uploads too. Code that builds the record with a record expression instead of `New` needs the field
- The map fields under Fixed change type, and `Files.CreateOptions.File` changes from `string` to `FileUpload`. Before this release, responses with those maps could not be read and uploads did not work, so no working code depended on the old types
- Type changes from Stripe within the endive train. As with 2.4.0, these ship as a minor release, since they affect only code that names the types or builds the records:
  - The Radar rule type is renamed `Rule` → `RadarRule` (with `Markers.Rule` → `Markers.RadarRule`), so `ChargeOutcome.Rule` is now `StripeId<Markers.RadarRule> option`
  - `RefundDestinationDetails.AfterpayClearpay` and `.Klarna` change from `DestinationDetailsUnimplemented` to their own types, which carry `Reference` and `ReferenceStatus` (as `RefundDestinationDetailsPaypal` now also does)
  - `SubscriptionsResourcePaymentMethodOptions.SepaDebit` is now a `SubscriptionPaymentMethodOptionsSepaDebit` (was `InvoicePaymentMethodOptionsSepaDebit`, same shape)
  - `SubscriptionSchedule.PauseSchedules` is now required (`list`, was `list option`)

### Changed
- Regenerated against Stripe OpenAPI spec `2026-10-28.endive` (was `2026-09-30.endive`). Highlights:
  - **Subscription pausing in the customer portal**: `subscription_pause` portal feature (indefinite or chosen intervals) and flow type; `after_expiration.customer_login` on portal sessions; `pause_schedules` on invoice preview `schedule_details`
  - **Dispute appeals and Smart Disputes**: `evidence.appeal`, `appeal_needs_response` and `appeal_under_review` statuses, `intended_submission_method` on dispute update and `evidence_details.submission_method`
  - **Card stored credentials**: `stored_credential_usage` and `setup_credential_usage` on card payment method options for PaymentIntent and SetupIntent, and on charge and payment record card details
  - **3D Secure**: `three_d_secure.authentication.*` event types for the standalone authentication resource added in 3.0.0
  - **Tax**: 18 new tax ID types (`au_acn`, `au_wpn`, `bw_vat`, `ci_vat`, `cz_dic`, `fr_siren`, `fr_siret`, `fr_spi`, `gh_tin`, `is_kt`, `md_cf`, `mu_vat`, `mz_nuit`, `nz_bn`, `pt_nif`, `sm_coe`, `tt_bir`, `tt_vat`); registrations in Botswana, Côte d'Ivoire, Ghana and Mauritius and for US utility users tax; Ghana's `get_fund` and `nhil` and the US admissions, entertainment, hospitality and similar tax-rate types
  - **Connect**: `wero_payments` capability, company `physical_address`, `proof_of_business_presence` documents, and the `reporting_chart`, `terminal_hardware_orders` and `terminal_hardware_shop` embedded components
  - **Checkout and payment links**: `subscription_data.invoice_settings` takes account tax IDs, custom fields and more; Checkout Session update takes `payment_intent_data`; Scalapay on payment links; SeQura on invoice and subscription payment settings
  - **Terminal**: `reader_security` (admin menu passcode) and Stripe T600 configurations
  - Issuing card shipping: `shipped_at` and `delivered_at`

### Fixed
- **Maps with typed values deserialise.** Response fields whose spec schema is a map of integers, numbers, strings or objects were all generated as `Map<string, string list>`, so any response that carried one failed to deserialise. They now get the value type of the spec: `Map<string, int>` for the balances of Financial Connections accounts, customer cash balances, `invoice_credit_balance` and the balance settings by currency, `Map<string, CurrencyOption>` (and the coupon, promotion code and shipping rate equivalents) for `currency_options`, `Map<string, string>` for billing meter event payloads, `Map<string, decimal>` for exchange rates, and so on
- **Map and currency query parameters are sent.** `RestApi.formatQueryString` dropped `Map<string, string>` and `IsoCurrencyCode` values, so filters such as `FinancialConnectionsAccounts.List(accountHolder = ...)` and `Prices.List(currency = ...)` were silently ignored. Maps are now sent as `key[entry]=value`, currencies as their lower-case code
- **`Files.Create` uploads files.** It sent a url-encoded form to `api.stripe.com`; Stripe takes uploads as `multipart/form-data` on `files.stripe.com`. The generator now emits `RestApi.postMultipartAsync` for multipart endpoints, and the `file` parameter is a `FileUpload` (file name, content type, bytes) instead of a `string`
- **The `issuing_logo` file purpose** (needed for the card logo of an Issuing personalization design) is in `Files.Create'Purpose` and `FilePurpose`. Stripe's spec leaves it out; the generator now applies a small set of spec corrections (`SpecPatches.fs`), each only while the spec still needs it
- Form-encoding a record that holds binary content no longer overflows the stack

## [3.0.0] - 2026-10-01

Targets Stripe's new **endive** release train (`2026-09-30.endive`). Stripe uses a new train for breaking API changes, and several of them surface as breaking changes in FunStripe's types, so this is a major release.

### Upgrade notes
- **`payment_method_types` is removed** from Checkout Session create, PaymentIntent create/update/confirm and SetupIntent create/update. Use `allowedPaymentMethodTypes` instead (new on Checkout Session create; already present on PaymentIntent and SetupIntent). It acts as a filter on the payment methods Stripe computes dynamically, so a type you list is offered only if it is also eligible for the payment. The `payment_method_types` fields on the response models remain
- `PaymentMethodDetailsCard.Mandate` (on `Charge.payment_method_details.card`) changes from `string option` to `StripeId<Markers.Mandate> option`, since Stripe now makes it an expandable `Mandate`
- `ThreeDSecureUsage` and `ThreeDSecureDetailsCharge` (with their enum types) move from `Stripe.PaymentMethod` to the new `Stripe.ThreeDSecure` namespace. Add `open Stripe.ThreeDSecure` where you name them or build them as record literals
- Removed by Stripe: the `igic` tax registration country option added in 2.4.0, `payto` on PaymentMethod update, `countries` on Financial Connections session filters (use the new singular `country`), and the `bulk_hold_expiry` reserve release reason (Stripe replaces it with `hold_expired`)
- Type changes from Stripe:
  - Account reject `reason` is now an enum
  - `billing_cycle_anchor` on Subscription update/resume and on invoice preview `subscription_details` is now an object with a `type` field (`now` / `unchanged`), where it used to be a bare enum. In F#, write `BillingCycleAnchor = Some (Update'BillingCycleAnchor.New(type' = Update'BillingCycleAnchorType.Now))`
  - `setup_future_usage` on Checkout Bancontact and PaymentIntent Blik options is now an enum (`none` / `off_session`) where it used to be a fixed `none`
  - The Radar payment evaluation `fraudulent_payment.score` is nullable
- Several response models gained required fields (e.g. `CheckoutSession.AllowedPaymentMethodTypes`, `PaymentIntent.PaymentRecord`, `Product.TaxDetails`, `SubscriptionItem.CurrentTrial`), which adds parameters to their generated `New(...)` constructors. This only affects code that constructs these models directly, typically in tests
- **`FunStripe.Core.Fable` is discontinued**; there is no 3.x Fable package (see Removed below). Existing 2.x versions stay on NuGet, marked deprecated
- Release tags now carry the major version: `v3/X.Y.Z` (previously `v2/…`). The publish workflow accepts any `vN/` prefix and rejects a tag whose prefix doesn't match the version's major

### Changed
- Regenerated against Stripe OpenAPI spec `2026-09-30.endive` (was `2026-08-26.dahlia`). Highlights:
  - **Standalone 3D Secure**: new `ThreeDSecure.Authentication` resource (`/v1/three_d_secure/authentications`: create, retrieve, list, `submit` and `cancel`)
  - **Subscription pausing**: new `pause` endpoint on subscriptions, `pause_schedules` on subscription schedules, `status_details` on `Invoice` and `Subscription` (paused-subscription reasons include `first_payment_failure` and `final_payment_failure`), `payment_behavior` on resume, and `pause` on invoice preview `subscription_details`
  - **Trial offers**: new `ProductCatalog.TrialOffer` resource (create, retrieve, update, list), with `current_trial` on subscription items and `billing_cycle_anchor` on the trial-end behaviour
  - **Apps installs**: new `Apps.Install` resource (create, retrieve, update, list, `uninstall`) and `apps.install.*` event types
  - **Tax**: new `Tax.Location` resource (create, retrieve, list); `performance_location` on calculation line items; `tax_details` on products and inline `product_data`; `requirements` on `TaxCode`; new US registration types (admissions, attendance, entertainment, gross receipts, hospitality, luxury, resort, tourism) and tax-rate types (`digital_excise_tax`, `utility_users_tax`)
  - **New payment methods**: PayPay and SeQura across PaymentIntent, SetupIntent, Checkout, PaymentMethod and payment records; MoMo on payment records; Blik mandates and recurring payments (`blik` options on SetupIntent, Invoice and Subscription)
  - **Billie**: `company_details` and `reference` on the Billie payment method options
  - **Reserves**: `destination` on holds, plans and releases; `manual_release` on reserve plans
  - `PaymentIntent`: `payment_record`; `card_present` and `interac_present` on `allowed_payment_method_types`
  - `Charge` card details: `electronic_commerce_indicator`; `Mandate` card details: `india`
  - `Invoiceitem`: `invoicing_rules`
  - `rtp` network on Treasury financial accounts and received credits
  - `2026-09-30.endive` added to the webhook endpoint API version enum

### Fixed
- Generator: enum values `ok`, `error` and `some` are now emitted as `Ok'`, `Error'` and `Some'`, the same way `none` becomes `None'`. Endive is the first spec with an `error` enum value (3DS authentication status, subscription-schedule pause/resume status); a bare `Error` case shadowed `Result.Error` in any code that opened the namespace
- **`Config.DefaultStripeApiVersion` and the assembly `StripeApiVersion` attribute were stale**, stuck at `2026-04-22.dahlia` since 2.0 while the models moved on. Code that sent `DefaultStripeApiVersion` as the `Stripe-Version` header (as the README suggests) was pinning requests to an older API version than the models describe. Both now read `SpecInfo.ApiVersion`, a literal the generator emits into `StripeIds.fs` from the spec's `info.version`, so they can't drift again. `DefaultStripeApiVersion` is now a `[<Literal>]`
- Generator: deletes generated files in `src/Stripe/` and `src/StripeRequest/` that a run no longer emits (only files carrying the `GeneratedCode("FunStripe", …)` stamp). Removes the uncompiled leftovers `Stripe/SubscriptionItem.fs` and `Stripe/Transfer.fs`

### Removed
- **`FunStripe.Core.Fable`** package, with its project, `Json/FableCore.fs`, the `FABLE_COMPILER` code paths and the `v2-fable/*` publish workflow. No 2.x release of it worked: running the Fable compiler on 2.0.0, 2.4.0 and 3.0.0 fails with over 4,000 errors, because the shared source depends on System.Text.Json's `JsonPropertyName` and on .NET reflection that Fable doesn't support. CI only built the project as .NET with `FABLE_COMPILER` defined, so the failure went unnoticed. Its HTTP layer, `Fable.SimpleHttp`, also depends on `XMLHttpRequest`, which Node.js (the package's only supported runtime) doesn't provide. For F# on Node.js, use Stripe's official `stripe` npm package through Fable interop

## [2.4.0] - 2026-09-07

### Upgrade notes
- Three payment-method-details types were renamed to track renamed schema titles in Stripe's spec: `AlmaInstallments` → `PaymentFlowsPrivatePaymentMethodsAlmaDetailsResourceInstallments`, `PaymentMethodDetailsKonbiniStore` → `PaymentFlowsPrivatePaymentMethodsKonbiniDetailsResourceStore`, `PaymentMethodDetailsKonbiniStoreChain` → `PaymentFlowsPrivatePaymentMethodsKonbiniDetailsResourceStoreChain`. Field names and shapes are unchanged, so only code that names these types explicitly needs updating

### Changed
- Regenerated against Stripe OpenAPI spec `2026-08-26.dahlia` (was `2026-07-29.dahlia`). Highlights:
  - **Billing feedback options**: new `BillingFeedbackOption` resource (`/v1/billing/feedback_options` — create, retrieve, update, list, and `deactivate`) with `status` and `status_transitions`. Portal cancellation-reason configuration takes a list of `feedback_options`, and subscription `cancellation_details` takes a `feedback_option` on cancel and update
  - **Billing portal**: new `customer_update` flow type (`PortalFlowsFlowCustomerUpdate`)
  - **Customer sessions**: `active_entitlements` and `customer_portal` components (the latter with `disable_stripe_user_authentication`)
  - **Tax registrations**: `igic` country option (Canary Islands IGIC) with `place_of_supply_scheme` (`standard` / `inbound_goods`), available across the EU country options
  - **Checkout**: Financial Connections payment method options (`filters.account_subcategories`, `permissions`, `prefetch`, `return_url`), and card `restrictions.funding_types_blocked` (`credit` / `debit` / `prepaid`)
  - **Billie**: invoice and subscription payment method options (`InvoicePaymentMethodOptionsBillie`, `SubscriptionPaymentMethodOptionsBillie`)
  - **Payment links**: `application_fee_amount`, `application_fee_percent`, `on_behalf_of` and `transfer_data` on update
  - **Connect embedded components**: new `payment_method_settings` component (`ConnectEmbeddedPaymentMethodSettingsConfigClaim`)
  - `Invoiceitem`: `frozen_fields` (`discounts`, `pricing`, `quantity`); `ConfirmationToken`: `metadata`
  - `Terminal` location addresses now use a dedicated `AddressApiResourceTerminal` type
  - Payment-record NZ bank account details gained their own `PaymentMethodDetailsPaymentRecordNzBankAccount` type (account holder name, bank/branch code, bank name, last4, suffix)
  - `touch_n_go` added to the FPX bank enums on `PaymentIntent` and `SetupIntent`
  - `2026-08-26.dahlia` added to the webhook endpoint API version enum

## [2.3.0] - 2026-08-03

### Upgrade notes
- `Event.Data.Object`, `Event.Data.PreviousAttributes`, and `next_action.use_stripe_sdk` (on `PaymentIntent`/`SetupIntent`) change type from `string` to `RawJson`. This is shipped as a **minor** release despite the type change because these fields previously could not deserialise at all — any real webhook payload or 3DS `next_action` threw `JsonException` — so no working code can depend on the old type. If you constructed these values manually (e.g. in tests), wrap the string in `RawJson`; to read them, use the new `Util.deserialiseRaw<'a>`
- Pattern matches on `EventType` and `StripeError.ErrorType` need an `UnknownEnumValue` case (or a wildcard). Previously an enum value unknown to the library failed the whole response at deserialisation, so no match on such a value could ever run

### Changed
- Regenerated against Stripe OpenAPI spec `2026-07-29.dahlia` (was `2026-06-24.dahlia`). Highlights:
  - Financial Connections: new `FinancialConnectionsAuthorization` resource with status details, session limits and manual-entry options, plus account/authorization deactivation lifecycle event types (`financial_connections.account.upcoming_deactivation`, `*.expected_deactivation_date_updated`, and authorization equivalents)
  - `PaymentIntent`/`SetupIntent`: `allowed_payment_method_types`; expanded payment-record payment method details across many payment methods
  - `Topup`: `initiated_by` and US bank account payment method options
  - Tax: US mass-transit parking tax and parking tax registration options; `ic_nif` tax ID type
- **Lenient deserialisation for high-churn enums**: `EventType` and `StripeError.ErrorType` gained an `UnknownEnumValue of string` catch-all case. Stripe adds enum values without an API-version bump, and one unknown nested value fails the whole response, so webhook event types and error types added after this library version was generated now deserialise to the catch-all instead of throwing; the case round-trips to its raw string on serialisation. Pattern matches on these two unions need a case for `UnknownEnumValue` (or a wildcard). All other enums keep strict exhaustive matching; the allowlist is `enumsWithCatchAll` in the generator

### Fixed
- **Form encoding of list parameters**: `Util.format` now recurses into list elements instead of calling `ToString()` on them, so `List<record>` and `List<union>` request fields serialise correctly. Previously e.g. `Checkout.Sessions.Create` with `line_items` sent the F# record representation (`line_items[0] = { PriceData = ... }`) and `payment_method_types` sent PascalCase case names; both were rejected by Stripe. They now emit `line_items[0][price_data][unit_amount]=500` and `payment_method_types[0]=card`
- **Webhook `Event` deserialisation**: `Event.Data.Object` and `Event.Data.PreviousAttributes` (and `next_action.use_stripe_sdk` on `PaymentIntent`/`SetupIntent`) were typed `string`, so deserialising any real webhook payload (or a 3DS `next_action`) threw `JsonException`. These untyped-object fields are now `RawJson`, which preserves the JSON fragment verbatim; deserialise it with the new `Util.deserialiseRaw<'a>` (breaking: these fields change type from `string` to `RawJson`)
- Generator: `--spec` omitted on the command line now resolves to the `StripeApiVersion` in `Directory.Build.props` for the model and request builders too (previously only `StripeIds.fs` used it; models/requests silently fell back to a hard-coded older spec)
- Generator: boolean-valued `additionalProperties` (`additionalProperties: true`, meaning "any JSON") is now recognised as an untyped object and emitted as `RawJson`; previously it was conflated with schema-valued `additionalProperties` (free-form maps) and emitted as `Map<string, string list>`. The `2026-07-29.dahlia` spec is the first to use the boolean form (on exactly the webhook/`use_stripe_sdk` fields above)

### Added
- `RawJson` type (`FunStripe` namespace) with System.Text.Json and Fable converters
- `Util.deserialiseRaw<'a>`: deserialise a `RawJson` fragment (e.g. a webhook event's `data.object`) into a typed model

## [2.2.0] - 2026-07-06

### Changed
- Regenerated against Stripe OpenAPI spec `2026-06-24.dahlia` (was `2026-05-27.dahlia`)
- `SetupAttempt` Pix details: field `SetupAttemptPaymentMethodDetailsPix` replaced by `Fingerprint` (uniquely identifies the Pix account), tracking Stripe's spec

### Added
- `Satispay` payment method support across `PaymentMethod`, `SetupAttempt`, and `Checkout` (including `PaymentMethodOptionsSatispay` with `setup_future_usage`)
- `Checkout`: `Sunbit` payment method options (`capture_method`, `setup_future_usage`) and `WeChat Pay` options (`app_id`, `client`: Android/iOS/Web)
- `Disputes`: Mastercard compliance evidence submission (`MastercardCompliance` / `FeeAcknowledged`)
- `Reserve`: `ReleaseDetails` on reserve holds (per-release amounts and originating `ReserveRelease`)
- `Event`: new billing event types (`billing.meter.*`, `billing.credit_balance_transaction.created`, `billing.credit_grant.updated`)

## [2.1.0] - 2026-06-17

### Changed
- Regenerated against Stripe OpenAPI spec `2026-05-27.dahlia` (was `2026-04-22.dahlia`)

## [2.0.6] - 2026-05-06

### Fixed
- `formatQueryString`: `List<string>` and `Option<List<string>>` query parameters (e.g. `expand`, `ids`) now emit Rack-style repeated keys (`key[]=a&key[]=b`) instead of a single semicolon-joined value (`key[]=a;b`), matching Stripe's expected encoding
- `WebhookSigning.verifySignature`: future-dated timestamps (clock skew or replay) are now correctly rejected; tolerance check uses `abs (currentTime - timestamp)` instead of the one-sided `currentTime - timestamp`

### Added
- `WebhookSigning.verifyWithDefaultTolerance`: convenience wrapper using the default 5-minute tolerance
- `WebhookSigning.parseHeader`: previously private; now public so callers can inspect or log parsed header components
- `AsyncResult` module with `ofResult`, `ofAsync`, `map`, and `mapError` helpers
- `AsyncResultBuilder.ReturnFrom` overload for `Result<'a,'e>` (lifting a plain `Result` into `AsyncResult`)
- `AsyncResultBuilder.Bind` error-type constraint tightened: both arms now share the same `'e` type parameter

### Tests
- Updated `expand list produces array notation` assertion to match corrected Rack-style encoding (`expand[]=default_source&expand[]=sources`)
- Added `future timestamp outside tolerance returns TimestampOutOfTolerance` test to `WebhookSigningTests`
- Added `hasStripeKey` / `assumeStripeKey` helpers; all integration test fixtures now emit `Assert.Ignore` and skip cleanly when `STRIPE_TEST_API_KEY` is not set

## [2.0.5] - 2026-05-05

### Added
- Unit tests for serialisation edge cases in `tests/Tests.fs`
- CI workflow (`.github/workflows/check-stripe-spec.yml`) to detect new Stripe OpenAPI spec versions and trigger regeneration automatically

### Fixed
- Serialisation edge cases in generated model and request files (`ConfirmationToken`, `Issuing`, `IssuingCard`, `IssuingCardholder`, `PaymentLink`, `PaymentMethod`, `SetupAttempt`, `SourceTransaction`, `Terminal`, and request files for `Accounts`, `Checkout`, `Invoices`, `Issuing`, `Payment`, `Setup`, `Sources`, `Subscriptions`, `TestHelpers`)

## [2.0.4] - 2026-05-04

### Changed
- Refactored Tarjan's SCC and Kahn's topological sort algorithms in the code generator to idiomatic functional style; generated file and type ordering is updated accordingly

## [2.0.3] - 2026-05-01

### Fixed
- `bool option` query parameters (e.g. `BillingPortalConfigurations.ListOptions.Active`) were silently dropped from query strings; `formatQueryString` now handles `bool option` and `bool`, serialising as lowercase `true`/`false`

### Removed
- Redundant `module XxxOptions = let create(...)` tupled-parameter constructors from all generated `src/StripeRequest/*.fs` files; the idiomatic `static member New(...)` augmentations remain the sole public construction API

### Changed
- `[<GeneratedCode("FunStripe", ...)>]` version updated from `"1.0.0"` to `"2.0.3"` in all generated files

## [2.0.2] - 2026-05-01

### Fixed
- Removed obsolete `ModelBuilder` and `RequestBuilder` calls from `FunStripe.Generator` that referenced deleted monolithic generator code

## [2.0.1] - 2026-05-01

### Fixed
- Removed stale `ModelBuilder.fs` / `RequestBuilder.fs` project references from `FunStripe.Generator.fsproj` that pointed to deleted files

## [2.0.0] - 2026-05-01

### Branch / package strategy
- Renamed default branch from `master` → `main`; the `v1` branch (`FunStripe` / `FunStripeLite` package IDs) is no longer maintained

### Added
- Modular per-domain code layout: `Stripe.{Domain}` namespaces under `src/Stripe/` for response models and `StripeRequest.{Domain}` namespaces under `src/StripeRequest/` for request options, replacing the monolithic `StripeModel.fs` / `StripeRequest.*.fs` files
- Phantom-typed `StripeId<'phantom>` and `StripeList<'T>` in `src/StripeIds.fs`, with marker types for ~73 Stripe resources giving compile-time differentiation of ID strings
- `static member New(...)` augmentations on every modular record and request options record for ergonomic named/optional-argument construction
- `FunStripe.Core` NuGet package (netstandard2.0/2.1) — v2 successor to `FunStripe`
- `FunStripe.Core.Fable` NuGet package (netstandard2.0) — v2 Fable-compatible package; replaces `FunStripeLite` for Node.js projects upgrading to v2
- `FunStripe.Generator` project (net10.0 console app) containing code generators, separated from the published library
- `CONTRIBUTING.md` documenting branch model, backport policy, and release process
- `MIGRATION-v1-to-v2.md` upgrade guide for v1 consumers
- `Config.DefaultStripeApiVersion` constant and `Config.StripeApiVersionAttribute` assembly attribute for auditable API version tracking

### Changed
- All package dependencies updated to latest versions (FSharp.Core 10.1.203, FSharp.Data.Json.Core 8.1.11, NUnit 4.5.1, NUnit3TestAdapter 6.2.0, Microsoft.NET.Test.Sdk 18.5.1)
- JSON serialization replaced: forked `FSharp.Json` removed and replaced by `FSharp.SystemTextJson` + custom converters
- `Config.StripeTestApiKey` now reads from the `STRIPE_TEST_API_KEY` environment variable; replaces `Microsoft.Extensions.Configuration.UserSecrets`

### Removed
- Monolithic `src/StripeModel.fs` (~40k lines) and `src/StripeRequest.fs` files (73k lines)
- Forked `FSharp.Json` library files (`InterfaceTypes.fs`, `Reflection.fs`, `Core.fs`, `Transforms.fs`, `JsonValueHelpers.fs`)
- `Microsoft.Extensions.Configuration.*` dependency

## [FunStripe 0.11.3] - 2025-02-24 _(FunStripe only)_

### Fixed
- Order of generated types changed to reduce the need for recursive type declarations (thanks [Thorium](https://github.com/Thorium))

## [1.4.0] - 2023-12-06 [FunStripe 0.11.0]

### Changed
- Target frameworks changed to .NET Standard 2.0 and .NET Standard 2.1
- FSharp.Core updated to 8.0.100

## [1.3.3] - 2023-11-13 [FunStripe 0.10.2]

### Changed
- Minor performance enhancements

## [1.3.2] - 2023-10-13

### Fixed
- Corrected `serialise` utility function

## [1.3.1] - 2023-10-13 [FunStripe 0.10.1]

### Changed
- Minor tweaks to normalise folder structure

## [1.3.0] - 2023-10-13 [FunStripe 0.10.0]

### Fixed
- Form serialisation issue where `JsonField` names were only applied to top-level elements

## [1.2.3] - 2023-08-29 [FunStripe 0.9.3]

### Changed
- Stripe API updated from version 2022-11-15 to 2023-08-16 (breaking — see [Stripe API changelog](https://stripe.com/docs/upgrades#api-changelog))

## [1.2.2] - 2023-06-29

### Changed
- FSharp.Core updated to 6.0.7
- FSharp.Data updated to 6.2.0

## [1.2.0] - 2022-11-22 [FunStripe 0.9.2]

### Changed
- Stripe API updated from version 2022-08-01 to 2022-11-15 (breaking — see [Stripe API changelog](https://stripe.com/docs/upgrades#api-changelog))

### Removed
- .NET 5 target (out of support)

## [1.1.0] - 2022-10-05 [FunStripe 0.9.0]

### Changed
- Stripe API updated from version 2020-08-27 to 2022-08-01 (breaking — see [Stripe API changelog](https://stripe.com/docs/upgrades#api-changelog))

## [1.0.0] - 2022-04-22

### Added
- FunStripeLite forked from FunStripe as a lightweight variant without code generators

## [FunStripe 0.8.0] - 2021-07-18 _(FunStripe only — predates FunStripeLite)_

### Changed
- Stripe API updated from version 2020-03-02 to 2020-08-27 (breaking — see [Stripe API changelog](https://stripe.com/docs/upgrades#api-changelog))

---

## Stripe API Version Compatibility

| Package | Version | Stripe API version    | Notes                          |
|---------|---------|-----------------------|--------------------------------|
| `FunStripe.Core` | 2.0.x | 2026-04-22.dahlia | Current |
| `FunStripe` | 0.11.x | 2023-08-16 | Upgraded from 2022-11-15 |
| `FunStripeLite` | 1.4.x | 2023-08-16 | Upgraded from 2022-11-15 |
| `FunStripe` | 0.9.3–0.10.x | 2023-08-16 | Upgraded from 2022-11-15 |
| `FunStripeLite` | 1.2.3–1.3.x | 2023-08-16 | Upgraded from 2022-11-15 |
| `FunStripe` | 0.9.2 | 2022-11-15 | Upgraded from 2022-08-01 |
| `FunStripeLite` | 1.2.0–1.2.2 | 2022-11-15 | Upgraded from 2022-08-01 |
| `FunStripe` | 0.9.0–0.9.1 | 2022-08-01 | Upgraded from 2020-08-27 |
| `FunStripeLite` | 1.1.0 | 2022-08-01 | Upgraded from 2020-08-27 |
| `FunStripe` | 0.8.x | 2020-08-27 | Upgraded from 2020-03-02 |
| `FunStripeLite` | 1.0.0 | 2020-08-27 | Forked from `FunStripe` |

> **Updating the Stripe API version:** when the target changes, update these locations together:
>
> 1. `Config.DefaultStripeApiVersion` in `src/Config.fs`
> 2. The attribute literal in `src/AssemblyInfo.fs`
> 3. `<StripeApiVersion>` in `src/FunStripe.Core/FunStripe.Core.fsproj`
