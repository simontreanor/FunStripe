namespace Stripe.Reserve

open System.Text.Json.Serialization
open FunStripe
open System

[<Struct; System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
type ReserveHoldCreatedBy =
    | Application
    | Stripe

[<Struct>]
type ReserveHoldDestination =
    | Other
    | RiskReserved
    | SettlementReserved

[<Struct>]
type ReserveHoldReason =
    | Charge
    | Standalone

[<Struct>]
type ReserveHoldSourceType =
    | BankAccount
    | Card
    | Fpx

type ReservesReserveHoldsResourcesReleaseDetail =
    {
        /// The amount released by the ReserveRelease from this ReserveHold. A positive integer representing how much is released in the [smallest currency unit](https://docs.stripe.com/currencies#zero-decimal).
        Amount: int
        /// The ReserveRelease which released funds from this ReserveHold (e.g., resrel_123).
        ReserveRelease: string
    }

type ReservesReserveHoldsResourcesReleaseDetail with
    static member New(amount: int, reserveRelease: string) =
        {
            Amount = amount
            ReserveRelease = reserveRelease
        }

type ReservesReserveHoldsResourcesReleaseSchedule =
    {
        /// The time after which the ReserveHold is requested to be released.
        ReleaseAfter: DateTime option
        /// The time at which the ReserveHold is scheduled to be released, automatically set to midnight UTC of the day after `release_after`.
        ScheduledRelease: DateTime option
    }

type ReservesReserveHoldsResourcesReleaseSchedule with
    static member New(releaseAfter: DateTime option, scheduledRelease: DateTime option) =
        {
            ReleaseAfter = releaseAfter
            ScheduledRelease = scheduledRelease
        }

/// A ReserveHold holds a portion of an account's funds until it's released. Stripe or the account's platform can create a ReserveHold directly, and a ReservePlan creates ReserveHolds automatically from incoming Charges.
type ReserveHold =
    {
        /// Amount reserved. A positive integer representing how much is reserved in the [smallest currency unit](https://docs.stripe.com/currencies#zero-decimal).
        Amount: int
        /// Amount in cents that can be released from this ReserveHold
        AmountReleasable: int option
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        Created: DateTime
        /// Indicates which party created this ReserveHold.
        CreatedBy: ReserveHoldCreatedBy
        /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
        Currency: IsoTypes.IsoCurrencyCode
        /// The balance destination to which the reserved funds are sent.
        Destination: ReserveHoldDestination
        /// Unique identifier for the object.
        Id: string
        /// Whether there are any funds available to release on this ReserveHold. Note that if the ReserveHold is in the process of being released, this could be false, even though the funds haven't been fully released yet.
        IsReleasable: bool option
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format.
        Metadata: Map<string, string> option
        /// The reason for the ReserveHold.
        Reason: ReserveHoldReason
        /// List of ReserveReleases and the amounts released from this ReserveHold.
        ReleaseDetails: ReservesReserveHoldsResourcesReleaseDetail list option
        ReleaseSchedule: ReservesReserveHoldsResourcesReleaseSchedule
        /// The ReservePlan which produced this ReserveHold (i.e., resplan_123)
        ReservePlan: StripeId<Markers.ReservePlan> option
        /// The Charge which funded this ReserveHold (e.g., ch_123)
        SourceCharge: StripeId<Markers.Charge> option
        /// Which source balance type this ReserveHold reserves funds from. One of `bank_account`, `card`, or `fpx`.
        SourceType: ReserveHoldSourceType
    }

type ReserveHold with
    static member New(amount: int, created: DateTime, createdBy: ReserveHoldCreatedBy, currency: IsoTypes.IsoCurrencyCode, destination: ReserveHoldDestination, id: string, livemode: bool, reason: ReserveHoldReason, releaseSchedule: ReservesReserveHoldsResourcesReleaseSchedule, reservePlan: StripeId<Markers.ReservePlan> option, sourceCharge: StripeId<Markers.Charge> option, sourceType: ReserveHoldSourceType, ?amountReleasable: int, ?isReleasable: bool, ?metadata: Map<string, string>, ?releaseDetails: ReservesReserveHoldsResourcesReleaseDetail list) =
        {
            Amount = amount
            Created = created
            CreatedBy = createdBy
            Currency = currency
            Destination = destination
            Id = id
            Livemode = livemode
            Reason = reason
            ReleaseSchedule = releaseSchedule
            ReservePlan = reservePlan
            SourceCharge = sourceCharge
            SourceType = sourceType
            AmountReleasable = amountReleasable
            IsReleasable = isReleasable
            Metadata = metadata
            ReleaseDetails = releaseDetails
        }

module ReserveHold =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "reserve.hold"

/// Occurs when a reserve hold is created.
type ReserveHoldCreated = { Object: ReserveHold }

type ReserveHoldCreated with
    static member New(object: ReserveHold) =
        {
            Object = object
        }

/// Occurs when a reserve hold is updated.
type ReserveHoldUpdated = { Object: ReserveHold }

type ReserveHoldUpdated with
    static member New(object: ReserveHold) =
        {
            Object = object
        }

[<Struct>]
type ReservePlanCreatedBy =
    | Application
    | Stripe

[<Struct>]
type ReservePlanDestination =
    | Other
    | RiskReserved
    | SettlementReserved

[<Struct>]
type ReservePlanStatus =
    | Active
    | Disabled
    | Expired
    | Other

[<Struct>]
type ReservePlanType =
    | FixedRelease
    | ManualRelease
    | Other
    | RollingRelease

type ReservesReservePlansResourcesFixedRelease =
    {
        /// The time after which all reserved funds are requested for release.
        ReleaseAfter: int
        /// The time at which reserved funds are scheduled for release, automatically set to midnight UTC of the day after `release_after`.
        ScheduledRelease: DateTime
    }

type ReservesReservePlansResourcesFixedRelease with
    static member New(releaseAfter: int, scheduledRelease: DateTime) =
        {
            ReleaseAfter = releaseAfter
            ScheduledRelease = scheduledRelease
        }

type ReservesReservePlansResourcesManualRelease =
    { ReservesReservePlansResourcesManualRelease: string option }

type ReservesReservePlansResourcesManualRelease with
    static member New(?reservesReservePlansResourcesManualRelease: string option) =
        {
            ReservesReservePlansResourcesManualRelease = reservesReservePlansResourcesManualRelease |> Option.flatten
        }

type ReservesReservePlansResourcesRollingRelease =
    {
        /// The number of days to reserve funds before releasing.
        DaysAfterCharge: int
        /// The time at which the ReservePlan expires.
        ExpiresOn: int option
    }

type ReservesReservePlansResourcesRollingRelease with
    static member New(daysAfterCharge: int, expiresOn: int option) =
        {
            DaysAfterCharge = daysAfterCharge
            ExpiresOn = expiresOn
        }

/// ReservePlans are used to automatically place holds on a merchant's funds until the plan expires. It takes a portion of each incoming Charge (including those resulting from a Transfer from a platform account).
type ReservePlan =
    {
        /// The amount, in the smallest unit of the plan's currency, at or above which the plan pauses collection. Stripe compares the threshold with the amount in the plan's destination balance in that currency. The plan stays `active` and resumes collection when the balance falls below the threshold. Omitted if no threshold is set. The plan may briefly collect above the threshold while the collection status update propagates.
        CollectionThreshold: int option
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        Created: DateTime
        /// Indicates which party created this ReservePlan.
        CreatedBy: ReservePlanCreatedBy
        /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies). An unset currency indicates that the plan applies to all currencies.
        Currency: IsoTypes.IsoCurrencyCode option
        /// The balance destination to which the reserved funds are sent.
        Destination: ReservePlanDestination
        /// Time at which the ReservePlan was disabled.
        DisabledAt: DateTime option
        FixedRelease: ReservesReservePlansResourcesFixedRelease option
        /// Unique identifier for the object.
        Id: string
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        ManualRelease: ReservesReservePlansResourcesManualRelease option
        /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format.
        Metadata: Map<string, string> option
        /// The percent of each Charge to reserve.
        Percent: int
        RollingRelease: ReservesReservePlansResourcesRollingRelease option
        /// The current status of the ReservePlan. The ReservePlan only affects charges if it is `active`.
        Status: ReservePlanStatus
        /// The type of the ReservePlan.
        Type: ReservePlanType
    }

