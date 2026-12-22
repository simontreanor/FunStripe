namespace Stripe.BillingPortal

open System.Text.Json.Serialization
open FunStripe
open System
open Stripe.Application

[<System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
type BillingPortalConfigurationApplication'AnyOf =
    | String of string
    | Application of Application
    | DeletedApplication of DeletedApplication

type PortalBusinessProfile =
    {
        /// The messaging shown to customers in the portal.
        Headline: string option
        /// A link to the business’s publicly available privacy policy.
        PrivacyPolicyUrl: string option
        /// A link to the business’s publicly available terms of service.
        TermsOfServiceUrl: string option
    }

type PortalBusinessProfile with
    static member New(headline: string option, privacyPolicyUrl: string option, termsOfServiceUrl: string option) =
        {
            Headline = headline
            PrivacyPolicyUrl = privacyPolicyUrl
            TermsOfServiceUrl = termsOfServiceUrl
        }

type PortalBrowserBinding =
    {
        /// Whether the feature is enabled.
        Enabled: bool
    }

type PortalBrowserBinding with
    static member New(enabled: bool) =
        {
            Enabled = enabled
        }

type PortalCustomerUpdateAllowedUpdates =
    | Address
    | Email
    | Name
    | Phone
    | Shipping
    | TaxId

type PortalCustomerUpdate =
    {
        /// The types of customer updates that are supported. When empty, customers are not updateable.
        AllowedUpdates: PortalCustomerUpdateAllowedUpdates list
        /// Whether the feature is enabled.
        Enabled: bool
    }

type PortalCustomerUpdate with
    static member New(allowedUpdates: PortalCustomerUpdateAllowedUpdates list, enabled: bool) =
        {
            AllowedUpdates = allowedUpdates
            Enabled = enabled
        }

type PortalInvoiceList =
    {
        /// Whether the feature is enabled.
        Enabled: bool
    }

type PortalInvoiceList with
    static member New(enabled: bool) =
        {
            Enabled = enabled
        }

type PortalPaymentMethodUpdate =
    {
        /// Whether the feature is enabled.
        Enabled: bool
        /// The [Payment Method Configuration](/api/payment_method_configurations) to use for this portal session. When specified, customers will be able to update their payment method to one of the options specified by the payment method configuration. If not set, the default payment method configuration is used.
        PaymentMethodConfiguration: string option
    }

type PortalPaymentMethodUpdate with
    static member New(enabled: bool, paymentMethodConfiguration: string option) =
        {
            Enabled = enabled
            PaymentMethodConfiguration = paymentMethodConfiguration
        }

[<Struct>]
type PortalSubscriptionCancelMode =
    | AtPeriodEnd
    | Immediately

[<Struct>]
type PortalSubscriptionCancelProrationBehavior =
    | AlwaysInvoice
    | CreateProrations
    | [<JsonPropertyName("none")>] None'

type PortalSubscriptionCancellationReasonOptions =
    | CustomerService
    | LowQuality
    | MissingFeatures
    | Other
    | SwitchedService
    | TooComplex
    | TooExpensive
    | Unused

type PortalSubscriptionCancellationReason =
    {
        /// Whether the feature is enabled.
        Enabled: bool
        /// The IDs of custom feedback options configured for this cancellation reason.
        FeedbackOptions: StripeId<Markers.BillingFeedbackOption> list option
        /// Which cancellation reasons will be given as options to the customer.
        Options: PortalSubscriptionCancellationReasonOptions list
    }

type PortalSubscriptionCancellationReason with
    static member New(enabled: bool, feedbackOptions: StripeId<Markers.BillingFeedbackOption> list option, options: PortalSubscriptionCancellationReasonOptions list) =
        {
            Enabled = enabled
            FeedbackOptions = feedbackOptions
            Options = options
        }

type PortalSubscriptionCancel =
    {
        CancellationReason: PortalSubscriptionCancellationReason
        /// Whether the feature is enabled.
        Enabled: bool
        /// Whether to cancel subscriptions immediately or at the end of the billing period.
        Mode: PortalSubscriptionCancelMode
        /// Whether to create prorations when canceling subscriptions. Possible values are `none` and `create_prorations`.
        ProrationBehavior: PortalSubscriptionCancelProrationBehavior
    }

type PortalSubscriptionCancel with
    static member New(cancellationReason: PortalSubscriptionCancellationReason, enabled: bool, mode: PortalSubscriptionCancelMode, prorationBehavior: PortalSubscriptionCancelProrationBehavior) =
        {
            CancellationReason = cancellationReason
            Enabled = enabled
            Mode = mode
            ProrationBehavior = prorationBehavior
        }

[<Struct>]
type PortalSubscriptionPauseDurationType =
    | Indefinite
    | IntervalOptions

[<Struct>]
type PortalSubscriptionPauseIntervalOptionInterval =
    | Day
    | Month
    | Week
    | Year

type PortalSubscriptionPauseIntervalOption =
    {
        /// Specifies the pause duration unit. Either `day`, `week`, `month`, or `year`.
        Interval: PortalSubscriptionPauseIntervalOptionInterval
        /// The number of intervals in the pause duration. The maximum duration is three years.
        IntervalCount: int
    }

type PortalSubscriptionPauseIntervalOption with
    static member New(interval: PortalSubscriptionPauseIntervalOptionInterval, intervalCount: int) =
        {
            Interval = interval
            IntervalCount = intervalCount
        }

type PortalSubscriptionPauseDuration =
    {
        /// The preset pause durations customers can choose from.
        IntervalOptions: PortalSubscriptionPauseIntervalOption list
        /// Whether subscriptions can be paused indefinitely or for a preset duration.
        Type: PortalSubscriptionPauseDurationType
    }

type PortalSubscriptionPauseDuration with
    static member New(intervalOptions: PortalSubscriptionPauseIntervalOption list, ``type``: PortalSubscriptionPauseDurationType) =
        {
            IntervalOptions = intervalOptions
            Type = ``type``
        }

type PortalSubscriptionPause =
    {
        Duration: PortalSubscriptionPauseDuration
        /// Whether the feature is enabled. Customers can only pause subscriptions in the [redesigned customer portal](/customer-management).
        Enabled: bool
    }

type PortalSubscriptionPause with
    static member New(duration: PortalSubscriptionPauseDuration, enabled: bool) =
        {
            Duration = duration
            Enabled = enabled
        }

[<Struct>]
type PortalResourceScheduleUpdateAtPeriodEndConditionType =
    | DecreasingItemAmount
    | ShorteningInterval

type PortalResourceScheduleUpdateAtPeriodEndCondition =
    {
        /// The type of condition.
        Type: PortalResourceScheduleUpdateAtPeriodEndConditionType
    }

type PortalResourceScheduleUpdateAtPeriodEndCondition with
    static member New(``type``: PortalResourceScheduleUpdateAtPeriodEndConditionType) =
        {
            Type = ``type``
        }

type PortalResourceScheduleUpdateAtPeriodEnd =
    {
        /// List of conditions. When any condition is true, an update will be scheduled at the end of the current period.
        Conditions: PortalResourceScheduleUpdateAtPeriodEndCondition list
    }

type PortalResourceScheduleUpdateAtPeriodEnd with
    static member New(conditions: PortalResourceScheduleUpdateAtPeriodEndCondition list) =
        {
            Conditions = conditions
        }

[<Struct>]
type PortalSubscriptionUpdateBillingCycleAnchor =
    | Now
    | Unchanged

[<Struct>]
type PortalSubscriptionUpdateDefaultAllowedUpdates =
    | Price
    | PromotionCode
    | Quantity

type PortalSubscriptionUpdateProductAdjustableQuantity =
    {
        /// If true, the quantity can be adjusted to any integer between `minimum` and `maximum`.
        Enabled: bool
        /// The maximum quantity that can be set for the product.
        Maximum: int option
        /// The minimum quantity that can be set for the product.
        Minimum: int
    }

type PortalSubscriptionUpdateProductAdjustableQuantity with
    static member New(enabled: bool, maximum: int option, minimum: int) =
        {
            Enabled = enabled
            Maximum = maximum
            Minimum = minimum
        }

type PortalSubscriptionUpdateProduct =
    {
        AdjustableQuantity: PortalSubscriptionUpdateProductAdjustableQuantity
        /// The list of price IDs which, when subscribed to, a subscription can be updated.
        Prices: string list
        /// The product ID.
        Product: string
    }

type PortalSubscriptionUpdateProduct with
    static member New(adjustableQuantity: PortalSubscriptionUpdateProductAdjustableQuantity, prices: string list, product: string) =
        {
            AdjustableQuantity = adjustableQuantity
            Prices = prices
            Product = product
        }

[<Struct>]
type PortalSubscriptionUpdateProrationBehavior =
    | AlwaysInvoice
    | CreateProrations
    | [<JsonPropertyName("none")>] None'

[<Struct>]
type PortalSubscriptionUpdateTrialUpdateBehavior =
    | ContinueTrial
    | EndTrial

type PortalSubscriptionUpdate =
    {
        /// Determines the value to use for the billing cycle anchor on subscription updates. Valid values are `now` or `unchanged`, and the default value is `unchanged`. Setting the value to `now` resets the subscription's billing cycle anchor to the current time (in UTC). For more information, see the billing cycle [documentation](https://docs.stripe.com/billing/subscriptions/billing-cycle).
        BillingCycleAnchor: PortalSubscriptionUpdateBillingCycleAnchor option
        /// The types of subscription updates that are supported for items listed in the `products` attribute. When empty, subscriptions are not updateable.
        DefaultAllowedUpdates: PortalSubscriptionUpdateDefaultAllowedUpdates list
        /// Whether the feature is enabled.
        Enabled: bool
        /// The list of up to 10 products that support subscription updates.
        Products: PortalSubscriptionUpdateProduct list option
        /// Determines how to handle prorations resulting from subscription updates. Valid values are `none`, `create_prorations`, and `always_invoice`. Defaults to a value of `none` if you don't set it during creation.
        ProrationBehavior: PortalSubscriptionUpdateProrationBehavior
        ScheduleAtPeriodEnd: PortalResourceScheduleUpdateAtPeriodEnd
        /// Determines how handle updates to trialing subscriptions. Valid values are `end_trial` and `continue_trial`. Defaults to a value of `end_trial` if you don't set it during creation.
        TrialUpdateBehavior: PortalSubscriptionUpdateTrialUpdateBehavior
    }

type PortalSubscriptionUpdate with
    static member New(billingCycleAnchor: PortalSubscriptionUpdateBillingCycleAnchor option, defaultAllowedUpdates: PortalSubscriptionUpdateDefaultAllowedUpdates list, enabled: bool, prorationBehavior: PortalSubscriptionUpdateProrationBehavior, scheduleAtPeriodEnd: PortalResourceScheduleUpdateAtPeriodEnd, trialUpdateBehavior: PortalSubscriptionUpdateTrialUpdateBehavior, ?products: PortalSubscriptionUpdateProduct list option) =
        {
            BillingCycleAnchor = billingCycleAnchor
            DefaultAllowedUpdates = defaultAllowedUpdates
            Enabled = enabled
            ProrationBehavior = prorationBehavior
            ScheduleAtPeriodEnd = scheduleAtPeriodEnd
            TrialUpdateBehavior = trialUpdateBehavior
            Products = products |> Option.flatten
        }

type PortalFeatures =
    { BrowserBinding: PortalBrowserBinding option
      CustomerUpdate: PortalCustomerUpdate
      InvoiceHistory: PortalInvoiceList
      PaymentMethodUpdate: PortalPaymentMethodUpdate
      SubscriptionCancel: PortalSubscriptionCancel
      SubscriptionPause: PortalSubscriptionPause
      SubscriptionUpdate: PortalSubscriptionUpdate }

type PortalFeatures with
    static member New(customerUpdate: PortalCustomerUpdate, invoiceHistory: PortalInvoiceList, paymentMethodUpdate: PortalPaymentMethodUpdate, subscriptionCancel: PortalSubscriptionCancel, subscriptionPause: PortalSubscriptionPause, subscriptionUpdate: PortalSubscriptionUpdate, ?browserBinding: PortalBrowserBinding) =
        {
            CustomerUpdate = customerUpdate
            InvoiceHistory = invoiceHistory
            PaymentMethodUpdate = paymentMethodUpdate
            SubscriptionCancel = subscriptionCancel
            SubscriptionPause = subscriptionPause
            SubscriptionUpdate = subscriptionUpdate
            BrowserBinding = browserBinding
        }

type PortalLoginPage =
    {
        /// If `true`, a shareable `url` will be generated that will take your customers to a hosted login page for the customer portal.
        /// If `false`, the previously generated `url`, if any, will be deactivated.
        Enabled: bool
        /// A shareable URL to the hosted portal login page. Your customers will be able to log in with their [email](https://docs.stripe.com/api/customers/object#customer_object-email) and receive a link to their customer portal.
        Url: string option
    }

type PortalLoginPage with
    static member New(enabled: bool, url: string option) =
        {
            Enabled = enabled
            Url = url
        }

/// A portal configuration describes the functionality and behavior you embed in a portal session. Related guide: [Configure the customer portal](/customer-management/configure-portal).
type BillingPortalConfiguration =
    {
        /// Whether the configuration is active and can be used to create portal sessions.
        Active: bool
        /// ID of the Connect Application that created the configuration.
        Application: BillingPortalConfigurationApplication'AnyOf option
        BusinessProfile: PortalBusinessProfile
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        Created: DateTime
        /// The default URL to redirect customers to when they click on the portal's link to return to your website. This can be [overridden](https://docs.stripe.com/api/customer_portal/sessions/create#create_portal_session-return_url) when creating the session.
        DefaultReturnUrl: string option
        Features: PortalFeatures
        /// Unique identifier for the object.
        Id: string
        /// Whether the configuration is the default. If `true`, this configuration can be managed in the Dashboard and portal sessions will use this configuration unless it is overriden when creating the session.
        IsDefault: bool
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        LoginPage: PortalLoginPage
        /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format.
        Metadata: Map<string, string> option
        /// The name of the configuration.
        Name: string option
        /// Time at which the object was last updated. Measured in seconds since the Unix epoch.
        Updated: DateTime
    }

type BillingPortalConfiguration with
    static member New(active: bool, application: BillingPortalConfigurationApplication'AnyOf option, businessProfile: PortalBusinessProfile, created: DateTime, defaultReturnUrl: string option, features: PortalFeatures, id: string, isDefault: bool, livemode: bool, loginPage: PortalLoginPage, metadata: Map<string, string> option, name: string option, updated: DateTime) =
        {
            Active = active
            Application = application
            BusinessProfile = businessProfile
            Created = created
            DefaultReturnUrl = defaultReturnUrl
            Features = features
            Id = id
            IsDefault = isDefault
            Livemode = livemode
            LoginPage = loginPage
            Metadata = metadata
            Name = name
            Updated = updated
        }

module BillingPortalConfiguration =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "billing_portal.configuration"

/// Occurs whenever a portal configuration is created.
type BillingPortalConfigurationCreated = { Object: BillingPortalConfiguration }

type BillingPortalConfigurationCreated with
    static member New(object: BillingPortalConfiguration) =
        {
            Object = object
        }

/// Occurs whenever a portal configuration is updated.
type BillingPortalConfigurationUpdated = { Object: BillingPortalConfiguration }

type BillingPortalConfigurationUpdated with
    static member New(object: BillingPortalConfiguration) =
        {
            Object = object
        }

type BillingPortalSessionLocale =
    | Auto
    | Bg
    | Cs
    | Da
    | De
    | El
    | En
    | [<JsonPropertyName("en-AU")>] EnAU
    | [<JsonPropertyName("en-CA")>] EnCA
    | [<JsonPropertyName("en-GB")>] EnGB
    | [<JsonPropertyName("en-IE")>] EnIE
    | [<JsonPropertyName("en-IN")>] EnIN
    | [<JsonPropertyName("en-NZ")>] EnNZ
    | [<JsonPropertyName("en-SG")>] EnSG
    | Es
    | [<JsonPropertyName("es-419")>] Es419
    | Et
    | Fi
    | Fil
    | Fr
    | [<JsonPropertyName("fr-CA")>] FrCA
    | Hr
    | Hu
    | Id
    | It
    | Ja
    | Ko
    | Lt
    | Lv
    | Ms
    | Mt
    | Nb
    | Nl
    | Pl
    | Pt
    | [<JsonPropertyName("pt-BR")>] PtBR
    | Ro
    | Ru
    | Sk
    | Sl
    | Sv
    | Th
    | Tr
    | Vi
    | Zh
    | [<JsonPropertyName("zh-HK")>] ZhHK
    | [<JsonPropertyName("zh-TW")>] ZhTW

type PortalAfterExpirationCustomerLogin =
    {
        /// The time after which the customer can no longer recover this session.
        ExpiresAt: DateTime option
    }

type PortalAfterExpirationCustomerLogin with
    static member New(expiresAt: DateTime option) =
        {
            ExpiresAt = expiresAt
        }

type PortalAfterExpiration =
    {
        /// Configuration for authenticating the customer after the session expires.
        CustomerLogin: PortalAfterExpirationCustomerLogin option
    }

type PortalAfterExpiration with
    static member New(customerLogin: PortalAfterExpirationCustomerLogin option) =
        {
            CustomerLogin = customerLogin
        }

module PortalAfterExpiration =
    ///The behavior to apply when the session expires.
    let ``type`` = "customer_login"

type PortalFlowsAfterCompletionHostedConfirmation =
    {
        /// A custom message to display to the customer after the flow is completed.
        CustomMessage: string option
    }

type PortalFlowsAfterCompletionHostedConfirmation with
    static member New(customMessage: string option) =
        {
            CustomMessage = customMessage
        }

type PortalFlowsAfterCompletionRedirect =
    {
        /// The URL the customer will be redirected to after the flow is completed.
        ReturnUrl: string
    }

type PortalFlowsAfterCompletionRedirect with
    static member New(returnUrl: string) =
        {
            ReturnUrl = returnUrl
        }

[<Struct>]
type PortalFlowsFlowAfterCompletionType =
    | HostedConfirmation
    | PortalHomepage
    | Redirect

type PortalFlowsFlowAfterCompletion =
    {
        /// Configuration when `after_completion.type=hosted_confirmation`.
        HostedConfirmation: PortalFlowsAfterCompletionHostedConfirmation option
        /// Configuration when `after_completion.type=redirect`.
        Redirect: PortalFlowsAfterCompletionRedirect option
        /// The specified type of behavior after the flow is completed.
        Type: PortalFlowsFlowAfterCompletionType
    }

type PortalFlowsFlowAfterCompletion with
    static member New(hostedConfirmation: PortalFlowsAfterCompletionHostedConfirmation option, redirect: PortalFlowsAfterCompletionRedirect option, ``type``: PortalFlowsFlowAfterCompletionType) =
        {
            HostedConfirmation = hostedConfirmation
            Redirect = redirect
            Type = ``type``
        }

type PortalFlowsFlowCustomerUpdate =
    { PortalFlowsFlowCustomerUpdate: string option }

type PortalFlowsFlowCustomerUpdate with
    static member New(?portalFlowsFlowCustomerUpdate: string option) =
        {
            PortalFlowsFlowCustomerUpdate = portalFlowsFlowCustomerUpdate |> Option.flatten
        }

type PortalFlowsCouponOffer =
    {
        /// The ID of the coupon to be offered.
        Coupon: string
    }

type PortalFlowsCouponOffer with
    static member New(coupon: string) =
        {
            Coupon = coupon
        }

type PortalFlowsRetention =
    {
        /// Configuration when `retention.type=coupon_offer`.
        CouponOffer: PortalFlowsCouponOffer option
    }

type PortalFlowsRetention with
    static member New(couponOffer: PortalFlowsCouponOffer option) =
        {
            CouponOffer = couponOffer
        }

module PortalFlowsRetention =
    ///Type of retention strategy that will be used.
    let ``type`` = "coupon_offer"

type PortalFlowsFlowSubscriptionCancel =
    {
        /// Specify a retention strategy to be used in the cancellation flow.
        Retention: PortalFlowsRetention option
        /// The ID of the subscription to be canceled.
        Subscription: string
    }

type PortalFlowsFlowSubscriptionCancel with
    static member New(retention: PortalFlowsRetention option, subscription: string) =
        {
            Retention = retention
            Subscription = subscription
        }

type PortalFlowsFlowSubscriptionPause =
    {
        /// The ID of the subscription to be paused.
        Subscription: string
    }

type PortalFlowsFlowSubscriptionPause with
    static member New(subscription: string) =
        {
            Subscription = subscription
        }

type PortalFlowsFlowSubscriptionUpdate =
    {
        /// The ID of the subscription to be updated.
        Subscription: string
    }

type PortalFlowsFlowSubscriptionUpdate with
    static member New(subscription: string) =
        {
            Subscription = subscription
        }

type PortalFlowsSubscriptionUpdateConfirmDiscount =
    {
        /// The ID of the coupon to apply to this subscription update.
        Coupon: string option
        /// The ID of a promotion code to apply to this subscription update.
        PromotionCode: string option
    }

type PortalFlowsSubscriptionUpdateConfirmDiscount with
    static member New(coupon: string option, promotionCode: string option) =
        {
            Coupon = coupon
            PromotionCode = promotionCode
        }

type PortalFlowsSubscriptionUpdateConfirmItem =
    {
        /// The ID of the [subscription item](https://docs.stripe.com/api/subscriptions/object#subscription_object-items-data-id) to be updated.
        Id: string option
        /// The price the customer should subscribe to through this flow. The price must also be included in the configuration's [`features.subscription_update.products`](https://docs.stripe.com/api/customer_portal/configuration#portal_configuration_object-features-subscription_update-products).
        Price: string option
        /// [Quantity](https://docs.stripe.com/subscriptions/quantities) for this item that the customer should subscribe to through this flow.
        Quantity: int option
    }

type PortalFlowsSubscriptionUpdateConfirmItem with
    static member New(id: string option, price: string option, ?quantity: int) =
        {
            Id = id
            Price = price
            Quantity = quantity
        }

type PortalFlowsFlowSubscriptionUpdateConfirm =
    {
        /// The coupon or promotion code to apply to this subscription update.
        Discounts: PortalFlowsSubscriptionUpdateConfirmDiscount list option
        /// The [subscription item](https://docs.stripe.com/api/subscription_items) to be updated through this flow. Currently, only up to one may be specified and subscriptions with multiple items are not updatable.
        Items: PortalFlowsSubscriptionUpdateConfirmItem list
        /// The ID of the subscription to be updated.
        Subscription: string
    }

type PortalFlowsFlowSubscriptionUpdateConfirm with
    static member New(discounts: PortalFlowsSubscriptionUpdateConfirmDiscount list option, items: PortalFlowsSubscriptionUpdateConfirmItem list, subscription: string) =
        {
            Discounts = discounts
            Items = items
            Subscription = subscription
        }

type PortalFlowsFlowType =
    | CustomerUpdate
    | PaymentMethodUpdate
    | SubscriptionCancel
    | SubscriptionPause
    | SubscriptionUpdate
    | SubscriptionUpdateConfirm

type PortalFlowsFlow =
    {
        AfterCompletion: PortalFlowsFlowAfterCompletion
        /// Configuration when `flow.type=customer_update`.
        CustomerUpdate: PortalFlowsFlowCustomerUpdate option
        /// Configuration when `flow.type=subscription_cancel`.
        SubscriptionCancel: PortalFlowsFlowSubscriptionCancel option
        /// Configuration when `flow.type=subscription_pause`.
        SubscriptionPause: PortalFlowsFlowSubscriptionPause option
        /// Configuration when `flow.type=subscription_update`.
        SubscriptionUpdate: PortalFlowsFlowSubscriptionUpdate option
        /// Configuration when `flow.type=subscription_update_confirm`.
        SubscriptionUpdateConfirm: PortalFlowsFlowSubscriptionUpdateConfirm option
        /// Type of flow that the customer will go through.
        Type: PortalFlowsFlowType
    }

type PortalFlowsFlow with
    static member New(afterCompletion: PortalFlowsFlowAfterCompletion, customerUpdate: PortalFlowsFlowCustomerUpdate option, subscriptionCancel: PortalFlowsFlowSubscriptionCancel option, subscriptionPause: PortalFlowsFlowSubscriptionPause option, subscriptionUpdate: PortalFlowsFlowSubscriptionUpdate option, subscriptionUpdateConfirm: PortalFlowsFlowSubscriptionUpdateConfirm option, ``type``: PortalFlowsFlowType) =
        {
            AfterCompletion = afterCompletion
            CustomerUpdate = customerUpdate
            SubscriptionCancel = subscriptionCancel
            SubscriptionPause = subscriptionPause
            SubscriptionUpdate = subscriptionUpdate
            SubscriptionUpdateConfirm = subscriptionUpdateConfirm
            Type = ``type``
        }

/// The Billing customer portal is a Stripe-hosted UI for subscription and
/// billing management.
/// A portal configuration describes the functionality and features that you
/// want to provide to your customers through the portal.
/// A portal session describes the instantiation of the customer portal for
/// a particular customer. By visiting the session's URL, the customer
/// can manage their subscriptions and billing details. For security reasons,
/// sessions are short-lived and will expire if the customer does not visit the URL.
/// Create sessions on-demand when customers intend to manage their subscriptions
/// and billing details.
/// Related guide: [Customer management](/customer-management)
type BillingPortalSession =
    {
        /// Behavior after the portal session expires.
        AfterExpiration: PortalAfterExpiration option
        /// The configuration used by this session, describing the features available.
        Configuration: StripeId<Markers.BillingPortalConfiguration>
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        Created: DateTime
        /// The ID of the customer for this session.
        Customer: string
        /// The ID of the account for this session.
        CustomerAccount: string option
        /// Information about a specific flow for the customer to go through. See the [docs](https://docs.stripe.com/customer-management/portal-deep-links) to learn more about using customer portal deep links and flows.
        Flow: PortalFlowsFlow option
        /// Unique identifier for the object.
        Id: string
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        /// The IETF language tag of the locale Customer Portal is displayed in. If blank or auto, the customer’s `preferred_locales` or browser’s locale is used.
        Locale: BillingPortalSessionLocale option
        /// The account for which the session was created on behalf of. When specified, only subscriptions and invoices with this `on_behalf_of` account appear in the portal. For more information, see the [docs](https://docs.stripe.com/connect/separate-charges-and-transfers#settlement-merchant). Use the [Accounts API](https://docs.stripe.com/api/accounts/object#account_object-settings-branding) to modify the `on_behalf_of` account's branding settings, which the portal displays.
        OnBehalfOf: string option
        /// The URL to redirect customers to when they click on the portal's link to return to your website.
        ReturnUrl: string option
        /// The short-lived URL of the session that gives customers access to the customer portal.
        Url: string
    }

type BillingPortalSession with
    static member New(configuration: StripeId<Markers.BillingPortalConfiguration>, created: DateTime, customer: string, customerAccount: string option, flow: PortalFlowsFlow option, id: string, livemode: bool, locale: BillingPortalSessionLocale option, onBehalfOf: string option, returnUrl: string option, url: string, ?afterExpiration: PortalAfterExpiration option) =
        {
            Configuration = configuration
            Created = created
            Customer = customer
            CustomerAccount = customerAccount
            Flow = flow
            Id = id
            Livemode = livemode
            Locale = locale
            OnBehalfOf = onBehalfOf
            ReturnUrl = returnUrl
            Url = url
            AfterExpiration = afterExpiration |> Option.flatten
        }

module BillingPortalSession =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "billing_portal.session"

/// Occurs whenever a portal session is created.
type BillingPortalSessionCreated = { Object: BillingPortalSession }

type BillingPortalSessionCreated with
    static member New(object: BillingPortalSession) =
        {
            Object = object
        }

