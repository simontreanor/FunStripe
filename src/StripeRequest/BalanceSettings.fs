namespace StripeRequest.BalanceSettings

open FunStripe
open System.Text.Json.Serialization
open Stripe.BalanceSettings
open System

[<System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
module BalanceSettings =

    type RetrieveOptions =
        {
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
        }

    type RetrieveOptions with
        static member New(?expand: string list) =
            {
                Expand = expand
            }

    type Update'PaymentsPayoutsScheduleInterval =
        | Daily
        | Manual
        | Monthly
        | Weekly

    type Update'PaymentsPayoutsScheduleWeeklyPayoutDays =
        | Friday
        | Monday
        | Thursday
        | Tuesday
        | Wednesday

    type Update'PaymentsPayoutsSchedule =
        {
            /// How frequently available funds are paid out. One of: `daily`, `manual`, `weekly`, or `monthly`. Default is `daily`.
            [<Config.Form>]
            Interval: Update'PaymentsPayoutsScheduleInterval option
            /// The days of the month when available funds are paid out, specified as an array of numbers between 1--31. Payouts nominally scheduled between the 29th and 31st of the month are instead sent on the last day of a shorter month. Required and applicable only if `interval` is `monthly`.
            [<Config.Form>]
            MonthlyPayoutDays: int list option
            /// The days of the week when available funds are paid out, specified as an array, e.g., [`monday`, `tuesday`]. Required and applicable only if `interval` is `weekly`.
            [<Config.Form>]
            WeeklyPayoutDays: Update'PaymentsPayoutsScheduleWeeklyPayoutDays list option
        }

    type Update'PaymentsPayoutsSchedule with
        static member New(?interval: Update'PaymentsPayoutsScheduleInterval, ?monthlyPayoutDays: int list, ?weeklyPayoutDays: Update'PaymentsPayoutsScheduleWeeklyPayoutDays list) =
            {
                Interval = interval
                MonthlyPayoutDays = monthlyPayoutDays
                WeeklyPayoutDays = weeklyPayoutDays
            }

    type Update'PaymentsPayouts =
        {
            /// Configures per-currency rules for automatically transferring funds from the payments balance to a FinancialAccount.
            [<Config.Form>]
            AutomaticTransferRulesByCurrency: Choice<Map<string, string>,string> option
            /// The minimum balance amount to retain per currency after automatic payouts. Only funds that exceed these amounts are paid out. Learn more about the [minimum balances for automatic payouts](/payouts/minimum-balances-for-automatic-payouts).
            [<Config.Form>]
            MinimumBalanceByCurrency: Choice<Map<string, string>,string> option
            /// Details on when funds from charges are available, and when they are paid out to an external account. For details, see [Manage payout schedule](/connect/manage-payout-schedule).
            [<Config.Form>]
            Schedule: Update'PaymentsPayoutsSchedule option
            /// The text that appears on the bank account statement for payouts. If not set, this defaults to the platform's bank descriptor as set in the Dashboard.
            [<Config.Form>]
            StatementDescriptor: string option
        }

    type Update'PaymentsPayouts with
        static member New(?automaticTransferRulesByCurrency: Choice<Map<string, string>,string>, ?minimumBalanceByCurrency: Choice<Map<string, string>,string>, ?schedule: Update'PaymentsPayoutsSchedule, ?statementDescriptor: string) =
            {
                AutomaticTransferRulesByCurrency = automaticTransferRulesByCurrency
                MinimumBalanceByCurrency = minimumBalanceByCurrency
                Schedule = schedule
                StatementDescriptor = statementDescriptor
            }

    type Update'PaymentsSettlementTimingStartOfDayStartOfDay =
        {
            /// Hour at which the customized start of day begins according to the given timezone. Must be a [supported customized start of day hour](/connect/customized-start-of-day#available-timezones-and-cutoffs).
            [<Config.Form>]
            Hour: int option
            /// Minutes at which the customized start of day begins according to the given timezone. Must be either 0 or 30.
            [<Config.Form>]
            Minutes: int option
            /// Timezone for the customized start of day. Must be a [supported customized start of day timezone](/connect/customized-start-of-day#available-timezones-and-cutoffs).
            [<Config.Form>]
            Timezone: string option
        }

    type Update'PaymentsSettlementTimingStartOfDayStartOfDay with
        static member New(?hour: int, ?minutes: int, ?timezone: string) =
            {
                Hour = hour
                Minutes = minutes
                Timezone = timezone
            }

    type Update'PaymentsSettlementTiming =
        {
            /// Change `delay_days` for this account, which determines the number of days charge funds are held before becoming available. The maximum value is 31. Passing an empty string to `delay_days_override` will return `delay_days` to the default, which is the lowest available value for the account. [Learn more about controlling delay days](/connect/manage-payout-schedule).
            [<Config.Form>]
            DelayDaysOverride: Choice<int,string> option
            /// Customized start of day configuration for automatic payouts to group and send payments in local timezones with a customized day starting time. For details, see our [Customized start of day](/connect/customized-start-of-day) documentation.
            [<Config.Form>]
            StartOfDay: Choice<Update'PaymentsSettlementTimingStartOfDayStartOfDay,string> option
        }

    type Update'PaymentsSettlementTiming with
        static member New(?delayDaysOverride: Choice<int,string>, ?startOfDay: Choice<Update'PaymentsSettlementTimingStartOfDayStartOfDay,string>) =
            {
                DelayDaysOverride = delayDaysOverride
                StartOfDay = startOfDay
            }

    type Update'Payments =
        {
            /// A Boolean indicating whether Stripe should try to reclaim negative balances from an attached bank account. For details, see [Understanding Connect Account Balances](/connect/account-balances).
            [<Config.Form>]
            DebitNegativeBalances: bool option
            /// Settings specific to the account's payouts.
            [<Config.Form>]
            Payouts: Update'PaymentsPayouts option
            /// A hash of settlement currencies to update. Each key is an ISO 4217 currency code, and the value is either `enabled` or `disabled`.
            [<Config.Form>]
            SettlementCurrencies: Map<string, string> option
            /// Settings related to the account's balance settlement timing.
            [<Config.Form>]
            SettlementTiming: Update'PaymentsSettlementTiming option
        }

    type Update'Payments with
        static member New(?debitNegativeBalances: bool, ?payouts: Update'PaymentsPayouts, ?settlementCurrencies: Map<string, string>, ?settlementTiming: Update'PaymentsSettlementTiming) =
            {
                DebitNegativeBalances = debitNegativeBalances
                Payouts = payouts
                SettlementCurrencies = settlementCurrencies
                SettlementTiming = settlementTiming
            }

    type UpdateOptions =
        {
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Settings that apply to the [Payments Balance](https://docs.stripe.com/api/balance).
            [<Config.Form>]
            Payments: Update'Payments option
        }

    type UpdateOptions with
        static member New(?expand: string list, ?payments: Update'Payments) =
            {
                Expand = expand
                Payments = payments
            }

    ///<p>Retrieves balance settings for a given connected account.
    /// Related guide: <a href="/connect/authentication">Making API calls for connected accounts</a></p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/balance_settings"
        |> RestApi.getAsync<BalanceSettings> settings qs

    ///<p>Updates balance settings for a given connected account.
    /// Related guide: <a href="/connect/authentication">Making API calls for connected accounts</a></p>
    let Update settings (options: UpdateOptions) =
        $"/v1/balance_settings"
        |> RestApi.postAsync<_, BalanceSettings> settings (Map.empty) options