type ReservePlan with
    static member New(created: DateTime, createdBy: ReservePlanCreatedBy, currency: IsoTypes.IsoCurrencyCode option, destination: ReservePlanDestination, disabledAt: DateTime option, id: string, livemode: bool, percent: int, status: ReservePlanStatus, ``type``: ReservePlanType, ?collectionThreshold: int, ?fixedRelease: ReservesReservePlansResourcesFixedRelease, ?manualRelease: ReservesReservePlansResourcesManualRelease, ?metadata: Map<string, string>, ?rollingRelease: ReservesReservePlansResourcesRollingRelease) =
        {
            Created = created
            CreatedBy = createdBy
            Currency = currency
            Destination = destination
            DisabledAt = disabledAt
            Id = id
            Livemode = livemode
            Percent = percent
            Status = status
            Type = ``type``
            CollectionThreshold = collectionThreshold
            FixedRelease = fixedRelease
            ManualRelease = manualRelease
            Metadata = metadata
            RollingRelease = rollingRelease
        }

module ReservePlan =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "reserve.plan"

/// Occurs when a reserve plan is created.
type ReservePlanCreated = { Object: ReservePlan }

type ReservePlanCreated with
    static member New(object: ReservePlan) =
        {
            Object = object
        }

/// Occurs when a reserve plan is disabled.
type ReservePlanDisabled = { Object: ReservePlan }

