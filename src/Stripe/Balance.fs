namespace Stripe.Balance

open System.Text.Json.Serialization
open FunStripe
open System

[<System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
type BalanceAmountBySourceType =
    {
        /// Amount coming from [legacy US ACH payments](https://docs.stripe.com/ach-deprecated).
        BankAccount: int option
        /// Amount coming from most payment methods, including cards as well as [non-legacy bank debits](https://docs.stripe.com/payments/bank-debits).
        Card: int option
        /// Amount coming from [FPX](https://docs.stripe.com/payments/fpx), a Malaysian payment method.
        Fpx: int option
    }

type BalanceAmountBySourceType with
    static member New(?bankAccount: int, ?card: int, ?fpx: int) =
        {
            BankAccount = bankAccount
            Card = card
            Fpx = fpx
        }

type BalanceAmount =
    {
        /// Balance amount.
        Amount: int
        /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
        Currency: IsoTypes.IsoCurrencyCode
        SourceTypes: BalanceAmountBySourceType option
    }

type BalanceAmount with
    static member New(amount: int, currency: IsoTypes.IsoCurrencyCode, ?sourceTypes: BalanceAmountBySourceType) =
        {
            Amount = amount
            Currency = currency
            SourceTypes = sourceTypes
        }

type BalanceAmountAvailable =
    {
        /// Balance amount.
        Amount: int
        /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
        Currency: IsoTypes.IsoCurrencyCode
        SourceTypes: BalanceAmountBySourceType option
    }

type BalanceAmountAvailable with
    static member New(amount: int, currency: IsoTypes.IsoCurrencyCode, ?sourceTypes: BalanceAmountBySourceType) =
        {
            Amount = amount
            Currency = currency
            SourceTypes = sourceTypes
        }

type BalanceNetAvailable =
    {
        /// Net balance amount, subtracting fees from platform-set pricing.
        Amount: int
        /// ID of the external account for this net balance (not expandable).
        Destination: string
        SourceTypes: BalanceAmountBySourceType option
    }

type BalanceNetAvailable with
    static member New(amount: int, destination: string, ?sourceTypes: BalanceAmountBySourceType) =
        {
            Amount = amount
            Destination = destination
            SourceTypes = sourceTypes
        }

type BalanceAmountNet =
    {
        /// Balance amount.
        Amount: int
        /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
        Currency: IsoTypes.IsoCurrencyCode
        /// Breakdown of balance by destination.
        NetAvailable: BalanceNetAvailable list option
        SourceTypes: BalanceAmountBySourceType option
    }

type BalanceAmountNet with
    static member New(amount: int, currency: IsoTypes.IsoCurrencyCode, ?netAvailable: BalanceNetAvailable list, ?sourceTypes: BalanceAmountBySourceType) =
        {
            Amount = amount
            Currency = currency
            NetAvailable = netAvailable
            SourceTypes = sourceTypes
        }

type BalanceDetail =
    {
        /// Funds that are available for use.
        Available: BalanceAmount list
    }

type BalanceDetail with
    static member New(available: BalanceAmount list) =
        {
            Available = available
        }

type BalanceDetailUngated =
    {
        /// Funds that are available for use.
        Available: BalanceAmount list
        /// Funds that are pending
        Pending: BalanceAmount list
    }

type BalanceDetailUngated with
    static member New(available: BalanceAmount list, pending: BalanceAmount list) =
        {
            Available = available
            Pending = pending
        }

/// This is an object representing your Stripe balance. You can retrieve it to see
/// the balance currently on your Stripe account.
/// The top-level `available` and `pending` comprise your "payments balance."
/// Related guide: [Balances and settlement time](https://docs.stripe.com/payments/balances), [Understanding Connect account balances](https://docs.stripe.com/connect/account-balances)
type Balance =
    {
        /// Available funds that you can transfer or pay out automatically by Stripe or explicitly through the [Transfers API](https://docs.stripe.com/api#transfers) or [Payouts API](https://docs.stripe.com/api#payouts). You can find the available balance for each currency and payment type in the `source_types` property.
        Available: BalanceAmountAvailable list
        /// Funds held due to negative balances on connected accounts where [account.controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts. You can find the connect reserve balance for each currency and payment type in the `source_types` property.
        ConnectReserved: BalanceAmount list option
        /// Funds that you can pay out using Instant Payouts.
        InstantAvailable: BalanceAmountNet list option
        Issuing: BalanceDetail option
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        /// Funds that aren't available in the balance yet. You can find the pending balance for each currency and each payment type in the `source_types` property.
        Pending: BalanceAmount list
        RefundAndDisputePrefunding: BalanceDetailUngated option
    }

type Balance with
    static member New(available: BalanceAmountAvailable list, livemode: bool, pending: BalanceAmount list, ?connectReserved: BalanceAmount list, ?instantAvailable: BalanceAmountNet list, ?issuing: BalanceDetail, ?refundAndDisputePrefunding: BalanceDetailUngated) =
        {
            Available = available
            Livemode = livemode
            Pending = pending
            ConnectReserved = connectReserved
            InstantAvailable = instantAvailable
            Issuing = issuing
            RefundAndDisputePrefunding = refundAndDisputePrefunding
        }

module Balance =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "balance"

/// Occurs whenever your Stripe balance has been updated (e.g., when a charge is available to be paid out). By default, Stripe automatically transfers funds in your balance to your bank account on a daily basis. This event is not fired for negative transactions.
type BalanceAvailable = { Object: Balance }

type BalanceAvailable with
    static member New(object: Balance) =
        {
            Object = object
        }

