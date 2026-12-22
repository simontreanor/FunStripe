namespace StripeRequest.Accounts

open FunStripe
open System.Text.Json.Serialization
open Stripe.Capability
open Stripe.LoginLink
open Stripe.PaymentMethod
open System

[<System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
module Accounts =

    type ListOptions =
        {
            /// Only return connected accounts that were created during the given date interval.
            [<Config.Query>]
            Created: int option
            /// A cursor for use in pagination. `ending_before` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, starting with `obj_bar`, your subsequent call can include `ending_before=obj_bar` in order to fetch the previous page of the list.
            [<Config.Query>]
            EndingBefore: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the default is 10.
            [<Config.Query>]
            Limit: int option
            /// A cursor for use in pagination. `starting_after` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, ending with `obj_foo`, your subsequent call can include `starting_after=obj_foo` in order to fetch the next page of the list.
            [<Config.Query>]
            StartingAfter: string option
        }

    type ListOptions with
        static member New(?created: int, ?endingBefore: string, ?expand: string list, ?limit: int, ?startingAfter: string) =
            {
                Created = created
                EndingBefore = endingBefore
                Expand = expand
                Limit = limit
                StartingAfter = startingAfter
            }

    type Create'BusinessProfileAnnualRevenue =
        {
            /// A non-negative integer representing the amount in the [smallest currency unit](/currencies#zero-decimal).
            [<Config.Form>]
            Amount: int option
            /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
            [<Config.Form>]
            Currency: IsoTypes.IsoCurrencyCode option
            /// The close-out date of the preceding fiscal year in ISO 8601 format. E.g. 2023-12-31 for the 31st of December, 2023.
            [<Config.Form>]
            FiscalYearEnd: string option
        }

    type Create'BusinessProfileAnnualRevenue with
        static member New(?amount: int, ?currency: IsoTypes.IsoCurrencyCode, ?fiscalYearEnd: string) =
            {
                Amount = amount
                Currency = currency
                FiscalYearEnd = fiscalYearEnd
            }

    type Create'BusinessProfileMinorityOwnedBusinessDesignation =
        | LgbtqiOwnedBusiness
        | MinorityOwnedBusiness
        | NoneOfTheseApply
        | PreferNotToAnswer
        | WomenOwnedBusiness

    type Create'BusinessProfileMonthlyEstimatedRevenue =
        {
            /// A non-negative integer representing how much to charge in the [smallest currency unit](/currencies#zero-decimal).
            [<Config.Form>]
            Amount: int option
            /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
            [<Config.Form>]
            Currency: IsoTypes.IsoCurrencyCode option
        }

    type Create'BusinessProfileMonthlyEstimatedRevenue with
        static member New(?amount: int, ?currency: IsoTypes.IsoCurrencyCode) =
            {
                Amount = amount
                Currency = currency
            }

    type Create'BusinessProfileSupportAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Create'BusinessProfileSupportAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Create'BusinessProfile =
        {
            /// The applicant's gross annual revenue for its preceding fiscal year.
            [<Config.Form>]
            AnnualRevenue: Create'BusinessProfileAnnualRevenue option
            /// An estimated upper bound of employees, contractors, vendors, etc. currently working for the business.
            [<Config.Form>]
            EstimatedWorkerCount: int option
            /// [The merchant category code for the account](/connect/setting-mcc). MCCs are used to classify businesses based on the goods or services they provide.
            [<Config.Form>]
            Mcc: string option
            /// Whether the business is a minority-owned, women-owned, and/or LGBTQI+ -owned business.
            [<Config.Form>]
            MinorityOwnedBusinessDesignation: Create'BusinessProfileMinorityOwnedBusinessDesignation list option
            /// An estimate of the monthly revenue of the business. Only accepted for accounts in Brazil and India.
            [<Config.Form>]
            MonthlyEstimatedRevenue: Create'BusinessProfileMonthlyEstimatedRevenue option
            /// The customer-facing business name.
            [<Config.Form>]
            Name: string option
            /// Internal-only description of the product sold by, or service provided by, the business. Used by Stripe for risk and underwriting purposes.
            [<Config.Form>]
            ProductDescription: string option
            /// A link to the business's publicly available terms related to the Specified Commercial Transaction Act. Used by the Checkout product and for Japanese payment methods.
            [<Config.Form>]
            SpecifiedCommercialTransactionsActUrl: Choice<string,string> option
            /// A publicly available mailing address for sending support issues to.
            [<Config.Form>]
            SupportAddress: Create'BusinessProfileSupportAddress option
            /// A publicly available email address for sending support issues to.
            [<Config.Form>]
            SupportEmail: string option
            /// A publicly available phone number to call with support issues.
            [<Config.Form>]
            SupportPhone: string option
            /// A publicly available website for handling support issues.
            [<Config.Form>]
            SupportUrl: Choice<string,string> option
            /// The business's publicly available website.
            [<Config.Form>]
            Url: string option
        }

    type Create'BusinessProfile with
        static member New(?annualRevenue: Create'BusinessProfileAnnualRevenue, ?estimatedWorkerCount: int, ?mcc: string, ?minorityOwnedBusinessDesignation: Create'BusinessProfileMinorityOwnedBusinessDesignation list, ?monthlyEstimatedRevenue: Create'BusinessProfileMonthlyEstimatedRevenue, ?name: string, ?productDescription: string, ?specifiedCommercialTransactionsActUrl: Choice<string,string>, ?supportAddress: Create'BusinessProfileSupportAddress, ?supportEmail: string, ?supportPhone: string, ?supportUrl: Choice<string,string>, ?url: string) =
            {
                AnnualRevenue = annualRevenue
                EstimatedWorkerCount = estimatedWorkerCount
                Mcc = mcc
                MinorityOwnedBusinessDesignation = minorityOwnedBusinessDesignation
                MonthlyEstimatedRevenue = monthlyEstimatedRevenue
                Name = name
                ProductDescription = productDescription
                SpecifiedCommercialTransactionsActUrl = specifiedCommercialTransactionsActUrl
                SupportAddress = supportAddress
                SupportEmail = supportEmail
                SupportPhone = supportPhone
                SupportUrl = supportUrl
                Url = url
            }

    type Create'BusinessType =
        | Company
        | GovernmentEntity
        | Individual
        | NonProfit

    type Create'CapabilitiesAcssDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesAcssDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesAffirmPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesAffirmPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesAfterpayClearpayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesAfterpayClearpayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesAlmaPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesAlmaPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesAmazonPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesAmazonPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesAppDistribution =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesAppDistribution with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesAuBecsDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesAuBecsDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesBacsDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesBacsDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesBancontactPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesBancontactPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesBilliePayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesBilliePayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesBizumPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesBizumPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesBlikPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesBlikPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesBlikRecurringPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesBlikRecurringPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesBoletoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesBoletoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesCardIssuing =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesCardIssuing with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesCardPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesCardPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesCartesBancairesPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesCartesBancairesPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesCashappPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesCashappPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesCryptoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesCryptoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesEpsPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesEpsPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesFpxPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesFpxPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesGbBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesGbBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesGiropayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesGiropayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesGrabpayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesGrabpayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesIdealPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesIdealPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesIndiaInternationalPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesIndiaInternationalPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesJcbPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesJcbPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesJpBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesJpBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesKakaoPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesKakaoPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesKlarnaPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesKlarnaPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesKonbiniPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesKonbiniPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesKrCardPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesKrCardPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesLegacyPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesLegacyPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesLinkPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesLinkPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesMbWayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesMbWayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesMobilepayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesMobilepayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesMultibancoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesMultibancoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesMxBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesMxBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesNaverPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesNaverPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesNzBankAccountBecsDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesNzBankAccountBecsDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesOxxoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesOxxoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesP24Payments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesP24Payments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesPayByBankPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesPayByBankPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesPaycoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesPaycoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesPaynowPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesPaynowPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesPaypayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesPaypayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesPaytoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesPaytoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesPixPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesPixPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesPromptpayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesPromptpayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesRevolutPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesRevolutPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesSamsungPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesSamsungPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesSatispayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesSatispayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesScalapayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesScalapayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesSepaBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesSepaBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesSepaDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesSepaDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesSequraPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesSequraPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesSofortPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesSofortPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesSunbitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesSunbitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesSwishPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesSwishPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesTaxReportingUs1099K =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesTaxReportingUs1099K with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesTaxReportingUs1099Misc =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesTaxReportingUs1099Misc with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesTransfers =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesTransfers with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesTreasury =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesTreasury with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesTwintPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesTwintPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesUpiPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesUpiPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesUsBankAccountAchPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesUsBankAccountAchPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesUsBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesUsBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesVippsPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesVippsPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesWeroPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesWeroPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'CapabilitiesZipPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Create'CapabilitiesZipPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Create'Capabilities =
        {
            /// The acss_debit_payments capability.
            [<Config.Form>]
            AcssDebitPayments: Create'CapabilitiesAcssDebitPayments option
            /// The affirm_payments capability.
            [<Config.Form>]
            AffirmPayments: Create'CapabilitiesAffirmPayments option
            /// The afterpay_clearpay_payments capability.
            [<Config.Form>]
            AfterpayClearpayPayments: Create'CapabilitiesAfterpayClearpayPayments option
            /// The alma_payments capability.
            [<Config.Form>]
            AlmaPayments: Create'CapabilitiesAlmaPayments option
            /// The amazon_pay_payments capability.
            [<Config.Form>]
            AmazonPayPayments: Create'CapabilitiesAmazonPayPayments option
            /// The app_distribution capability.
            [<Config.Form>]
            AppDistribution: Create'CapabilitiesAppDistribution option
            /// The au_becs_debit_payments capability.
            [<Config.Form>]
            AuBecsDebitPayments: Create'CapabilitiesAuBecsDebitPayments option
            /// The bacs_debit_payments capability.
            [<Config.Form>]
            BacsDebitPayments: Create'CapabilitiesBacsDebitPayments option
            /// The bancontact_payments capability.
            [<Config.Form>]
            BancontactPayments: Create'CapabilitiesBancontactPayments option
            /// The bank_transfer_payments capability.
            [<Config.Form>]
            BankTransferPayments: Create'CapabilitiesBankTransferPayments option
            /// The billie_payments capability.
            [<Config.Form>]
            BilliePayments: Create'CapabilitiesBilliePayments option
            /// The bizum_payments capability.
            [<Config.Form>]
            BizumPayments: Create'CapabilitiesBizumPayments option
            /// The blik_payments capability.
            [<Config.Form>]
            BlikPayments: Create'CapabilitiesBlikPayments option
            /// The blik_recurring_payments capability.
            [<Config.Form>]
            BlikRecurringPayments: Create'CapabilitiesBlikRecurringPayments option
            /// The boleto_payments capability.
            [<Config.Form>]
            BoletoPayments: Create'CapabilitiesBoletoPayments option
            /// The card_issuing capability.
            [<Config.Form>]
            CardIssuing: Create'CapabilitiesCardIssuing option
            /// The card_payments capability.
            [<Config.Form>]
            CardPayments: Create'CapabilitiesCardPayments option
            /// The cartes_bancaires_payments capability.
            [<Config.Form>]
            CartesBancairesPayments: Create'CapabilitiesCartesBancairesPayments option
            /// The cashapp_payments capability.
            [<Config.Form>]
            CashappPayments: Create'CapabilitiesCashappPayments option
            /// The crypto_payments capability.
            [<Config.Form>]
            CryptoPayments: Create'CapabilitiesCryptoPayments option
            /// The eps_payments capability.
            [<Config.Form>]
            EpsPayments: Create'CapabilitiesEpsPayments option
            /// The fpx_payments capability.
            [<Config.Form>]
            FpxPayments: Create'CapabilitiesFpxPayments option
            /// The gb_bank_transfer_payments capability.
            [<Config.Form>]
            GbBankTransferPayments: Create'CapabilitiesGbBankTransferPayments option
            /// The giropay_payments capability.
            [<Config.Form>]
            GiropayPayments: Create'CapabilitiesGiropayPayments option
            /// The grabpay_payments capability.
            [<Config.Form>]
            GrabpayPayments: Create'CapabilitiesGrabpayPayments option
            /// The ideal_payments capability.
            [<Config.Form>]
            IdealPayments: Create'CapabilitiesIdealPayments option
            /// The india_international_payments capability.
            [<Config.Form>]
            IndiaInternationalPayments: Create'CapabilitiesIndiaInternationalPayments option
            /// The jcb_payments capability.
            [<Config.Form>]
            JcbPayments: Create'CapabilitiesJcbPayments option
            /// The jp_bank_transfer_payments capability.
            [<Config.Form>]
            JpBankTransferPayments: Create'CapabilitiesJpBankTransferPayments option
            /// The kakao_pay_payments capability.
            [<Config.Form>]
            KakaoPayPayments: Create'CapabilitiesKakaoPayPayments option
            /// The klarna_payments capability.
            [<Config.Form>]
            KlarnaPayments: Create'CapabilitiesKlarnaPayments option
            /// The konbini_payments capability.
            [<Config.Form>]
            KonbiniPayments: Create'CapabilitiesKonbiniPayments option
            /// The kr_card_payments capability.
            [<Config.Form>]
            KrCardPayments: Create'CapabilitiesKrCardPayments option
            /// The legacy_payments capability.
            [<Config.Form>]
            LegacyPayments: Create'CapabilitiesLegacyPayments option
            /// The link_payments capability.
            [<Config.Form>]
            LinkPayments: Create'CapabilitiesLinkPayments option
            /// The mb_way_payments capability.
            [<Config.Form>]
            MbWayPayments: Create'CapabilitiesMbWayPayments option
            /// The mobilepay_payments capability.
            [<Config.Form>]
            MobilepayPayments: Create'CapabilitiesMobilepayPayments option
            /// The multibanco_payments capability.
            [<Config.Form>]
            MultibancoPayments: Create'CapabilitiesMultibancoPayments option
            /// The mx_bank_transfer_payments capability.
            [<Config.Form>]
            MxBankTransferPayments: Create'CapabilitiesMxBankTransferPayments option
            /// The naver_pay_payments capability.
            [<Config.Form>]
            NaverPayPayments: Create'CapabilitiesNaverPayPayments option
            /// The nz_bank_account_becs_debit_payments capability.
            [<Config.Form>]
            NzBankAccountBecsDebitPayments: Create'CapabilitiesNzBankAccountBecsDebitPayments option
            /// The oxxo_payments capability.
            [<Config.Form>]
            OxxoPayments: Create'CapabilitiesOxxoPayments option
            /// The p24_payments capability.
            [<JsonPropertyName("p24_payments"); Config.Form>]
            P24Payments: Create'CapabilitiesP24Payments option
            /// The pay_by_bank_payments capability.
            [<Config.Form>]
            PayByBankPayments: Create'CapabilitiesPayByBankPayments option
            /// The payco_payments capability.
            [<Config.Form>]
            PaycoPayments: Create'CapabilitiesPaycoPayments option
            /// The paynow_payments capability.
            [<Config.Form>]
            PaynowPayments: Create'CapabilitiesPaynowPayments option
            /// The paypay_payments capability.
            [<Config.Form>]
            PaypayPayments: Create'CapabilitiesPaypayPayments option
            /// The payto_payments capability.
            [<Config.Form>]
            PaytoPayments: Create'CapabilitiesPaytoPayments option
            /// The pix_payments capability.
            [<Config.Form>]
            PixPayments: Create'CapabilitiesPixPayments option
            /// The promptpay_payments capability.
            [<Config.Form>]
            PromptpayPayments: Create'CapabilitiesPromptpayPayments option
            /// The revolut_pay_payments capability.
            [<Config.Form>]
            RevolutPayPayments: Create'CapabilitiesRevolutPayPayments option
            /// The samsung_pay_payments capability.
            [<Config.Form>]
            SamsungPayPayments: Create'CapabilitiesSamsungPayPayments option
            /// The satispay_payments capability.
            [<Config.Form>]
            SatispayPayments: Create'CapabilitiesSatispayPayments option
            /// The scalapay_payments capability.
            [<Config.Form>]
            ScalapayPayments: Create'CapabilitiesScalapayPayments option
            /// The sepa_bank_transfer_payments capability.
            [<Config.Form>]
            SepaBankTransferPayments: Create'CapabilitiesSepaBankTransferPayments option
            /// The sepa_debit_payments capability.
            [<Config.Form>]
            SepaDebitPayments: Create'CapabilitiesSepaDebitPayments option
            /// The sequra_payments capability.
            [<Config.Form>]
            SequraPayments: Create'CapabilitiesSequraPayments option
            /// The sofort_payments capability.
            [<Config.Form>]
            SofortPayments: Create'CapabilitiesSofortPayments option
            /// The sunbit_payments capability.
            [<Config.Form>]
            SunbitPayments: Create'CapabilitiesSunbitPayments option
            /// The swish_payments capability.
            [<Config.Form>]
            SwishPayments: Create'CapabilitiesSwishPayments option
            /// The tax_reporting_us_1099_k capability.
            [<JsonPropertyName("tax_reporting_us_1099_k"); Config.Form>]
            TaxReportingUs1099K: Create'CapabilitiesTaxReportingUs1099K option
            /// The tax_reporting_us_1099_misc capability.
            [<JsonPropertyName("tax_reporting_us_1099_misc"); Config.Form>]
            TaxReportingUs1099Misc: Create'CapabilitiesTaxReportingUs1099Misc option
            /// The transfers capability.
            [<Config.Form>]
            Transfers: Create'CapabilitiesTransfers option
            /// The treasury capability.
            [<Config.Form>]
            Treasury: Create'CapabilitiesTreasury option
            /// The twint_payments capability.
            [<Config.Form>]
            TwintPayments: Create'CapabilitiesTwintPayments option
            /// The upi_payments capability.
            [<Config.Form>]
            UpiPayments: Create'CapabilitiesUpiPayments option
            /// The us_bank_account_ach_payments capability.
            [<Config.Form>]
            UsBankAccountAchPayments: Create'CapabilitiesUsBankAccountAchPayments option
            /// The us_bank_transfer_payments capability.
            [<Config.Form>]
            UsBankTransferPayments: Create'CapabilitiesUsBankTransferPayments option
            /// The vipps_payments capability.
            [<Config.Form>]
            VippsPayments: Create'CapabilitiesVippsPayments option
            /// The wero_payments capability.
            [<Config.Form>]
            WeroPayments: Create'CapabilitiesWeroPayments option
            /// The zip_payments capability.
            [<Config.Form>]
            ZipPayments: Create'CapabilitiesZipPayments option
        }

    type Create'Capabilities with
        static member New(?acssDebitPayments: Create'CapabilitiesAcssDebitPayments, ?affirmPayments: Create'CapabilitiesAffirmPayments, ?afterpayClearpayPayments: Create'CapabilitiesAfterpayClearpayPayments, ?almaPayments: Create'CapabilitiesAlmaPayments, ?amazonPayPayments: Create'CapabilitiesAmazonPayPayments, ?appDistribution: Create'CapabilitiesAppDistribution, ?auBecsDebitPayments: Create'CapabilitiesAuBecsDebitPayments, ?bacsDebitPayments: Create'CapabilitiesBacsDebitPayments, ?bancontactPayments: Create'CapabilitiesBancontactPayments, ?bankTransferPayments: Create'CapabilitiesBankTransferPayments, ?billiePayments: Create'CapabilitiesBilliePayments, ?bizumPayments: Create'CapabilitiesBizumPayments, ?blikPayments: Create'CapabilitiesBlikPayments, ?blikRecurringPayments: Create'CapabilitiesBlikRecurringPayments, ?boletoPayments: Create'CapabilitiesBoletoPayments, ?cardIssuing: Create'CapabilitiesCardIssuing, ?cardPayments: Create'CapabilitiesCardPayments, ?cartesBancairesPayments: Create'CapabilitiesCartesBancairesPayments, ?cashappPayments: Create'CapabilitiesCashappPayments, ?cryptoPayments: Create'CapabilitiesCryptoPayments, ?epsPayments: Create'CapabilitiesEpsPayments, ?fpxPayments: Create'CapabilitiesFpxPayments, ?gbBankTransferPayments: Create'CapabilitiesGbBankTransferPayments, ?giropayPayments: Create'CapabilitiesGiropayPayments, ?grabpayPayments: Create'CapabilitiesGrabpayPayments, ?idealPayments: Create'CapabilitiesIdealPayments, ?indiaInternationalPayments: Create'CapabilitiesIndiaInternationalPayments, ?jcbPayments: Create'CapabilitiesJcbPayments, ?jpBankTransferPayments: Create'CapabilitiesJpBankTransferPayments, ?kakaoPayPayments: Create'CapabilitiesKakaoPayPayments, ?klarnaPayments: Create'CapabilitiesKlarnaPayments, ?konbiniPayments: Create'CapabilitiesKonbiniPayments, ?krCardPayments: Create'CapabilitiesKrCardPayments, ?legacyPayments: Create'CapabilitiesLegacyPayments, ?linkPayments: Create'CapabilitiesLinkPayments, ?mbWayPayments: Create'CapabilitiesMbWayPayments, ?mobilepayPayments: Create'CapabilitiesMobilepayPayments, ?multibancoPayments: Create'CapabilitiesMultibancoPayments, ?mxBankTransferPayments: Create'CapabilitiesMxBankTransferPayments, ?naverPayPayments: Create'CapabilitiesNaverPayPayments, ?nzBankAccountBecsDebitPayments: Create'CapabilitiesNzBankAccountBecsDebitPayments, ?oxxoPayments: Create'CapabilitiesOxxoPayments, ?p24Payments: Create'CapabilitiesP24Payments, ?payByBankPayments: Create'CapabilitiesPayByBankPayments, ?paycoPayments: Create'CapabilitiesPaycoPayments, ?paynowPayments: Create'CapabilitiesPaynowPayments, ?paypayPayments: Create'CapabilitiesPaypayPayments, ?paytoPayments: Create'CapabilitiesPaytoPayments, ?pixPayments: Create'CapabilitiesPixPayments, ?promptpayPayments: Create'CapabilitiesPromptpayPayments, ?revolutPayPayments: Create'CapabilitiesRevolutPayPayments, ?samsungPayPayments: Create'CapabilitiesSamsungPayPayments, ?satispayPayments: Create'CapabilitiesSatispayPayments, ?scalapayPayments: Create'CapabilitiesScalapayPayments, ?sepaBankTransferPayments: Create'CapabilitiesSepaBankTransferPayments, ?sepaDebitPayments: Create'CapabilitiesSepaDebitPayments, ?sequraPayments: Create'CapabilitiesSequraPayments, ?sofortPayments: Create'CapabilitiesSofortPayments, ?sunbitPayments: Create'CapabilitiesSunbitPayments, ?swishPayments: Create'CapabilitiesSwishPayments, ?taxReportingUs1099K: Create'CapabilitiesTaxReportingUs1099K, ?taxReportingUs1099Misc: Create'CapabilitiesTaxReportingUs1099Misc, ?transfers: Create'CapabilitiesTransfers, ?treasury: Create'CapabilitiesTreasury, ?twintPayments: Create'CapabilitiesTwintPayments, ?upiPayments: Create'CapabilitiesUpiPayments, ?usBankAccountAchPayments: Create'CapabilitiesUsBankAccountAchPayments, ?usBankTransferPayments: Create'CapabilitiesUsBankTransferPayments, ?vippsPayments: Create'CapabilitiesVippsPayments, ?weroPayments: Create'CapabilitiesWeroPayments, ?zipPayments: Create'CapabilitiesZipPayments) =
            {
                AcssDebitPayments = acssDebitPayments
                AffirmPayments = affirmPayments
                AfterpayClearpayPayments = afterpayClearpayPayments
                AlmaPayments = almaPayments
                AmazonPayPayments = amazonPayPayments
                AppDistribution = appDistribution
                AuBecsDebitPayments = auBecsDebitPayments
                BacsDebitPayments = bacsDebitPayments
                BancontactPayments = bancontactPayments
                BankTransferPayments = bankTransferPayments
                BilliePayments = billiePayments
                BizumPayments = bizumPayments
                BlikPayments = blikPayments
                BlikRecurringPayments = blikRecurringPayments
                BoletoPayments = boletoPayments
                CardIssuing = cardIssuing
                CardPayments = cardPayments
                CartesBancairesPayments = cartesBancairesPayments
                CashappPayments = cashappPayments
                CryptoPayments = cryptoPayments
                EpsPayments = epsPayments
                FpxPayments = fpxPayments
                GbBankTransferPayments = gbBankTransferPayments
                GiropayPayments = giropayPayments
                GrabpayPayments = grabpayPayments
                IdealPayments = idealPayments
                IndiaInternationalPayments = indiaInternationalPayments
                JcbPayments = jcbPayments
                JpBankTransferPayments = jpBankTransferPayments
                KakaoPayPayments = kakaoPayPayments
                KlarnaPayments = klarnaPayments
                KonbiniPayments = konbiniPayments
                KrCardPayments = krCardPayments
                LegacyPayments = legacyPayments
                LinkPayments = linkPayments
                MbWayPayments = mbWayPayments
                MobilepayPayments = mobilepayPayments
                MultibancoPayments = multibancoPayments
                MxBankTransferPayments = mxBankTransferPayments
                NaverPayPayments = naverPayPayments
                NzBankAccountBecsDebitPayments = nzBankAccountBecsDebitPayments
                OxxoPayments = oxxoPayments
                P24Payments = p24Payments
                PayByBankPayments = payByBankPayments
                PaycoPayments = paycoPayments
                PaynowPayments = paynowPayments
                PaypayPayments = paypayPayments
                PaytoPayments = paytoPayments
                PixPayments = pixPayments
                PromptpayPayments = promptpayPayments
                RevolutPayPayments = revolutPayPayments
                SamsungPayPayments = samsungPayPayments
                SatispayPayments = satispayPayments
                ScalapayPayments = scalapayPayments
                SepaBankTransferPayments = sepaBankTransferPayments
                SepaDebitPayments = sepaDebitPayments
                SequraPayments = sequraPayments
                SofortPayments = sofortPayments
                SunbitPayments = sunbitPayments
                SwishPayments = swishPayments
                TaxReportingUs1099K = taxReportingUs1099K
                TaxReportingUs1099Misc = taxReportingUs1099Misc
                Transfers = transfers
                Treasury = treasury
                TwintPayments = twintPayments
                UpiPayments = upiPayments
                UsBankAccountAchPayments = usBankAccountAchPayments
                UsBankTransferPayments = usBankTransferPayments
                VippsPayments = vippsPayments
                WeroPayments = weroPayments
                ZipPayments = zipPayments
            }

    type Create'CompanyAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Create'CompanyAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Create'CompanyAddressKana =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Create'CompanyAddressKana with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Create'CompanyAddressKanji =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Create'CompanyAddressKanji with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Create'CompanyAdministrativeAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Create'CompanyAdministrativeAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Create'CompanyDirectorshipDeclaration =
        {
            /// The Unix timestamp marking when the directorship declaration attestation was made.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the directorship declaration attestation was made.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the directorship declaration attestation was made.
            [<Config.Form>]
            UserAgent: string option
        }

    type Create'CompanyDirectorshipDeclaration with
        static member New(?date: DateTime, ?ip: string, ?userAgent: string) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Create'CompanyOwnershipDeclaration =
        {
            /// The Unix timestamp marking when the beneficial owner attestation was made.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the beneficial owner attestation was made.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the beneficial owner attestation was made.
            [<Config.Form>]
            UserAgent: string option
        }

    type Create'CompanyOwnershipDeclaration with
        static member New(?date: DateTime, ?ip: string, ?userAgent: string) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Create'CompanyOwnershipExemptionReason =
        | QualifiedEntityExceedsOwnershipThreshold
        | QualifiesAsFinancialInstitution

    type Create'CompanyPhysicalAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Create'CompanyPhysicalAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Create'CompanyPrincipalPlaceOfBusiness =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Create'CompanyPrincipalPlaceOfBusiness with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Create'CompanyRegistrationDateRegistrationDateSpecs =
        {
            /// The day of registration, between 1 and 31.
            [<Config.Form>]
            Day: int option
            /// The month of registration, between 1 and 12.
            [<Config.Form>]
            Month: int option
            /// The four-digit year of registration.
            [<Config.Form>]
            Year: int option
        }

    type Create'CompanyRegistrationDateRegistrationDateSpecs with
        static member New(?day: int, ?month: int, ?year: int) =
            {
                Day = day
                Month = month
                Year = year
            }

    type Create'CompanyRepresentativeDeclaration =
        {
            /// The Unix timestamp marking when the representative declaration attestation was made.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the representative declaration attestation was made.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the representative declaration attestation was made.
            [<Config.Form>]
            UserAgent: string option
        }

    type Create'CompanyRepresentativeDeclaration with
        static member New(?date: DateTime, ?ip: string, ?userAgent: string) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Create'CompanyStructure =
        | FreeZoneEstablishment
        | FreeZoneLlc
        | GovernmentInstrumentality
        | GovernmentalUnit
        | IncorporatedNonProfit
        | IncorporatedPartnership
        | LimitedLiabilityPartnership
        | Llc
        | MultiMemberLlc
        | PrivateCompany
        | PrivateCorporation
        | PrivatePartnership
        | PublicCompany
        | PublicCorporation
        | PublicPartnership
        | RegisteredCharity
        | SingleMemberLlc
        | SoleEstablishment
        | SoleProprietorship
        | TaxExemptGovernmentInstrumentality
        | UnincorporatedAssociation
        | UnincorporatedNonProfit
        | UnincorporatedPartnership

    type Create'CompanyVerificationDocument =
        {
            /// The back of a document returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `additional_verification`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of a document returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `additional_verification`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Create'CompanyVerificationDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Create'CompanyVerification =
        {
            /// A document verifying the business.
            [<Config.Form>]
            Document: Create'CompanyVerificationDocument option
        }

    type Create'CompanyVerification with
        static member New(?document: Create'CompanyVerificationDocument) =
            {
                Document = document
            }

    type Create'Company =
        {
            /// The company's primary address.
            [<Config.Form>]
            Address: Create'CompanyAddress option
            /// The Kana variation of the company's primary address (Japan only).
            [<Config.Form>]
            AddressKana: Create'CompanyAddressKana option
            /// The Kanji variation of the company's primary address (Japan only).
            [<Config.Form>]
            AddressKanji: Create'CompanyAddressKanji option
            /// The location where the business is administered.
            [<Config.Form>]
            AdministrativeAddress: Create'CompanyAdministrativeAddress option
            /// Whether the company's directors have been provided. Set this Boolean to `true` after creating all the company's directors with [the Persons API](/api/persons) for accounts with a `relationship.director` requirement. This value is not automatically set to `true` after creating directors, so it needs to be updated to indicate all directors have been provided.
            [<Config.Form>]
            DirectorsProvided: bool option
            /// This hash is used to attest that the directors information provided to Stripe is both current and correct.
            [<Config.Form>]
            DirectorshipDeclaration: Create'CompanyDirectorshipDeclaration option
            /// Whether the company's executives have been provided. Set this Boolean to `true` after creating all the company's executives with [the Persons API](/api/persons) for accounts with a `relationship.executive` requirement.
            [<Config.Form>]
            ExecutivesProvided: bool option
            /// The export license ID number of the company, also referred as Import Export Code (India only).
            [<Config.Form>]
            ExportLicenseId: string option
            /// The purpose code to use for export transactions (India only).
            [<Config.Form>]
            ExportPurposeCode: string option
            /// The company's legal name.
            [<Config.Form>]
            Name: string option
            /// The Kana variation of the company's legal name (Japan only).
            [<Config.Form>]
            NameKana: string option
            /// The Kanji variation of the company's legal name (Japan only).
            [<Config.Form>]
            NameKanji: string option
            /// Whether the company's owners have been provided. Set this Boolean to `true` after creating all the company's owners with [the Persons API](/api/persons) for accounts with a `relationship.owner` requirement.
            [<Config.Form>]
            OwnersProvided: bool option
            /// This hash is used to attest that the beneficial owner information provided to Stripe is both current and correct.
            [<Config.Form>]
            OwnershipDeclaration: Create'CompanyOwnershipDeclaration option
            /// This value is used to determine if a business is exempt from providing ultimate beneficial owners. See [this support article](https://support.stripe.com/questions/exemption-from-providing-ownership-details) and [changelog](https://docs.stripe.com/changelog/acacia/2025-01-27/ownership-exemption-reason-accounts-api) for more details.
            [<Config.Form>]
            OwnershipExemptionReason: Create'CompanyOwnershipExemptionReason option
            /// The company's phone number (used for verification).
            [<Config.Form>]
            Phone: string option
            /// A location where the business has a meaningful physical operating presence.
            [<Config.Form>]
            PhysicalAddress: Create'CompanyPhysicalAddress option
            /// The primary location where the business conducts operations.
            [<Config.Form>]
            PrincipalPlaceOfBusiness: Create'CompanyPrincipalPlaceOfBusiness option
            /// When the business was incorporated or registered.
            [<Config.Form>]
            RegistrationDate: Choice<Create'CompanyRegistrationDateRegistrationDateSpecs,string> option
            /// The identification number given to a company when it is registered or incorporated, if distinct from the identification number used for filing taxes. (Examples are the CIN for companies and LLP IN for partnerships in India, and the Company Registration Number in Hong Kong).
            [<Config.Form>]
            RegistrationNumber: string option
            /// This hash is used to attest that the representative is authorized to act as the representative of their legal entity.
            [<Config.Form>]
            RepresentativeDeclaration: Create'CompanyRepresentativeDeclaration option
            /// The category identifying the legal structure of the company or legal entity. See [Business structure](/connect/identity-verification#business-structure) for more details. Pass an empty string to unset this value.
            [<Config.Form>]
            Structure: Create'CompanyStructure option
            /// The business ID number of the company, as appropriate for the company’s country. (Examples are an Employer ID Number in the U.S., a Business Number in Canada, or a Company Number in the UK.)
            /// Changing this value requires that the account re-accept the [terms of service](/api/accounts/object#account_object-tos_acceptance).
            [<Config.Form>]
            TaxId: string option
            /// The jurisdiction in which the `tax_id` is registered (Germany-based companies only).
            [<Config.Form>]
            TaxIdRegistrar: string option
            /// The VAT number of the company.
            [<Config.Form>]
            VatId: string option
            /// Information on the verification state of the company.
            [<Config.Form>]
            Verification: Create'CompanyVerification option
        }

    type Create'Company with
        static member New(?address: Create'CompanyAddress, ?addressKana: Create'CompanyAddressKana, ?addressKanji: Create'CompanyAddressKanji, ?administrativeAddress: Create'CompanyAdministrativeAddress, ?directorsProvided: bool, ?directorshipDeclaration: Create'CompanyDirectorshipDeclaration, ?executivesProvided: bool, ?exportLicenseId: string, ?exportPurposeCode: string, ?name: string, ?nameKana: string, ?nameKanji: string, ?ownersProvided: bool, ?ownershipDeclaration: Create'CompanyOwnershipDeclaration, ?ownershipExemptionReason: Create'CompanyOwnershipExemptionReason, ?phone: string, ?physicalAddress: Create'CompanyPhysicalAddress, ?principalPlaceOfBusiness: Create'CompanyPrincipalPlaceOfBusiness, ?registrationDate: Choice<Create'CompanyRegistrationDateRegistrationDateSpecs,string>, ?registrationNumber: string, ?representativeDeclaration: Create'CompanyRepresentativeDeclaration, ?structure: Create'CompanyStructure, ?taxId: string, ?taxIdRegistrar: string, ?vatId: string, ?verification: Create'CompanyVerification) =
            {
                Address = address
                AddressKana = addressKana
                AddressKanji = addressKanji
                AdministrativeAddress = administrativeAddress
                DirectorsProvided = directorsProvided
                DirectorshipDeclaration = directorshipDeclaration
                ExecutivesProvided = executivesProvided
                ExportLicenseId = exportLicenseId
                ExportPurposeCode = exportPurposeCode
                Name = name
                NameKana = nameKana
                NameKanji = nameKanji
                OwnersProvided = ownersProvided
                OwnershipDeclaration = ownershipDeclaration
                OwnershipExemptionReason = ownershipExemptionReason
                Phone = phone
                PhysicalAddress = physicalAddress
                PrincipalPlaceOfBusiness = principalPlaceOfBusiness
                RegistrationDate = registrationDate
                RegistrationNumber = registrationNumber
                RepresentativeDeclaration = representativeDeclaration
                Structure = structure
                TaxId = taxId
                TaxIdRegistrar = taxIdRegistrar
                VatId = vatId
                Verification = verification
            }

    type Create'ControllerFeesPayer =
        | Account
        | Application

    type Create'ControllerFees =
        {
            /// Controls who pays Stripe fees for direct charges and other pricing-control-eligible Stripe products. Setting `controller.losses.payments=application` requires `controller.fees.payer=application`. For destination charges and separate charges and transfers, Stripe bills the platform regardless of this setting. Defaults to `account`. Learn more about [fee behavior on connected accounts](https://docs.stripe.com/connect/direct-charges-fee-payer-behavior), including application fees and pricing considerations.
            [<Config.Form>]
            Payer: Create'ControllerFeesPayer option
        }

    type Create'ControllerFees with
        static member New(?payer: Create'ControllerFeesPayer) =
            {
                Payer = payer
            }

    type Create'ControllerLossesPayments =
        | Application
        | Stripe

    type Create'ControllerLosses =
        {
            /// Controls who is responsible for payment-related negative balances on this account. The platform remains liable for negative balances on its own account. To use Stripe negative balance liability, your integration must meet [Managed Risk requirements](https://docs.stripe.com/connect/risk-management/managed-risk). Defaults to `stripe`.
            [<Config.Form>]
            Payments: Create'ControllerLossesPayments option
        }

    type Create'ControllerLosses with
        static member New(?payments: Create'ControllerLossesPayments) =
            {
                Payments = payments
            }

    type Create'ControllerRequirementCollection =
        | Application
        | Stripe

    type Create'ControllerStripeDashboardType =
        | Express
        | Full
        | [<JsonPropertyName("none")>] None'

    type Create'ControllerStripeDashboard =
        {
            /// Whether this account should have access to the full Stripe Dashboard (`full`), to the Express Dashboard (`express`), or to no Stripe-hosted dashboard (`none`). Defaults to `full`.
            [<Config.Form>]
            Type: Create'ControllerStripeDashboardType option
        }

    type Create'ControllerStripeDashboard with
        static member New(?type': Create'ControllerStripeDashboardType) =
            {
                Type = type'
            }

    type Create'Controller =
        {
            /// A hash of configuration for who pays Stripe fees for product usage on this account.
            [<Config.Form>]
            Fees: Create'ControllerFees option
            /// A hash of configuration for products that have negative balance liability, and whether Stripe or a Connect application is responsible for them.
            [<Config.Form>]
            Losses: Create'ControllerLosses option
            /// Who collects updated information when the account's requirements are due or change. Defaults to `stripe`. Setting this to `application` can require you to acknowledge responsibility for collecting requirements in your [Platform profile](https://dashboard.stripe.com/settings/connect/platform-profile) before you create the account.
            [<Config.Form>]
            RequirementCollection: Create'ControllerRequirementCollection option
            /// A hash of configuration for Stripe-hosted dashboards.
            [<Config.Form>]
            StripeDashboard: Create'ControllerStripeDashboard option
        }

    type Create'Controller with
        static member New(?fees: Create'ControllerFees, ?losses: Create'ControllerLosses, ?requirementCollection: Create'ControllerRequirementCollection, ?stripeDashboard: Create'ControllerStripeDashboard) =
            {
                Fees = fees
                Losses = losses
                RequirementCollection = requirementCollection
                StripeDashboard = stripeDashboard
            }

    type Create'DocumentsBankAccountOwnershipVerification =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Create'DocumentsBankAccountOwnershipVerification with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Create'DocumentsCompanyLicense =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Create'DocumentsCompanyLicense with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Create'DocumentsCompanyMemorandumOfAssociation =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Create'DocumentsCompanyMemorandumOfAssociation with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Create'DocumentsCompanyMinisterialDecree =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Create'DocumentsCompanyMinisterialDecree with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Create'DocumentsCompanyRegistrationVerification =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Create'DocumentsCompanyRegistrationVerification with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Create'DocumentsCompanyTaxIdVerification =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Create'DocumentsCompanyTaxIdVerification with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Create'DocumentsProofOfAddress =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Create'DocumentsProofOfAddress with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Create'DocumentsProofOfBusinessPresence =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Create'DocumentsProofOfBusinessPresence with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Create'DocumentsProofOfRegistrationSigner =
        {
            /// The token of the person signing the document, if applicable.
            [<Config.Form>]
            Person: string option
        }

    type Create'DocumentsProofOfRegistrationSigner with
        static member New(?person: string) =
            {
                Person = person
            }

    type Create'DocumentsProofOfRegistration =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
            /// Information regarding the person signing the document if applicable.
            [<Config.Form>]
            Signer: Create'DocumentsProofOfRegistrationSigner option
        }

    type Create'DocumentsProofOfRegistration with
        static member New(?files: string list, ?signer: Create'DocumentsProofOfRegistrationSigner) =
            {
                Files = files
                Signer = signer
            }

    type Create'DocumentsProofOfUltimateBeneficialOwnershipSigner =
        {
            /// The token of the person signing the document, if applicable.
            [<Config.Form>]
            Person: string option
        }

    type Create'DocumentsProofOfUltimateBeneficialOwnershipSigner with
        static member New(?person: string) =
            {
                Person = person
            }

    type Create'DocumentsProofOfUltimateBeneficialOwnership =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
            /// Information regarding the person signing the document if applicable.
            [<Config.Form>]
            Signer: Create'DocumentsProofOfUltimateBeneficialOwnershipSigner option
        }

    type Create'DocumentsProofOfUltimateBeneficialOwnership with
        static member New(?files: string list, ?signer: Create'DocumentsProofOfUltimateBeneficialOwnershipSigner) =
            {
                Files = files
                Signer = signer
            }

    type Create'Documents =
        {
            /// One or more documents that support the [Bank account ownership verification](https://support.stripe.com/questions/bank-account-ownership-verification) requirement. Must be a document associated with the account’s primary active bank account that displays the last 4 digits of the account number, either a statement or a check.
            [<Config.Form>]
            BankAccountOwnershipVerification: Create'DocumentsBankAccountOwnershipVerification option
            /// One or more documents that demonstrate proof of a company's license to operate.
            [<Config.Form>]
            CompanyLicense: Create'DocumentsCompanyLicense option
            /// One or more documents showing the company's governing document (for example, a memorandum of association, constitution, or articles of association).
            [<Config.Form>]
            CompanyMemorandumOfAssociation: Create'DocumentsCompanyMemorandumOfAssociation option
            /// (Certain countries only) One or more documents showing the ministerial decree legalizing the company's establishment.
            [<Config.Form>]
            CompanyMinisterialDecree: Create'DocumentsCompanyMinisterialDecree option
            /// One or more documents that demonstrate proof of a company's registration with the appropriate local authorities.
            [<Config.Form>]
            CompanyRegistrationVerification: Create'DocumentsCompanyRegistrationVerification option
            /// One or more documents that demonstrate proof of a company's tax ID.
            [<Config.Form>]
            CompanyTaxIdVerification: Create'DocumentsCompanyTaxIdVerification option
            /// One or more documents that demonstrate proof of address.
            [<Config.Form>]
            ProofOfAddress: Create'DocumentsProofOfAddress option
            /// One or more documents that demonstrate proof of business presence.
            [<Config.Form>]
            ProofOfBusinessPresence: Create'DocumentsProofOfBusinessPresence option
            /// One or more documents showing the company’s proof of registration with the national business registry.
            [<Config.Form>]
            ProofOfRegistration: Create'DocumentsProofOfRegistration option
            /// One or more documents that demonstrate proof of ultimate beneficial ownership.
            [<Config.Form>]
            ProofOfUltimateBeneficialOwnership: Create'DocumentsProofOfUltimateBeneficialOwnership option
        }

    type Create'Documents with
        static member New(?bankAccountOwnershipVerification: Create'DocumentsBankAccountOwnershipVerification, ?companyLicense: Create'DocumentsCompanyLicense, ?companyMemorandumOfAssociation: Create'DocumentsCompanyMemorandumOfAssociation, ?companyMinisterialDecree: Create'DocumentsCompanyMinisterialDecree, ?companyRegistrationVerification: Create'DocumentsCompanyRegistrationVerification, ?companyTaxIdVerification: Create'DocumentsCompanyTaxIdVerification, ?proofOfAddress: Create'DocumentsProofOfAddress, ?proofOfBusinessPresence: Create'DocumentsProofOfBusinessPresence, ?proofOfRegistration: Create'DocumentsProofOfRegistration, ?proofOfUltimateBeneficialOwnership: Create'DocumentsProofOfUltimateBeneficialOwnership) =
            {
                BankAccountOwnershipVerification = bankAccountOwnershipVerification
                CompanyLicense = companyLicense
                CompanyMemorandumOfAssociation = companyMemorandumOfAssociation
                CompanyMinisterialDecree = companyMinisterialDecree
                CompanyRegistrationVerification = companyRegistrationVerification
                CompanyTaxIdVerification = companyTaxIdVerification
                ProofOfAddress = proofOfAddress
                ProofOfBusinessPresence = proofOfBusinessPresence
                ProofOfRegistration = proofOfRegistration
                ProofOfUltimateBeneficialOwnership = proofOfUltimateBeneficialOwnership
            }

    type Create'Groups =
        {
            /// The group the account is in to determine their payments pricing, and null if the account is on customized pricing. [See the Platform pricing tool documentation](https://docs.stripe.com/connect/platform-pricing-tools) for details.
            [<Config.Form>]
            PaymentsPricing: Choice<string,string> option
        }

    type Create'Groups with
        static member New(?paymentsPricing: Choice<string,string>) =
            {
                PaymentsPricing = paymentsPricing
            }

    type Create'IndividualAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Create'IndividualAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Create'IndividualAddressKana =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Create'IndividualAddressKana with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Create'IndividualAddressKanji =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Create'IndividualAddressKanji with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Create'IndividualDobDateOfBirthSpecs =
        {
            /// The day of birth, between 1 and 31.
            [<Config.Form>]
            Day: int option
            /// The month of birth, between 1 and 12.
            [<Config.Form>]
            Month: int option
            /// The four-digit year of birth.
            [<Config.Form>]
            Year: int option
        }

    type Create'IndividualDobDateOfBirthSpecs with
        static member New(?day: int, ?month: int, ?year: int) =
            {
                Day = day
                Month = month
                Year = year
            }

    type Create'IndividualPoliticalExposure =
        | Existing
        | [<JsonPropertyName("none")>] None'

    type Create'IndividualRegisteredAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Create'IndividualRegisteredAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Create'IndividualRelationship =
        {
            /// Whether the person is a director of the account's legal entity. Directors are typically members of the governing board of the company, or responsible for ensuring the company meets its regulatory obligations.
            [<Config.Form>]
            Director: bool option
            /// Whether the person has significant responsibility to control, manage, or direct the organization.
            [<Config.Form>]
            Executive: bool option
            /// Whether the person is an owner of the account’s legal entity.
            [<Config.Form>]
            Owner: bool option
            /// The percent owned by the person of the account's legal entity.
            [<Config.Form>]
            PercentOwnership: Choice<decimal,string> option
            /// The person's title (e.g., CEO, Support Engineer).
            [<Config.Form>]
            Title: string option
        }

    type Create'IndividualRelationship with
        static member New(?director: bool, ?executive: bool, ?owner: bool, ?percentOwnership: Choice<decimal,string>, ?title: string) =
            {
                Director = director
                Executive = executive
                Owner = owner
                PercentOwnership = percentOwnership
                Title = title
            }

    type Create'IndividualVerificationAdditionalDocument =
        {
            /// The back of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Create'IndividualVerificationAdditionalDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Create'IndividualVerificationDocument =
        {
            /// The back of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Create'IndividualVerificationDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Create'IndividualVerification =
        {
            /// A document showing address, either a passport, local ID card, or utility bill from a well-known utility company.
            [<Config.Form>]
            AdditionalDocument: Create'IndividualVerificationAdditionalDocument option
            /// An identifying document, either a passport or local ID card.
            [<Config.Form>]
            Document: Create'IndividualVerificationDocument option
        }

    type Create'IndividualVerification with
        static member New(?additionalDocument: Create'IndividualVerificationAdditionalDocument, ?document: Create'IndividualVerificationDocument) =
            {
                AdditionalDocument = additionalDocument
                Document = document
            }

    type Create'Individual =
        {
            /// The individual's primary address.
            [<Config.Form>]
            Address: Create'IndividualAddress option
            /// The Kana variation of the individual's primary address (Japan only).
            [<Config.Form>]
            AddressKana: Create'IndividualAddressKana option
            /// The Kanji variation of the individual's primary address (Japan only).
            [<Config.Form>]
            AddressKanji: Create'IndividualAddressKanji option
            /// The individual's date of birth.
            [<Config.Form>]
            Dob: Choice<Create'IndividualDobDateOfBirthSpecs,string> option
            /// The individual's email address.
            [<Config.Form>]
            Email: string option
            /// The individual's first name.
            [<Config.Form>]
            FirstName: string option
            /// The Kana variation of the individual's first name (Japan only).
            [<Config.Form>]
            FirstNameKana: string option
            /// The Kanji variation of the individual's first name (Japan only).
            [<Config.Form>]
            FirstNameKanji: string option
            /// A list of alternate names or aliases that the individual is known by.
            [<Config.Form>]
            FullNameAliases: Choice<string list,string> option
            /// The individual's gender
            [<Config.Form>]
            Gender: string option
            /// The government-issued ID number of the individual, as appropriate for the representative's country. (Examples are a Social Security Number in the U.S., or a Social Insurance Number in Canada). Instead of the number itself, you can also provide a [PII token created with Stripe.js](/js/tokens/create_token?type=pii).
            [<Config.Form>]
            IdNumber: string option
            /// The government-issued secondary ID number of the individual, as appropriate for the representative's country, will be used for enhanced verification checks. In Thailand, this would be the laser code found on the back of an ID card. Instead of the number itself, you can also provide a [PII token created with Stripe.js](/js/tokens/create_token?type=pii).
            [<Config.Form>]
            IdNumberSecondary: string option
            /// The individual's last name.
            [<Config.Form>]
            LastName: string option
            /// The Kana variation of the individual's last name (Japan only).
            [<Config.Form>]
            LastNameKana: string option
            /// The Kanji variation of the individual's last name (Japan only).
            [<Config.Form>]
            LastNameKanji: string option
            /// The individual's maiden name.
            [<Config.Form>]
            MaidenName: string option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// The individual's phone number.
            [<Config.Form>]
            Phone: string option
            /// Indicates if the person or any of their representatives, family members, or other closely related persons, declares that they hold or have held an important public job or function, in any jurisdiction.
            [<Config.Form>]
            PoliticalExposure: Create'IndividualPoliticalExposure option
            /// The individual's registered address.
            [<Config.Form>]
            RegisteredAddress: Create'IndividualRegisteredAddress option
            /// Describes the person’s relationship to the account.
            [<Config.Form>]
            Relationship: Create'IndividualRelationship option
            /// The last four digits of the individual's Social Security Number (U.S. only).
            [<Config.Form>]
            SsnLast4: string option
            /// The individual's verification document information.
            [<Config.Form>]
            Verification: Create'IndividualVerification option
        }

    type Create'Individual with
        static member New(?address: Create'IndividualAddress, ?addressKana: Create'IndividualAddressKana, ?addressKanji: Create'IndividualAddressKanji, ?dob: Choice<Create'IndividualDobDateOfBirthSpecs,string>, ?email: string, ?firstName: string, ?firstNameKana: string, ?firstNameKanji: string, ?fullNameAliases: Choice<string list,string>, ?gender: string, ?idNumber: string, ?idNumberSecondary: string, ?lastName: string, ?lastNameKana: string, ?lastNameKanji: string, ?maidenName: string, ?metadata: Map<string, string>, ?phone: string, ?politicalExposure: Create'IndividualPoliticalExposure, ?registeredAddress: Create'IndividualRegisteredAddress, ?relationship: Create'IndividualRelationship, ?ssnLast4: string, ?verification: Create'IndividualVerification) =
            {
                Address = address
                AddressKana = addressKana
                AddressKanji = addressKanji
                Dob = dob
                Email = email
                FirstName = firstName
                FirstNameKana = firstNameKana
                FirstNameKanji = firstNameKanji
                FullNameAliases = fullNameAliases
                Gender = gender
                IdNumber = idNumber
                IdNumberSecondary = idNumberSecondary
                LastName = lastName
                LastNameKana = lastNameKana
                LastNameKanji = lastNameKanji
                MaidenName = maidenName
                Metadata = metadata
                Phone = phone
                PoliticalExposure = politicalExposure
                RegisteredAddress = registeredAddress
                Relationship = relationship
                SsnLast4 = ssnLast4
                Verification = verification
            }

    type Create'SettingsBacsDebitPayments =
        {
            /// The Bacs Direct Debit Display Name for this account. For payments made with Bacs Direct Debit, this name appears on the mandate as the statement descriptor. Mobile banking apps display it as the name of the business. To use custom branding, set the Bacs Direct Debit Display Name during or right after creation. Custom branding incurs an additional monthly fee for the platform. If you don't set the display name before requesting Bacs capability, it's automatically set as "Stripe" and the account is onboarded to Stripe branding, which is free.
            [<Config.Form>]
            DisplayName: string option
        }

    type Create'SettingsBacsDebitPayments with
        static member New(?displayName: string) =
            {
                DisplayName = displayName
            }

    type Create'SettingsBranding =
        {
            /// (ID of a [file upload](https://stripe.com/docs/guides/file-upload)) An icon for the account. Must be square and at least 128px x 128px.
            [<Config.Form>]
            Icon: string option
            /// (ID of a [file upload](https://stripe.com/docs/guides/file-upload)) A logo for the account that will be used in Checkout instead of the icon and without the account's name next to it if provided. Must be at least 128px x 128px.
            [<Config.Form>]
            Logo: string option
            /// A CSS hex color value representing the primary branding color for this account.
            [<Config.Form>]
            PrimaryColor: string option
            /// A CSS hex color value representing the secondary branding color for this account.
            [<Config.Form>]
            SecondaryColor: string option
        }

    type Create'SettingsBranding with
        static member New(?icon: string, ?logo: string, ?primaryColor: string, ?secondaryColor: string) =
            {
                Icon = icon
                Logo = logo
                PrimaryColor = primaryColor
                SecondaryColor = secondaryColor
            }

    type Create'SettingsCardIssuingTosAcceptance =
        {
            /// The Unix timestamp marking when the account representative accepted the service agreement.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the account representative accepted the service agreement.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the account representative accepted the service agreement.
            [<Config.Form>]
            UserAgent: Choice<string,string> option
        }

    type Create'SettingsCardIssuingTosAcceptance with
        static member New(?date: DateTime, ?ip: string, ?userAgent: Choice<string,string>) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Create'SettingsCardIssuing =
        {
            /// Details on the account's acceptance of the [Stripe Issuing Terms and Disclosures](/issuing/connect/tos_acceptance).
            [<Config.Form>]
            TosAcceptance: Create'SettingsCardIssuingTosAcceptance option
        }

    type Create'SettingsCardIssuing with
        static member New(?tosAcceptance: Create'SettingsCardIssuingTosAcceptance) =
            {
                TosAcceptance = tosAcceptance
            }

    type Create'SettingsCardPaymentsDeclineOn =
        {
            /// Whether Stripe automatically declines charges with an incorrect ZIP or postal code. This setting only applies when a ZIP or postal code is provided and they fail bank verification.
            [<Config.Form>]
            AvsFailure: bool option
            /// Whether Stripe automatically declines charges with an incorrect CVC. This setting only applies when a CVC is provided and it fails bank verification.
            [<Config.Form>]
            CvcFailure: bool option
        }

    type Create'SettingsCardPaymentsDeclineOn with
        static member New(?avsFailure: bool, ?cvcFailure: bool) =
            {
                AvsFailure = avsFailure
                CvcFailure = cvcFailure
            }

    type Create'SettingsCardPayments =
        {
            /// Automatically declines certain charge types regardless of whether the card issuer accepted or declined the charge.
            [<Config.Form>]
            DeclineOn: Create'SettingsCardPaymentsDeclineOn option
            /// The default text that appears on credit card statements when a charge is made. This field prefixes any dynamic `statement_descriptor` specified on the charge. `statement_descriptor_prefix` is useful for maximizing descriptor space for the dynamic portion.
            [<Config.Form>]
            StatementDescriptorPrefix: string option
            /// The Kana variation of the default text that appears on credit card statements when a charge is made (Japan only). This field prefixes any dynamic `statement_descriptor_suffix_kana` specified on the charge. `statement_descriptor_prefix_kana` is useful for maximizing descriptor space for the dynamic portion.
            [<Config.Form>]
            StatementDescriptorPrefixKana: Choice<string,string> option
            /// The Kanji variation of the default text that appears on credit card statements when a charge is made (Japan only). This field prefixes any dynamic `statement_descriptor_suffix_kanji` specified on the charge. `statement_descriptor_prefix_kanji` is useful for maximizing descriptor space for the dynamic portion.
            [<Config.Form>]
            StatementDescriptorPrefixKanji: Choice<string,string> option
        }

    type Create'SettingsCardPayments with
        static member New(?declineOn: Create'SettingsCardPaymentsDeclineOn, ?statementDescriptorPrefix: string, ?statementDescriptorPrefixKana: Choice<string,string>, ?statementDescriptorPrefixKanji: Choice<string,string>) =
            {
                DeclineOn = declineOn
                StatementDescriptorPrefix = statementDescriptorPrefix
                StatementDescriptorPrefixKana = statementDescriptorPrefixKana
                StatementDescriptorPrefixKanji = statementDescriptorPrefixKanji
            }

    type Create'SettingsInvoicesHostedPaymentMethodSave =
        | Always
        | Never
        | Offer

    type Create'SettingsInvoices =
        {
            /// Whether to save the payment method after a payment is completed for a one-time invoice or a subscription invoice when the customer already has a default payment method on the hosted invoice page.
            [<Config.Form>]
            HostedPaymentMethodSave: Create'SettingsInvoicesHostedPaymentMethodSave option
        }

    type Create'SettingsInvoices with
        static member New(?hostedPaymentMethodSave: Create'SettingsInvoicesHostedPaymentMethodSave) =
            {
                HostedPaymentMethodSave = hostedPaymentMethodSave
            }

    type Create'SettingsPayments =
        {
            /// The default text that appears on statements for non-card charges outside of Japan. For card charges, if you don't set a `statement_descriptor_prefix`, this text is also used as the statement descriptor prefix. In that case, if concatenating the statement descriptor suffix causes the combined statement descriptor to exceed 22 characters, we truncate the `statement_descriptor` text to limit the full descriptor to 22 characters. For more information about statement descriptors and their requirements, see the [account settings documentation](https://docs.stripe.com/get-started/account/statement-descriptors).
            [<Config.Form>]
            StatementDescriptor: string option
            /// The Kana variation of `statement_descriptor` used for charges in Japan. Japanese statement descriptors have [special requirements](https://docs.stripe.com/get-started/account/statement-descriptors#set-japanese-statement-descriptors).
            [<Config.Form>]
            StatementDescriptorKana: string option
            /// The Kanji variation of `statement_descriptor` used for charges in Japan. Japanese statement descriptors have [special requirements](https://docs.stripe.com/get-started/account/statement-descriptors#set-japanese-statement-descriptors).
            [<Config.Form>]
            StatementDescriptorKanji: string option
        }

    type Create'SettingsPayments with
        static member New(?statementDescriptor: string, ?statementDescriptorKana: string, ?statementDescriptorKanji: string) =
            {
                StatementDescriptor = statementDescriptor
                StatementDescriptorKana = statementDescriptorKana
                StatementDescriptorKanji = statementDescriptorKanji
            }

    type Create'SettingsPayoutsScheduleDelayDays = | Minimum

    type Create'SettingsPayoutsScheduleInterval =
        | Daily
        | Manual
        | Monthly
        | Weekly

    type Create'SettingsPayoutsScheduleWeeklyAnchor =
        | Friday
        | Monday
        | Saturday
        | Sunday
        | Thursday
        | Tuesday
        | Wednesday

    type Create'SettingsPayoutsScheduleWeeklyPayoutDays =
        | Friday
        | Monday
        | Thursday
        | Tuesday
        | Wednesday

    type Create'SettingsPayoutsSchedule =
        {
            /// The number of days charge funds are held before being paid out. May also be set to `minimum`, representing the lowest available value for the account country. Default is `minimum`. The `delay_days` parameter remains at the last configured value if `interval` is `manual`. [Learn more about controlling payout delay days](/connect/manage-payout-schedule).
            [<Config.Form>]
            DelayDays: Choice<Create'SettingsPayoutsScheduleDelayDays,int> option
            /// How frequently available funds are paid out. One of: `daily`, `manual`, `weekly`, or `monthly`. Default is `daily`.
            [<Config.Form>]
            Interval: Create'SettingsPayoutsScheduleInterval option
            /// The day of the month when available funds are paid out, specified as a number between 1--31. Payouts nominally scheduled between the 29th and 31st of the month are instead sent on the last day of a shorter month. Required and applicable only if `interval` is `monthly` and `monthly_payout_days` is not set.
            [<Config.Form>]
            MonthlyAnchor: int option
            /// The days of the month when available funds are paid out, specified as an array of numbers between 1--31. Payouts nominally scheduled between the 29th and 31st of the month are instead sent on the last day of a shorter month. Required and applicable only if `interval` is `monthly` and `monthly_anchor` is not set.
            [<Config.Form>]
            MonthlyPayoutDays: int list option
            /// The day of the week when available funds are paid out, specified as `monday`, `tuesday`, etc. Required and applicable only if `interval` is `weekly` and `weekly_payout_days` is not set.
            [<Config.Form>]
            WeeklyAnchor: Create'SettingsPayoutsScheduleWeeklyAnchor option
            /// The days of the week when available funds are paid out, specified as an array, e.g., [`monday`, `tuesday`]. Required and applicable only if `interval` is `weekly` and `weekly_anchor` is not set.
            [<Config.Form>]
            WeeklyPayoutDays: Create'SettingsPayoutsScheduleWeeklyPayoutDays list option
        }

    type Create'SettingsPayoutsSchedule with
        static member New(?delayDays: Choice<Create'SettingsPayoutsScheduleDelayDays,int>, ?interval: Create'SettingsPayoutsScheduleInterval, ?monthlyAnchor: int, ?monthlyPayoutDays: int list, ?weeklyAnchor: Create'SettingsPayoutsScheduleWeeklyAnchor, ?weeklyPayoutDays: Create'SettingsPayoutsScheduleWeeklyPayoutDays list) =
            {
                DelayDays = delayDays
                Interval = interval
                MonthlyAnchor = monthlyAnchor
                MonthlyPayoutDays = monthlyPayoutDays
                WeeklyAnchor = weeklyAnchor
                WeeklyPayoutDays = weeklyPayoutDays
            }

    type Create'SettingsPayouts =
        {
            /// A Boolean indicating whether Stripe should try to reclaim negative balances from an attached bank account. For details, see [Understanding Connect Account Balances](/connect/account-balances).
            [<Config.Form>]
            DebitNegativeBalances: bool option
            /// Details on when funds from charges are available, and when they are paid out to an external account. For details, see [Manage payout schedule](/connect/manage-payout-schedule).
            [<Config.Form>]
            Schedule: Create'SettingsPayoutsSchedule option
            /// The text that appears on the bank account statement for payouts. If not set, this defaults to the platform's bank descriptor as set in the Dashboard.
            [<Config.Form>]
            StatementDescriptor: string option
        }

    type Create'SettingsPayouts with
        static member New(?debitNegativeBalances: bool, ?schedule: Create'SettingsPayoutsSchedule, ?statementDescriptor: string) =
            {
                DebitNegativeBalances = debitNegativeBalances
                Schedule = schedule
                StatementDescriptor = statementDescriptor
            }

    type Create'SettingsPaypayPaymentsGoodsType =
        | DigitalContent
        | Other

    type Create'SettingsPaypayPaymentsSiteInDevelopment =
        {
            /// The password needed to access your business's website.
            [<Config.Form>]
            Password: string option
            /// The username needed to access your business's website.
            [<Config.Form>]
            Username: string option
        }

    type Create'SettingsPaypayPaymentsSiteInDevelopment with
        static member New(?password: string, ?username: string) =
            {
                Password = password
                Username = username
            }

    type Create'SettingsPaypayPaymentsSiteRestricted =
        {
            /// The file explaining the payment flow for your business.
            [<Config.Form>]
            PaymentFlowFile: string option
        }

    type Create'SettingsPaypayPaymentsSiteRestricted with
        static member New(?paymentFlowFile: string) =
            {
                PaymentFlowFile = paymentFlowFile
            }

    type Create'SettingsPaypayPaymentsSiteType =
        | Accessible
        | InDevelopment
        | Restricted

    type Create'SettingsPaypayPaymentsSite =
        {
            /// Additional information about your business's website.
            [<Config.Form>]
            Accessible: string option
            /// Additional information about your business's website.
            [<Config.Form>]
            InDevelopment: Create'SettingsPaypayPaymentsSiteInDevelopment option
            /// Additional information about your business's website.
            [<Config.Form>]
            Restricted: Create'SettingsPaypayPaymentsSiteRestricted option
            /// The status of your business's website.
            [<Config.Form>]
            Type: Create'SettingsPaypayPaymentsSiteType option
        }

    type Create'SettingsPaypayPaymentsSite with
        static member New(?accessible: string, ?inDevelopment: Create'SettingsPaypayPaymentsSiteInDevelopment, ?restricted: Create'SettingsPaypayPaymentsSiteRestricted, ?type': Create'SettingsPaypayPaymentsSiteType) =
            {
                Accessible = accessible
                InDevelopment = inDevelopment
                Restricted = restricted
                Type = type'
            }

    type Create'SettingsPaypayPayments =
        {
            /// Additional files that are required to support the onboarding process of your business.
            [<Config.Form>]
            AdditionalFiles: string list option
            /// The type of goods your business sells. Use `digital_content` if you sell digital content. Use `other` for all other types of goods or services.
            [<Config.Form>]
            GoodsType: Create'SettingsPaypayPaymentsGoodsType option
            /// Details regarding your business's website.
            [<Config.Form>]
            Site: Create'SettingsPaypayPaymentsSite option
        }

    type Create'SettingsPaypayPayments with
        static member New(?additionalFiles: string list, ?goodsType: Create'SettingsPaypayPaymentsGoodsType, ?site: Create'SettingsPaypayPaymentsSite) =
            {
                AdditionalFiles = additionalFiles
                GoodsType = goodsType
                Site = site
            }

    type Create'SettingsSepaDebitPayments =
        {
            /// The business creditor id for european payments.
            [<Config.Form>]
            CreditorId: string option
        }

    type Create'SettingsSepaDebitPayments with
        static member New(?creditorId: string) =
            {
                CreditorId = creditorId
            }

    type Create'SettingsTreasuryTosAcceptance =
        {
            /// The Unix timestamp marking when the account representative accepted the service agreement.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the account representative accepted the service agreement.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the account representative accepted the service agreement.
            [<Config.Form>]
            UserAgent: Choice<string,string> option
        }

    type Create'SettingsTreasuryTosAcceptance with
        static member New(?date: DateTime, ?ip: string, ?userAgent: Choice<string,string>) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Create'SettingsTreasury =
        {
            /// Details on the account's acceptance of the Stripe Treasury Services Agreement.
            [<Config.Form>]
            TosAcceptance: Create'SettingsTreasuryTosAcceptance option
        }

    type Create'SettingsTreasury with
        static member New(?tosAcceptance: Create'SettingsTreasuryTosAcceptance) =
            {
                TosAcceptance = tosAcceptance
            }

    type Create'Settings =
        {
            /// Settings specific to Bacs Direct Debit.
            [<Config.Form>]
            BacsDebitPayments: Create'SettingsBacsDebitPayments option
            /// Settings used to apply the account's branding to email receipts, invoices, Checkout, and other products.
            [<Config.Form>]
            Branding: Create'SettingsBranding option
            /// Settings specific to the account's use of the Card Issuing product.
            [<Config.Form>]
            CardIssuing: Create'SettingsCardIssuing option
            /// Settings specific to card charging on the account.
            [<Config.Form>]
            CardPayments: Create'SettingsCardPayments option
            /// Settings specific to the account’s use of Invoices.
            [<Config.Form>]
            Invoices: Create'SettingsInvoices option
            /// Settings that apply across payment methods for charging on the account.
            [<Config.Form>]
            Payments: Create'SettingsPayments option
            /// Settings specific to the account's payouts.
            [<Config.Form>]
            Payouts: Create'SettingsPayouts option
            /// Settings specific to the PayPay payments method.
            [<Config.Form>]
            PaypayPayments: Create'SettingsPaypayPayments option
            /// Settings specific to SEPA Direct Debit payments.
            [<Config.Form>]
            SepaDebitPayments: Create'SettingsSepaDebitPayments option
            /// Settings specific to the account's Treasury FinancialAccounts.
            [<Config.Form>]
            Treasury: Create'SettingsTreasury option
        }

    type Create'Settings with
        static member New(?bacsDebitPayments: Create'SettingsBacsDebitPayments, ?branding: Create'SettingsBranding, ?cardIssuing: Create'SettingsCardIssuing, ?cardPayments: Create'SettingsCardPayments, ?invoices: Create'SettingsInvoices, ?payments: Create'SettingsPayments, ?payouts: Create'SettingsPayouts, ?paypayPayments: Create'SettingsPaypayPayments, ?sepaDebitPayments: Create'SettingsSepaDebitPayments, ?treasury: Create'SettingsTreasury) =
            {
                BacsDebitPayments = bacsDebitPayments
                Branding = branding
                CardIssuing = cardIssuing
                CardPayments = cardPayments
                Invoices = invoices
                Payments = payments
                Payouts = payouts
                PaypayPayments = paypayPayments
                SepaDebitPayments = sepaDebitPayments
                Treasury = treasury
            }

    type Create'TosAcceptance =
        {
            /// The Unix timestamp marking when the account representative accepted their service agreement.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the account representative accepted their service agreement.
            [<Config.Form>]
            Ip: string option
            /// The user's service agreement type.
            [<Config.Form>]
            ServiceAgreement: string option
            /// The user agent of the browser from which the account representative accepted their service agreement.
            [<Config.Form>]
            UserAgent: string option
        }

    type Create'TosAcceptance with
        static member New(?date: DateTime, ?ip: string, ?serviceAgreement: string, ?userAgent: string) =
            {
                Date = date
                Ip = ip
                ServiceAgreement = serviceAgreement
                UserAgent = userAgent
            }

    type Create'Type =
        | Custom
        | Express
        | Standard

    type CreateOptions =
        {
            /// An [account token](https://docs.stripe.com/api#create_account_token), used to securely provide details to the account.
            [<Config.Form>]
            AccountToken: string option
            /// Business information about the account.
            [<Config.Form>]
            BusinessProfile: Create'BusinessProfile option
            /// The business type. Once you create an [Account Link](/api/account_links) or [Account Session](/api/account_sessions), this property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts.
            [<Config.Form>]
            BusinessType: Create'BusinessType option
            /// Each key of the dictionary represents a capability, and each capability
            /// maps to its settings (for example, whether it has been requested or not). Each
            /// capability is inactive until you have provided its specific
            /// requirements and Stripe has verified them. An account might have some
            /// of its requested capabilities be active and some be inactive.
            /// Required when [account.controller.stripe_dashboard.type](/api/accounts/create#create_account-controller-dashboard-type)
            /// is `none`, which includes Custom accounts.
            [<Config.Form>]
            Capabilities: Create'Capabilities option
            /// Information about the company or business. This field is available for any `business_type`. Once you create an [Account Link](/api/account_links) or [Account Session](/api/account_sessions), this property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts.
            [<Config.Form>]
            Company: Create'Company option
            /// Configures the account's Dashboard access, loss liability, requirements collection, and Stripe fee responsibility.
            [<Config.Form>]
            Controller: Create'Controller option
            /// The country in which the account holder resides, or in which the business is legally established. This should be an ISO 3166-1 alpha-2 country code. For example, if you are in the United States and the business for which you're creating an account is legally represented in Canada, you would use `CA` as the country for the account being created. Available countries include [Stripe's global markets](https://stripe.com/global) as well as countries where [cross-border payouts](https://stripe.com/docs/connect/cross-border-payouts) are supported.
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Three-letter ISO currency code representing the default currency for the account. This must be a currency that [Stripe supports in the account's country](https://docs.stripe.com/payouts).
            [<Config.Form>]
            DefaultCurrency: IsoTypes.IsoCurrencyCode option
            /// Documents that may be submitted to satisfy various informational requests.
            [<Config.Form>]
            Documents: Create'Documents option
            /// The email address of the account holder. This is only to make the account easier to identify to you. If [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts, Stripe doesn't email the account without your consent.
            [<Config.Form>]
            Email: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// A card or bank account to attach to the account for receiving [payouts](/connect/bank-debit-card-payouts) (you won’t be able to use it for top-ups). You can provide either a token, like the ones returned by [Stripe.js](/js), or a dictionary, as documented in the `external_account` parameter for [bank account](/api#account_create_bank_account) creation. <br><br>By default, providing an external account sets it as the new default external account for its currency, and deletes the old default if one exists. To add additional external accounts without replacing the existing default for the currency, use the [bank account](/api#account_create_bank_account) or [card creation](/api#account_create_card) APIs. After you create an [Account Link](/api/account_links) or [Account Session](/api/account_sessions), this property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts.
            [<Config.Form>]
            ExternalAccount: string option
            /// A hash of account group type to tokens. These are account groups this account should be added to.
            [<Config.Form>]
            Groups: Create'Groups option
            /// Information about the person represented by the account. This field is null unless `business_type` is set to `individual`. Once you create an [Account Link](/api/account_links) or [Account Session](/api/account_sessions), this property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts.
            [<Config.Form>]
            Individual: Create'Individual option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// Options for customizing how the account functions within Stripe.
            [<Config.Form>]
            Settings: Create'Settings option
            /// Details on the account's acceptance of the [Stripe Services Agreement](/connect/updating-accounts#tos-acceptance). This property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts. This property defaults to a `full` service agreement when empty.
            [<Config.Form>]
            TosAcceptance: Create'TosAcceptance option
            /// The `type` parameter is deprecated. Use [`controller`](/api/accounts/create#create_account-controller) instead to configure dashboard access, fee payer, loss liability, and requirement collection.
            [<Config.Form>]
            Type: Create'Type option
        }

    type CreateOptions with
        static member New(?accountToken: string, ?businessProfile: Create'BusinessProfile, ?businessType: Create'BusinessType, ?capabilities: Create'Capabilities, ?company: Create'Company, ?controller: Create'Controller, ?country: IsoTypes.IsoCountryCode, ?defaultCurrency: IsoTypes.IsoCurrencyCode, ?documents: Create'Documents, ?email: string, ?expand: string list, ?externalAccount: string, ?groups: Create'Groups, ?individual: Create'Individual, ?metadata: Map<string, string>, ?settings: Create'Settings, ?tosAcceptance: Create'TosAcceptance, ?type': Create'Type) =
            {
                AccountToken = accountToken
                BusinessProfile = businessProfile
                BusinessType = businessType
                Capabilities = capabilities
                Company = company
                Controller = controller
                Country = country
                DefaultCurrency = defaultCurrency
                Documents = documents
                Email = email
                Expand = expand
                ExternalAccount = externalAccount
                Groups = groups
                Individual = individual
                Metadata = metadata
                Settings = settings
                TosAcceptance = tosAcceptance
                Type = type'
            }

    type RetrieveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
        }

    type RetrieveOptions with
        static member New(account: string, ?expand: string list) =
            {
                Account = account
                Expand = expand
            }

    type Update'BusinessProfileAnnualRevenue =
        {
            /// A non-negative integer representing the amount in the [smallest currency unit](/currencies#zero-decimal).
            [<Config.Form>]
            Amount: int option
            /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
            [<Config.Form>]
            Currency: IsoTypes.IsoCurrencyCode option
            /// The close-out date of the preceding fiscal year in ISO 8601 format. E.g. 2023-12-31 for the 31st of December, 2023.
            [<Config.Form>]
            FiscalYearEnd: string option
        }

    type Update'BusinessProfileAnnualRevenue with
        static member New(?amount: int, ?currency: IsoTypes.IsoCurrencyCode, ?fiscalYearEnd: string) =
            {
                Amount = amount
                Currency = currency
                FiscalYearEnd = fiscalYearEnd
            }

    type Update'BusinessProfileMinorityOwnedBusinessDesignation =
        | LgbtqiOwnedBusiness
        | MinorityOwnedBusiness
        | NoneOfTheseApply
        | PreferNotToAnswer
        | WomenOwnedBusiness

    type Update'BusinessProfileMonthlyEstimatedRevenue =
        {
            /// A non-negative integer representing how much to charge in the [smallest currency unit](/currencies#zero-decimal).
            [<Config.Form>]
            Amount: int option
            /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
            [<Config.Form>]
            Currency: IsoTypes.IsoCurrencyCode option
        }

    type Update'BusinessProfileMonthlyEstimatedRevenue with
        static member New(?amount: int, ?currency: IsoTypes.IsoCurrencyCode) =
            {
                Amount = amount
                Currency = currency
            }

    type Update'BusinessProfileSupportAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Update'BusinessProfileSupportAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Update'BusinessProfile =
        {
            /// The applicant's gross annual revenue for its preceding fiscal year.
            [<Config.Form>]
            AnnualRevenue: Update'BusinessProfileAnnualRevenue option
            /// An estimated upper bound of employees, contractors, vendors, etc. currently working for the business.
            [<Config.Form>]
            EstimatedWorkerCount: int option
            /// [The merchant category code for the account](/connect/setting-mcc). MCCs are used to classify businesses based on the goods or services they provide.
            [<Config.Form>]
            Mcc: string option
            /// Whether the business is a minority-owned, women-owned, and/or LGBTQI+ -owned business.
            [<Config.Form>]
            MinorityOwnedBusinessDesignation: Update'BusinessProfileMinorityOwnedBusinessDesignation list option
            /// An estimate of the monthly revenue of the business. Only accepted for accounts in Brazil and India.
            [<Config.Form>]
            MonthlyEstimatedRevenue: Update'BusinessProfileMonthlyEstimatedRevenue option
            /// The customer-facing business name.
            [<Config.Form>]
            Name: string option
            /// Internal-only description of the product sold by, or service provided by, the business. Used by Stripe for risk and underwriting purposes.
            [<Config.Form>]
            ProductDescription: string option
            /// A link to the business's publicly available terms related to the Specified Commercial Transaction Act. Only used for accounts in Japan.
            [<Config.Form>]
            SpecifiedCommercialTransactionsActUrl: Choice<string,string> option
            /// A publicly available mailing address for sending support issues to.
            [<Config.Form>]
            SupportAddress: Update'BusinessProfileSupportAddress option
            /// A publicly available email address for sending support issues to.
            [<Config.Form>]
            SupportEmail: string option
            /// A publicly available phone number to call with support issues.
            [<Config.Form>]
            SupportPhone: string option
            /// A publicly available website for handling support issues.
            [<Config.Form>]
            SupportUrl: Choice<string,string> option
            /// The business's publicly available website.
            [<Config.Form>]
            Url: string option
        }

    type Update'BusinessProfile with
        static member New(?annualRevenue: Update'BusinessProfileAnnualRevenue, ?estimatedWorkerCount: int, ?mcc: string, ?minorityOwnedBusinessDesignation: Update'BusinessProfileMinorityOwnedBusinessDesignation list, ?monthlyEstimatedRevenue: Update'BusinessProfileMonthlyEstimatedRevenue, ?name: string, ?productDescription: string, ?specifiedCommercialTransactionsActUrl: Choice<string,string>, ?supportAddress: Update'BusinessProfileSupportAddress, ?supportEmail: string, ?supportPhone: string, ?supportUrl: Choice<string,string>, ?url: string) =
            {
                AnnualRevenue = annualRevenue
                EstimatedWorkerCount = estimatedWorkerCount
                Mcc = mcc
                MinorityOwnedBusinessDesignation = minorityOwnedBusinessDesignation
                MonthlyEstimatedRevenue = monthlyEstimatedRevenue
                Name = name
                ProductDescription = productDescription
                SpecifiedCommercialTransactionsActUrl = specifiedCommercialTransactionsActUrl
                SupportAddress = supportAddress
                SupportEmail = supportEmail
                SupportPhone = supportPhone
                SupportUrl = supportUrl
                Url = url
            }

    type Update'BusinessType =
        | Company
        | GovernmentEntity
        | Individual
        | NonProfit

    type Update'CapabilitiesAcssDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesAcssDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesAffirmPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesAffirmPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesAfterpayClearpayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesAfterpayClearpayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesAlmaPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesAlmaPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesAmazonPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesAmazonPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesAppDistribution =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesAppDistribution with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesAuBecsDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesAuBecsDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesBacsDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesBacsDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesBancontactPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesBancontactPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesBilliePayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesBilliePayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesBizumPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesBizumPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesBlikPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesBlikPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesBlikRecurringPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesBlikRecurringPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesBoletoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesBoletoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesCardIssuing =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesCardIssuing with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesCardPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesCardPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesCartesBancairesPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesCartesBancairesPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesCashappPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesCashappPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesCryptoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesCryptoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesEpsPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesEpsPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesFpxPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesFpxPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesGbBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesGbBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesGiropayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesGiropayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesGrabpayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesGrabpayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesIdealPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesIdealPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesIndiaInternationalPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesIndiaInternationalPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesJcbPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesJcbPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesJpBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesJpBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesKakaoPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesKakaoPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesKlarnaPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesKlarnaPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesKonbiniPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesKonbiniPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesKrCardPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesKrCardPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesLegacyPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesLegacyPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesLinkPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesLinkPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesMbWayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesMbWayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesMobilepayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesMobilepayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesMultibancoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesMultibancoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesMxBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesMxBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesNaverPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesNaverPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesNzBankAccountBecsDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesNzBankAccountBecsDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesOxxoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesOxxoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesP24Payments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesP24Payments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesPayByBankPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesPayByBankPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesPaycoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesPaycoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesPaynowPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesPaynowPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesPaypayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesPaypayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesPaytoPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesPaytoPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesPixPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesPixPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesPromptpayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesPromptpayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesRevolutPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesRevolutPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesSamsungPayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesSamsungPayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesSatispayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesSatispayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesScalapayPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesScalapayPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesSepaBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesSepaBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesSepaDebitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesSepaDebitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesSequraPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesSequraPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesSofortPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesSofortPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesSunbitPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesSunbitPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesSwishPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesSwishPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesTaxReportingUs1099K =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesTaxReportingUs1099K with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesTaxReportingUs1099Misc =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesTaxReportingUs1099Misc with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesTransfers =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesTransfers with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesTreasury =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesTreasury with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesTwintPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesTwintPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesUpiPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesUpiPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesUsBankAccountAchPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesUsBankAccountAchPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesUsBankTransferPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesUsBankTransferPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesVippsPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesVippsPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesWeroPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesWeroPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'CapabilitiesZipPayments =
        {
            /// Passing true requests the capability for the account, if it is not already requested. A requested capability may not immediately become active. Any requirements to activate the capability are returned in the `requirements` arrays.
            [<Config.Form>]
            Requested: bool option
        }

    type Update'CapabilitiesZipPayments with
        static member New(?requested: bool) =
            {
                Requested = requested
            }

    type Update'Capabilities =
        {
            /// The acss_debit_payments capability.
            [<Config.Form>]
            AcssDebitPayments: Update'CapabilitiesAcssDebitPayments option
            /// The affirm_payments capability.
            [<Config.Form>]
            AffirmPayments: Update'CapabilitiesAffirmPayments option
            /// The afterpay_clearpay_payments capability.
            [<Config.Form>]
            AfterpayClearpayPayments: Update'CapabilitiesAfterpayClearpayPayments option
            /// The alma_payments capability.
            [<Config.Form>]
            AlmaPayments: Update'CapabilitiesAlmaPayments option
            /// The amazon_pay_payments capability.
            [<Config.Form>]
            AmazonPayPayments: Update'CapabilitiesAmazonPayPayments option
            /// The app_distribution capability.
            [<Config.Form>]
            AppDistribution: Update'CapabilitiesAppDistribution option
            /// The au_becs_debit_payments capability.
            [<Config.Form>]
            AuBecsDebitPayments: Update'CapabilitiesAuBecsDebitPayments option
            /// The bacs_debit_payments capability.
            [<Config.Form>]
            BacsDebitPayments: Update'CapabilitiesBacsDebitPayments option
            /// The bancontact_payments capability.
            [<Config.Form>]
            BancontactPayments: Update'CapabilitiesBancontactPayments option
            /// The bank_transfer_payments capability.
            [<Config.Form>]
            BankTransferPayments: Update'CapabilitiesBankTransferPayments option
            /// The billie_payments capability.
            [<Config.Form>]
            BilliePayments: Update'CapabilitiesBilliePayments option
            /// The bizum_payments capability.
            [<Config.Form>]
            BizumPayments: Update'CapabilitiesBizumPayments option
            /// The blik_payments capability.
            [<Config.Form>]
            BlikPayments: Update'CapabilitiesBlikPayments option
            /// The blik_recurring_payments capability.
            [<Config.Form>]
            BlikRecurringPayments: Update'CapabilitiesBlikRecurringPayments option
            /// The boleto_payments capability.
            [<Config.Form>]
            BoletoPayments: Update'CapabilitiesBoletoPayments option
            /// The card_issuing capability.
            [<Config.Form>]
            CardIssuing: Update'CapabilitiesCardIssuing option
            /// The card_payments capability.
            [<Config.Form>]
            CardPayments: Update'CapabilitiesCardPayments option
            /// The cartes_bancaires_payments capability.
            [<Config.Form>]
            CartesBancairesPayments: Update'CapabilitiesCartesBancairesPayments option
            /// The cashapp_payments capability.
            [<Config.Form>]
            CashappPayments: Update'CapabilitiesCashappPayments option
            /// The crypto_payments capability.
            [<Config.Form>]
            CryptoPayments: Update'CapabilitiesCryptoPayments option
            /// The eps_payments capability.
            [<Config.Form>]
            EpsPayments: Update'CapabilitiesEpsPayments option
            /// The fpx_payments capability.
            [<Config.Form>]
            FpxPayments: Update'CapabilitiesFpxPayments option
            /// The gb_bank_transfer_payments capability.
            [<Config.Form>]
            GbBankTransferPayments: Update'CapabilitiesGbBankTransferPayments option
            /// The giropay_payments capability.
            [<Config.Form>]
            GiropayPayments: Update'CapabilitiesGiropayPayments option
            /// The grabpay_payments capability.
            [<Config.Form>]
            GrabpayPayments: Update'CapabilitiesGrabpayPayments option
            /// The ideal_payments capability.
            [<Config.Form>]
            IdealPayments: Update'CapabilitiesIdealPayments option
            /// The india_international_payments capability.
            [<Config.Form>]
            IndiaInternationalPayments: Update'CapabilitiesIndiaInternationalPayments option
            /// The jcb_payments capability.
            [<Config.Form>]
            JcbPayments: Update'CapabilitiesJcbPayments option
            /// The jp_bank_transfer_payments capability.
            [<Config.Form>]
            JpBankTransferPayments: Update'CapabilitiesJpBankTransferPayments option
            /// The kakao_pay_payments capability.
            [<Config.Form>]
            KakaoPayPayments: Update'CapabilitiesKakaoPayPayments option
            /// The klarna_payments capability.
            [<Config.Form>]
            KlarnaPayments: Update'CapabilitiesKlarnaPayments option
            /// The konbini_payments capability.
            [<Config.Form>]
            KonbiniPayments: Update'CapabilitiesKonbiniPayments option
            /// The kr_card_payments capability.
            [<Config.Form>]
            KrCardPayments: Update'CapabilitiesKrCardPayments option
            /// The legacy_payments capability.
            [<Config.Form>]
            LegacyPayments: Update'CapabilitiesLegacyPayments option
            /// The link_payments capability.
            [<Config.Form>]
            LinkPayments: Update'CapabilitiesLinkPayments option
            /// The mb_way_payments capability.
            [<Config.Form>]
            MbWayPayments: Update'CapabilitiesMbWayPayments option
            /// The mobilepay_payments capability.
            [<Config.Form>]
            MobilepayPayments: Update'CapabilitiesMobilepayPayments option
            /// The multibanco_payments capability.
            [<Config.Form>]
            MultibancoPayments: Update'CapabilitiesMultibancoPayments option
            /// The mx_bank_transfer_payments capability.
            [<Config.Form>]
            MxBankTransferPayments: Update'CapabilitiesMxBankTransferPayments option
            /// The naver_pay_payments capability.
            [<Config.Form>]
            NaverPayPayments: Update'CapabilitiesNaverPayPayments option
            /// The nz_bank_account_becs_debit_payments capability.
            [<Config.Form>]
            NzBankAccountBecsDebitPayments: Update'CapabilitiesNzBankAccountBecsDebitPayments option
            /// The oxxo_payments capability.
            [<Config.Form>]
            OxxoPayments: Update'CapabilitiesOxxoPayments option
            /// The p24_payments capability.
            [<JsonPropertyName("p24_payments"); Config.Form>]
            P24Payments: Update'CapabilitiesP24Payments option
            /// The pay_by_bank_payments capability.
            [<Config.Form>]
            PayByBankPayments: Update'CapabilitiesPayByBankPayments option
            /// The payco_payments capability.
            [<Config.Form>]
            PaycoPayments: Update'CapabilitiesPaycoPayments option
            /// The paynow_payments capability.
            [<Config.Form>]
            PaynowPayments: Update'CapabilitiesPaynowPayments option
            /// The paypay_payments capability.
            [<Config.Form>]
            PaypayPayments: Update'CapabilitiesPaypayPayments option
            /// The payto_payments capability.
            [<Config.Form>]
            PaytoPayments: Update'CapabilitiesPaytoPayments option
            /// The pix_payments capability.
            [<Config.Form>]
            PixPayments: Update'CapabilitiesPixPayments option
            /// The promptpay_payments capability.
            [<Config.Form>]
            PromptpayPayments: Update'CapabilitiesPromptpayPayments option
            /// The revolut_pay_payments capability.
            [<Config.Form>]
            RevolutPayPayments: Update'CapabilitiesRevolutPayPayments option
            /// The samsung_pay_payments capability.
            [<Config.Form>]
            SamsungPayPayments: Update'CapabilitiesSamsungPayPayments option
            /// The satispay_payments capability.
            [<Config.Form>]
            SatispayPayments: Update'CapabilitiesSatispayPayments option
            /// The scalapay_payments capability.
            [<Config.Form>]
            ScalapayPayments: Update'CapabilitiesScalapayPayments option
            /// The sepa_bank_transfer_payments capability.
            [<Config.Form>]
            SepaBankTransferPayments: Update'CapabilitiesSepaBankTransferPayments option
            /// The sepa_debit_payments capability.
            [<Config.Form>]
            SepaDebitPayments: Update'CapabilitiesSepaDebitPayments option
            /// The sequra_payments capability.
            [<Config.Form>]
            SequraPayments: Update'CapabilitiesSequraPayments option
            /// The sofort_payments capability.
            [<Config.Form>]
            SofortPayments: Update'CapabilitiesSofortPayments option
            /// The sunbit_payments capability.
            [<Config.Form>]
            SunbitPayments: Update'CapabilitiesSunbitPayments option
            /// The swish_payments capability.
            [<Config.Form>]
            SwishPayments: Update'CapabilitiesSwishPayments option
            /// The tax_reporting_us_1099_k capability.
            [<JsonPropertyName("tax_reporting_us_1099_k"); Config.Form>]
            TaxReportingUs1099K: Update'CapabilitiesTaxReportingUs1099K option
            /// The tax_reporting_us_1099_misc capability.
            [<JsonPropertyName("tax_reporting_us_1099_misc"); Config.Form>]
            TaxReportingUs1099Misc: Update'CapabilitiesTaxReportingUs1099Misc option
            /// The transfers capability.
            [<Config.Form>]
            Transfers: Update'CapabilitiesTransfers option
            /// The treasury capability.
            [<Config.Form>]
            Treasury: Update'CapabilitiesTreasury option
            /// The twint_payments capability.
            [<Config.Form>]
            TwintPayments: Update'CapabilitiesTwintPayments option
            /// The upi_payments capability.
            [<Config.Form>]
            UpiPayments: Update'CapabilitiesUpiPayments option
            /// The us_bank_account_ach_payments capability.
            [<Config.Form>]
            UsBankAccountAchPayments: Update'CapabilitiesUsBankAccountAchPayments option
            /// The us_bank_transfer_payments capability.
            [<Config.Form>]
            UsBankTransferPayments: Update'CapabilitiesUsBankTransferPayments option
            /// The vipps_payments capability.
            [<Config.Form>]
            VippsPayments: Update'CapabilitiesVippsPayments option
            /// The wero_payments capability.
            [<Config.Form>]
            WeroPayments: Update'CapabilitiesWeroPayments option
            /// The zip_payments capability.
            [<Config.Form>]
            ZipPayments: Update'CapabilitiesZipPayments option
        }

    type Update'Capabilities with
        static member New(?acssDebitPayments: Update'CapabilitiesAcssDebitPayments, ?affirmPayments: Update'CapabilitiesAffirmPayments, ?afterpayClearpayPayments: Update'CapabilitiesAfterpayClearpayPayments, ?almaPayments: Update'CapabilitiesAlmaPayments, ?amazonPayPayments: Update'CapabilitiesAmazonPayPayments, ?appDistribution: Update'CapabilitiesAppDistribution, ?auBecsDebitPayments: Update'CapabilitiesAuBecsDebitPayments, ?bacsDebitPayments: Update'CapabilitiesBacsDebitPayments, ?bancontactPayments: Update'CapabilitiesBancontactPayments, ?bankTransferPayments: Update'CapabilitiesBankTransferPayments, ?billiePayments: Update'CapabilitiesBilliePayments, ?bizumPayments: Update'CapabilitiesBizumPayments, ?blikPayments: Update'CapabilitiesBlikPayments, ?blikRecurringPayments: Update'CapabilitiesBlikRecurringPayments, ?boletoPayments: Update'CapabilitiesBoletoPayments, ?cardIssuing: Update'CapabilitiesCardIssuing, ?cardPayments: Update'CapabilitiesCardPayments, ?cartesBancairesPayments: Update'CapabilitiesCartesBancairesPayments, ?cashappPayments: Update'CapabilitiesCashappPayments, ?cryptoPayments: Update'CapabilitiesCryptoPayments, ?epsPayments: Update'CapabilitiesEpsPayments, ?fpxPayments: Update'CapabilitiesFpxPayments, ?gbBankTransferPayments: Update'CapabilitiesGbBankTransferPayments, ?giropayPayments: Update'CapabilitiesGiropayPayments, ?grabpayPayments: Update'CapabilitiesGrabpayPayments, ?idealPayments: Update'CapabilitiesIdealPayments, ?indiaInternationalPayments: Update'CapabilitiesIndiaInternationalPayments, ?jcbPayments: Update'CapabilitiesJcbPayments, ?jpBankTransferPayments: Update'CapabilitiesJpBankTransferPayments, ?kakaoPayPayments: Update'CapabilitiesKakaoPayPayments, ?klarnaPayments: Update'CapabilitiesKlarnaPayments, ?konbiniPayments: Update'CapabilitiesKonbiniPayments, ?krCardPayments: Update'CapabilitiesKrCardPayments, ?legacyPayments: Update'CapabilitiesLegacyPayments, ?linkPayments: Update'CapabilitiesLinkPayments, ?mbWayPayments: Update'CapabilitiesMbWayPayments, ?mobilepayPayments: Update'CapabilitiesMobilepayPayments, ?multibancoPayments: Update'CapabilitiesMultibancoPayments, ?mxBankTransferPayments: Update'CapabilitiesMxBankTransferPayments, ?naverPayPayments: Update'CapabilitiesNaverPayPayments, ?nzBankAccountBecsDebitPayments: Update'CapabilitiesNzBankAccountBecsDebitPayments, ?oxxoPayments: Update'CapabilitiesOxxoPayments, ?p24Payments: Update'CapabilitiesP24Payments, ?payByBankPayments: Update'CapabilitiesPayByBankPayments, ?paycoPayments: Update'CapabilitiesPaycoPayments, ?paynowPayments: Update'CapabilitiesPaynowPayments, ?paypayPayments: Update'CapabilitiesPaypayPayments, ?paytoPayments: Update'CapabilitiesPaytoPayments, ?pixPayments: Update'CapabilitiesPixPayments, ?promptpayPayments: Update'CapabilitiesPromptpayPayments, ?revolutPayPayments: Update'CapabilitiesRevolutPayPayments, ?samsungPayPayments: Update'CapabilitiesSamsungPayPayments, ?satispayPayments: Update'CapabilitiesSatispayPayments, ?scalapayPayments: Update'CapabilitiesScalapayPayments, ?sepaBankTransferPayments: Update'CapabilitiesSepaBankTransferPayments, ?sepaDebitPayments: Update'CapabilitiesSepaDebitPayments, ?sequraPayments: Update'CapabilitiesSequraPayments, ?sofortPayments: Update'CapabilitiesSofortPayments, ?sunbitPayments: Update'CapabilitiesSunbitPayments, ?swishPayments: Update'CapabilitiesSwishPayments, ?taxReportingUs1099K: Update'CapabilitiesTaxReportingUs1099K, ?taxReportingUs1099Misc: Update'CapabilitiesTaxReportingUs1099Misc, ?transfers: Update'CapabilitiesTransfers, ?treasury: Update'CapabilitiesTreasury, ?twintPayments: Update'CapabilitiesTwintPayments, ?upiPayments: Update'CapabilitiesUpiPayments, ?usBankAccountAchPayments: Update'CapabilitiesUsBankAccountAchPayments, ?usBankTransferPayments: Update'CapabilitiesUsBankTransferPayments, ?vippsPayments: Update'CapabilitiesVippsPayments, ?weroPayments: Update'CapabilitiesWeroPayments, ?zipPayments: Update'CapabilitiesZipPayments) =
            {
                AcssDebitPayments = acssDebitPayments
                AffirmPayments = affirmPayments
                AfterpayClearpayPayments = afterpayClearpayPayments
                AlmaPayments = almaPayments
                AmazonPayPayments = amazonPayPayments
                AppDistribution = appDistribution
                AuBecsDebitPayments = auBecsDebitPayments
                BacsDebitPayments = bacsDebitPayments
                BancontactPayments = bancontactPayments
                BankTransferPayments = bankTransferPayments
                BilliePayments = billiePayments
                BizumPayments = bizumPayments
                BlikPayments = blikPayments
                BlikRecurringPayments = blikRecurringPayments
                BoletoPayments = boletoPayments
                CardIssuing = cardIssuing
                CardPayments = cardPayments
                CartesBancairesPayments = cartesBancairesPayments
                CashappPayments = cashappPayments
                CryptoPayments = cryptoPayments
                EpsPayments = epsPayments
                FpxPayments = fpxPayments
                GbBankTransferPayments = gbBankTransferPayments
                GiropayPayments = giropayPayments
                GrabpayPayments = grabpayPayments
                IdealPayments = idealPayments
                IndiaInternationalPayments = indiaInternationalPayments
                JcbPayments = jcbPayments
                JpBankTransferPayments = jpBankTransferPayments
                KakaoPayPayments = kakaoPayPayments
                KlarnaPayments = klarnaPayments
                KonbiniPayments = konbiniPayments
                KrCardPayments = krCardPayments
                LegacyPayments = legacyPayments
                LinkPayments = linkPayments
                MbWayPayments = mbWayPayments
                MobilepayPayments = mobilepayPayments
                MultibancoPayments = multibancoPayments
                MxBankTransferPayments = mxBankTransferPayments
                NaverPayPayments = naverPayPayments
                NzBankAccountBecsDebitPayments = nzBankAccountBecsDebitPayments
                OxxoPayments = oxxoPayments
                P24Payments = p24Payments
                PayByBankPayments = payByBankPayments
                PaycoPayments = paycoPayments
                PaynowPayments = paynowPayments
                PaypayPayments = paypayPayments
                PaytoPayments = paytoPayments
                PixPayments = pixPayments
                PromptpayPayments = promptpayPayments
                RevolutPayPayments = revolutPayPayments
                SamsungPayPayments = samsungPayPayments
                SatispayPayments = satispayPayments
                ScalapayPayments = scalapayPayments
                SepaBankTransferPayments = sepaBankTransferPayments
                SepaDebitPayments = sepaDebitPayments
                SequraPayments = sequraPayments
                SofortPayments = sofortPayments
                SunbitPayments = sunbitPayments
                SwishPayments = swishPayments
                TaxReportingUs1099K = taxReportingUs1099K
                TaxReportingUs1099Misc = taxReportingUs1099Misc
                Transfers = transfers
                Treasury = treasury
                TwintPayments = twintPayments
                UpiPayments = upiPayments
                UsBankAccountAchPayments = usBankAccountAchPayments
                UsBankTransferPayments = usBankTransferPayments
                VippsPayments = vippsPayments
                WeroPayments = weroPayments
                ZipPayments = zipPayments
            }

    type Update'CompanyAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Update'CompanyAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Update'CompanyAddressKana =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Update'CompanyAddressKana with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Update'CompanyAddressKanji =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Update'CompanyAddressKanji with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Update'CompanyAdministrativeAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Update'CompanyAdministrativeAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Update'CompanyDirectorshipDeclaration =
        {
            /// The Unix timestamp marking when the directorship declaration attestation was made.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the directorship declaration attestation was made.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the directorship declaration attestation was made.
            [<Config.Form>]
            UserAgent: string option
        }

    type Update'CompanyDirectorshipDeclaration with
        static member New(?date: DateTime, ?ip: string, ?userAgent: string) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Update'CompanyOwnershipDeclaration =
        {
            /// The Unix timestamp marking when the beneficial owner attestation was made.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the beneficial owner attestation was made.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the beneficial owner attestation was made.
            [<Config.Form>]
            UserAgent: string option
        }

    type Update'CompanyOwnershipDeclaration with
        static member New(?date: DateTime, ?ip: string, ?userAgent: string) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Update'CompanyOwnershipExemptionReason =
        | QualifiedEntityExceedsOwnershipThreshold
        | QualifiesAsFinancialInstitution

    type Update'CompanyPhysicalAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Update'CompanyPhysicalAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Update'CompanyPrincipalPlaceOfBusiness =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Update'CompanyPrincipalPlaceOfBusiness with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Update'CompanyRegistrationDateRegistrationDateSpecs =
        {
            /// The day of registration, between 1 and 31.
            [<Config.Form>]
            Day: int option
            /// The month of registration, between 1 and 12.
            [<Config.Form>]
            Month: int option
            /// The four-digit year of registration.
            [<Config.Form>]
            Year: int option
        }

    type Update'CompanyRegistrationDateRegistrationDateSpecs with
        static member New(?day: int, ?month: int, ?year: int) =
            {
                Day = day
                Month = month
                Year = year
            }

    type Update'CompanyRepresentativeDeclaration =
        {
            /// The Unix timestamp marking when the representative declaration attestation was made.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the representative declaration attestation was made.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the representative declaration attestation was made.
            [<Config.Form>]
            UserAgent: string option
        }

    type Update'CompanyRepresentativeDeclaration with
        static member New(?date: DateTime, ?ip: string, ?userAgent: string) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Update'CompanyStructure =
        | FreeZoneEstablishment
        | FreeZoneLlc
        | GovernmentInstrumentality
        | GovernmentalUnit
        | IncorporatedNonProfit
        | IncorporatedPartnership
        | LimitedLiabilityPartnership
        | Llc
        | MultiMemberLlc
        | PrivateCompany
        | PrivateCorporation
        | PrivatePartnership
        | PublicCompany
        | PublicCorporation
        | PublicPartnership
        | RegisteredCharity
        | SingleMemberLlc
        | SoleEstablishment
        | SoleProprietorship
        | TaxExemptGovernmentInstrumentality
        | UnincorporatedAssociation
        | UnincorporatedNonProfit
        | UnincorporatedPartnership

    type Update'CompanyVerificationDocument =
        {
            /// The back of a document returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `additional_verification`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of a document returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `additional_verification`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Update'CompanyVerificationDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Update'CompanyVerification =
        {
            /// A document verifying the business.
            [<Config.Form>]
            Document: Update'CompanyVerificationDocument option
        }

    type Update'CompanyVerification with
        static member New(?document: Update'CompanyVerificationDocument) =
            {
                Document = document
            }

    type Update'Company =
        {
            /// The company's primary address.
            [<Config.Form>]
            Address: Update'CompanyAddress option
            /// The Kana variation of the company's primary address (Japan only).
            [<Config.Form>]
            AddressKana: Update'CompanyAddressKana option
            /// The Kanji variation of the company's primary address (Japan only).
            [<Config.Form>]
            AddressKanji: Update'CompanyAddressKanji option
            /// The location where the business is administered.
            [<Config.Form>]
            AdministrativeAddress: Update'CompanyAdministrativeAddress option
            /// Whether the company's directors have been provided. Set this Boolean to `true` after creating all the company's directors with [the Persons API](/api/persons) for accounts with a `relationship.director` requirement. This value is not automatically set to `true` after creating directors, so it needs to be updated to indicate all directors have been provided.
            [<Config.Form>]
            DirectorsProvided: bool option
            /// This hash is used to attest that the directors information provided to Stripe is both current and correct.
            [<Config.Form>]
            DirectorshipDeclaration: Update'CompanyDirectorshipDeclaration option
            /// Whether the company's executives have been provided. Set this Boolean to `true` after creating all the company's executives with [the Persons API](/api/persons) for accounts with a `relationship.executive` requirement.
            [<Config.Form>]
            ExecutivesProvided: bool option
            /// The export license ID number of the company, also referred as Import Export Code (India only).
            [<Config.Form>]
            ExportLicenseId: string option
            /// The purpose code to use for export transactions (India only).
            [<Config.Form>]
            ExportPurposeCode: string option
            /// The company's legal name.
            [<Config.Form>]
            Name: string option
            /// The Kana variation of the company's legal name (Japan only).
            [<Config.Form>]
            NameKana: string option
            /// The Kanji variation of the company's legal name (Japan only).
            [<Config.Form>]
            NameKanji: string option
            /// Whether the company's owners have been provided. Set this Boolean to `true` after creating all the company's owners with [the Persons API](/api/persons) for accounts with a `relationship.owner` requirement.
            [<Config.Form>]
            OwnersProvided: bool option
            /// This hash is used to attest that the beneficial owner information provided to Stripe is both current and correct.
            [<Config.Form>]
            OwnershipDeclaration: Update'CompanyOwnershipDeclaration option
            /// This value is used to determine if a business is exempt from providing ultimate beneficial owners. See [this support article](https://support.stripe.com/questions/exemption-from-providing-ownership-details) and [changelog](https://docs.stripe.com/changelog/acacia/2025-01-27/ownership-exemption-reason-accounts-api) for more details.
            [<Config.Form>]
            OwnershipExemptionReason: Update'CompanyOwnershipExemptionReason option
            /// The company's phone number (used for verification).
            [<Config.Form>]
            Phone: string option
            /// A location where the business has a meaningful physical operating presence.
            [<Config.Form>]
            PhysicalAddress: Update'CompanyPhysicalAddress option
            /// The primary location where the business conducts operations.
            [<Config.Form>]
            PrincipalPlaceOfBusiness: Update'CompanyPrincipalPlaceOfBusiness option
            [<Config.Form>]
            RegistrationDate: Choice<Update'CompanyRegistrationDateRegistrationDateSpecs,string> option
            /// The identification number given to a company when it is registered or incorporated, if distinct from the identification number used for filing taxes. (Examples are the CIN for companies and LLP IN for partnerships in India, and the Company Registration Number in Hong Kong).
            [<Config.Form>]
            RegistrationNumber: string option
            /// This hash is used to attest that the representative is authorized to act as the representative of their legal entity.
            [<Config.Form>]
            RepresentativeDeclaration: Update'CompanyRepresentativeDeclaration option
            /// The category identifying the legal structure of the company or legal entity. See [Business structure](/connect/identity-verification#business-structure) for more details. Pass an empty string to unset this value.
            [<Config.Form>]
            Structure: Update'CompanyStructure option
            /// The business ID number of the company, as appropriate for the company’s country. (Examples are an Employer ID Number in the U.S., a Business Number in Canada, or a Company Number in the UK.)
            /// Changing this value requires that the account re-accept the [terms of service](/api/accounts/object#account_object-tos_acceptance).
            [<Config.Form>]
            TaxId: string option
            /// The jurisdiction in which the `tax_id` is registered (Germany-based companies only).
            [<Config.Form>]
            TaxIdRegistrar: string option
            /// The VAT number of the company.
            [<Config.Form>]
            VatId: string option
            /// Information on the verification state of the company.
            [<Config.Form>]
            Verification: Update'CompanyVerification option
        }

    type Update'Company with
        static member New(?address: Update'CompanyAddress, ?addressKana: Update'CompanyAddressKana, ?addressKanji: Update'CompanyAddressKanji, ?administrativeAddress: Update'CompanyAdministrativeAddress, ?directorsProvided: bool, ?directorshipDeclaration: Update'CompanyDirectorshipDeclaration, ?executivesProvided: bool, ?exportLicenseId: string, ?exportPurposeCode: string, ?name: string, ?nameKana: string, ?nameKanji: string, ?ownersProvided: bool, ?ownershipDeclaration: Update'CompanyOwnershipDeclaration, ?ownershipExemptionReason: Update'CompanyOwnershipExemptionReason, ?phone: string, ?physicalAddress: Update'CompanyPhysicalAddress, ?principalPlaceOfBusiness: Update'CompanyPrincipalPlaceOfBusiness, ?registrationDate: Choice<Update'CompanyRegistrationDateRegistrationDateSpecs,string>, ?registrationNumber: string, ?representativeDeclaration: Update'CompanyRepresentativeDeclaration, ?structure: Update'CompanyStructure, ?taxId: string, ?taxIdRegistrar: string, ?vatId: string, ?verification: Update'CompanyVerification) =
            {
                Address = address
                AddressKana = addressKana
                AddressKanji = addressKanji
                AdministrativeAddress = administrativeAddress
                DirectorsProvided = directorsProvided
                DirectorshipDeclaration = directorshipDeclaration
                ExecutivesProvided = executivesProvided
                ExportLicenseId = exportLicenseId
                ExportPurposeCode = exportPurposeCode
                Name = name
                NameKana = nameKana
                NameKanji = nameKanji
                OwnersProvided = ownersProvided
                OwnershipDeclaration = ownershipDeclaration
                OwnershipExemptionReason = ownershipExemptionReason
                Phone = phone
                PhysicalAddress = physicalAddress
                PrincipalPlaceOfBusiness = principalPlaceOfBusiness
                RegistrationDate = registrationDate
                RegistrationNumber = registrationNumber
                RepresentativeDeclaration = representativeDeclaration
                Structure = structure
                TaxId = taxId
                TaxIdRegistrar = taxIdRegistrar
                VatId = vatId
                Verification = verification
            }

    type Update'DocumentsBankAccountOwnershipVerification =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Update'DocumentsBankAccountOwnershipVerification with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Update'DocumentsCompanyLicense =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Update'DocumentsCompanyLicense with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Update'DocumentsCompanyMemorandumOfAssociation =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Update'DocumentsCompanyMemorandumOfAssociation with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Update'DocumentsCompanyMinisterialDecree =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Update'DocumentsCompanyMinisterialDecree with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Update'DocumentsCompanyRegistrationVerification =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Update'DocumentsCompanyRegistrationVerification with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Update'DocumentsCompanyTaxIdVerification =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Update'DocumentsCompanyTaxIdVerification with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Update'DocumentsProofOfAddress =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Update'DocumentsProofOfAddress with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Update'DocumentsProofOfBusinessPresence =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Update'DocumentsProofOfBusinessPresence with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Update'DocumentsProofOfRegistrationSigner =
        {
            /// The token of the person signing the document, if applicable.
            [<Config.Form>]
            Person: string option
        }

    type Update'DocumentsProofOfRegistrationSigner with
        static member New(?person: string) =
            {
                Person = person
            }

    type Update'DocumentsProofOfRegistration =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
            /// Information regarding the person signing the document if applicable.
            [<Config.Form>]
            Signer: Update'DocumentsProofOfRegistrationSigner option
        }

    type Update'DocumentsProofOfRegistration with
        static member New(?files: string list, ?signer: Update'DocumentsProofOfRegistrationSigner) =
            {
                Files = files
                Signer = signer
            }

    type Update'DocumentsProofOfUltimateBeneficialOwnershipSigner =
        {
            /// The token of the person signing the document, if applicable.
            [<Config.Form>]
            Person: string option
        }

    type Update'DocumentsProofOfUltimateBeneficialOwnershipSigner with
        static member New(?person: string) =
            {
                Person = person
            }

    type Update'DocumentsProofOfUltimateBeneficialOwnership =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
            /// Information regarding the person signing the document if applicable.
            [<Config.Form>]
            Signer: Update'DocumentsProofOfUltimateBeneficialOwnershipSigner option
        }

    type Update'DocumentsProofOfUltimateBeneficialOwnership with
        static member New(?files: string list, ?signer: Update'DocumentsProofOfUltimateBeneficialOwnershipSigner) =
            {
                Files = files
                Signer = signer
            }

    type Update'Documents =
        {
            /// One or more documents that support the [Bank account ownership verification](https://support.stripe.com/questions/bank-account-ownership-verification) requirement. Must be a document associated with the account’s primary active bank account that displays the last 4 digits of the account number, either a statement or a check.
            [<Config.Form>]
            BankAccountOwnershipVerification: Update'DocumentsBankAccountOwnershipVerification option
            /// One or more documents that demonstrate proof of a company's license to operate.
            [<Config.Form>]
            CompanyLicense: Update'DocumentsCompanyLicense option
            /// One or more documents showing the company's governing document (for example, a memorandum of association, constitution, or articles of association).
            [<Config.Form>]
            CompanyMemorandumOfAssociation: Update'DocumentsCompanyMemorandumOfAssociation option
            /// (Certain countries only) One or more documents showing the ministerial decree legalizing the company's establishment.
            [<Config.Form>]
            CompanyMinisterialDecree: Update'DocumentsCompanyMinisterialDecree option
            /// One or more documents that demonstrate proof of a company's registration with the appropriate local authorities.
            [<Config.Form>]
            CompanyRegistrationVerification: Update'DocumentsCompanyRegistrationVerification option
            /// One or more documents that demonstrate proof of a company's tax ID.
            [<Config.Form>]
            CompanyTaxIdVerification: Update'DocumentsCompanyTaxIdVerification option
            /// One or more documents that demonstrate proof of address.
            [<Config.Form>]
            ProofOfAddress: Update'DocumentsProofOfAddress option
            /// One or more documents that demonstrate proof of business presence.
            [<Config.Form>]
            ProofOfBusinessPresence: Update'DocumentsProofOfBusinessPresence option
            /// One or more documents showing the company’s proof of registration with the national business registry.
            [<Config.Form>]
            ProofOfRegistration: Update'DocumentsProofOfRegistration option
            /// One or more documents that demonstrate proof of ultimate beneficial ownership.
            [<Config.Form>]
            ProofOfUltimateBeneficialOwnership: Update'DocumentsProofOfUltimateBeneficialOwnership option
        }

    type Update'Documents with
        static member New(?bankAccountOwnershipVerification: Update'DocumentsBankAccountOwnershipVerification, ?companyLicense: Update'DocumentsCompanyLicense, ?companyMemorandumOfAssociation: Update'DocumentsCompanyMemorandumOfAssociation, ?companyMinisterialDecree: Update'DocumentsCompanyMinisterialDecree, ?companyRegistrationVerification: Update'DocumentsCompanyRegistrationVerification, ?companyTaxIdVerification: Update'DocumentsCompanyTaxIdVerification, ?proofOfAddress: Update'DocumentsProofOfAddress, ?proofOfBusinessPresence: Update'DocumentsProofOfBusinessPresence, ?proofOfRegistration: Update'DocumentsProofOfRegistration, ?proofOfUltimateBeneficialOwnership: Update'DocumentsProofOfUltimateBeneficialOwnership) =
            {
                BankAccountOwnershipVerification = bankAccountOwnershipVerification
                CompanyLicense = companyLicense
                CompanyMemorandumOfAssociation = companyMemorandumOfAssociation
                CompanyMinisterialDecree = companyMinisterialDecree
                CompanyRegistrationVerification = companyRegistrationVerification
                CompanyTaxIdVerification = companyTaxIdVerification
                ProofOfAddress = proofOfAddress
                ProofOfBusinessPresence = proofOfBusinessPresence
                ProofOfRegistration = proofOfRegistration
                ProofOfUltimateBeneficialOwnership = proofOfUltimateBeneficialOwnership
            }

    type Update'Groups =
        {
            /// The group the account is in to determine their payments pricing, and null if the account is on customized pricing. [See the Platform pricing tool documentation](https://docs.stripe.com/connect/platform-pricing-tools) for details.
            [<Config.Form>]
            PaymentsPricing: Choice<string,string> option
        }

    type Update'Groups with
        static member New(?paymentsPricing: Choice<string,string>) =
            {
                PaymentsPricing = paymentsPricing
            }

    type Update'IndividualAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Update'IndividualAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Update'IndividualAddressKana =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Update'IndividualAddressKana with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Update'IndividualAddressKanji =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Update'IndividualAddressKanji with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Update'IndividualDobDateOfBirthSpecs =
        {
            /// The day of birth, between 1 and 31.
            [<Config.Form>]
            Day: int option
            /// The month of birth, between 1 and 12.
            [<Config.Form>]
            Month: int option
            /// The four-digit year of birth.
            [<Config.Form>]
            Year: int option
        }

    type Update'IndividualDobDateOfBirthSpecs with
        static member New(?day: int, ?month: int, ?year: int) =
            {
                Day = day
                Month = month
                Year = year
            }

    type Update'IndividualPoliticalExposure =
        | Existing
        | [<JsonPropertyName("none")>] None'

    type Update'IndividualRegisteredAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Update'IndividualRegisteredAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Update'IndividualRelationship =
        {
            /// Whether the person is a director of the account's legal entity. Directors are typically members of the governing board of the company, or responsible for ensuring the company meets its regulatory obligations.
            [<Config.Form>]
            Director: bool option
            /// Whether the person has significant responsibility to control, manage, or direct the organization.
            [<Config.Form>]
            Executive: bool option
            /// Whether the person is an owner of the account’s legal entity.
            [<Config.Form>]
            Owner: bool option
            /// The percent owned by the person of the account's legal entity.
            [<Config.Form>]
            PercentOwnership: Choice<decimal,string> option
            /// The person's title (e.g., CEO, Support Engineer).
            [<Config.Form>]
            Title: string option
        }

    type Update'IndividualRelationship with
        static member New(?director: bool, ?executive: bool, ?owner: bool, ?percentOwnership: Choice<decimal,string>, ?title: string) =
            {
                Director = director
                Executive = executive
                Owner = owner
                PercentOwnership = percentOwnership
                Title = title
            }

    type Update'IndividualVerificationAdditionalDocument =
        {
            /// The back of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Update'IndividualVerificationAdditionalDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Update'IndividualVerificationDocument =
        {
            /// The back of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Update'IndividualVerificationDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Update'IndividualVerification =
        {
            /// A document showing address, either a passport, local ID card, or utility bill from a well-known utility company.
            [<Config.Form>]
            AdditionalDocument: Update'IndividualVerificationAdditionalDocument option
            /// An identifying document, either a passport or local ID card.
            [<Config.Form>]
            Document: Update'IndividualVerificationDocument option
        }

    type Update'IndividualVerification with
        static member New(?additionalDocument: Update'IndividualVerificationAdditionalDocument, ?document: Update'IndividualVerificationDocument) =
            {
                AdditionalDocument = additionalDocument
                Document = document
            }

    type Update'Individual =
        {
            /// The individual's primary address.
            [<Config.Form>]
            Address: Update'IndividualAddress option
            /// The Kana variation of the individual's primary address (Japan only).
            [<Config.Form>]
            AddressKana: Update'IndividualAddressKana option
            /// The Kanji variation of the individual's primary address (Japan only).
            [<Config.Form>]
            AddressKanji: Update'IndividualAddressKanji option
            /// The individual's date of birth.
            [<Config.Form>]
            Dob: Choice<Update'IndividualDobDateOfBirthSpecs,string> option
            /// The individual's email address.
            [<Config.Form>]
            Email: string option
            /// The individual's first name.
            [<Config.Form>]
            FirstName: string option
            /// The Kana variation of the individual's first name (Japan only).
            [<Config.Form>]
            FirstNameKana: string option
            /// The Kanji variation of the individual's first name (Japan only).
            [<Config.Form>]
            FirstNameKanji: string option
            /// A list of alternate names or aliases that the individual is known by.
            [<Config.Form>]
            FullNameAliases: Choice<string list,string> option
            /// The individual's gender
            [<Config.Form>]
            Gender: string option
            /// The government-issued ID number of the individual, as appropriate for the representative's country. (Examples are a Social Security Number in the U.S., or a Social Insurance Number in Canada). Instead of the number itself, you can also provide a [PII token created with Stripe.js](/js/tokens/create_token?type=pii).
            [<Config.Form>]
            IdNumber: string option
            /// The government-issued secondary ID number of the individual, as appropriate for the representative's country, will be used for enhanced verification checks. In Thailand, this would be the laser code found on the back of an ID card. Instead of the number itself, you can also provide a [PII token created with Stripe.js](/js/tokens/create_token?type=pii).
            [<Config.Form>]
            IdNumberSecondary: string option
            /// The individual's last name.
            [<Config.Form>]
            LastName: string option
            /// The Kana variation of the individual's last name (Japan only).
            [<Config.Form>]
            LastNameKana: string option
            /// The Kanji variation of the individual's last name (Japan only).
            [<Config.Form>]
            LastNameKanji: string option
            /// The individual's maiden name.
            [<Config.Form>]
            MaidenName: string option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// The individual's phone number.
            [<Config.Form>]
            Phone: string option
            /// Indicates if the person or any of their representatives, family members, or other closely related persons, declares that they hold or have held an important public job or function, in any jurisdiction.
            [<Config.Form>]
            PoliticalExposure: Update'IndividualPoliticalExposure option
            /// The individual's registered address.
            [<Config.Form>]
            RegisteredAddress: Update'IndividualRegisteredAddress option
            /// Describes the person’s relationship to the account.
            [<Config.Form>]
            Relationship: Update'IndividualRelationship option
            /// The last four digits of the individual's Social Security Number (U.S. only).
            [<Config.Form>]
            SsnLast4: string option
            /// The individual's verification document information.
            [<Config.Form>]
            Verification: Update'IndividualVerification option
        }

    type Update'Individual with
        static member New(?address: Update'IndividualAddress, ?addressKana: Update'IndividualAddressKana, ?addressKanji: Update'IndividualAddressKanji, ?dob: Choice<Update'IndividualDobDateOfBirthSpecs,string>, ?email: string, ?firstName: string, ?firstNameKana: string, ?firstNameKanji: string, ?fullNameAliases: Choice<string list,string>, ?gender: string, ?idNumber: string, ?idNumberSecondary: string, ?lastName: string, ?lastNameKana: string, ?lastNameKanji: string, ?maidenName: string, ?metadata: Map<string, string>, ?phone: string, ?politicalExposure: Update'IndividualPoliticalExposure, ?registeredAddress: Update'IndividualRegisteredAddress, ?relationship: Update'IndividualRelationship, ?ssnLast4: string, ?verification: Update'IndividualVerification) =
            {
                Address = address
                AddressKana = addressKana
                AddressKanji = addressKanji
                Dob = dob
                Email = email
                FirstName = firstName
                FirstNameKana = firstNameKana
                FirstNameKanji = firstNameKanji
                FullNameAliases = fullNameAliases
                Gender = gender
                IdNumber = idNumber
                IdNumberSecondary = idNumberSecondary
                LastName = lastName
                LastNameKana = lastNameKana
                LastNameKanji = lastNameKanji
                MaidenName = maidenName
                Metadata = metadata
                Phone = phone
                PoliticalExposure = politicalExposure
                RegisteredAddress = registeredAddress
                Relationship = relationship
                SsnLast4 = ssnLast4
                Verification = verification
            }

    type Update'SettingsBacsDebitPayments =
        {
            /// The Bacs Direct Debit Display Name for this account. For payments made with Bacs Direct Debit, this name appears on the mandate as the statement descriptor. Mobile banking apps display it as the name of the business. To use custom branding, set the Bacs Direct Debit Display Name during or right after creation. Custom branding incurs an additional monthly fee for the platform. If you don't set the display name before requesting Bacs capability, it's automatically set as "Stripe" and the account is onboarded to Stripe branding, which is free.
            [<Config.Form>]
            DisplayName: string option
        }

    type Update'SettingsBacsDebitPayments with
        static member New(?displayName: string) =
            {
                DisplayName = displayName
            }

    type Update'SettingsBranding =
        {
            /// (ID of a [file upload](https://stripe.com/docs/guides/file-upload)) An icon for the account. Must be square and at least 128px x 128px.
            [<Config.Form>]
            Icon: string option
            /// (ID of a [file upload](https://stripe.com/docs/guides/file-upload)) A logo for the account that will be used in Checkout instead of the icon and without the account's name next to it if provided. Must be at least 128px x 128px.
            [<Config.Form>]
            Logo: string option
            /// A CSS hex color value representing the primary branding color for this account.
            [<Config.Form>]
            PrimaryColor: string option
            /// A CSS hex color value representing the secondary branding color for this account.
            [<Config.Form>]
            SecondaryColor: string option
        }

    type Update'SettingsBranding with
        static member New(?icon: string, ?logo: string, ?primaryColor: string, ?secondaryColor: string) =
            {
                Icon = icon
                Logo = logo
                PrimaryColor = primaryColor
                SecondaryColor = secondaryColor
            }

    type Update'SettingsCardIssuingTosAcceptance =
        {
            /// The Unix timestamp marking when the account representative accepted the service agreement.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the account representative accepted the service agreement.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the account representative accepted the service agreement.
            [<Config.Form>]
            UserAgent: Choice<string,string> option
        }

    type Update'SettingsCardIssuingTosAcceptance with
        static member New(?date: DateTime, ?ip: string, ?userAgent: Choice<string,string>) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Update'SettingsCardIssuing =
        {
            /// Details on the account's acceptance of the [Stripe Issuing Terms and Disclosures](/issuing/connect/tos_acceptance).
            [<Config.Form>]
            TosAcceptance: Update'SettingsCardIssuingTosAcceptance option
        }

    type Update'SettingsCardIssuing with
        static member New(?tosAcceptance: Update'SettingsCardIssuingTosAcceptance) =
            {
                TosAcceptance = tosAcceptance
            }

    type Update'SettingsCardPaymentsDeclineOn =
        {
            /// Whether Stripe automatically declines charges with an incorrect ZIP or postal code. This setting only applies when a ZIP or postal code is provided and they fail bank verification.
            [<Config.Form>]
            AvsFailure: bool option
            /// Whether Stripe automatically declines charges with an incorrect CVC. This setting only applies when a CVC is provided and it fails bank verification.
            [<Config.Form>]
            CvcFailure: bool option
        }

    type Update'SettingsCardPaymentsDeclineOn with
        static member New(?avsFailure: bool, ?cvcFailure: bool) =
            {
                AvsFailure = avsFailure
                CvcFailure = cvcFailure
            }

    type Update'SettingsCardPayments =
        {
            /// Automatically declines certain charge types regardless of whether the card issuer accepted or declined the charge.
            [<Config.Form>]
            DeclineOn: Update'SettingsCardPaymentsDeclineOn option
            /// The default text that appears on credit card statements when a charge is made. This field prefixes any dynamic `statement_descriptor` specified on the charge. `statement_descriptor_prefix` is useful for maximizing descriptor space for the dynamic portion.
            [<Config.Form>]
            StatementDescriptorPrefix: string option
            /// The Kana variation of the default text that appears on credit card statements when a charge is made (Japan only). This field prefixes any dynamic `statement_descriptor_suffix_kana` specified on the charge. `statement_descriptor_prefix_kana` is useful for maximizing descriptor space for the dynamic portion.
            [<Config.Form>]
            StatementDescriptorPrefixKana: Choice<string,string> option
            /// The Kanji variation of the default text that appears on credit card statements when a charge is made (Japan only). This field prefixes any dynamic `statement_descriptor_suffix_kanji` specified on the charge. `statement_descriptor_prefix_kanji` is useful for maximizing descriptor space for the dynamic portion.
            [<Config.Form>]
            StatementDescriptorPrefixKanji: Choice<string,string> option
        }

    type Update'SettingsCardPayments with
        static member New(?declineOn: Update'SettingsCardPaymentsDeclineOn, ?statementDescriptorPrefix: string, ?statementDescriptorPrefixKana: Choice<string,string>, ?statementDescriptorPrefixKanji: Choice<string,string>) =
            {
                DeclineOn = declineOn
                StatementDescriptorPrefix = statementDescriptorPrefix
                StatementDescriptorPrefixKana = statementDescriptorPrefixKana
                StatementDescriptorPrefixKanji = statementDescriptorPrefixKanji
            }

    type Update'SettingsInvoicesHostedPaymentMethodSave =
        | Always
        | Never
        | Offer

    type Update'SettingsInvoices =
        {
            /// The list of default Account Tax IDs to automatically include on invoices. Account Tax IDs get added when an invoice is finalized.
            [<Config.Form>]
            DefaultAccountTaxIds: Choice<string list,string> option
            /// Whether to save the payment method after a payment is completed for a one-time invoice or a subscription invoice when the customer already has a default payment method on the hosted invoice page.
            [<Config.Form>]
            HostedPaymentMethodSave: Update'SettingsInvoicesHostedPaymentMethodSave option
        }

    type Update'SettingsInvoices with
        static member New(?defaultAccountTaxIds: Choice<string list,string>, ?hostedPaymentMethodSave: Update'SettingsInvoicesHostedPaymentMethodSave) =
            {
                DefaultAccountTaxIds = defaultAccountTaxIds
                HostedPaymentMethodSave = hostedPaymentMethodSave
            }

    type Update'SettingsPayments =
        {
            /// The default text that appears on statements for non-card charges outside of Japan. For card charges, if you don't set a `statement_descriptor_prefix`, this text is also used as the statement descriptor prefix. In that case, if concatenating the statement descriptor suffix causes the combined statement descriptor to exceed 22 characters, we truncate the `statement_descriptor` text to limit the full descriptor to 22 characters. For more information about statement descriptors and their requirements, see the [account settings documentation](https://docs.stripe.com/get-started/account/statement-descriptors).
            [<Config.Form>]
            StatementDescriptor: string option
            /// The Kana variation of `statement_descriptor` used for charges in Japan. Japanese statement descriptors have [special requirements](https://docs.stripe.com/get-started/account/statement-descriptors#set-japanese-statement-descriptors).
            [<Config.Form>]
            StatementDescriptorKana: string option
            /// The Kanji variation of `statement_descriptor` used for charges in Japan. Japanese statement descriptors have [special requirements](https://docs.stripe.com/get-started/account/statement-descriptors#set-japanese-statement-descriptors).
            [<Config.Form>]
            StatementDescriptorKanji: string option
        }

    type Update'SettingsPayments with
        static member New(?statementDescriptor: string, ?statementDescriptorKana: string, ?statementDescriptorKanji: string) =
            {
                StatementDescriptor = statementDescriptor
                StatementDescriptorKana = statementDescriptorKana
                StatementDescriptorKanji = statementDescriptorKanji
            }

    type Update'SettingsPayoutsScheduleDelayDays = | Minimum

    type Update'SettingsPayoutsScheduleInterval =
        | Daily
        | Manual
        | Monthly
        | Weekly

    type Update'SettingsPayoutsScheduleWeeklyAnchor =
        | Friday
        | Monday
        | Saturday
        | Sunday
        | Thursday
        | Tuesday
        | Wednesday

    type Update'SettingsPayoutsScheduleWeeklyPayoutDays =
        | Friday
        | Monday
        | Thursday
        | Tuesday
        | Wednesday

    type Update'SettingsPayoutsSchedule =
        {
            /// The number of days charge funds are held before being paid out. May also be set to `minimum`, representing the lowest available value for the account country. Default is `minimum`. The `delay_days` parameter remains at the last configured value if `interval` is `manual`. [Learn more about controlling payout delay days](/connect/manage-payout-schedule).
            [<Config.Form>]
            DelayDays: Choice<Update'SettingsPayoutsScheduleDelayDays,int> option
            /// How frequently available funds are paid out. One of: `daily`, `manual`, `weekly`, or `monthly`. Default is `daily`.
            [<Config.Form>]
            Interval: Update'SettingsPayoutsScheduleInterval option
            /// The day of the month when available funds are paid out, specified as a number between 1--31. Payouts nominally scheduled between the 29th and 31st of the month are instead sent on the last day of a shorter month. Required and applicable only if `interval` is `monthly` and `monthly_payout_days` is not set.
            [<Config.Form>]
            MonthlyAnchor: int option
            /// The days of the month when available funds are paid out, specified as an array of numbers between 1--31. Payouts nominally scheduled between the 29th and 31st of the month are instead sent on the last day of a shorter month. Required and applicable only if `interval` is `monthly` and `monthly_anchor` is not set.
            [<Config.Form>]
            MonthlyPayoutDays: int list option
            /// The day of the week when available funds are paid out, specified as `monday`, `tuesday`, etc. Required and applicable only if `interval` is `weekly` and `weekly_payout_days` is not set.
            [<Config.Form>]
            WeeklyAnchor: Update'SettingsPayoutsScheduleWeeklyAnchor option
            /// The days of the week when available funds are paid out, specified as an array, e.g., [`monday`, `tuesday`]. Required and applicable only if `interval` is `weekly` and `weekly_anchor` is not set.
            [<Config.Form>]
            WeeklyPayoutDays: Update'SettingsPayoutsScheduleWeeklyPayoutDays list option
        }

    type Update'SettingsPayoutsSchedule with
        static member New(?delayDays: Choice<Update'SettingsPayoutsScheduleDelayDays,int>, ?interval: Update'SettingsPayoutsScheduleInterval, ?monthlyAnchor: int, ?monthlyPayoutDays: int list, ?weeklyAnchor: Update'SettingsPayoutsScheduleWeeklyAnchor, ?weeklyPayoutDays: Update'SettingsPayoutsScheduleWeeklyPayoutDays list) =
            {
                DelayDays = delayDays
                Interval = interval
                MonthlyAnchor = monthlyAnchor
                MonthlyPayoutDays = monthlyPayoutDays
                WeeklyAnchor = weeklyAnchor
                WeeklyPayoutDays = weeklyPayoutDays
            }

    type Update'SettingsPayouts =
        {
            /// A Boolean indicating whether Stripe should try to reclaim negative balances from an attached bank account. For details, see [Understanding Connect Account Balances](/connect/account-balances).
            [<Config.Form>]
            DebitNegativeBalances: bool option
            /// Details on when funds from charges are available, and when they are paid out to an external account. For details, see [Manage payout schedule](/connect/manage-payout-schedule).
            [<Config.Form>]
            Schedule: Update'SettingsPayoutsSchedule option
            /// The text that appears on the bank account statement for payouts. If not set, this defaults to the platform's bank descriptor as set in the Dashboard.
            [<Config.Form>]
            StatementDescriptor: string option
        }

    type Update'SettingsPayouts with
        static member New(?debitNegativeBalances: bool, ?schedule: Update'SettingsPayoutsSchedule, ?statementDescriptor: string) =
            {
                DebitNegativeBalances = debitNegativeBalances
                Schedule = schedule
                StatementDescriptor = statementDescriptor
            }

    type Update'SettingsPaypayPaymentsGoodsType =
        | DigitalContent
        | Other

    type Update'SettingsPaypayPaymentsSiteInDevelopment =
        {
            /// The password needed to access your business's website.
            [<Config.Form>]
            Password: string option
            /// The username needed to access your business's website.
            [<Config.Form>]
            Username: string option
        }

    type Update'SettingsPaypayPaymentsSiteInDevelopment with
        static member New(?password: string, ?username: string) =
            {
                Password = password
                Username = username
            }

    type Update'SettingsPaypayPaymentsSiteRestricted =
        {
            /// The file explaining the payment flow for your business.
            [<Config.Form>]
            PaymentFlowFile: string option
        }

    type Update'SettingsPaypayPaymentsSiteRestricted with
        static member New(?paymentFlowFile: string) =
            {
                PaymentFlowFile = paymentFlowFile
            }

    type Update'SettingsPaypayPaymentsSiteType =
        | Accessible
        | InDevelopment
        | Restricted

    type Update'SettingsPaypayPaymentsSite =
        {
            /// Additional information about your business's website.
            [<Config.Form>]
            Accessible: string option
            /// Additional information about your business's website.
            [<Config.Form>]
            InDevelopment: Update'SettingsPaypayPaymentsSiteInDevelopment option
            /// Additional information about your business's website.
            [<Config.Form>]
            Restricted: Update'SettingsPaypayPaymentsSiteRestricted option
            /// The status of your business's website.
            [<Config.Form>]
            Type: Update'SettingsPaypayPaymentsSiteType option
        }

    type Update'SettingsPaypayPaymentsSite with
        static member New(?accessible: string, ?inDevelopment: Update'SettingsPaypayPaymentsSiteInDevelopment, ?restricted: Update'SettingsPaypayPaymentsSiteRestricted, ?type': Update'SettingsPaypayPaymentsSiteType) =
            {
                Accessible = accessible
                InDevelopment = inDevelopment
                Restricted = restricted
                Type = type'
            }

    type Update'SettingsPaypayPayments =
        {
            /// Additional files that are required to support the onboarding process of your business.
            [<Config.Form>]
            AdditionalFiles: string list option
            /// The type of goods your business sells. Use `digital_content` if you sell digital content. Use `other` for all other types of goods or services.
            [<Config.Form>]
            GoodsType: Update'SettingsPaypayPaymentsGoodsType option
            /// Details regarding your business's website.
            [<Config.Form>]
            Site: Update'SettingsPaypayPaymentsSite option
        }

    type Update'SettingsPaypayPayments with
        static member New(?additionalFiles: string list, ?goodsType: Update'SettingsPaypayPaymentsGoodsType, ?site: Update'SettingsPaypayPaymentsSite) =
            {
                AdditionalFiles = additionalFiles
                GoodsType = goodsType
                Site = site
            }

    type Update'SettingsSepaDebitPayments =
        {
            /// The business creditor id for european payments.
            [<Config.Form>]
            CreditorId: string option
        }

    type Update'SettingsSepaDebitPayments with
        static member New(?creditorId: string) =
            {
                CreditorId = creditorId
            }

    type Update'SettingsTreasuryTosAcceptance =
        {
            /// The Unix timestamp marking when the account representative accepted the service agreement.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the account representative accepted the service agreement.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the account representative accepted the service agreement.
            [<Config.Form>]
            UserAgent: Choice<string,string> option
        }

    type Update'SettingsTreasuryTosAcceptance with
        static member New(?date: DateTime, ?ip: string, ?userAgent: Choice<string,string>) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Update'SettingsTreasury =
        {
            /// Details on the account's acceptance of the Stripe Treasury Services Agreement.
            [<Config.Form>]
            TosAcceptance: Update'SettingsTreasuryTosAcceptance option
        }

    type Update'SettingsTreasury with
        static member New(?tosAcceptance: Update'SettingsTreasuryTosAcceptance) =
            {
                TosAcceptance = tosAcceptance
            }

    type Update'Settings =
        {
            /// Settings specific to Bacs Direct Debit payments.
            [<Config.Form>]
            BacsDebitPayments: Update'SettingsBacsDebitPayments option
            /// Settings used to apply the account's branding to email receipts, invoices, Checkout, and other products.
            [<Config.Form>]
            Branding: Update'SettingsBranding option
            /// Settings specific to the account's use of the Card Issuing product.
            [<Config.Form>]
            CardIssuing: Update'SettingsCardIssuing option
            /// Settings specific to card charging on the account.
            [<Config.Form>]
            CardPayments: Update'SettingsCardPayments option
            /// Settings specific to the account's use of Invoices.
            [<Config.Form>]
            Invoices: Update'SettingsInvoices option
            /// Settings that apply across payment methods for charging on the account.
            [<Config.Form>]
            Payments: Update'SettingsPayments option
            /// Settings specific to the account's payouts.
            [<Config.Form>]
            Payouts: Update'SettingsPayouts option
            /// Settings specific to the PayPay payments method.
            [<Config.Form>]
            PaypayPayments: Update'SettingsPaypayPayments option
            /// Settings specific to SEPA Direct Debit payments.
            [<Config.Form>]
            SepaDebitPayments: Update'SettingsSepaDebitPayments option
            /// Settings specific to the account's Treasury FinancialAccounts.
            [<Config.Form>]
            Treasury: Update'SettingsTreasury option
        }

    type Update'Settings with
        static member New(?bacsDebitPayments: Update'SettingsBacsDebitPayments, ?branding: Update'SettingsBranding, ?cardIssuing: Update'SettingsCardIssuing, ?cardPayments: Update'SettingsCardPayments, ?invoices: Update'SettingsInvoices, ?payments: Update'SettingsPayments, ?payouts: Update'SettingsPayouts, ?paypayPayments: Update'SettingsPaypayPayments, ?sepaDebitPayments: Update'SettingsSepaDebitPayments, ?treasury: Update'SettingsTreasury) =
            {
                BacsDebitPayments = bacsDebitPayments
                Branding = branding
                CardIssuing = cardIssuing
                CardPayments = cardPayments
                Invoices = invoices
                Payments = payments
                Payouts = payouts
                PaypayPayments = paypayPayments
                SepaDebitPayments = sepaDebitPayments
                Treasury = treasury
            }

    type Update'TosAcceptance =
        {
            /// The Unix timestamp marking when the account representative accepted their service agreement.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the account representative accepted their service agreement.
            [<Config.Form>]
            Ip: string option
            /// The user's service agreement type.
            [<Config.Form>]
            ServiceAgreement: string option
            /// The user agent of the browser from which the account representative accepted their service agreement.
            [<Config.Form>]
            UserAgent: string option
        }

    type Update'TosAcceptance with
        static member New(?date: DateTime, ?ip: string, ?serviceAgreement: string, ?userAgent: string) =
            {
                Date = date
                Ip = ip
                ServiceAgreement = serviceAgreement
                UserAgent = userAgent
            }

    type UpdateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// An [account token](https://docs.stripe.com/api#create_account_token), used to securely provide details to the account.
            [<Config.Form>]
            AccountToken: string option
            /// Business information about the account.
            [<Config.Form>]
            BusinessProfile: Update'BusinessProfile option
            /// The business type. Once you create an [Account Link](/api/account_links) or [Account Session](/api/account_sessions), this property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts.
            [<Config.Form>]
            BusinessType: Update'BusinessType option
            /// Each key of the dictionary represents a capability, and each capability
            /// maps to its settings (for example, whether it has been requested or not). Each
            /// capability is inactive until you have provided its specific
            /// requirements and Stripe has verified them. An account might have some
            /// of its requested capabilities be active and some be inactive.
            /// Required when [account.controller.stripe_dashboard.type](/api/accounts/create#create_account-controller-dashboard-type)
            /// is `none`, which includes Custom accounts.
            [<Config.Form>]
            Capabilities: Update'Capabilities option
            /// Information about the company or business. This field is available for any `business_type`. Once you create an [Account Link](/api/account_links) or [Account Session](/api/account_sessions), this property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts.
            [<Config.Form>]
            Company: Update'Company option
            /// Three-letter ISO currency code representing the default currency for the account. This must be a currency that [Stripe supports in the account's country](https://docs.stripe.com/payouts).
            [<Config.Form>]
            DefaultCurrency: IsoTypes.IsoCurrencyCode option
            /// Documents that may be submitted to satisfy various informational requests.
            [<Config.Form>]
            Documents: Update'Documents option
            /// The email address of the account holder. This is only to make the account easier to identify to you. If [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts, Stripe doesn't email the account without your consent.
            [<Config.Form>]
            Email: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// A card or bank account to attach to the account for receiving [payouts](/connect/bank-debit-card-payouts) (you won’t be able to use it for top-ups). You can provide either a token, like the ones returned by [Stripe.js](/js), or a dictionary, as documented in the `external_account` parameter for [bank account](/api#account_create_bank_account) creation. <br><br>By default, providing an external account sets it as the new default external account for its currency, and deletes the old default if one exists. To add additional external accounts without replacing the existing default for the currency, use the [bank account](/api#account_create_bank_account) or [card creation](/api#account_create_card) APIs. After you create an [Account Link](/api/account_links) or [Account Session](/api/account_sessions), this property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts.
            [<Config.Form>]
            ExternalAccount: string option
            /// A hash of account group type to tokens. These are account groups this account should be added to.
            [<Config.Form>]
            Groups: Update'Groups option
            /// Information about the person represented by the account. This field is null unless `business_type` is set to `individual`. Once you create an [Account Link](/api/account_links) or [Account Session](/api/account_sessions), this property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts.
            [<Config.Form>]
            Individual: Update'Individual option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// Options for customizing how the account functions within Stripe.
            [<Config.Form>]
            Settings: Update'Settings option
            /// Details on the account's acceptance of the [Stripe Services Agreement](/connect/updating-accounts#tos-acceptance). This property can only be updated for accounts where [controller.requirement_collection](/api/accounts/object#account_object-controller-requirement_collection) is `application`, which includes Custom accounts. This property defaults to a `full` service agreement when empty.
            [<Config.Form>]
            TosAcceptance: Update'TosAcceptance option
        }

    type UpdateOptions with
        static member New(account: string, ?accountToken: string, ?businessProfile: Update'BusinessProfile, ?businessType: Update'BusinessType, ?capabilities: Update'Capabilities, ?company: Update'Company, ?defaultCurrency: IsoTypes.IsoCurrencyCode, ?documents: Update'Documents, ?email: string, ?expand: string list, ?externalAccount: string, ?groups: Update'Groups, ?individual: Update'Individual, ?metadata: Map<string, string>, ?settings: Update'Settings, ?tosAcceptance: Update'TosAcceptance) =
            {
                Account = account
                AccountToken = accountToken
                BusinessProfile = businessProfile
                BusinessType = businessType
                Capabilities = capabilities
                Company = company
                DefaultCurrency = defaultCurrency
                Documents = documents
                Email = email
                Expand = expand
                ExternalAccount = externalAccount
                Groups = groups
                Individual = individual
                Metadata = metadata
                Settings = settings
                TosAcceptance = tosAcceptance
            }

    type DeleteOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
        }

    type DeleteOptions with
        static member New(account: string) =
            {
                Account = account
            }

    ///<p>Returns a list of accounts connected to your platform via <a href="/docs/connect">Connect</a>. If you’re not a platform, the list is empty.</p>
    let List settings (options: ListOptions) =
        let qs = [("created", options.Created |> box); ("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("limit", options.Limit |> box); ("starting_after", options.StartingAfter |> box)] |> Map.ofList
        $"/v1/accounts"
        |> RestApi.getAsync<StripeList<Account>> settings qs

    ///<p>With <a href="/docs/connect">Connect</a>, you can create Stripe accounts for your users.
    ///To do this, you’ll first need to <a href="https://dashboard.stripe.com/account/applications/settings">register your platform</a>.</p>
    ///<p>If you’ve already collected information for your connected accounts, you <a href="/connect/marketplace/tasks/create#prefill-account-information">can prefill that information</a> when
    ///creating the account. Connect Onboarding won’t ask for the prefilled information during account onboarding.
    ///You can prefill any information on the account.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/accounts"
        |> RestApi.postAsync<_, Account> settings (Map.empty) options

    ///<p>Retrieves the details of an account.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/accounts/{options.Account}"
        |> RestApi.getAsync<Account> settings qs

    ///<p>Updates a <a href="/connect/accounts">connected account</a> by setting the values of the parameters passed. Any parameters not provided are
    ///left unchanged.</p>
    ///<p>For accounts where <a href="/api/accounts/object#account_object-controller-requirement_collection">controller.requirement_collection</a>
    ///is <code>application</code>, which includes Custom accounts, you can update any information on the account.</p>
    ///<p>For accounts where <a href="/api/accounts/object#account_object-controller-requirement_collection">controller.requirement_collection</a>
    ///is <code>stripe</code>, which includes Standard and Express accounts, you can update all information until you create
    ///an <a href="/api/account_links">Account Link</a> or <a href="/api/account_sessions">Account Session</a> to start Connect onboarding,
    ///after which some properties can no longer be updated.</p>
    ///<p>To update your own account, use the <a href="https://dashboard.stripe.com/settings/account">Dashboard</a>. Refer to our
    ///<a href="/docs/connect/updating-accounts">Connect</a> documentation to learn more about updating accounts.</p>
    let Update settings (options: UpdateOptions) =
        $"/v1/accounts/{options.Account}"
        |> RestApi.postAsync<_, Account> settings (Map.empty) options

    ///<p>With <a href="/connect">Connect</a>, you can delete accounts you manage.</p>
    ///<p>Sandbox accounts can be deleted at any time.</p>
    ///<p>Live-mode accounts that have access to the standard dashboard and Stripe is responsible for negative account balances cannot be deleted, which includes Standard accounts. All other Live-mode accounts, can be deleted when all <a href="/api/balance/balance_object">balances</a> are zero.</p>
    ///<p>If you want to delete your own account, use the <a href="https://dashboard.stripe.com/settings/account">account information tab in your account settings</a> instead.</p>
    let Delete settings (options: DeleteOptions) =
        $"/v1/accounts/{options.Account}"
        |> RestApi.deleteAsync<DeletedAccount> settings (Map.empty)

module AccountsCapabilities =

    type CapabilitiesOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
        }

    type CapabilitiesOptions with
        static member New(account: string, ?expand: string list) =
            {
                Account = account
                Expand = expand
            }

    type RetrieveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// Unique identifier for the object.
            [<Config.Path>]
            Capability: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
        }

    type RetrieveOptions with
        static member New(account: string, capability: string, ?expand: string list) =
            {
                Account = account
                Capability = capability
                Expand = expand
            }

    type UpdateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// Unique identifier for the object.
            [<Config.Path>]
            Capability: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// To request a new capability for an account, pass true. There can be a delay before the requested capability becomes active. If the capability has any activation requirements, the response includes them in the `requirements` arrays.
            /// If a capability isn't permanent, you can remove it from the account by passing false. Some capabilities are permanent after they've been requested. Attempting to remove a permanent capability returns an error.
            [<Config.Form>]
            Requested: bool option
        }

    type UpdateOptions with
        static member New(account: string, capability: string, ?expand: string list, ?requested: bool) =
            {
                Account = account
                Capability = capability
                Expand = expand
                Requested = requested
            }

    ///<p>Returns a list of capabilities associated with the account. The capabilities are returned sorted by creation date, with the most recent capability appearing first.</p>
    let Capabilities settings (options: CapabilitiesOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/accounts/{options.Account}/capabilities"
        |> RestApi.getAsync<StripeList<Capability>> settings qs

    ///<p>Retrieves information about the specified Account Capability.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/accounts/{options.Account}/capabilities/{options.Capability}"
        |> RestApi.getAsync<Capability> settings qs

    ///<p>Updates an existing Account Capability. Request or remove a capability by updating its <code>requested</code> parameter.</p>
    let Update settings (options: UpdateOptions) =
        $"/v1/accounts/{options.Account}/capabilities/{options.Capability}"
        |> RestApi.postAsync<_, Capability> settings (Map.empty) options

module AccountsExternalAccounts =

    type ListOptions =
        {
            [<Config.Path>]
            Account: string
            /// A cursor for use in pagination. `ending_before` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, starting with `obj_bar`, your subsequent call can include `ending_before=obj_bar` in order to fetch the previous page of the list.
            [<Config.Query>]
            EndingBefore: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the default is 10.
            [<Config.Query>]
            Limit: int option
            /// Filter external accounts according to a particular object type.
            [<Config.Query>]
            Object: string option
            /// A cursor for use in pagination. `starting_after` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, ending with `obj_foo`, your subsequent call can include `starting_after=obj_foo` in order to fetch the next page of the list.
            [<Config.Query>]
            StartingAfter: string option
        }

    type ListOptions with
        static member New(account: string, ?endingBefore: string, ?expand: string list, ?limit: int, ?object: string, ?startingAfter: string) =
            {
                Account = account
                EndingBefore = endingBefore
                Expand = expand
                Limit = limit
                Object = object
                StartingAfter = startingAfter
            }

    type CreateOptions =
        {
            [<Config.Path>]
            Account: string
            /// When set to true, or if this is the first external account added in this currency, this account becomes the default external account for its currency.
            [<Config.Form>]
            DefaultForCurrency: bool option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// A token, like the ones returned by [Stripe.js](https://docs.stripe.com/js) or a dictionary containing a user's external account details (with the options shown below). Please refer to full [documentation](https://stripe.com/docs/api/external_accounts) instead.
            [<Config.Form>]
            ExternalAccount: string
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
        }

    type CreateOptions with
        static member New(account: string, externalAccount: string, ?defaultForCurrency: bool, ?expand: string list, ?metadata: Map<string, string>) =
            {
                Account = account
                ExternalAccount = externalAccount
                DefaultForCurrency = defaultForCurrency
                Expand = expand
                Metadata = metadata
            }

    type RetrieveOptions =
        {
            [<Config.Path>]
            Account: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// Unique identifier for the external account to be retrieved.
            [<Config.Path>]
            Id: string
        }

    type RetrieveOptions with
        static member New(account: string, id: string, ?expand: string list) =
            {
                Account = account
                Id = id
                Expand = expand
            }

    type Update'AccountHolderType =
        | Company
        | Individual

    type Update'AccountType =
        | Checking
        | Futsu
        | Savings
        | Toza

    type Update'DocumentsBankAccountOwnershipVerification =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: string list option
        }

    type Update'DocumentsBankAccountOwnershipVerification with
        static member New(?files: string list) =
            {
                Files = files
            }

    type Update'Documents =
        {
            /// One or more documents that support the [Bank account ownership verification](https://support.stripe.com/questions/bank-account-ownership-verification) requirement. Must be a document associated with the bank account that displays the last 4 digits of the account number, either a statement or a check.
            [<Config.Form>]
            BankAccountOwnershipVerification: Update'DocumentsBankAccountOwnershipVerification option
        }

    type Update'Documents with
        static member New(?bankAccountOwnershipVerification: Update'DocumentsBankAccountOwnershipVerification) =
            {
                BankAccountOwnershipVerification = bankAccountOwnershipVerification
            }

    type UpdateOptions =
        {
            [<Config.Path>]
            Account: string
            [<Config.Path>]
            Id: string
            /// The name of the person or business that owns the bank account.
            [<Config.Form>]
            AccountHolderName: string option
            /// The type of entity that holds the account. This can be either `individual` or `company`.
            [<Config.Form>]
            AccountHolderType: Update'AccountHolderType option
            /// The bank account type. This can only be `checking` or `savings` in most countries. In Japan, this can only be `futsu` or `toza`.
            [<Config.Form>]
            AccountType: Update'AccountType option
            /// City/District/Suburb/Town/Village.
            [<Config.Form>]
            AddressCity: string option
            /// Billing address country, if provided when creating card.
            [<Config.Form>]
            AddressCountry: IsoTypes.IsoCountryCode option
            /// Address line 1 (Street address/PO Box/Company name).
            [<JsonPropertyName("address_line1"); Config.Form>]
            AddressLine1: string option
            /// Address line 2 (Apartment/Suite/Unit/Building).
            [<JsonPropertyName("address_line2"); Config.Form>]
            AddressLine2: string option
            /// State/County/Province/Region.
            [<Config.Form>]
            AddressState: string option
            /// ZIP or postal code.
            [<Config.Form>]
            AddressZip: string option
            /// When set to true, this becomes the default external account for its currency.
            [<Config.Form>]
            DefaultForCurrency: bool option
            /// Documents that may be submitted to satisfy various informational requests.
            [<Config.Form>]
            Documents: Update'Documents option
            /// Two digit number representing the card’s expiration month.
            [<Config.Form>]
            ExpMonth: string option
            /// Four digit number representing the card’s expiration year.
            [<Config.Form>]
            ExpYear: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// Cardholder name.
            [<Config.Form>]
            Name: string option
        }

    type UpdateOptions with
        static member New(account: string, id: string, ?accountHolderName: string, ?accountHolderType: Update'AccountHolderType, ?accountType: Update'AccountType, ?addressCity: string, ?addressCountry: IsoTypes.IsoCountryCode, ?addressLine1: string, ?addressLine2: string, ?addressState: string, ?addressZip: string, ?defaultForCurrency: bool, ?documents: Update'Documents, ?expMonth: string, ?expYear: string, ?expand: string list, ?metadata: Map<string, string>, ?name: string) =
            {
                Account = account
                Id = id
                AccountHolderName = accountHolderName
                AccountHolderType = accountHolderType
                AccountType = accountType
                AddressCity = addressCity
                AddressCountry = addressCountry
                AddressLine1 = addressLine1
                AddressLine2 = addressLine2
                AddressState = addressState
                AddressZip = addressZip
                DefaultForCurrency = defaultForCurrency
                Documents = documents
                ExpMonth = expMonth
                ExpYear = expYear
                Expand = expand
                Metadata = metadata
                Name = name
            }

    type DeleteOptions =
        {
            [<Config.Path>]
            Account: string
            /// Unique identifier for the external account to be deleted.
            [<Config.Path>]
            Id: string
        }

    type DeleteOptions with
        static member New(account: string, id: string) =
            {
                Account = account
                Id = id
            }

    ///<p>List external accounts for an account.</p>
    let List settings (options: ListOptions) =
        let qs = [("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("limit", options.Limit |> box); ("object", options.Object |> box); ("starting_after", options.StartingAfter |> box)] |> Map.ofList
        $"/v1/accounts/{options.Account}/external_accounts"
        |> RestApi.getAsync<StripeList<ExternalAccount>> settings qs

    ///<p>Create an external account for a given account.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/accounts/{options.Account}/external_accounts"
        |> RestApi.postAsync<_, ExternalAccount> settings (Map.empty) options

    ///<p>Retrieve a specified external account for a given account.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/accounts/{options.Account}/external_accounts/{options.Id}"
        |> RestApi.getAsync<ExternalAccount> settings qs

    ///<p>Updates the metadata, account holder name, account holder type of a bank account belonging to
    ///a connected account and optionally sets it as the default for its currency. Other bank account
    ///details are not editable by design.</p>
    ///<p>You can only update bank accounts when <a href="/api/accounts/object#account_object-controller-requirement_collection">account.controller.requirement_collection</a> is <code>application</code>, which includes <a href="/connect/custom-accounts">Custom accounts</a>.</p>
    ///<p>You can re-enable a disabled bank account by performing an update call without providing any
    ///arguments or changes.</p>
    let Update settings (options: UpdateOptions) =
        $"/v1/accounts/{options.Account}/external_accounts/{options.Id}"
        |> RestApi.postAsync<_, ExternalAccount> settings (Map.empty) options

    ///<p>Delete a specified external account for a given account.</p>
    let Delete settings (options: DeleteOptions) =
        $"/v1/accounts/{options.Account}/external_accounts/{options.Id}"
        |> RestApi.deleteAsync<DeletedExternalAccount> settings (Map.empty)

module AccountsLoginLinks =

    type CreateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type CreateOptions with
        static member New(account: string, ?expand: string list) =
            {
                Account = account
                Expand = expand
            }

    ///<p>Creates a login link for a connected account to access the Express Dashboard.</p>
    ///<p><strong>You can only create login links for accounts that use the <a href="/connect/express-dashboard">Express Dashboard</a> and are connected to your platform</strong>.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/accounts/{options.Account}/login_links"
        |> RestApi.postAsync<_, LoginLink> settings (Map.empty) options

module AccountsPersons =

    type PersonsOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// A cursor for use in pagination. `ending_before` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, starting with `obj_bar`, your subsequent call can include `ending_before=obj_bar` in order to fetch the previous page of the list.
            [<Config.Query>]
            EndingBefore: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the default is 10.
            [<Config.Query>]
            Limit: int option
            /// Filters on the list of people returned based on the person's relationship to the account's company.
            [<Config.Query>]
            Relationship: Map<string, string> option
            /// A cursor for use in pagination. `starting_after` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, ending with `obj_foo`, your subsequent call can include `starting_after=obj_foo` in order to fetch the next page of the list.
            [<Config.Query>]
            StartingAfter: string option
        }

    type PersonsOptions with
        static member New(account: string, ?endingBefore: string, ?expand: string list, ?limit: int, ?relationship: Map<string, string>, ?startingAfter: string) =
            {
                Account = account
                EndingBefore = endingBefore
                Expand = expand
                Limit = limit
                Relationship = relationship
                StartingAfter = startingAfter
            }

    type Create'AdditionalTosAcceptancesAccount =
        {
            /// The Unix timestamp marking when the account representative accepted the service agreement.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the account representative accepted the service agreement.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the account representative accepted the service agreement.
            [<Config.Form>]
            UserAgent: Choice<string,string> option
        }

    type Create'AdditionalTosAcceptancesAccount with
        static member New(?date: DateTime, ?ip: string, ?userAgent: Choice<string,string>) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Create'AdditionalTosAcceptances =
        {
            /// Details on the legal guardian's acceptance of the main Stripe service agreement.
            [<Config.Form>]
            Account: Create'AdditionalTosAcceptancesAccount option
        }

    type Create'AdditionalTosAcceptances with
        static member New(?account: Create'AdditionalTosAcceptancesAccount) =
            {
                Account = account
            }

    type Create'Address =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Create'Address with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Create'AddressKana =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Create'AddressKana with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Create'AddressKanji =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Create'AddressKanji with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Create'DobDateOfBirthSpecs =
        {
            /// The day of birth, between 1 and 31.
            [<Config.Form>]
            Day: int option
            /// The month of birth, between 1 and 12.
            [<Config.Form>]
            Month: int option
            /// The four-digit year of birth.
            [<Config.Form>]
            Year: int option
        }

    type Create'DobDateOfBirthSpecs with
        static member New(?day: int, ?month: int, ?year: int) =
            {
                Day = day
                Month = month
                Year = year
            }

    type Create'DocumentsCompanyAuthorization =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: Choice<string,string> list option
        }

    type Create'DocumentsCompanyAuthorization with
        static member New(?files: Choice<string,string> list) =
            {
                Files = files
            }

    type Create'DocumentsPassport =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: Choice<string,string> list option
        }

    type Create'DocumentsPassport with
        static member New(?files: Choice<string,string> list) =
            {
                Files = files
            }

    type Create'DocumentsVisa =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: Choice<string,string> list option
        }

    type Create'DocumentsVisa with
        static member New(?files: Choice<string,string> list) =
            {
                Files = files
            }

    type Create'Documents =
        {
            /// One or more documents that demonstrate proof that this person is authorized to represent the company.
            [<Config.Form>]
            CompanyAuthorization: Create'DocumentsCompanyAuthorization option
            /// One or more documents showing the person's passport page with photo and personal data.
            [<Config.Form>]
            Passport: Create'DocumentsPassport option
            /// One or more documents showing the person's visa required for living in the country where they are residing.
            [<Config.Form>]
            Visa: Create'DocumentsVisa option
        }

    type Create'Documents with
        static member New(?companyAuthorization: Create'DocumentsCompanyAuthorization, ?passport: Create'DocumentsPassport, ?visa: Create'DocumentsVisa) =
            {
                CompanyAuthorization = companyAuthorization
                Passport = passport
                Visa = visa
            }

    type Create'PoliticalExposure =
        | Existing
        | [<JsonPropertyName("none")>] None'

    type Create'RegisteredAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Create'RegisteredAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Create'Relationship =
        {
            /// Whether the person is the authorizer of the account's representative.
            [<Config.Form>]
            Authorizer: bool option
            /// Whether the person is a director of the account's legal entity. Directors are typically members of the governing board of the company, or responsible for ensuring the company meets its regulatory obligations.
            [<Config.Form>]
            Director: bool option
            /// Whether the person has significant responsibility to control, manage, or direct the organization.
            [<Config.Form>]
            Executive: bool option
            /// Whether the person is the legal guardian of the account's representative.
            [<Config.Form>]
            LegalGuardian: bool option
            /// Whether the person is an owner of the account’s legal entity.
            [<Config.Form>]
            Owner: bool option
            /// The percent owned by the person of the account's legal entity.
            [<Config.Form>]
            PercentOwnership: Choice<decimal,string> option
            /// Whether the person is authorized as the primary representative of the account. This is the person nominated by the business to provide information about themselves, and general information about the account. There can only be one representative at any given time. At the time the account is created, this person should be set to the person responsible for opening the account.
            [<Config.Form>]
            Representative: bool option
            /// The person's title (e.g., CEO, Support Engineer).
            [<Config.Form>]
            Title: string option
        }

    type Create'Relationship with
        static member New(?authorizer: bool, ?director: bool, ?executive: bool, ?legalGuardian: bool, ?owner: bool, ?percentOwnership: Choice<decimal,string>, ?representative: bool, ?title: string) =
            {
                Authorizer = authorizer
                Director = director
                Executive = executive
                LegalGuardian = legalGuardian
                Owner = owner
                PercentOwnership = percentOwnership
                Representative = representative
                Title = title
            }

    type Create'UsCfpbDataEthnicityDetailsEthnicity =
        | Cuban
        | HispanicOrLatino
        | Mexican
        | NotHispanicOrLatino
        | OtherHispanicOrLatino
        | PreferNotToAnswer
        | PuertoRican

    type Create'UsCfpbDataEthnicityDetails =
        {
            /// The persons ethnicity
            [<Config.Form>]
            Ethnicity: Create'UsCfpbDataEthnicityDetailsEthnicity list option
            /// Please specify your origin, when other is selected.
            [<Config.Form>]
            EthnicityOther: string option
        }

    type Create'UsCfpbDataEthnicityDetails with
        static member New(?ethnicity: Create'UsCfpbDataEthnicityDetailsEthnicity list, ?ethnicityOther: string) =
            {
                Ethnicity = ethnicity
                EthnicityOther = ethnicityOther
            }

    type Create'UsCfpbDataRaceDetailsRace =
        | AfricanAmerican
        | AmericanIndianOrAlaskaNative
        | Asian
        | AsianIndian
        | BlackOrAfricanAmerican
        | Chinese
        | Ethiopian
        | Filipino
        | GuamanianOrChamorro
        | Haitian
        | Jamaican
        | Japanese
        | Korean
        | NativeHawaiian
        | NativeHawaiianOrOtherPacificIslander
        | Nigerian
        | OtherAsian
        | OtherBlackOrAfricanAmerican
        | OtherPacificIslander
        | PreferNotToAnswer
        | Samoan
        | Somali
        | Vietnamese
        | White

    type Create'UsCfpbDataRaceDetails =
        {
            /// The persons race.
            [<Config.Form>]
            Race: Create'UsCfpbDataRaceDetailsRace list option
            /// Please specify your race, when other is selected.
            [<Config.Form>]
            RaceOther: string option
        }

    type Create'UsCfpbDataRaceDetails with
        static member New(?race: Create'UsCfpbDataRaceDetailsRace list, ?raceOther: string) =
            {
                Race = race
                RaceOther = raceOther
            }

    type Create'UsCfpbData =
        {
            /// The persons ethnicity details
            [<Config.Form>]
            EthnicityDetails: Create'UsCfpbDataEthnicityDetails option
            /// The persons race details
            [<Config.Form>]
            RaceDetails: Create'UsCfpbDataRaceDetails option
            /// The persons self-identified gender
            [<Config.Form>]
            SelfIdentifiedGender: string option
        }

    type Create'UsCfpbData with
        static member New(?ethnicityDetails: Create'UsCfpbDataEthnicityDetails, ?raceDetails: Create'UsCfpbDataRaceDetails, ?selfIdentifiedGender: string) =
            {
                EthnicityDetails = ethnicityDetails
                RaceDetails = raceDetails
                SelfIdentifiedGender = selfIdentifiedGender
            }

    type Create'VerificationAdditionalDocument =
        {
            /// The back of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Create'VerificationAdditionalDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Create'VerificationDocument =
        {
            /// The back of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Create'VerificationDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Create'Verification =
        {
            /// A document showing address, either a passport, local ID card, or utility bill from a well-known utility company.
            [<Config.Form>]
            AdditionalDocument: Create'VerificationAdditionalDocument option
            /// An identifying document, either a passport or local ID card.
            [<Config.Form>]
            Document: Create'VerificationDocument option
        }

    type Create'Verification with
        static member New(?additionalDocument: Create'VerificationAdditionalDocument, ?document: Create'VerificationDocument) =
            {
                AdditionalDocument = additionalDocument
                Document = document
            }

    type CreateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// Details on the legal guardian's or authorizer's acceptance of the required Stripe agreements.
            [<Config.Form>]
            AdditionalTosAcceptances: Create'AdditionalTosAcceptances option
            /// The person's address.
            [<Config.Form>]
            Address: Create'Address option
            /// The Kana variation of the person's address (Japan only).
            [<Config.Form>]
            AddressKana: Create'AddressKana option
            /// The Kanji variation of the person's address (Japan only).
            [<Config.Form>]
            AddressKanji: Create'AddressKanji option
            /// The person's date of birth.
            [<Config.Form>]
            Dob: Choice<Create'DobDateOfBirthSpecs,string> option
            /// Documents that may be submitted to satisfy various informational requests.
            [<Config.Form>]
            Documents: Create'Documents option
            /// The person's email address.
            [<Config.Form>]
            Email: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// The person's first name.
            [<Config.Form>]
            FirstName: string option
            /// The Kana variation of the person's first name (Japan only).
            [<Config.Form>]
            FirstNameKana: string option
            /// The Kanji variation of the person's first name (Japan only).
            [<Config.Form>]
            FirstNameKanji: string option
            /// A list of alternate names or aliases that the person is known by.
            [<Config.Form>]
            FullNameAliases: Choice<string list,string> option
            /// The person's gender (International regulations require either "male" or "female").
            [<Config.Form>]
            Gender: string option
            /// The person's ID number, as appropriate for their country. For example, a social security number in the U.S., social insurance number in Canada, etc. Instead of the number itself, you can also provide a [PII token provided by Stripe.js](https://docs.stripe.com/js/tokens/create_token?type=pii).
            /// Changing this value for the account's representative requires that the account re-accept the [terms of service](/api/accounts/object#account_object-tos_acceptance).
            [<Config.Form>]
            IdNumber: string option
            /// The person's secondary ID number, as appropriate for their country, will be used for enhanced verification checks. In Thailand, this would be the laser code found on the back of an ID card. Instead of the number itself, you can also provide a [PII token provided by Stripe.js](https://docs.stripe.com/js/tokens/create_token?type=pii).
            /// Changing this value for the account's representative requires that the account re-accept the [terms of service](/api/accounts/object#account_object-tos_acceptance).
            [<Config.Form>]
            IdNumberSecondary: string option
            /// The person's last name.
            [<Config.Form>]
            LastName: string option
            /// The Kana variation of the person's last name (Japan only).
            [<Config.Form>]
            LastNameKana: string option
            /// The Kanji variation of the person's last name (Japan only).
            [<Config.Form>]
            LastNameKanji: string option
            /// The person's maiden name.
            [<Config.Form>]
            MaidenName: string option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// The country where the person is a national. Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)), or "XX" if unavailable.
            [<Config.Form>]
            Nationality: string option
            /// A [person token](https://docs.stripe.com/connect/account-tokens), used to securely provide details to the person.
            [<Config.Form>]
            PersonToken: string option
            /// The person's phone number.
            [<Config.Form>]
            Phone: string option
            /// Indicates if the person or any of their representatives, family members, or other closely related persons, declares that they hold or have held an important public job or function, in any jurisdiction.
            [<Config.Form>]
            PoliticalExposure: Create'PoliticalExposure option
            /// The person's registered address.
            [<Config.Form>]
            RegisteredAddress: Create'RegisteredAddress option
            /// The relationship that this person has with the account's legal entity.
            [<Config.Form>]
            Relationship: Create'Relationship option
            /// The last four digits of the person's Social Security number (U.S. only).
            /// Changing this value for the account's representative requires that the account re-accept the [terms of service](/api/accounts/object#account_object-tos_acceptance).
            [<Config.Form>]
            SsnLast4: string option
            /// Demographic data related to the person.
            [<Config.Form>]
            UsCfpbData: Create'UsCfpbData option
            /// The person's verification status.
            [<Config.Form>]
            Verification: Create'Verification option
        }

    type CreateOptions with
        static member New(account: string, ?additionalTosAcceptances: Create'AdditionalTosAcceptances, ?address: Create'Address, ?addressKana: Create'AddressKana, ?addressKanji: Create'AddressKanji, ?dob: Choice<Create'DobDateOfBirthSpecs,string>, ?documents: Create'Documents, ?email: string, ?expand: string list, ?firstName: string, ?firstNameKana: string, ?firstNameKanji: string, ?fullNameAliases: Choice<string list,string>, ?gender: string, ?idNumber: string, ?idNumberSecondary: string, ?lastName: string, ?lastNameKana: string, ?lastNameKanji: string, ?maidenName: string, ?metadata: Map<string, string>, ?nationality: string, ?personToken: string, ?phone: string, ?politicalExposure: Create'PoliticalExposure, ?registeredAddress: Create'RegisteredAddress, ?relationship: Create'Relationship, ?ssnLast4: string, ?usCfpbData: Create'UsCfpbData, ?verification: Create'Verification) =
            {
                Account = account
                AdditionalTosAcceptances = additionalTosAcceptances
                Address = address
                AddressKana = addressKana
                AddressKanji = addressKanji
                Dob = dob
                Documents = documents
                Email = email
                Expand = expand
                FirstName = firstName
                FirstNameKana = firstNameKana
                FirstNameKanji = firstNameKanji
                FullNameAliases = fullNameAliases
                Gender = gender
                IdNumber = idNumber
                IdNumberSecondary = idNumberSecondary
                LastName = lastName
                LastNameKana = lastNameKana
                LastNameKanji = lastNameKanji
                MaidenName = maidenName
                Metadata = metadata
                Nationality = nationality
                PersonToken = personToken
                Phone = phone
                PoliticalExposure = politicalExposure
                RegisteredAddress = registeredAddress
                Relationship = relationship
                SsnLast4 = ssnLast4
                UsCfpbData = usCfpbData
                Verification = verification
            }

    type RetrieveOptions =
        {
            /// The ID of the [account](/api/accounts) the person is associated with.
            [<Config.Path>]
            Account: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// Unique identifier for the object.
            [<Config.Path>]
            Person: string
        }

    type RetrieveOptions with
        static member New(account: string, person: string, ?expand: string list) =
            {
                Account = account
                Person = person
                Expand = expand
            }

    type Update'AdditionalTosAcceptancesAccount =
        {
            /// The Unix timestamp marking when the account representative accepted the service agreement.
            [<Config.Form>]
            Date: DateTime option
            /// The IP address from which the account representative accepted the service agreement.
            [<Config.Form>]
            Ip: string option
            /// The user agent of the browser from which the account representative accepted the service agreement.
            [<Config.Form>]
            UserAgent: Choice<string,string> option
        }

    type Update'AdditionalTosAcceptancesAccount with
        static member New(?date: DateTime, ?ip: string, ?userAgent: Choice<string,string>) =
            {
                Date = date
                Ip = ip
                UserAgent = userAgent
            }

    type Update'AdditionalTosAcceptances =
        {
            /// Details on the legal guardian's acceptance of the main Stripe service agreement.
            [<Config.Form>]
            Account: Update'AdditionalTosAcceptancesAccount option
        }

    type Update'AdditionalTosAcceptances with
        static member New(?account: Update'AdditionalTosAcceptancesAccount) =
            {
                Account = account
            }

    type Update'Address =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Update'Address with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Update'AddressKana =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Update'AddressKana with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Update'AddressKanji =
        {
            /// City or ward.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Block or building number.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Building details.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// Postal code.
            [<Config.Form>]
            PostalCode: string option
            /// Prefecture.
            [<Config.Form>]
            State: string option
            /// Town or cho-me.
            [<Config.Form>]
            Town: string option
        }

    type Update'AddressKanji with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string, ?town: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
                Town = town
            }

    type Update'DobDateOfBirthSpecs =
        {
            /// The day of birth, between 1 and 31.
            [<Config.Form>]
            Day: int option
            /// The month of birth, between 1 and 12.
            [<Config.Form>]
            Month: int option
            /// The four-digit year of birth.
            [<Config.Form>]
            Year: int option
        }

    type Update'DobDateOfBirthSpecs with
        static member New(?day: int, ?month: int, ?year: int) =
            {
                Day = day
                Month = month
                Year = year
            }

    type Update'DocumentsCompanyAuthorization =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: Choice<string,string> list option
        }

    type Update'DocumentsCompanyAuthorization with
        static member New(?files: Choice<string,string> list) =
            {
                Files = files
            }

    type Update'DocumentsPassport =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: Choice<string,string> list option
        }

    type Update'DocumentsPassport with
        static member New(?files: Choice<string,string> list) =
            {
                Files = files
            }

    type Update'DocumentsVisa =
        {
            /// One or more document ids returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `account_requirement`.
            [<Config.Form>]
            Files: Choice<string,string> list option
        }

    type Update'DocumentsVisa with
        static member New(?files: Choice<string,string> list) =
            {
                Files = files
            }

    type Update'Documents =
        {
            /// One or more documents that demonstrate proof that this person is authorized to represent the company.
            [<Config.Form>]
            CompanyAuthorization: Update'DocumentsCompanyAuthorization option
            /// One or more documents showing the person's passport page with photo and personal data.
            [<Config.Form>]
            Passport: Update'DocumentsPassport option
            /// One or more documents showing the person's visa required for living in the country where they are residing.
            [<Config.Form>]
            Visa: Update'DocumentsVisa option
        }

    type Update'Documents with
        static member New(?companyAuthorization: Update'DocumentsCompanyAuthorization, ?passport: Update'DocumentsPassport, ?visa: Update'DocumentsVisa) =
            {
                CompanyAuthorization = companyAuthorization
                Passport = passport
                Visa = visa
            }

    type Update'PoliticalExposure =
        | Existing
        | [<JsonPropertyName("none")>] None'

    type Update'RegisteredAddress =
        {
            /// City, district, suburb, town, or village.
            [<Config.Form>]
            City: string option
            /// Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)).
            [<Config.Form>]
            Country: IsoTypes.IsoCountryCode option
            /// Address line 1, such as the street, PO Box, or company name.
            [<JsonPropertyName("line1"); Config.Form>]
            Line1: string option
            /// Address line 2, such as the apartment, suite, unit, or building.
            [<JsonPropertyName("line2"); Config.Form>]
            Line2: string option
            /// ZIP or postal code.
            [<Config.Form>]
            PostalCode: string option
            /// State, county, province, or region ([ISO 3166-2](https://en.wikipedia.org/wiki/ISO_3166-2)).
            [<Config.Form>]
            State: string option
        }

    type Update'RegisteredAddress with
        static member New(?city: string, ?country: IsoTypes.IsoCountryCode, ?line1: string, ?line2: string, ?postalCode: string, ?state: string) =
            {
                City = city
                Country = country
                Line1 = line1
                Line2 = line2
                PostalCode = postalCode
                State = state
            }

    type Update'Relationship =
        {
            /// Whether the person is the authorizer of the account's representative.
            [<Config.Form>]
            Authorizer: bool option
            /// Whether the person is a director of the account's legal entity. Directors are typically members of the governing board of the company, or responsible for ensuring the company meets its regulatory obligations.
            [<Config.Form>]
            Director: bool option
            /// Whether the person has significant responsibility to control, manage, or direct the organization.
            [<Config.Form>]
            Executive: bool option
            /// Whether the person is the legal guardian of the account's representative.
            [<Config.Form>]
            LegalGuardian: bool option
            /// Whether the person is an owner of the account’s legal entity.
            [<Config.Form>]
            Owner: bool option
            /// The percent owned by the person of the account's legal entity.
            [<Config.Form>]
            PercentOwnership: Choice<decimal,string> option
            /// Whether the person is authorized as the primary representative of the account. This is the person nominated by the business to provide information about themselves, and general information about the account. There can only be one representative at any given time. At the time the account is created, this person should be set to the person responsible for opening the account.
            [<Config.Form>]
            Representative: bool option
            /// The person's title (e.g., CEO, Support Engineer).
            [<Config.Form>]
            Title: string option
        }

    type Update'Relationship with
        static member New(?authorizer: bool, ?director: bool, ?executive: bool, ?legalGuardian: bool, ?owner: bool, ?percentOwnership: Choice<decimal,string>, ?representative: bool, ?title: string) =
            {
                Authorizer = authorizer
                Director = director
                Executive = executive
                LegalGuardian = legalGuardian
                Owner = owner
                PercentOwnership = percentOwnership
                Representative = representative
                Title = title
            }

    type Update'UsCfpbDataEthnicityDetailsEthnicity =
        | Cuban
        | HispanicOrLatino
        | Mexican
        | NotHispanicOrLatino
        | OtherHispanicOrLatino
        | PreferNotToAnswer
        | PuertoRican

    type Update'UsCfpbDataEthnicityDetails =
        {
            /// The persons ethnicity
            [<Config.Form>]
            Ethnicity: Update'UsCfpbDataEthnicityDetailsEthnicity list option
            /// Please specify your origin, when other is selected.
            [<Config.Form>]
            EthnicityOther: string option
        }

    type Update'UsCfpbDataEthnicityDetails with
        static member New(?ethnicity: Update'UsCfpbDataEthnicityDetailsEthnicity list, ?ethnicityOther: string) =
            {
                Ethnicity = ethnicity
                EthnicityOther = ethnicityOther
            }

    type Update'UsCfpbDataRaceDetailsRace =
        | AfricanAmerican
        | AmericanIndianOrAlaskaNative
        | Asian
        | AsianIndian
        | BlackOrAfricanAmerican
        | Chinese
        | Ethiopian
        | Filipino
        | GuamanianOrChamorro
        | Haitian
        | Jamaican
        | Japanese
        | Korean
        | NativeHawaiian
        | NativeHawaiianOrOtherPacificIslander
        | Nigerian
        | OtherAsian
        | OtherBlackOrAfricanAmerican
        | OtherPacificIslander
        | PreferNotToAnswer
        | Samoan
        | Somali
        | Vietnamese
        | White

    type Update'UsCfpbDataRaceDetails =
        {
            /// The persons race.
            [<Config.Form>]
            Race: Update'UsCfpbDataRaceDetailsRace list option
            /// Please specify your race, when other is selected.
            [<Config.Form>]
            RaceOther: string option
        }

    type Update'UsCfpbDataRaceDetails with
        static member New(?race: Update'UsCfpbDataRaceDetailsRace list, ?raceOther: string) =
            {
                Race = race
                RaceOther = raceOther
            }

    type Update'UsCfpbData =
        {
            /// The persons ethnicity details
            [<Config.Form>]
            EthnicityDetails: Update'UsCfpbDataEthnicityDetails option
            /// The persons race details
            [<Config.Form>]
            RaceDetails: Update'UsCfpbDataRaceDetails option
            /// The persons self-identified gender
            [<Config.Form>]
            SelfIdentifiedGender: string option
        }

    type Update'UsCfpbData with
        static member New(?ethnicityDetails: Update'UsCfpbDataEthnicityDetails, ?raceDetails: Update'UsCfpbDataRaceDetails, ?selfIdentifiedGender: string) =
            {
                EthnicityDetails = ethnicityDetails
                RaceDetails = raceDetails
                SelfIdentifiedGender = selfIdentifiedGender
            }

    type Update'VerificationAdditionalDocument =
        {
            /// The back of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Update'VerificationAdditionalDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Update'VerificationDocument =
        {
            /// The back of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Back: string option
            /// The front of an ID returned by a [file upload](https://docs.stripe.com/api#create_file) with a `purpose` value of `identity_document`. The uploaded file needs to be a color image (smaller than 8,000px by 8,000px), in JPG, PNG, or PDF format, and less than 10 MB in size.
            [<Config.Form>]
            Front: string option
        }

    type Update'VerificationDocument with
        static member New(?back: string, ?front: string) =
            {
                Back = back
                Front = front
            }

    type Update'Verification =
        {
            /// A document showing address, either a passport, local ID card, or utility bill from a well-known utility company.
            [<Config.Form>]
            AdditionalDocument: Update'VerificationAdditionalDocument option
            /// An identifying document, either a passport or local ID card.
            [<Config.Form>]
            Document: Update'VerificationDocument option
        }

    type Update'Verification with
        static member New(?additionalDocument: Update'VerificationAdditionalDocument, ?document: Update'VerificationDocument) =
            {
                AdditionalDocument = additionalDocument
                Document = document
            }

    type UpdateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// Unique identifier for the object.
            [<Config.Path>]
            Person: string
            /// Details on the legal guardian's or authorizer's acceptance of the required Stripe agreements.
            [<Config.Form>]
            AdditionalTosAcceptances: Update'AdditionalTosAcceptances option
            /// The person's address.
            [<Config.Form>]
            Address: Update'Address option
            /// The Kana variation of the person's address (Japan only).
            [<Config.Form>]
            AddressKana: Update'AddressKana option
            /// The Kanji variation of the person's address (Japan only).
            [<Config.Form>]
            AddressKanji: Update'AddressKanji option
            /// The person's date of birth.
            [<Config.Form>]
            Dob: Choice<Update'DobDateOfBirthSpecs,string> option
            /// Documents that may be submitted to satisfy various informational requests.
            [<Config.Form>]
            Documents: Update'Documents option
            /// The person's email address.
            [<Config.Form>]
            Email: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// The person's first name.
            [<Config.Form>]
            FirstName: string option
            /// The Kana variation of the person's first name (Japan only).
            [<Config.Form>]
            FirstNameKana: string option
            /// The Kanji variation of the person's first name (Japan only).
            [<Config.Form>]
            FirstNameKanji: string option
            /// A list of alternate names or aliases that the person is known by.
            [<Config.Form>]
            FullNameAliases: Choice<string list,string> option
            /// The person's gender (International regulations require either "male" or "female").
            [<Config.Form>]
            Gender: string option
            /// The person's ID number, as appropriate for their country. For example, a social security number in the U.S., social insurance number in Canada, etc. Instead of the number itself, you can also provide a [PII token provided by Stripe.js](https://docs.stripe.com/js/tokens/create_token?type=pii).
            /// Changing this value for the account's representative requires that the account re-accept the [terms of service](/api/accounts/object#account_object-tos_acceptance).
            [<Config.Form>]
            IdNumber: string option
            /// The person's secondary ID number, as appropriate for their country, will be used for enhanced verification checks. In Thailand, this would be the laser code found on the back of an ID card. Instead of the number itself, you can also provide a [PII token provided by Stripe.js](https://docs.stripe.com/js/tokens/create_token?type=pii).
            /// Changing this value for the account's representative requires that the account re-accept the [terms of service](/api/accounts/object#account_object-tos_acceptance).
            [<Config.Form>]
            IdNumberSecondary: string option
            /// The person's last name.
            [<Config.Form>]
            LastName: string option
            /// The Kana variation of the person's last name (Japan only).
            [<Config.Form>]
            LastNameKana: string option
            /// The Kanji variation of the person's last name (Japan only).
            [<Config.Form>]
            LastNameKanji: string option
            /// The person's maiden name.
            [<Config.Form>]
            MaidenName: string option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// The country where the person is a national. Two-letter country code ([ISO 3166-1 alpha-2](https://en.wikipedia.org/wiki/ISO_3166-1_alpha-2)), or "XX" if unavailable.
            [<Config.Form>]
            Nationality: string option
            /// A [person token](https://docs.stripe.com/connect/account-tokens), used to securely provide details to the person.
            [<Config.Form>]
            PersonToken: string option
            /// The person's phone number.
            [<Config.Form>]
            Phone: string option
            /// Indicates if the person or any of their representatives, family members, or other closely related persons, declares that they hold or have held an important public job or function, in any jurisdiction.
            [<Config.Form>]
            PoliticalExposure: Update'PoliticalExposure option
            /// The person's registered address.
            [<Config.Form>]
            RegisteredAddress: Update'RegisteredAddress option
            /// The relationship that this person has with the account's legal entity.
            [<Config.Form>]
            Relationship: Update'Relationship option
            /// The last four digits of the person's Social Security number (U.S. only).
            /// Changing this value for the account's representative requires that the account re-accept the [terms of service](/api/accounts/object#account_object-tos_acceptance).
            [<Config.Form>]
            SsnLast4: string option
            /// Demographic data related to the person.
            [<Config.Form>]
            UsCfpbData: Update'UsCfpbData option
            /// The person's verification status.
            [<Config.Form>]
            Verification: Update'Verification option
        }

    type UpdateOptions with
        static member New(account: string, person: string, ?additionalTosAcceptances: Update'AdditionalTosAcceptances, ?address: Update'Address, ?addressKana: Update'AddressKana, ?addressKanji: Update'AddressKanji, ?dob: Choice<Update'DobDateOfBirthSpecs,string>, ?documents: Update'Documents, ?email: string, ?expand: string list, ?firstName: string, ?firstNameKana: string, ?firstNameKanji: string, ?fullNameAliases: Choice<string list,string>, ?gender: string, ?idNumber: string, ?idNumberSecondary: string, ?lastName: string, ?lastNameKana: string, ?lastNameKanji: string, ?maidenName: string, ?metadata: Map<string, string>, ?nationality: string, ?personToken: string, ?phone: string, ?politicalExposure: Update'PoliticalExposure, ?registeredAddress: Update'RegisteredAddress, ?relationship: Update'Relationship, ?ssnLast4: string, ?usCfpbData: Update'UsCfpbData, ?verification: Update'Verification) =
            {
                Account = account
                Person = person
                AdditionalTosAcceptances = additionalTosAcceptances
                Address = address
                AddressKana = addressKana
                AddressKanji = addressKanji
                Dob = dob
                Documents = documents
                Email = email
                Expand = expand
                FirstName = firstName
                FirstNameKana = firstNameKana
                FirstNameKanji = firstNameKanji
                FullNameAliases = fullNameAliases
                Gender = gender
                IdNumber = idNumber
                IdNumberSecondary = idNumberSecondary
                LastName = lastName
                LastNameKana = lastNameKana
                LastNameKanji = lastNameKanji
                MaidenName = maidenName
                Metadata = metadata
                Nationality = nationality
                PersonToken = personToken
                Phone = phone
                PoliticalExposure = politicalExposure
                RegisteredAddress = registeredAddress
                Relationship = relationship
                SsnLast4 = ssnLast4
                UsCfpbData = usCfpbData
                Verification = verification
            }

    type DeleteOptions =
        {
            /// The ID of the [account](/api/accounts) the person is associated with.
            [<Config.Path>]
            Account: string
            /// Unique identifier for the object.
            [<Config.Path>]
            Person: string
        }

    type DeleteOptions with
        static member New(account: string, person: string) =
            {
                Account = account
                Person = person
            }

    ///<p>Returns a list of people associated with the account’s legal entity. The people are returned sorted by creation date, with the most recent people appearing first.</p>
    let Persons settings (options: PersonsOptions) =
        let qs = [("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("limit", options.Limit |> box); ("relationship", options.Relationship |> box); ("starting_after", options.StartingAfter |> box)] |> Map.ofList
        $"/v1/accounts/{options.Account}/persons"
        |> RestApi.getAsync<StripeList<Person>> settings qs

    ///<p>Creates a new person.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/accounts/{options.Account}/persons"
        |> RestApi.postAsync<_, Person> settings (Map.empty) options

    ///<p>Retrieves an existing person.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/accounts/{options.Account}/persons/{options.Person}"
        |> RestApi.getAsync<Person> settings qs

    ///<p>Updates an existing person.</p>
    let Update settings (options: UpdateOptions) =
        $"/v1/accounts/{options.Account}/persons/{options.Person}"
        |> RestApi.postAsync<_, Person> settings (Map.empty) options

    ///<p>Deletes an existing person’s relationship to the account’s legal entity. Any person with a relationship for an account can be deleted through the API, except if the person is the <code>representative</code>. If your integration is using the <code>executive</code> parameter, you cannot delete the only verified <code>executive</code> on file.</p>
    let Delete settings (options: DeleteOptions) =
        $"/v1/accounts/{options.Account}/persons/{options.Person}"
        |> RestApi.deleteAsync<DeletedPerson> settings (Map.empty)

module AccountsReject =

    type Reject'PayoutsAction =
        | [<JsonPropertyName("none")>] None'
        | Pause

    type Reject'Reason =
        | Credit
        | FraudNoIntentToFulfill
        | FraudOther
        | FraudPaymentMethodCasher
        | FraudPaymentMethodTester
        | Other
        | TermsOfService

    type RejectOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Whether to pause payouts on the account as part of the rejection. Defaults to `pause`. Use `none` to leave payouts enabled.
            [<Config.Form>]
            PayoutsAction: Reject'PayoutsAction option
            /// The reason for rejecting the account. Can be `fraud_payment_method_casher`, `fraud_payment_method_tester`, `fraud_no_intent_to_fulfill`, `fraud_other`, `credit`, `terms_of_service`, or `other`.
            [<Config.Form>]
            Reason: Reject'Reason
        }

    type RejectOptions with
        static member New(account: string, reason: Reject'Reason, ?expand: string list, ?payoutsAction: Reject'PayoutsAction) =
            {
                Account = account
                Reason = reason
                Expand = expand
                PayoutsAction = payoutsAction
            }

    ///<p>With <a href="/connect">Connect</a>, you can reject accounts that you have flagged as suspicious.</p>
    ///<p>Only accounts where your platform is liable for negative account balances, which includes Custom and Express accounts, can be rejected.</p>
    let Reject settings (options: RejectOptions) =
        $"/v1/accounts/{options.Account}/reject"
        |> RestApi.postAsync<_, Account> settings (Map.empty) options

module AccountsUnreject =

    type UnrejectOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Account: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type UnrejectOptions with
        static member New(account: string, ?expand: string list) =
            {
                Account = account
                Expand = expand
            }

    ///<p>With Connect, you can unreject accounts that you have previously rejected.</p>
    ///<p>Only accounts that were rejected by your platform can be unrejected. This API cannot be used to unreject accounts that were rejected by Stripe.</p>
    ///<p>Unreject will only enable charges and/or payouts if there are no other restrictions other than those placed by a previous rejection. If you have separately paused charges and/or payouts outside of rejection, those pauses will remain in place after unrejection.</p>
    let Unreject settings (options: UnrejectOptions) =
        $"/v1/accounts/{options.Account}/unreject"
        |> RestApi.postAsync<_, Account> settings (Map.empty) options