type ReservePlanDisabled with
    static member New(object: ReservePlan) =
        {
            Object = object
        }

/// Occurs when a reserve plan expires.
type ReservePlanExpired = { Object: ReservePlan }

type ReservePlanExpired with
    static member New(object: ReservePlan) =
        {
            Object = object
        }

/// Occurs when a reserve plan is updated.
type ReservePlanUpdated = { Object: ReservePlan }

type ReservePlanUpdated with
    static member New(object: ReservePlan) =
        {
            Object = object
        }

[<Struct>]
type ReserveReleaseCreatedBy =
    | Application
    | Stripe

[<Struct>]
type ReserveReleaseDestination =
    | Other
    | Payments

[<Struct>]
type ReserveReleaseReason =
    | HoldExpired
    | HoldReleasedEarly
    | HoldReversed
    | PlanDisabled

[<Struct>]
type ReservesReserveReleasesResourcesSourceTransactionType =
    | Dispute
    | Refund

type ReservesReserveReleasesResourcesSourceTransaction =
    {
        /// The ID of the dispute.
        Dispute: StripeId<Markers.Dispute> option
        /// The ID of the refund.
        Refund: StripeId<Markers.Refund> option
        /// The type of source transaction.
        Type: ReservesReserveReleasesResourcesSourceTransactionType
    }

type ReservesReserveReleasesResourcesSourceTransaction with
    static member New(``type``: ReservesReserveReleasesResourcesSourceTransactionType, ?dispute: StripeId<Markers.Dispute>, ?refund: StripeId<Markers.Refund>) =
        {
            Type = ``type``
            Dispute = dispute
            Refund = refund
        }

/// ReserveReleases represent the release of funds from a ReserveHold.
type ReserveRelease =
    {
        /// Amount released. A positive integer representing how much is released in the [smallest currency unit](https://docs.stripe.com/currencies#zero-decimal).
        Amount: int
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        Created: DateTime
        /// Indicates which party created this ReserveRelease.
        CreatedBy: ReserveReleaseCreatedBy
        /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
        Currency: IsoTypes.IsoCurrencyCode
        /// The balance destination to which the released funds are sent.
        Destination: ReserveReleaseDestination
        /// Unique identifier for the object.
        Id: string
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format.
        Metadata: Map<string, string> option
        /// The reason for the ReserveRelease, indicating why the funds were released.
        Reason: ReserveReleaseReason
        /// The release timestamp of the funds.
        ReleasedAt: DateTime
        /// The ReserveHold this ReserveRelease is associated with.
        ReserveHold: StripeId<Markers.ReserveHold> option
        /// The ReservePlan ID this ReserveRelease is associated with. This field is only populated if a ReserveRelease is created by a ReservePlan disable operation, or from a scheduled ReservedHold expiry.
        ReservePlan: StripeId<Markers.ReservePlan> option
        SourceTransaction: ReservesReserveReleasesResourcesSourceTransaction option
    }

type ReserveRelease with
    static member New(amount: int, created: DateTime, createdBy: ReserveReleaseCreatedBy, currency: IsoTypes.IsoCurrencyCode, destination: ReserveReleaseDestination, id: string, livemode: bool, reason: ReserveReleaseReason, releasedAt: DateTime, reserveHold: StripeId<Markers.ReserveHold> option, reservePlan: StripeId<Markers.ReservePlan> option, ?metadata: Map<string, string>, ?sourceTransaction: ReservesReserveReleasesResourcesSourceTransaction) =
        {
            Amount = amount
            Created = created
            CreatedBy = createdBy
            Currency = currency
            Destination = destination
            Id = id
            Livemode = livemode
            Reason = reason
            ReleasedAt = releasedAt
            ReserveHold = reserveHold
            ReservePlan = reservePlan
            Metadata = metadata
            SourceTransaction = sourceTransaction
        }

module ReserveRelease =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "reserve.release"

/// Occurs when a reserve release is created.
type ReserveReleaseCreated = { Object: ReserveRelease }

type ReserveReleaseCreated with
    static member New(object: ReserveRelease) =
        {
            Object = object
        }

