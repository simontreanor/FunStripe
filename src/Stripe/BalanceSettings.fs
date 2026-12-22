namespace Stripe.BalanceSettings

open System.Text.Json.Serialization
open FunStripe
open System

[<Struct; System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
type BalanceSettingsResourcePaymentsSettlementCurrencies =
    | Disabled
    | Enabled
    | RestrictedByApplication

[<Struct>]
type BalanceSettingsResourceAutomaticTransferRuleType =
    | TransferAll
    | TransferUpToAmount

type BalanceSettingsResourceAutomaticTransferRule =
    {
        /// The ID of the FinancialAccount that funds will be transferred to during automatic transfers.
        PayoutMethod: string
        /// The maximum amount in minor units to transfer to the FinancialAccount. Only applicable when `type` is `transfer_up_to_amount`.
        TransferUpToAmount: int option
        /// The type of automatic transfer rule.
        Type: BalanceSettingsResourceAutomaticTransferRuleType
    }

type BalanceSettingsResourceAutomaticTransferRule with
    static member New(payoutMethod: string, transferUpToAmount: int option, ``type``: BalanceSettingsResourceAutomaticTransferRuleType) =
        {
            PayoutMethod = payoutMethod
            TransferUpToAmount = transferUpToAmount
            Type = ``type``
        }

[<Struct>]
type BalanceSettingsResourcePayoutScheduleInterval =
    | Daily
    | Manual
    | Monthly
    | Weekly

[<Struct>]
type BalanceSettingsResourcePayoutScheduleWeeklyPayoutDays =
    | Friday
    | Monday
    | Thursday
    | Tuesday
    | Wednesday

type BalanceSettingsResourcePayoutSchedule =
    {
        /// How frequently funds will be paid out. One of `manual` (payouts only created via API call), `daily`, `weekly`, or `monthly`.
        Interval: BalanceSettingsResourcePayoutScheduleInterval option
        /// The day of the month funds will be paid out. Only shown if `interval` is monthly. Payouts scheduled between the 29th and 31st of the month are sent on the last day of shorter months.
        MonthlyPayoutDays: int list option
        /// The days of the week when available funds are paid out, specified as an array, for example, [`monday`, `tuesday`]. Only shown if `interval` is weekly.
        WeeklyPayoutDays: BalanceSettingsResourcePayoutScheduleWeeklyPayoutDays list option
    }

type BalanceSettingsResourcePayoutSchedule with
    static member New(interval: BalanceSettingsResourcePayoutScheduleInterval option, ?monthlyPayoutDays: int list, ?weeklyPayoutDays: BalanceSettingsResourcePayoutScheduleWeeklyPayoutDays list) =
        {
            Interval = interval
            MonthlyPayoutDays = monthlyPayoutDays
            WeeklyPayoutDays = weeklyPayoutDays
        }

[<Struct>]
type BalanceSettingsResourcePayoutsStatus =
    | Disabled
    | Enabled

type BalanceSettingsResourcePayouts =
    {
        /// Configures per-currency rules for automatically transferring funds from the payments balance to a FinancialAccount.
        AutomaticTransferRulesByCurrency: Map<string, BalanceSettingsResourceAutomaticTransferRule list> option
        /// The minimum balance amount to retain per currency after automatic payouts. Only funds that exceed these amounts are paid out. Learn more about the [minimum balances for automatic payouts](/payouts/minimum-balances-for-automatic-payouts).
        MinimumBalanceByCurrency: Map<string, int> option
        /// Details on when funds from charges are available, and when they are paid out to an external account. For details, see [Manage payout schedule](https://docs.stripe.com/connect/manage-payout-schedule).
        Schedule: BalanceSettingsResourcePayoutSchedule option
        /// The text that appears on the bank account statement for payouts. If not set, this defaults to the platform's bank descriptor as set in the Dashboard.
        StatementDescriptor: string option
        /// Whether the funds in this account can be paid out.
        Status: BalanceSettingsResourcePayoutsStatus
    }

type BalanceSettingsResourcePayouts with
    static member New(automaticTransferRulesByCurrency: Map<string, BalanceSettingsResourceAutomaticTransferRule list> option, minimumBalanceByCurrency: Map<string, int> option, schedule: BalanceSettingsResourcePayoutSchedule option, statementDescriptor: string option, status: BalanceSettingsResourcePayoutsStatus) =
        {
            AutomaticTransferRulesByCurrency = automaticTransferRulesByCurrency
            MinimumBalanceByCurrency = minimumBalanceByCurrency
            Schedule = schedule
            StatementDescriptor = statementDescriptor
            Status = status
        }

type BalanceSettingsResourceStartOfDay =
    {
        /// Hour at which the customized start of day begins according to the given timezone. Must be a [supported customized start of day hour](/connect/customized-start-of-day#available-timezones-and-cutoffs).
        Hour: int
        /// Minutes at which the customized start of day begins according to the given timezone. Must be either 0 or 30.
        Minutes: int
        /// Timezone for the customized start of day. Must be a [supported customized start of day timezone](/connect/customized-start-of-day#available-timezones-and-cutoffs).
        Timezone: string
    }

type BalanceSettingsResourceStartOfDay with
    static member New(hour: int, minutes: int, timezone: string) =
        {
            Hour = hour
            Minutes = minutes
            Timezone = timezone
        }

type BalanceSettingsResourceSettlementTiming =
    {
        /// The number of days charge funds are held before becoming available.
        DelayDays: int
        /// The number of days charge funds are held before becoming available. If present, overrides the default, or minimum available, for the account.
        DelayDaysOverride: int option
        /// Customized start of day configuration for automatic payouts to group and send payments in local timezones with a customized day starting time. For details, see our [Customized start of day](/connect/customized-start-of-day) documentation.
        StartOfDay: BalanceSettingsResourceStartOfDay option
    }

type BalanceSettingsResourceSettlementTiming with
    static member New(delayDays: int, startOfDay: BalanceSettingsResourceStartOfDay option, ?delayDaysOverride: int) =
        {
            DelayDays = delayDays
            StartOfDay = startOfDay
            DelayDaysOverride = delayDaysOverride
        }

type BalanceSettingsResourcePayments =
    {
        /// A Boolean indicating if Stripe should try to reclaim negative balances from an attached bank account. See [Understanding Connect account balances](/connect/account-balances) for details. The default value is `false` when [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts, otherwise `true`.
        DebitNegativeBalances: bool option
        /// The default settlement currency for the account.
        DefaultSettlementCurrency: IsoTypes.IsoCurrencyCode
        /// Settings specific to the account's payouts.
        Payouts: BalanceSettingsResourcePayouts option
        /// A hash of settlement currencies and their states. Each key is an ISO 4217 currency code, and the value is one of `enabled`, `disabled`, or `restricted_by_application`.
        SettlementCurrencies: Map<string, BalanceSettingsResourcePaymentsSettlementCurrencies> option
        SettlementTiming: BalanceSettingsResourceSettlementTiming
    }

type BalanceSettingsResourcePayments with
    static member New(debitNegativeBalances: bool option, defaultSettlementCurrency: IsoTypes.IsoCurrencyCode, payouts: BalanceSettingsResourcePayouts option, settlementCurrencies: Map<string, BalanceSettingsResourcePaymentsSettlementCurrencies> option, settlementTiming: BalanceSettingsResourceSettlementTiming) =
        {
            DebitNegativeBalances = debitNegativeBalances
            DefaultSettlementCurrency = defaultSettlementCurrency
            Payouts = payouts
            SettlementCurrencies = settlementCurrencies
            SettlementTiming = settlementTiming
        }

/// Options for customizing account balances and payout settings for a Stripe platform’s connected accounts.
type BalanceSettings =
    { Payments: BalanceSettingsResourcePayments }

type BalanceSettings with
    static member New(payments: BalanceSettingsResourcePayments) =
        {
            Payments = payments
        }

module BalanceSettings =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "balance_settings"

/// Occurs whenever a balance settings status or property has changed.
type BalanceSettingsUpdated = { Object: BalanceSettings }

type BalanceSettingsUpdated with
    static member New(object: BalanceSettings) =
        {
            Object = object
        }

