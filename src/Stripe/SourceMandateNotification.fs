namespace Stripe.SourceMandateNotification

open System.Text.Json.Serialization
open FunStripe
open System
open Stripe.PaymentMethod

[<System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
type SourceMandateNotificationAcssDebitData =
    {
        /// The statement descriptor associate with the debit.
        StatementDescriptor: string option
    }

type SourceMandateNotificationAcssDebitData with
    static member New(?statementDescriptor: string) =
        {
            StatementDescriptor = statementDescriptor
        }

type SourceMandateNotificationBacsDebitData =
    {
        /// Last 4 digits of the account number associated with the debit.
        [<JsonPropertyName("last4")>]
        Last4: string option
    }

type SourceMandateNotificationBacsDebitData with
    static member New(?last4: string) =
        {
            Last4 = last4
        }

[<Struct>]
type SourceMandateNotificationReason =
    | MandateConfirmed
    | DebitInitiated

type SourceMandateNotificationSepaDebitData =
    {
        /// SEPA creditor ID.
        CreditorIdentifier: string option
        /// Last 4 digits of the account number associated with the debit.
        [<JsonPropertyName("last4")>]
        Last4: string option
        /// Mandate reference associated with the debit.
        MandateReference: string option
    }

type SourceMandateNotificationSepaDebitData with
    static member New(?creditorIdentifier: string, ?last4: string, ?mandateReference: string) =
        {
            CreditorIdentifier = creditorIdentifier
            Last4 = last4
            MandateReference = mandateReference
        }

[<Struct>]
type SourceMandateNotificationStatus =
    | Pending
    | Submitted

/// Source mandate notifications should be created when a notification related to
/// a source mandate must be sent to the payer. They will trigger a webhook or
/// deliver an email to the customer.
type SourceMandateNotification =
    {
        AcssDebit: SourceMandateNotificationAcssDebitData option
        /// A positive integer in the smallest currency unit (that is, 100 cents for $1.00, or 1 for ¥1, Japanese Yen being a zero-decimal currency) representing the amount associated with the mandate notification. The amount is expressed in the currency of the underlying source. Required if the notification type is `debit_initiated`.
        Amount: int option
        BacsDebit: SourceMandateNotificationBacsDebitData option
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        Created: DateTime
        /// Unique identifier for the object.
        Id: string
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        /// The reason of the mandate notification. Valid reasons are `mandate_confirmed` or `debit_initiated`.
        Reason: SourceMandateNotificationReason
        SepaDebit: SourceMandateNotificationSepaDebitData option
        Source: Source
        /// The status of the mandate notification. Valid statuses are `pending` or `submitted`.
        Status: SourceMandateNotificationStatus
        /// The type of source this mandate notification is attached to. Should be the source type identifier code for the payment method, such as `three_d_secure`.
        Type: string
    }

type SourceMandateNotification with
    static member New(amount: int option, created: DateTime, id: string, livemode: bool, reason: SourceMandateNotificationReason, source: Source, status: SourceMandateNotificationStatus, ``type``: string, ?acssDebit: SourceMandateNotificationAcssDebitData, ?bacsDebit: SourceMandateNotificationBacsDebitData, ?sepaDebit: SourceMandateNotificationSepaDebitData) =
        {
            Amount = amount
            Created = created
            Id = id
            Livemode = livemode
            Reason = reason
            Source = source
            Status = status
            Type = ``type``
            AcssDebit = acssDebit
            BacsDebit = bacsDebit
            SepaDebit = sepaDebit
        }

module SourceMandateNotification =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "source_mandate_notification"

