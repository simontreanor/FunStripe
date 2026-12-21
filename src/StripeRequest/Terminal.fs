namespace StripeRequest.Terminal

open FunStripe
open System.Text.Json.Serialization
open Stripe.Terminal
open System

[<System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
module TerminalConfigurations =

    type ListOptions =
        {
            /// A cursor for use in pagination. `ending_before` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, starting with `obj_bar`, your subsequent call can include `ending_before=obj_bar` in order to fetch the previous page of the list.
            [<Config.Query>]
            EndingBefore: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// if present, only return the account default or non-default configurations.
            [<Config.Query>]
            IsAccountDefault: bool option
            /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the default is 10.
            [<Config.Query>]
            Limit: int option
            /// A cursor for use in pagination. `starting_after` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, ending with `obj_foo`, your subsequent call can include `starting_after=obj_foo` in order to fetch the next page of the list.
            [<Config.Query>]
            StartingAfter: string option
        }

    type ListOptions with
        static member New(?endingBefore: string, ?expand: string list, ?isAccountDefault: bool, ?limit: int, ?startingAfter: string) =
            {
                EndingBefore = endingBefore
                Expand = expand
                IsAccountDefault = isAccountDefault
                Limit = limit
                StartingAfter = startingAfter
            }

    type Create'BbposWisepad3 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'BbposWisepad3 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'BbposWiseposE =
        {
            /// A File ID representing an image to display on the reader
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'BbposWiseposE with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'CellularCellular =
        {
            /// Determines whether to allow the reader to connect to a cellular network.
            [<Config.Form>]
            Enabled: bool option
        }

    type Create'CellularCellular with
        static member New(?enabled: bool) =
            {
                Enabled = enabled
            }

    type Create'OfflineOffline =
        {
            /// Determines whether to allow transactions to be collected while reader is offline.
            [<Config.Form>]
            Enabled: bool option
        }

    type Create'OfflineOffline with
        static member New(?enabled: bool) =
            {
                Enabled = enabled
            }

    type Create'ReaderSecurityReaderSecurity =
        {
            /// Passcode used to access a reader's admin menu.
            [<Config.Form>]
            AdminMenuPasscode: Choice<string,string> option
        }

    type Create'ReaderSecurityReaderSecurity with
        static member New(?adminMenuPasscode: Choice<string,string>) =
            {
                AdminMenuPasscode = adminMenuPasscode
            }

    type Create'RebootWindow =
        {
            /// Integer between 0 to 23 that represents the end hour of the reboot time window. The value must be different than the start_hour.
            [<Config.Form>]
            EndHour: int option
            /// Integer between 0 to 23 that represents the start hour of the reboot time window.
            [<Config.Form>]
            StartHour: int option
        }

    type Create'RebootWindow with
        static member New(?endHour: int, ?startHour: int) =
            {
                EndHour = endHour
                StartHour = startHour
            }

    type Create'StripeS700 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'StripeS700 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'StripeS710 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'StripeS710 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'StripeT600 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'StripeT600 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'TippingTippingAed =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingAed with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingAud =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingAud with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingCad =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingCad with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingChf =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingChf with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingCzk =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingCzk with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingDkk =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingDkk with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingEur =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingEur with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingGbp =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingGbp with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingGip =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingGip with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingHkd =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingHkd with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingHuf =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingHuf with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingJpy =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingJpy with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingMxn =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingMxn with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingMyr =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingMyr with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingNok =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingNok with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingNzd =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingNzd with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingPln =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingPln with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingRon =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingRon with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingSek =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingSek with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingSgd =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingSgd with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTippingUsd =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Create'TippingTippingUsd with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Create'TippingTipping =
        {
            /// Tipping configuration for AED
            [<Config.Form>]
            Aed: Create'TippingTippingAed option
            /// Tipping configuration for AUD
            [<Config.Form>]
            Aud: Create'TippingTippingAud option
            /// Tipping configuration for CAD
            [<Config.Form>]
            Cad: Create'TippingTippingCad option
            /// Tipping configuration for CHF
            [<Config.Form>]
            Chf: Create'TippingTippingChf option
            /// Tipping configuration for CZK
            [<Config.Form>]
            Czk: Create'TippingTippingCzk option
            /// Tipping configuration for DKK
            [<Config.Form>]
            Dkk: Create'TippingTippingDkk option
            /// Tipping configuration for EUR
            [<Config.Form>]
            Eur: Create'TippingTippingEur option
            /// Tipping configuration for GBP
            [<Config.Form>]
            Gbp: Create'TippingTippingGbp option
            /// Tipping configuration for GIP
            [<Config.Form>]
            Gip: Create'TippingTippingGip option
            /// Tipping configuration for HKD
            [<Config.Form>]
            Hkd: Create'TippingTippingHkd option
            /// Tipping configuration for HUF
            [<Config.Form>]
            Huf: Create'TippingTippingHuf option
            /// Tipping configuration for JPY
            [<Config.Form>]
            Jpy: Create'TippingTippingJpy option
            /// Tipping configuration for MXN
            [<Config.Form>]
            Mxn: Create'TippingTippingMxn option
            /// Tipping configuration for MYR
            [<Config.Form>]
            Myr: Create'TippingTippingMyr option
            /// Tipping configuration for NOK
            [<Config.Form>]
            Nok: Create'TippingTippingNok option
            /// Tipping configuration for NZD
            [<Config.Form>]
            Nzd: Create'TippingTippingNzd option
            /// Tipping configuration for PLN
            [<Config.Form>]
            Pln: Create'TippingTippingPln option
            /// Tipping configuration for RON
            [<Config.Form>]
            Ron: Create'TippingTippingRon option
            /// Tipping configuration for SEK
            [<Config.Form>]
            Sek: Create'TippingTippingSek option
            /// Tipping configuration for SGD
            [<Config.Form>]
            Sgd: Create'TippingTippingSgd option
            /// Tipping configuration for USD
            [<Config.Form>]
            Usd: Create'TippingTippingUsd option
        }

    type Create'TippingTipping with
        static member New(?aed: Create'TippingTippingAed, ?aud: Create'TippingTippingAud, ?cad: Create'TippingTippingCad, ?chf: Create'TippingTippingChf, ?czk: Create'TippingTippingCzk, ?dkk: Create'TippingTippingDkk, ?eur: Create'TippingTippingEur, ?gbp: Create'TippingTippingGbp, ?gip: Create'TippingTippingGip, ?hkd: Create'TippingTippingHkd, ?huf: Create'TippingTippingHuf, ?jpy: Create'TippingTippingJpy, ?mxn: Create'TippingTippingMxn, ?myr: Create'TippingTippingMyr, ?nok: Create'TippingTippingNok, ?nzd: Create'TippingTippingNzd, ?pln: Create'TippingTippingPln, ?ron: Create'TippingTippingRon, ?sek: Create'TippingTippingSek, ?sgd: Create'TippingTippingSgd, ?usd: Create'TippingTippingUsd) =
            {
                Aed = aed
                Aud = aud
                Cad = cad
                Chf = chf
                Czk = czk
                Dkk = dkk
                Eur = eur
                Gbp = gbp
                Gip = gip
                Hkd = hkd
                Huf = huf
                Jpy = jpy
                Mxn = mxn
                Myr = myr
                Nok = nok
                Nzd = nzd
                Pln = pln
                Ron = ron
                Sek = sek
                Sgd = sgd
                Usd = usd
            }

    type Create'VerifoneM425 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'VerifoneM425 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'VerifoneP400 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'VerifoneP400 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'VerifoneP630 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'VerifoneP630 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'VerifoneUx700 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'VerifoneUx700 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'VerifoneV660p =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Create'VerifoneV660p with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Create'WifiWifiEnterpriseEapPeap =
        {
            /// A File ID representing a PEM file containing the server certificate. The certificate is not currently used to validate the identity of the server, but will be used in a future device update.
            [<Config.Form>]
            CaCertificateFile: string option
            /// Password for connecting to the WiFi network
            [<Config.Form>]
            Password: string option
            /// Name of the WiFi network
            [<Config.Form>]
            Ssid: string option
            /// Username for connecting to the WiFi network
            [<Config.Form>]
            Username: string option
        }

    type Create'WifiWifiEnterpriseEapPeap with
        static member New(?caCertificateFile: string, ?password: string, ?ssid: string, ?username: string) =
            {
                CaCertificateFile = caCertificateFile
                Password = password
                Ssid = ssid
                Username = username
            }

    type Create'WifiWifiEnterpriseEapTls =
        {
            /// A File ID representing a PEM file containing the server certificate
            [<Config.Form>]
            CaCertificateFile: string option
            /// A File ID representing a PEM file containing the client certificate
            [<Config.Form>]
            ClientCertificateFile: string option
            /// A File ID representing a PEM file containing the client RSA private key
            [<Config.Form>]
            PrivateKeyFile: string option
            /// Password for the private key file
            [<Config.Form>]
            PrivateKeyFilePassword: string option
            /// Name of the WiFi network
            [<Config.Form>]
            Ssid: string option
        }

    type Create'WifiWifiEnterpriseEapTls with
        static member New(?caCertificateFile: string, ?clientCertificateFile: string, ?privateKeyFile: string, ?privateKeyFilePassword: string, ?ssid: string) =
            {
                CaCertificateFile = caCertificateFile
                ClientCertificateFile = clientCertificateFile
                PrivateKeyFile = privateKeyFile
                PrivateKeyFilePassword = privateKeyFilePassword
                Ssid = ssid
            }

    type Create'WifiWifiPersonalPsk =
        {
            /// Password for connecting to the WiFi network
            [<Config.Form>]
            Password: string option
            /// Name of the WiFi network
            [<Config.Form>]
            Ssid: string option
        }

    type Create'WifiWifiPersonalPsk with
        static member New(?password: string, ?ssid: string) =
            {
                Password = password
                Ssid = ssid
            }

    type Create'WifiWifiType =
        | EnterpriseEapPeap
        | EnterpriseEapTls
        | PersonalPsk

    type Create'WifiWifi =
        {
            /// Credentials for a WPA-Enterprise WiFi network using the EAP-PEAP authentication method.
            [<Config.Form>]
            EnterpriseEapPeap: Create'WifiWifiEnterpriseEapPeap option
            /// Credentials for a WPA-Enterprise WiFi network using the EAP-TLS authentication method.
            [<Config.Form>]
            EnterpriseEapTls: Create'WifiWifiEnterpriseEapTls option
            /// Credentials for a WPA-Personal WiFi network.
            [<Config.Form>]
            PersonalPsk: Create'WifiWifiPersonalPsk option
            /// Security type of the WiFi network. Fill out the hash with the corresponding name to provide the set of credentials for this security type.
            [<Config.Form>]
            Type: Create'WifiWifiType option
        }

    type Create'WifiWifi with
        static member New(?enterpriseEapPeap: Create'WifiWifiEnterpriseEapPeap, ?enterpriseEapTls: Create'WifiWifiEnterpriseEapTls, ?personalPsk: Create'WifiWifiPersonalPsk, ?type': Create'WifiWifiType) =
            {
                EnterpriseEapPeap = enterpriseEapPeap
                EnterpriseEapTls = enterpriseEapTls
                PersonalPsk = personalPsk
                Type = type'
            }

    type CreateOptions =
        {
            /// An object containing device type specific settings for BBPOS WisePad 3 readers.
            [<JsonPropertyName("bbpos_wisepad3"); Config.Form>]
            BbposWisepad3: Create'BbposWisepad3 option
            /// An object containing device type specific settings for BBPOS WisePOS E readers.
            [<Config.Form>]
            BbposWiseposE: Create'BbposWiseposE option
            /// Configuration for cellular connectivity.
            [<Config.Form>]
            Cellular: Choice<Create'CellularCellular,string> option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Name of the configuration
            [<Config.Form>]
            Name: string option
            /// Configurations for collecting transactions offline.
            [<Config.Form>]
            Offline: Choice<Create'OfflineOffline,string> option
            /// Configurations for reader security settings.
            [<Config.Form>]
            ReaderSecurity: Choice<Create'ReaderSecurityReaderSecurity,string> option
            /// Reboot time settings for readers. that support customized reboot time configuration.
            [<Config.Form>]
            RebootWindow: Create'RebootWindow option
            /// An object containing device type specific settings for Stripe S700 readers.
            [<JsonPropertyName("stripe_s700"); Config.Form>]
            StripeS700: Create'StripeS700 option
            /// An object containing device type specific settings for Stripe S710 readers.
            [<JsonPropertyName("stripe_s710"); Config.Form>]
            StripeS710: Create'StripeS710 option
            /// An object containing device type specific settings for Stripe T600 readers.
            [<JsonPropertyName("stripe_t600"); Config.Form>]
            StripeT600: Create'StripeT600 option
            /// Tipping configurations for readers that support on-reader tips.
            [<Config.Form>]
            Tipping: Choice<Create'TippingTipping,string> option
            /// An object containing device type specific settings for Verifone M425 readers.
            [<JsonPropertyName("verifone_m425"); Config.Form>]
            VerifoneM425: Create'VerifoneM425 option
            /// An object containing device type specific settings for Verifone P400 readers.
            [<JsonPropertyName("verifone_p400"); Config.Form>]
            VerifoneP400: Create'VerifoneP400 option
            /// An object containing device type specific settings for Verifone P630 readers.
            [<JsonPropertyName("verifone_p630"); Config.Form>]
            VerifoneP630: Create'VerifoneP630 option
            /// An object containing device type specific settings for Verifone UX700 readers.
            [<JsonPropertyName("verifone_ux700"); Config.Form>]
            VerifoneUx700: Create'VerifoneUx700 option
            /// An object containing device type specific settings for Verifone V660p readers.
            [<JsonPropertyName("verifone_v660p"); Config.Form>]
            VerifoneV660p: Create'VerifoneV660p option
            /// Configurations for connecting to a WiFi network.
            [<Config.Form>]
            Wifi: Choice<Create'WifiWifi,string> option
        }

    type CreateOptions with
        static member New(?bbposWisepad3: Create'BbposWisepad3, ?bbposWiseposE: Create'BbposWiseposE, ?cellular: Choice<Create'CellularCellular,string>, ?expand: string list, ?name: string, ?offline: Choice<Create'OfflineOffline,string>, ?readerSecurity: Choice<Create'ReaderSecurityReaderSecurity,string>, ?rebootWindow: Create'RebootWindow, ?stripeS700: Create'StripeS700, ?stripeS710: Create'StripeS710, ?stripeT600: Create'StripeT600, ?tipping: Choice<Create'TippingTipping,string>, ?verifoneM425: Create'VerifoneM425, ?verifoneP400: Create'VerifoneP400, ?verifoneP630: Create'VerifoneP630, ?verifoneUx700: Create'VerifoneUx700, ?verifoneV660p: Create'VerifoneV660p, ?wifi: Choice<Create'WifiWifi,string>) =
            {
                BbposWisepad3 = bbposWisepad3
                BbposWiseposE = bbposWiseposE
                Cellular = cellular
                Expand = expand
                Name = name
                Offline = offline
                ReaderSecurity = readerSecurity
                RebootWindow = rebootWindow
                StripeS700 = stripeS700
                StripeS710 = stripeS710
                StripeT600 = stripeT600
                Tipping = tipping
                VerifoneM425 = verifoneM425
                VerifoneP400 = verifoneP400
                VerifoneP630 = verifoneP630
                VerifoneUx700 = verifoneUx700
                VerifoneV660p = verifoneV660p
                Wifi = wifi
            }

    type RetrieveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Configuration: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
        }

    type RetrieveOptions with
        static member New(configuration: string, ?expand: string list) =
            {
                Configuration = configuration
                Expand = expand
            }

    type Update'BbposWisepad3BbposWisePad3 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'BbposWisepad3BbposWisePad3 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'BbposWiseposEBbposWisePose =
        {
            /// A File ID representing an image to display on the reader
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'BbposWiseposEBbposWisePose with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'CellularCellular =
        {
            /// Determines whether to allow the reader to connect to a cellular network.
            [<Config.Form>]
            Enabled: bool option
        }

    type Update'CellularCellular with
        static member New(?enabled: bool) =
            {
                Enabled = enabled
            }

    type Update'OfflineOffline =
        {
            /// Determines whether to allow transactions to be collected while reader is offline.
            [<Config.Form>]
            Enabled: bool option
        }

    type Update'OfflineOffline with
        static member New(?enabled: bool) =
            {
                Enabled = enabled
            }

    type Update'ReaderSecurityReaderSecurity =
        {
            /// Passcode used to access a reader's admin menu.
            [<Config.Form>]
            AdminMenuPasscode: Choice<string,string> option
        }

    type Update'ReaderSecurityReaderSecurity with
        static member New(?adminMenuPasscode: Choice<string,string>) =
            {
                AdminMenuPasscode = adminMenuPasscode
            }

    type Update'RebootWindowRebootWindow =
        {
            /// Integer between 0 to 23 that represents the end hour of the reboot time window. The value must be different than the start_hour.
            [<Config.Form>]
            EndHour: int option
            /// Integer between 0 to 23 that represents the start hour of the reboot time window.
            [<Config.Form>]
            StartHour: int option
        }

    type Update'RebootWindowRebootWindow with
        static member New(?endHour: int, ?startHour: int) =
            {
                EndHour = endHour
                StartHour = startHour
            }

    type Update'StripeS700StripeS700 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'StripeS700StripeS700 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'StripeS710StripeS710 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'StripeS710StripeS710 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'StripeT600StripeT600 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'StripeT600StripeT600 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'TippingTippingAed =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingAed with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingAud =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingAud with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingCad =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingCad with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingChf =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingChf with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingCzk =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingCzk with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingDkk =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingDkk with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingEur =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingEur with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingGbp =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingGbp with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingGip =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingGip with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingHkd =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingHkd with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingHuf =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingHuf with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingJpy =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingJpy with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingMxn =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingMxn with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingMyr =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingMyr with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingNok =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingNok with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingNzd =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingNzd with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingPln =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingPln with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingRon =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingRon with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingSek =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingSek with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingSgd =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingSgd with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTippingUsd =
        {
            /// Fixed amounts displayed when collecting a tip
            [<Config.Form>]
            FixedAmounts: int list option
            /// Percentages displayed when collecting a tip
            [<Config.Form>]
            Percentages: int list option
            /// Below this amount, fixed amounts will be displayed; above it, percentages will be displayed
            [<Config.Form>]
            SmartTipThreshold: int option
        }

    type Update'TippingTippingUsd with
        static member New(?fixedAmounts: int list, ?percentages: int list, ?smartTipThreshold: int) =
            {
                FixedAmounts = fixedAmounts
                Percentages = percentages
                SmartTipThreshold = smartTipThreshold
            }

    type Update'TippingTipping =
        {
            /// Tipping configuration for AED
            [<Config.Form>]
            Aed: Update'TippingTippingAed option
            /// Tipping configuration for AUD
            [<Config.Form>]
            Aud: Update'TippingTippingAud option
            /// Tipping configuration for CAD
            [<Config.Form>]
            Cad: Update'TippingTippingCad option
            /// Tipping configuration for CHF
            [<Config.Form>]
            Chf: Update'TippingTippingChf option
            /// Tipping configuration for CZK
            [<Config.Form>]
            Czk: Update'TippingTippingCzk option
            /// Tipping configuration for DKK
            [<Config.Form>]
            Dkk: Update'TippingTippingDkk option
            /// Tipping configuration for EUR
            [<Config.Form>]
            Eur: Update'TippingTippingEur option
            /// Tipping configuration for GBP
            [<Config.Form>]
            Gbp: Update'TippingTippingGbp option
            /// Tipping configuration for GIP
            [<Config.Form>]
            Gip: Update'TippingTippingGip option
            /// Tipping configuration for HKD
            [<Config.Form>]
            Hkd: Update'TippingTippingHkd option
            /// Tipping configuration for HUF
            [<Config.Form>]
            Huf: Update'TippingTippingHuf option
            /// Tipping configuration for JPY
            [<Config.Form>]
            Jpy: Update'TippingTippingJpy option
            /// Tipping configuration for MXN
            [<Config.Form>]
            Mxn: Update'TippingTippingMxn option
            /// Tipping configuration for MYR
            [<Config.Form>]
            Myr: Update'TippingTippingMyr option
            /// Tipping configuration for NOK
            [<Config.Form>]
            Nok: Update'TippingTippingNok option
            /// Tipping configuration for NZD
            [<Config.Form>]
            Nzd: Update'TippingTippingNzd option
            /// Tipping configuration for PLN
            [<Config.Form>]
            Pln: Update'TippingTippingPln option
            /// Tipping configuration for RON
            [<Config.Form>]
            Ron: Update'TippingTippingRon option
            /// Tipping configuration for SEK
            [<Config.Form>]
            Sek: Update'TippingTippingSek option
            /// Tipping configuration for SGD
            [<Config.Form>]
            Sgd: Update'TippingTippingSgd option
            /// Tipping configuration for USD
            [<Config.Form>]
            Usd: Update'TippingTippingUsd option
        }

    type Update'TippingTipping with
        static member New(?aed: Update'TippingTippingAed, ?aud: Update'TippingTippingAud, ?cad: Update'TippingTippingCad, ?chf: Update'TippingTippingChf, ?czk: Update'TippingTippingCzk, ?dkk: Update'TippingTippingDkk, ?eur: Update'TippingTippingEur, ?gbp: Update'TippingTippingGbp, ?gip: Update'TippingTippingGip, ?hkd: Update'TippingTippingHkd, ?huf: Update'TippingTippingHuf, ?jpy: Update'TippingTippingJpy, ?mxn: Update'TippingTippingMxn, ?myr: Update'TippingTippingMyr, ?nok: Update'TippingTippingNok, ?nzd: Update'TippingTippingNzd, ?pln: Update'TippingTippingPln, ?ron: Update'TippingTippingRon, ?sek: Update'TippingTippingSek, ?sgd: Update'TippingTippingSgd, ?usd: Update'TippingTippingUsd) =
            {
                Aed = aed
                Aud = aud
                Cad = cad
                Chf = chf
                Czk = czk
                Dkk = dkk
                Eur = eur
                Gbp = gbp
                Gip = gip
                Hkd = hkd
                Huf = huf
                Jpy = jpy
                Mxn = mxn
                Myr = myr
                Nok = nok
                Nzd = nzd
                Pln = pln
                Ron = ron
                Sek = sek
                Sgd = sgd
                Usd = usd
            }

    type Update'VerifoneM425VerifoneM425 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'VerifoneM425VerifoneM425 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'VerifoneP400VerifoneP400 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'VerifoneP400VerifoneP400 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'VerifoneP630VerifoneP630 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'VerifoneP630VerifoneP630 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'VerifoneUx700VerifoneUx700 =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'VerifoneUx700VerifoneUx700 with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'VerifoneV660pVerifoneV660p =
        {
            /// A File ID representing an image you want to display on the reader.
            [<Config.Form>]
            Splashscreen: Choice<string,string> option
        }

    type Update'VerifoneV660pVerifoneV660p with
        static member New(?splashscreen: Choice<string,string>) =
            {
                Splashscreen = splashscreen
            }

    type Update'WifiWifiEnterpriseEapPeap =
        {
            /// A File ID representing a PEM file containing the server certificate. The certificate is not currently used to validate the identity of the server, but will be used in a future device update.
            [<Config.Form>]
            CaCertificateFile: string option
            /// Password for connecting to the WiFi network
            [<Config.Form>]
            Password: string option
            /// Name of the WiFi network
            [<Config.Form>]
            Ssid: string option
            /// Username for connecting to the WiFi network
            [<Config.Form>]
            Username: string option
        }

    type Update'WifiWifiEnterpriseEapPeap with
        static member New(?caCertificateFile: string, ?password: string, ?ssid: string, ?username: string) =
            {
                CaCertificateFile = caCertificateFile
                Password = password
                Ssid = ssid
                Username = username
            }

    type Update'WifiWifiEnterpriseEapTls =
        {
            /// A File ID representing a PEM file containing the server certificate
            [<Config.Form>]
            CaCertificateFile: string option
            /// A File ID representing a PEM file containing the client certificate
            [<Config.Form>]
            ClientCertificateFile: string option
            /// A File ID representing a PEM file containing the client RSA private key
            [<Config.Form>]
            PrivateKeyFile: string option
            /// Password for the private key file
            [<Config.Form>]
            PrivateKeyFilePassword: string option
            /// Name of the WiFi network
            [<Config.Form>]
            Ssid: string option
        }

    type Update'WifiWifiEnterpriseEapTls with
        static member New(?caCertificateFile: string, ?clientCertificateFile: string, ?privateKeyFile: string, ?privateKeyFilePassword: string, ?ssid: string) =
            {
                CaCertificateFile = caCertificateFile
                ClientCertificateFile = clientCertificateFile
                PrivateKeyFile = privateKeyFile
                PrivateKeyFilePassword = privateKeyFilePassword
                Ssid = ssid
            }

    type Update'WifiWifiPersonalPsk =
        {
            /// Password for connecting to the WiFi network
            [<Config.Form>]
            Password: string option
            /// Name of the WiFi network
            [<Config.Form>]
            Ssid: string option
        }

    type Update'WifiWifiPersonalPsk with
        static member New(?password: string, ?ssid: string) =
            {
                Password = password
                Ssid = ssid
            }

    type Update'WifiWifiType =
        | EnterpriseEapPeap
        | EnterpriseEapTls
        | PersonalPsk

    type Update'WifiWifi =
        {
            /// Credentials for a WPA-Enterprise WiFi network using the EAP-PEAP authentication method.
            [<Config.Form>]
            EnterpriseEapPeap: Update'WifiWifiEnterpriseEapPeap option
            /// Credentials for a WPA-Enterprise WiFi network using the EAP-TLS authentication method.
            [<Config.Form>]
            EnterpriseEapTls: Update'WifiWifiEnterpriseEapTls option
            /// Credentials for a WPA-Personal WiFi network.
            [<Config.Form>]
            PersonalPsk: Update'WifiWifiPersonalPsk option
            /// Security type of the WiFi network. Fill out the hash with the corresponding name to provide the set of credentials for this security type.
            [<Config.Form>]
            Type: Update'WifiWifiType option
        }

    type Update'WifiWifi with
        static member New(?enterpriseEapPeap: Update'WifiWifiEnterpriseEapPeap, ?enterpriseEapTls: Update'WifiWifiEnterpriseEapTls, ?personalPsk: Update'WifiWifiPersonalPsk, ?type': Update'WifiWifiType) =
            {
                EnterpriseEapPeap = enterpriseEapPeap
                EnterpriseEapTls = enterpriseEapTls
                PersonalPsk = personalPsk
                Type = type'
            }

    type UpdateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Configuration: string
            /// An object containing device type specific settings for BBPOS WisePad 3 readers.
            [<JsonPropertyName("bbpos_wisepad3"); Config.Form>]
            BbposWisepad3: Choice<Update'BbposWisepad3BbposWisePad3,string> option
            /// An object containing device type specific settings for BBPOS WisePOS E readers.
            [<Config.Form>]
            BbposWiseposE: Choice<Update'BbposWiseposEBbposWisePose,string> option
            /// Configuration for cellular connectivity.
            [<Config.Form>]
            Cellular: Choice<Update'CellularCellular,string> option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Name of the configuration
            [<Config.Form>]
            Name: string option
            /// Configurations for collecting transactions offline.
            [<Config.Form>]
            Offline: Choice<Update'OfflineOffline,string> option
            /// Configurations for reader security settings.
            [<Config.Form>]
            ReaderSecurity: Choice<Update'ReaderSecurityReaderSecurity,string> option
            /// Reboot time settings for readers. that support customized reboot time configuration.
            [<Config.Form>]
            RebootWindow: Choice<Update'RebootWindowRebootWindow,string> option
            /// An object containing device type specific settings for Stripe S700 readers.
            [<JsonPropertyName("stripe_s700"); Config.Form>]
            StripeS700: Choice<Update'StripeS700StripeS700,string> option
            /// An object containing device type specific settings for Stripe S710 readers.
            [<JsonPropertyName("stripe_s710"); Config.Form>]
            StripeS710: Choice<Update'StripeS710StripeS710,string> option
            /// An object containing device type specific settings for Stripe T600 readers.
            [<JsonPropertyName("stripe_t600"); Config.Form>]
            StripeT600: Choice<Update'StripeT600StripeT600,string> option
            /// Tipping configurations for readers that support on-reader tips.
            [<Config.Form>]
            Tipping: Choice<Update'TippingTipping,string> option
            /// An object containing device type specific settings for Verifone M425 readers.
            [<JsonPropertyName("verifone_m425"); Config.Form>]
            VerifoneM425: Choice<Update'VerifoneM425VerifoneM425,string> option
            /// An object containing device type specific settings for Verifone P400 readers.
            [<JsonPropertyName("verifone_p400"); Config.Form>]
            VerifoneP400: Choice<Update'VerifoneP400VerifoneP400,string> option
            /// An object containing device type specific settings for Verifone P630 readers.
            [<JsonPropertyName("verifone_p630"); Config.Form>]
            VerifoneP630: Choice<Update'VerifoneP630VerifoneP630,string> option
            /// An object containing device type specific settings for Verifone UX700 readers.
            [<JsonPropertyName("verifone_ux700"); Config.Form>]
            VerifoneUx700: Choice<Update'VerifoneUx700VerifoneUx700,string> option
            /// An object containing device type specific settings for Verifone V660p readers.
            [<JsonPropertyName("verifone_v660p"); Config.Form>]
            VerifoneV660p: Choice<Update'VerifoneV660pVerifoneV660p,string> option
            /// Configurations for connecting to a WiFi network.
            [<Config.Form>]
            Wifi: Choice<Update'WifiWifi,string> option
        }

    type UpdateOptions with
        static member New(configuration: string, ?bbposWisepad3: Choice<Update'BbposWisepad3BbposWisePad3,string>, ?bbposWiseposE: Choice<Update'BbposWiseposEBbposWisePose,string>, ?cellular: Choice<Update'CellularCellular,string>, ?expand: string list, ?name: string, ?offline: Choice<Update'OfflineOffline,string>, ?readerSecurity: Choice<Update'ReaderSecurityReaderSecurity,string>, ?rebootWindow: Choice<Update'RebootWindowRebootWindow,string>, ?stripeS700: Choice<Update'StripeS700StripeS700,string>, ?stripeS710: Choice<Update'StripeS710StripeS710,string>, ?stripeT600: Choice<Update'StripeT600StripeT600,string>, ?tipping: Choice<Update'TippingTipping,string>, ?verifoneM425: Choice<Update'VerifoneM425VerifoneM425,string>, ?verifoneP400: Choice<Update'VerifoneP400VerifoneP400,string>, ?verifoneP630: Choice<Update'VerifoneP630VerifoneP630,string>, ?verifoneUx700: Choice<Update'VerifoneUx700VerifoneUx700,string>, ?verifoneV660p: Choice<Update'VerifoneV660pVerifoneV660p,string>, ?wifi: Choice<Update'WifiWifi,string>) =
            {
                Configuration = configuration
                BbposWisepad3 = bbposWisepad3
                BbposWiseposE = bbposWiseposE
                Cellular = cellular
                Expand = expand
                Name = name
                Offline = offline
                ReaderSecurity = readerSecurity
                RebootWindow = rebootWindow
                StripeS700 = stripeS700
                StripeS710 = stripeS710
                StripeT600 = stripeT600
                Tipping = tipping
                VerifoneM425 = verifoneM425
                VerifoneP400 = verifoneP400
                VerifoneP630 = verifoneP630
                VerifoneUx700 = verifoneUx700
                VerifoneV660p = verifoneV660p
                Wifi = wifi
            }

    type DeleteOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Configuration: string
        }

    type DeleteOptions with
        static member New(configuration: string) =
            {
                Configuration = configuration
            }

    ///<p>Returns a list of <code>Configuration</code> objects.</p>
    let List settings (options: ListOptions) =
        let qs = [("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("is_account_default", options.IsAccountDefault |> box); ("limit", options.Limit |> box); ("starting_after", options.StartingAfter |> box)] |> Map.ofList
        $"/v1/terminal/configurations"
        |> RestApi.getAsync<StripeList<TerminalConfiguration>> settings qs

    ///<p>Creates a new <code>Configuration</code> object.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/terminal/configurations"
        |> RestApi.postAsync<_, TerminalConfiguration> settings (Map.empty) options

    ///<p>Retrieves a <code>Configuration</code> object.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/terminal/configurations/{options.Configuration}"
        |> RestApi.getAsync<TerminalConfiguration> settings qs

    ///<p>Updates a new <code>Configuration</code> object.</p>
    let Update settings (options: UpdateOptions) =
        $"/v1/terminal/configurations/{options.Configuration}"
        |> RestApi.postAsync<_, TerminalConfiguration> settings (Map.empty) options

    ///<p>Deletes a <code>Configuration</code> object.</p>
    let Delete settings (options: DeleteOptions) =
        $"/v1/terminal/configurations/{options.Configuration}"
        |> RestApi.deleteAsync<DeletedTerminalConfiguration> settings (Map.empty)

module TerminalConnectionTokens =

    type CreateOptions =
        {
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// The id of the location that this connection token is scoped to. If specified the connection token will only be usable with readers assigned to that location, otherwise the connection token will be usable with all readers. Note that location scoping only applies to internet-connected readers. For more details, see [the docs on scoping connection tokens](https://docs.stripe.com/terminal/fleet/locations-and-zones?dashboard-or-api=api#connection-tokens).
            [<Config.Form>]
            Location: string option
        }

    type CreateOptions with
        static member New(?expand: string list, ?location: string) =
            {
                Expand = expand
                Location = location
            }

    ///<p>To connect to a reader the Stripe Terminal SDK needs to retrieve a short-lived connection token from Stripe, proxied through your server. On your backend, add an endpoint that creates and returns a connection token.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/terminal/connection_tokens"
        |> RestApi.postAsync<_, TerminalConnectionToken> settings (Map.empty) options

module TerminalDeployPlans =

    type ListOptions =
        {
            /// The ID of DeviceDeployGroup that attaches with DeployPlans
            [<Config.Query>]
            DeviceDeployGroup: string option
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
            /// One or more current statuses of DeployPlans.
            [<Config.Query>]
            Status: string list option
        }

    type ListOptions with
        static member New(?deviceDeployGroup: string, ?endingBefore: string, ?expand: string list, ?limit: int, ?startingAfter: string, ?status: string list) =
            {
                DeviceDeployGroup = deviceDeployGroup
                EndingBefore = endingBefore
                Expand = expand
                Limit = limit
                StartingAfter = startingAfter
                Status = status
            }

    type Create'MandatoryUpdateConfigurationDeferred =
        {
            /// A timestamp (measured in seconds since the Unix epoch) representing when the updates should be enforced.
            [<Config.Form>]
            MandatoryAt: DateTime option
        }

    type Create'MandatoryUpdateConfigurationDeferred with
        static member New(?mandatoryAt: DateTime) =
            {
                MandatoryAt = mandatoryAt
            }

    type Create'MandatoryUpdateConfigurationType =
        | Deferred
        | Immediate
        | Never

    type Create'MandatoryUpdateConfiguration =
        {
            /// Configuration for updates that become mandatory at a specified future time.
            [<Config.Form>]
            Deferred: Create'MandatoryUpdateConfigurationDeferred option
            /// Configuration for updates that become mandatory immediately.
            [<Config.Form>]
            Immediate: string option
            /// Configuration for updates that never become mandatory.
            [<Config.Form>]
            Never: string option
            /// The type of mandatory update configuration.
            [<Config.Form>]
            Type: Create'MandatoryUpdateConfigurationType option
        }

    type Create'MandatoryUpdateConfiguration with
        static member New(?deferred: Create'MandatoryUpdateConfigurationDeferred, ?immediate: string, ?never: string, ?type': Create'MandatoryUpdateConfigurationType) =
            {
                Deferred = deferred
                Immediate = immediate
                Never = never
                Type = type'
            }

    type Create'PreferredDeviceAssetsAndroidApk =
        {
            /// ID of the DeviceAsset for the app that launches automatically when the device starts
            [<Config.Form>]
            DefaultLaunchApp: string option
        }

    type Create'PreferredDeviceAssetsAndroidApk with
        static member New(?defaultLaunchApp: string) =
            {
                DefaultLaunchApp = defaultLaunchApp
            }

    type Create'PreferredDeviceAssets =
        {
            /// Preferred Android APK device assets
            [<Config.Form>]
            AndroidApk: Create'PreferredDeviceAssetsAndroidApk option
        }

    type Create'PreferredDeviceAssets with
        static member New(?androidApk: Create'PreferredDeviceAssetsAndroidApk) =
            {
                AndroidApk = androidApk
            }

    type CreateOptions =
        {
            /// Detailed explanation about changes introduced in the deploy plan
            [<Config.Form>]
            Description: string option
            /// A list of IDs of DeviceAssetVersion objects to install.
            [<Config.Form>]
            DeviceAssetVersionsToInstall: string list option
            /// A list of IDs of DeviceAsset objects to uninstall. Any version of this asset will be uninstalled.
            [<Config.Form>]
            DeviceAssetsToUninstall: string list option
            /// The ID of DeviceDeployGroup to deploy asset versions to
            [<Config.Form>]
            DeviceDeployGroup: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// An object representing when updates should be enforced. Set `type` to `immediate`, `deferred`, or `never`.
            [<Config.Form>]
            MandatoryUpdateConfiguration: Create'MandatoryUpdateConfiguration
            /// Brief explanation about changes introduced in the deploy plan
            [<Config.Form>]
            Name: string option
            /// Preferred device assets to use for the deployment
            [<Config.Form>]
            PreferredDeviceAssets: Create'PreferredDeviceAssets option
            /// Percentages that deploy plan should go through during rollout
            [<Config.Form>]
            RolloutPercentages: int list option
        }

    type CreateOptions with
        static member New(deviceDeployGroup: string, mandatoryUpdateConfiguration: Create'MandatoryUpdateConfiguration, ?description: string, ?deviceAssetVersionsToInstall: string list, ?deviceAssetsToUninstall: string list, ?expand: string list, ?name: string, ?preferredDeviceAssets: Create'PreferredDeviceAssets, ?rolloutPercentages: int list) =
            {
                DeviceDeployGroup = deviceDeployGroup
                MandatoryUpdateConfiguration = mandatoryUpdateConfiguration
                Description = description
                DeviceAssetVersionsToInstall = deviceAssetVersionsToInstall
                DeviceAssetsToUninstall = deviceAssetsToUninstall
                Expand = expand
                Name = name
                PreferredDeviceAssets = preferredDeviceAssets
                RolloutPercentages = rolloutPercentages
            }

    type RetrieveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeployPlan: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
        }

    type RetrieveOptions with
        static member New(deployPlan: string, ?expand: string list) =
            {
                DeployPlan = deployPlan
                Expand = expand
            }

    ///<p>Returns a list of <code>DeployPlan</code> objects.</p>
    let List settings (options: ListOptions) =
        let qs = [("device_deploy_group", options.DeviceDeployGroup |> box); ("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("limit", options.Limit |> box); ("starting_after", options.StartingAfter |> box); ("status", options.Status |> box)] |> Map.ofList
        $"/v1/terminal/deploy_plans"
        |> RestApi.getAsync<StripeList<TerminalDeployPlan>> settings qs

    ///<p>Creates a new <code>DeployPlan</code> object.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/terminal/deploy_plans"
        |> RestApi.postAsync<_, TerminalDeployPlan> settings (Map.empty) options

    ///<p>Retrieve a <code>DeployPlan</code> object.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/terminal/deploy_plans/{options.DeployPlan}"
        |> RestApi.getAsync<TerminalDeployPlan> settings qs

module TerminalDeployPlansActivate =

    type ActivateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeployPlan: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type ActivateOptions with
        static member New(deployPlan: string, ?expand: string list) =
            {
                DeployPlan = deployPlan
                Expand = expand
            }

    ///<p>Moving <code>DeployPlan</code> to activated state.</p>
    let Activate settings (options: ActivateOptions) =
        $"/v1/terminal/deploy_plans/{options.DeployPlan}/activate"
        |> RestApi.postAsync<_, TerminalDeployPlan> settings (Map.empty) options

module TerminalDeployPlansAdvance =

    type AdvanceOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeployPlan: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Rollout percentage to which the deploy plan should advance.
            [<Config.Form>]
            TargetRolloutPercentage: int
        }

    type AdvanceOptions with
        static member New(deployPlan: string, targetRolloutPercentage: int, ?expand: string list) =
            {
                DeployPlan = deployPlan
                TargetRolloutPercentage = targetRolloutPercentage
                Expand = expand
            }

    ///<p>Advancing progress <code>DeployPlan</code> object to next rollout stage.</p>
    let Advance settings (options: AdvanceOptions) =
        $"/v1/terminal/deploy_plans/{options.DeployPlan}/advance"
        |> RestApi.postAsync<_, TerminalDeployPlan> settings (Map.empty) options

module TerminalDeployPlansPause =

    type PauseOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeployPlan: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type PauseOptions with
        static member New(deployPlan: string, ?expand: string list) =
            {
                DeployPlan = deployPlan
                Expand = expand
            }

    ///<p>Moving <code>DeployPlan</code> to paused state.</p>
    let Pause settings (options: PauseOptions) =
        $"/v1/terminal/deploy_plans/{options.DeployPlan}/pause"
        |> RestApi.postAsync<_, TerminalDeployPlan> settings (Map.empty) options

module TerminalDeviceAssetVersions =

    type ListOptions =
        {
            /// ID of this object's DeviceAsset
            [<Config.Query>]
            DeviceAsset: string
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
        static member New(deviceAsset: string, ?endingBefore: string, ?expand: string list, ?limit: int, ?startingAfter: string) =
            {
                DeviceAsset = deviceAsset
                EndingBefore = endingBefore
                Expand = expand
                Limit = limit
                StartingAfter = startingAfter
            }

    type Create'AppReview =
        {
            /// Optional instructions and test credentials for the app reviewer to complete review
            [<Config.Form>]
            Instructions: Choice<string,string> option
        }

    type Create'AppReview with
        static member New(?instructions: Choice<string,string>) =
            {
                Instructions = instructions
            }

    type Create'CompatibleDeviceTypes =
        | [<JsonPropertyName("stripe_s700")>] StripeS700
        | [<JsonPropertyName("stripe_s700_devkit")>] StripeS700Devkit
        | [<JsonPropertyName("stripe_s710")>] StripeS710
        | [<JsonPropertyName("stripe_s710_devkit")>] StripeS710Devkit
        | [<JsonPropertyName("stripe_t600")>] StripeT600
        | [<JsonPropertyName("stripe_t600_devkit")>] StripeT600Devkit
        | [<JsonPropertyName("verifone_ux700")>] VerifoneUx700
        | [<JsonPropertyName("verifone_ux700_devkit")>] VerifoneUx700Devkit
        | [<JsonPropertyName("verifone_v660p")>] VerifoneV660p
        | [<JsonPropertyName("verifone_v660p_devkit")>] VerifoneV660pDevkit

    type CreateOptions =
        {
            /// Field that contains app review related data
            [<Config.Form>]
            AppReview: Create'AppReview option
            /// List of compatible device types for this object
            [<Config.Form>]
            CompatibleDeviceTypes: Create'CompatibleDeviceTypes list
            /// ID of this object's DeviceAsset
            [<Config.Form>]
            DeviceAsset: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// ID of File object used to create this object
            [<Config.Form>]
            File: string
        }

    type CreateOptions with
        static member New(compatibleDeviceTypes: Create'CompatibleDeviceTypes list, deviceAsset: string, file: string, ?appReview: Create'AppReview, ?expand: string list) =
            {
                CompatibleDeviceTypes = compatibleDeviceTypes
                DeviceAsset = deviceAsset
                File = file
                AppReview = appReview
                Expand = expand
            }

    type RetrieveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceAssetVersion: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
        }

    type RetrieveOptions with
        static member New(deviceAssetVersion: string, ?expand: string list) =
            {
                DeviceAssetVersion = deviceAssetVersion
                Expand = expand
            }

    type Update'AppReview =
        {
            /// Optional instructions and test credentials for the app reviewer to complete review
            [<Config.Form>]
            Instructions: Choice<string,string> option
        }

    type Update'AppReview with
        static member New(?instructions: Choice<string,string>) =
            {
                Instructions = instructions
            }

    type UpdateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceAssetVersion: string
            /// Field that contains app review related data
            [<Config.Form>]
            AppReview: Update'AppReview option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type UpdateOptions with
        static member New(deviceAssetVersion: string, ?appReview: Update'AppReview, ?expand: string list) =
            {
                DeviceAssetVersion = deviceAssetVersion
                AppReview = appReview
                Expand = expand
            }

    ///<p>Returns a list of <code>DeviceAssetVersion</code> objects.</p>
    let List settings (options: ListOptions) =
        let qs = [("device_asset", options.DeviceAsset |> box); ("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("limit", options.Limit |> box); ("starting_after", options.StartingAfter |> box)] |> Map.ofList
        $"/v1/terminal/device_asset_versions"
        |> RestApi.getAsync<StripeList<TerminalDeviceAssetVersion>> settings qs

    ///<p>Creates a new <code>DeviceAssetVersion</code> object.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/terminal/device_asset_versions"
        |> RestApi.postAsync<_, TerminalDeviceAssetVersion> settings (Map.empty) options

    ///<p>Retrieve a <code>DeviceAssetVersion</code> object.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/terminal/device_asset_versions/{options.DeviceAssetVersion}"
        |> RestApi.getAsync<TerminalDeviceAssetVersion> settings qs

    ///<p>Update a <code>DeviceAssetVersion</code> object.</p>
    let Update settings (options: UpdateOptions) =
        $"/v1/terminal/device_asset_versions/{options.DeviceAssetVersion}"
        |> RestApi.postAsync<_, TerminalDeviceAssetVersion> settings (Map.empty) options

module TerminalDeviceAssetVersionsArchive =

    type ArchiveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceAssetVersion: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type ArchiveOptions with
        static member New(deviceAssetVersion: string, ?expand: string list) =
            {
                DeviceAssetVersion = deviceAssetVersion
                Expand = expand
            }

    ///<p>Archives a <code>DeviceAssetVersion</code> object.</p>
    let Archive settings (options: ArchiveOptions) =
        $"/v1/terminal/device_asset_versions/{options.DeviceAssetVersion}/archive"
        |> RestApi.postAsync<_, TerminalDeviceAssetVersion> settings (Map.empty) options

module TerminalDeviceAssetVersionsUnarchive =

    type UnarchiveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceAssetVersion: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type UnarchiveOptions with
        static member New(deviceAssetVersion: string, ?expand: string list) =
            {
                DeviceAssetVersion = deviceAssetVersion
                Expand = expand
            }

    ///<p>Unarchives a <code>DeviceAssetVersion</code> object.</p>
    let Unarchive settings (options: UnarchiveOptions) =
        $"/v1/terminal/device_asset_versions/{options.DeviceAssetVersion}/unarchive"
        |> RestApi.postAsync<_, TerminalDeviceAssetVersion> settings (Map.empty) options

module TerminalDeviceAssets =

    type ListOptions =
        {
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
            /// The type of DeviceAssets to list
            [<Config.Query>]
            Type: string option
        }

    type ListOptions with
        static member New(?endingBefore: string, ?expand: string list, ?limit: int, ?startingAfter: string, ?type': string) =
            {
                EndingBefore = endingBefore
                Expand = expand
                Limit = limit
                StartingAfter = startingAfter
                Type = type'
            }

    type Create'AndroidApk =
        {
            /// The app's Android application ID. Must contain at least two dot-separated segments, each starting with an ASCII letter and containing only ASCII letters, digits, or underscores. Must be 95 characters or fewer.
            [<Config.Form>]
            PackageName: string option
        }

    type Create'AndroidApk with
        static member New(?packageName: string) =
            {
                PackageName = packageName
            }

    type Create'Type = | AndroidApk

    type CreateOptions =
        {
            /// Metadata about the DeviceAsset if the type is android_apk
            [<Config.Form>]
            AndroidApk: Create'AndroidApk option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Name of this DeviceAsset
            [<Config.Form>]
            Name: string
            /// Type of this DeviceAsset
            [<Config.Form>]
            Type: Create'Type
        }

    type CreateOptions with
        static member New(name: string, type': Create'Type, ?androidApk: Create'AndroidApk, ?expand: string list) =
            {
                Name = name
                Type = type'
                AndroidApk = androidApk
                Expand = expand
            }

    type RetrieveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceAsset: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
        }

    type RetrieveOptions with
        static member New(deviceAsset: string, ?expand: string list) =
            {
                DeviceAsset = deviceAsset
                Expand = expand
            }

    ///<p>Returns a list of <code>DeviceAsset</code> objects.</p>
    let List settings (options: ListOptions) =
        let qs = [("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("limit", options.Limit |> box); ("starting_after", options.StartingAfter |> box); ("type", options.Type |> box)] |> Map.ofList
        $"/v1/terminal/device_assets"
        |> RestApi.getAsync<StripeList<TerminalDeviceAsset>> settings qs

    ///<p>Creates a new <code>DeviceAsset</code> object.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/terminal/device_assets"
        |> RestApi.postAsync<_, TerminalDeviceAsset> settings (Map.empty) options

    ///<p>Retrieve a <code>DeviceAsset</code> object.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/terminal/device_assets/{options.DeviceAsset}"
        |> RestApi.getAsync<TerminalDeviceAsset> settings qs

module TerminalDeviceAssetsArchive =

    type ArchiveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceAsset: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type ArchiveOptions with
        static member New(deviceAsset: string, ?expand: string list) =
            {
                DeviceAsset = deviceAsset
                Expand = expand
            }

    ///<p>Archives a <code>DeviceAsset</code> object.</p>
    let Archive settings (options: ArchiveOptions) =
        $"/v1/terminal/device_assets/{options.DeviceAsset}/archive"
        |> RestApi.postAsync<_, TerminalDeviceAsset> settings (Map.empty) options

module TerminalDeviceAssetsUnarchive =

    type UnarchiveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceAsset: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type UnarchiveOptions with
        static member New(deviceAsset: string, ?expand: string list) =
            {
                DeviceAsset = deviceAsset
                Expand = expand
            }

    ///<p>Unarchives a <code>DeviceAsset</code> object.</p>
    let Unarchive settings (options: UnarchiveOptions) =
        $"/v1/terminal/device_assets/{options.DeviceAsset}/unarchive"
        |> RestApi.postAsync<_, TerminalDeviceAsset> settings (Map.empty) options

module TerminalDeviceDeployGroups =

    type ListOptions =
        {
            /// Device type that maps to a deploy group
            [<Config.Query>]
            DeviceType: string option
            /// A cursor for use in pagination. `ending_before` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, starting with `obj_bar`, your subsequent call can include `ending_before=obj_bar` in order to fetch the previous page of the list.
            [<Config.Query>]
            EndingBefore: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// Whether or not to return default device deploy groups
            [<Config.Query>]
            IsDefault: bool option
            /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the default is 10.
            [<Config.Query>]
            Limit: int option
            /// A cursor for use in pagination. `starting_after` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, ending with `obj_foo`, your subsequent call can include `starting_after=obj_foo` in order to fetch the next page of the list.
            [<Config.Query>]
            StartingAfter: string option
        }

    type ListOptions with
        static member New(?deviceType: string, ?endingBefore: string, ?expand: string list, ?isDefault: bool, ?limit: int, ?startingAfter: string) =
            {
                DeviceType = deviceType
                EndingBefore = endingBefore
                Expand = expand
                IsDefault = isDefault
                Limit = limit
                StartingAfter = startingAfter
            }

    type Create'CompatibleDeviceTypes =
        | [<JsonPropertyName("stripe_s700")>] StripeS700
        | [<JsonPropertyName("stripe_s700_devkit")>] StripeS700Devkit
        | [<JsonPropertyName("stripe_s710")>] StripeS710
        | [<JsonPropertyName("stripe_s710_devkit")>] StripeS710Devkit
        | [<JsonPropertyName("stripe_t600")>] StripeT600
        | [<JsonPropertyName("stripe_t600_devkit")>] StripeT600Devkit
        | [<JsonPropertyName("verifone_ux700")>] VerifoneUx700
        | [<JsonPropertyName("verifone_ux700_devkit")>] VerifoneUx700Devkit
        | [<JsonPropertyName("verifone_v660p")>] VerifoneV660p
        | [<JsonPropertyName("verifone_v660p_devkit")>] VerifoneV660pDevkit

    type CreateOptions =
        {
            /// List of compatible device types for this device deploy group.
            [<Config.Form>]
            CompatibleDeviceTypes: Create'CompatibleDeviceTypes list
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Whether or not this is the default device deploy group.
            [<Config.Form>]
            IsDefault: bool option
            /// Name of the device deploy group.
            [<Config.Form>]
            Name: string
        }

    type CreateOptions with
        static member New(compatibleDeviceTypes: Create'CompatibleDeviceTypes list, name: string, ?expand: string list, ?isDefault: bool) =
            {
                CompatibleDeviceTypes = compatibleDeviceTypes
                Name = name
                Expand = expand
                IsDefault = isDefault
            }

    type RetrieveOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceDeployGroup: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
        }

    type RetrieveOptions with
        static member New(deviceDeployGroup: string, ?expand: string list) =
            {
                DeviceDeployGroup = deviceDeployGroup
                Expand = expand
            }

    type Update'CompatibleDeviceTypes =
        | [<JsonPropertyName("stripe_s700")>] StripeS700
        | [<JsonPropertyName("stripe_s700_devkit")>] StripeS700Devkit
        | [<JsonPropertyName("stripe_s710")>] StripeS710
        | [<JsonPropertyName("stripe_s710_devkit")>] StripeS710Devkit
        | [<JsonPropertyName("stripe_t600")>] StripeT600
        | [<JsonPropertyName("stripe_t600_devkit")>] StripeT600Devkit
        | [<JsonPropertyName("verifone_ux700")>] VerifoneUx700
        | [<JsonPropertyName("verifone_ux700_devkit")>] VerifoneUx700Devkit
        | [<JsonPropertyName("verifone_v660p")>] VerifoneV660p
        | [<JsonPropertyName("verifone_v660p_devkit")>] VerifoneV660pDevkit

    type UpdateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceDeployGroup: string
            /// List of compatible device types for this device deploy group.
            [<Config.Form>]
            CompatibleDeviceTypes: Update'CompatibleDeviceTypes list option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Name of the device deploy group.
            [<Config.Form>]
            Name: string option
        }

    type UpdateOptions with
        static member New(deviceDeployGroup: string, ?compatibleDeviceTypes: Update'CompatibleDeviceTypes list, ?expand: string list, ?name: string) =
            {
                DeviceDeployGroup = deviceDeployGroup
                CompatibleDeviceTypes = compatibleDeviceTypes
                Expand = expand
                Name = name
            }

    type DeleteOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            DeviceDeployGroup: string
        }

    type DeleteOptions with
        static member New(deviceDeployGroup: string) =
            {
                DeviceDeployGroup = deviceDeployGroup
            }

    ///<p>Returns a list of <code>DeviceDeployGroup</code> objects.</p>
    let List settings (options: ListOptions) =
        let qs = [("device_type", options.DeviceType |> box); ("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("is_default", options.IsDefault |> box); ("limit", options.Limit |> box); ("starting_after", options.StartingAfter |> box)] |> Map.ofList
        $"/v1/terminal/device_deploy_groups"
        |> RestApi.getAsync<StripeList<TerminalDeviceDeployGroup>> settings qs

    ///<p>Creates a new <code>DeviceDeployGroup</code> object.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/terminal/device_deploy_groups"
        |> RestApi.postAsync<_, TerminalDeviceDeployGroup> settings (Map.empty) options

    ///<p>Retrieves a <code>DeviceDeployGroup</code> object.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/terminal/device_deploy_groups/{options.DeviceDeployGroup}"
        |> RestApi.getAsync<TerminalDeviceDeployGroup> settings qs

    ///<p>Updates a new <code>DeviceDeployGroup</code> object.</p>
    let Update settings (options: UpdateOptions) =
        $"/v1/terminal/device_deploy_groups/{options.DeviceDeployGroup}"
        |> RestApi.postAsync<_, TerminalDeviceDeployGroup> settings (Map.empty) options

    ///<p>Deletes a <code>DeviceDeployGroup</code> object. Remove all location assignments from the deploy group before deleting it.</p>
    let Delete settings (options: DeleteOptions) =
        $"/v1/terminal/device_deploy_groups/{options.DeviceDeployGroup}"
        |> RestApi.deleteAsync<DeletedTerminalDeviceDeployGroup> settings (Map.empty)

module TerminalLocations =

    type ListOptions =
        {
            /// If present, filter locations by DeviceDeployGroup ID.
            [<Config.Query>]
            DeviceDeployGroup: string option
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
        static member New(?deviceDeployGroup: string, ?endingBefore: string, ?expand: string list, ?limit: int, ?startingAfter: string) =
            {
                DeviceDeployGroup = deviceDeployGroup
                EndingBefore = endingBefore
                Expand = expand
                Limit = limit
                StartingAfter = startingAfter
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

    type CreateOptions =
        {
            /// The full address of the location.
            [<Config.Form>]
            Address: Create'Address option
            /// The Kana variation of the full address of the location (Japan only).
            [<Config.Form>]
            AddressKana: Create'AddressKana option
            /// The Kanji variation of the full address of the location (Japan only).
            [<Config.Form>]
            AddressKanji: Create'AddressKanji option
            /// The ID of a configuration that will be used to customize all readers in this location.
            [<Config.Form>]
            ConfigurationOverrides: string option
            /// A name for the location. Maximum length is 1000 characters.
            [<Config.Form>]
            DisplayName: string option
            /// The Kana variation of the name for the location (Japan only). Maximum length is 1000 characters.
            [<Config.Form>]
            DisplayNameKana: string option
            /// The Kanji variation of the name for the location (Japan only). Maximum length is 1000 characters.
            [<Config.Form>]
            DisplayNameKanji: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// The phone number for the location.
            [<Config.Form>]
            Phone: string option
        }

    type CreateOptions with
        static member New(?address: Create'Address, ?addressKana: Create'AddressKana, ?addressKanji: Create'AddressKanji, ?configurationOverrides: string, ?displayName: string, ?displayNameKana: string, ?displayNameKanji: string, ?expand: string list, ?metadata: Map<string, string>, ?phone: string) =
            {
                Address = address
                AddressKana = addressKana
                AddressKanji = addressKanji
                ConfigurationOverrides = configurationOverrides
                DisplayName = displayName
                DisplayNameKana = displayNameKana
                DisplayNameKanji = displayNameKanji
                Expand = expand
                Metadata = metadata
                Phone = phone
            }

    type RetrieveOptions =
        {
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// Unique identifier for the object.
            [<Config.Path>]
            Location: string
        }

    type RetrieveOptions with
        static member New(location: string, ?expand: string list) =
            {
                Location = location
                Expand = expand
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

    type UpdateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Location: string
            /// The full address of the location. You can't change the location's `country`. If you need to modify the `country` field, create a new `Location` object and re-register any existing readers to that location.
            [<Config.Form>]
            Address: Update'Address option
            /// The Kana variation of the full address of the location (Japan only).
            [<Config.Form>]
            AddressKana: Update'AddressKana option
            /// The Kanji variation of the full address of the location (Japan only).
            [<Config.Form>]
            AddressKanji: Update'AddressKanji option
            /// The ID of a configuration that will be used to customize all readers in this location.
            [<Config.Form>]
            ConfigurationOverrides: Choice<string,string> option
            /// An array of device deploy groups.
            [<Config.Form>]
            DeviceDeployGroups: Choice<string list,string> option
            /// A name for the location.
            [<Config.Form>]
            DisplayName: Choice<string,string> option
            /// The Kana variation of the name for the location (Japan only).
            [<Config.Form>]
            DisplayNameKana: Choice<string,string> option
            /// The Kanji variation of the name for the location (Japan only).
            [<Config.Form>]
            DisplayNameKanji: Choice<string,string> option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// The phone number for the location.
            [<Config.Form>]
            Phone: Choice<string,string> option
        }

    type UpdateOptions with
        static member New(location: string, ?address: Update'Address, ?addressKana: Update'AddressKana, ?addressKanji: Update'AddressKanji, ?configurationOverrides: Choice<string,string>, ?deviceDeployGroups: Choice<string list,string>, ?displayName: Choice<string,string>, ?displayNameKana: Choice<string,string>, ?displayNameKanji: Choice<string,string>, ?expand: string list, ?metadata: Map<string, string>, ?phone: Choice<string,string>) =
            {
                Location = location
                Address = address
                AddressKana = addressKana
                AddressKanji = addressKanji
                ConfigurationOverrides = configurationOverrides
                DeviceDeployGroups = deviceDeployGroups
                DisplayName = displayName
                DisplayNameKana = displayNameKana
                DisplayNameKanji = displayNameKanji
                Expand = expand
                Metadata = metadata
                Phone = phone
            }

    type DeleteOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Location: string
        }

    type DeleteOptions with
        static member New(location: string) =
            {
                Location = location
            }

    ///<p>Returns a list of <code>Location</code> objects.</p>
    let List settings (options: ListOptions) =
        let qs = [("device_deploy_group", options.DeviceDeployGroup |> box); ("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("limit", options.Limit |> box); ("starting_after", options.StartingAfter |> box)] |> Map.ofList
        $"/v1/terminal/locations"
        |> RestApi.getAsync<StripeList<TerminalLocation>> settings qs

    ///<p>Creates a new <code>Location</code> object.
    ///For further details, including which address fields are required in each country, see the <a href="/docs/terminal/fleet/locations">Manage locations</a> guide.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/terminal/locations"
        |> RestApi.postAsync<_, TerminalLocation> settings (Map.empty) options

    ///<p>Retrieves a <code>Location</code> object.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/terminal/locations/{options.Location}"
        |> RestApi.getAsync<TerminalLocation> settings qs

    ///<p>Updates a <code>Location</code> object by setting the values of the parameters passed. Any parameters not provided will be left unchanged.</p>
    let Update settings (options: UpdateOptions) =
        $"/v1/terminal/locations/{options.Location}"
        |> RestApi.postAsync<_, TerminalLocation> settings (Map.empty) options

    ///<p>Deletes a <code>Location</code> object.</p>
    let Delete settings (options: DeleteOptions) =
        $"/v1/terminal/locations/{options.Location}"
        |> RestApi.deleteAsync<DeletedTerminalLocation> settings (Map.empty)

module TerminalOnboardingLinks =

    type Create'LinkOptionsAppleTermsAndConditions =
        {
            /// Whether the link should also support users relinking their Apple account.
            [<Config.Form>]
            AllowRelinking: bool option
            /// The business name of the merchant accepting Apple's Terms and Conditions.
            [<Config.Form>]
            MerchantDisplayName: string option
        }

    type Create'LinkOptionsAppleTermsAndConditions with
        static member New(?allowRelinking: bool, ?merchantDisplayName: string) =
            {
                AllowRelinking = allowRelinking
                MerchantDisplayName = merchantDisplayName
            }

    type Create'LinkOptions =
        {
            /// The options associated with the Apple Terms and Conditions link type.
            [<Config.Form>]
            AppleTermsAndConditions: Create'LinkOptionsAppleTermsAndConditions option
        }

    type Create'LinkOptions with
        static member New(?appleTermsAndConditions: Create'LinkOptionsAppleTermsAndConditions) =
            {
                AppleTermsAndConditions = appleTermsAndConditions
            }

    type Create'LinkType = | AppleTermsAndConditions

    type CreateOptions =
        {
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Specific fields needed to generate the desired link type.
            [<Config.Form>]
            LinkOptions: Create'LinkOptions
            /// The type of link being generated.
            [<Config.Form>]
            LinkType: Create'LinkType
            /// Stripe account ID to generate the link for.
            [<Config.Form>]
            OnBehalfOf: string option
        }

    type CreateOptions with
        static member New(linkOptions: Create'LinkOptions, linkType: Create'LinkType, ?expand: string list, ?onBehalfOf: string) =
            {
                LinkOptions = linkOptions
                LinkType = linkType
                Expand = expand
                OnBehalfOf = onBehalfOf
            }

    ///<p>Creates a new <code>OnboardingLink</code> object that contains a redirect_url used for onboarding onto Tap to Pay on iPhone.
    ///The returned URL expires 30 minutes after creation.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/terminal/onboarding_links"
        |> RestApi.postAsync<_, TerminalOnboardingLink> settings (Map.empty) options

module TerminalReaders =

    type ListOptions =
        {
            /// Filters readers by deployment details
            [<Config.Query>]
            DeploymentDetails: Map<string, string> option
            /// Filters readers by device deploy group
            [<Config.Query>]
            DeviceDeployGroup: string option
            /// Filters readers by device type
            [<Config.Query>]
            DeviceType: string option
            /// A cursor for use in pagination. `ending_before` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, starting with `obj_bar`, your subsequent call can include `ending_before=obj_bar` in order to fetch the previous page of the list.
            [<Config.Query>]
            EndingBefore: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the default is 10.
            [<Config.Query>]
            Limit: int option
            /// A location ID to filter the response list to only readers at the specific location
            [<Config.Query>]
            Location: string option
            /// Filters readers by serial number
            [<Config.Query>]
            SerialNumber: string option
            /// A cursor for use in pagination. `starting_after` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, ending with `obj_foo`, your subsequent call can include `starting_after=obj_foo` in order to fetch the next page of the list.
            [<Config.Query>]
            StartingAfter: string option
            /// A status filter to filter readers to only offline or online readers
            [<Config.Query>]
            Status: string option
        }

    type ListOptions with
        static member New(?deploymentDetails: Map<string, string>, ?deviceDeployGroup: string, ?deviceType: string, ?endingBefore: string, ?expand: string list, ?limit: int, ?location: string, ?serialNumber: string, ?startingAfter: string, ?status: string) =
            {
                DeploymentDetails = deploymentDetails
                DeviceDeployGroup = deviceDeployGroup
                DeviceType = deviceType
                EndingBefore = endingBefore
                Expand = expand
                Limit = limit
                Location = location
                SerialNumber = serialNumber
                StartingAfter = startingAfter
                Status = status
            }

    type CreateOptions =
        {
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Custom label given to the reader for easier identification. If no label is specified, the registration code will be used.
            [<Config.Form>]
            Label: string option
            /// The location to assign the reader to.
            [<Config.Form>]
            Location: string option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// A code generated by the reader used for registering to an account.
            [<Config.Form>]
            RegistrationCode: string
        }

    type CreateOptions with
        static member New(registrationCode: string, ?expand: string list, ?label: string, ?location: string, ?metadata: Map<string, string>) =
            {
                RegistrationCode = registrationCode
                Expand = expand
                Label = label
                Location = location
                Metadata = metadata
            }

    type RetrieveOptions =
        {
            /// Specifies which fields in the response should be expanded.
            [<Config.Query>]
            Expand: string list option
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
        }

    type RetrieveOptions with
        static member New(reader: string, ?expand: string list) =
            {
                Reader = reader
                Expand = expand
            }

    type UpdateOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// The new label of the reader.
            [<Config.Form>]
            Label: Choice<string,string> option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
        }

    type UpdateOptions with
        static member New(reader: string, ?expand: string list, ?label: Choice<string,string>, ?metadata: Map<string, string>) =
            {
                Reader = reader
                Expand = expand
                Label = label
                Metadata = metadata
            }

    type DeleteOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
        }

    type DeleteOptions with
        static member New(reader: string) =
            {
                Reader = reader
            }

    ///<p>Returns a list of <code>Reader</code> objects.</p>
    let List settings (options: ListOptions) =
        let qs = [("deployment_details", options.DeploymentDetails |> box); ("device_deploy_group", options.DeviceDeployGroup |> box); ("device_type", options.DeviceType |> box); ("ending_before", options.EndingBefore |> box); ("expand", options.Expand |> box); ("limit", options.Limit |> box); ("location", options.Location |> box); ("serial_number", options.SerialNumber |> box); ("starting_after", options.StartingAfter |> box); ("status", options.Status |> box)] |> Map.ofList
        $"/v1/terminal/readers"
        |> RestApi.getAsync<StripeList<TerminalReader>> settings qs

    ///<p>Creates a new <code>Reader</code> object.</p>
    let Create settings (options: CreateOptions) =
        $"/v1/terminal/readers"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

    ///<p>Retrieves a <code>Reader</code> object.</p>
    let Retrieve settings (options: RetrieveOptions) =
        let qs = [("expand", options.Expand |> box)] |> Map.ofList
        $"/v1/terminal/readers/{options.Reader}"
        |> RestApi.getAsync<TerminalReader> settings qs

    ///<p>Updates a <code>Reader</code> object by setting the values of the parameters passed. Any parameters not provided will be left unchanged.</p>
    let Update settings (options: UpdateOptions) =
        $"/v1/terminal/readers/{options.Reader}"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

    ///<p>Deletes a <code>Reader</code> object.</p>
    let Delete settings (options: DeleteOptions) =
        $"/v1/terminal/readers/{options.Reader}"
        |> RestApi.deleteAsync<DeletedTerminalReader> settings (Map.empty)

module TerminalReadersCancelAction =

    type CancelActionOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
        }

    type CancelActionOptions with
        static member New(reader: string, ?expand: string list) =
            {
                Reader = reader
                Expand = expand
            }

    ///<p>Cancels the current reader action. See <a href="/docs/terminal/payments/collect-card-payment?terminal-sdk-platform=server-driven#programmatic-cancellation">Programmatic Cancellation</a> for more details.</p>
    let CancelAction settings (options: CancelActionOptions) =
        $"/v1/terminal/readers/{options.Reader}/cancel_action"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

module TerminalReadersCollectInputs =

    type CollectInputs'InputsCustomText =
        {
            /// The description which will be displayed when collecting this input
            [<Config.Form>]
            Description: string option
            /// Custom text for the skip button. Maximum 14 characters.
            [<Config.Form>]
            SkipButton: string option
            /// Custom text for the submit button. Maximum 30 characters.
            [<Config.Form>]
            SubmitButton: string option
            /// The title which will be displayed when collecting this input
            [<Config.Form>]
            Title: string option
        }

    type CollectInputs'InputsCustomText with
        static member New(?description: string, ?skipButton: string, ?submitButton: string, ?title: string) =
            {
                Description = description
                SkipButton = skipButton
                SubmitButton = submitButton
                Title = title
            }

    type CollectInputs'InputsSelectionChoicesStyle =
        | Primary
        | Secondary

    type CollectInputs'InputsSelectionChoices =
        {
            /// The unique identifier for this choice
            [<Config.Form>]
            Id: string option
            /// The style of the button which will be shown for this choice. Can be `primary` or `secondary`.
            [<Config.Form>]
            Style: CollectInputs'InputsSelectionChoicesStyle option
            /// The text which will be shown on the button for this choice
            [<Config.Form>]
            Text: string option
        }

    type CollectInputs'InputsSelectionChoices with
        static member New(?id: string, ?style: CollectInputs'InputsSelectionChoicesStyle, ?text: string) =
            {
                Id = id
                Style = style
                Text = text
            }

    type CollectInputs'InputsSelection =
        {
            /// List of choices for the `selection` input
            [<Config.Form>]
            Choices: CollectInputs'InputsSelectionChoices list option
        }

    type CollectInputs'InputsSelection with
        static member New(?choices: CollectInputs'InputsSelectionChoices list) =
            {
                Choices = choices
            }

    type CollectInputs'InputsTogglesDefaultValue =
        | Disabled
        | Enabled

    type CollectInputs'InputsToggles =
        {
            /// The default value of the toggle. Can be `enabled` or `disabled`.
            [<Config.Form>]
            DefaultValue: CollectInputs'InputsTogglesDefaultValue option
            /// The description which will be displayed for the toggle. Maximum 50 characters. At least one of title or description must be provided.
            [<Config.Form>]
            Description: string option
            /// The title which will be displayed for the toggle. Maximum 50 characters. At least one of title or description must be provided.
            [<Config.Form>]
            Title: string option
        }

    type CollectInputs'InputsToggles with
        static member New(?defaultValue: CollectInputs'InputsTogglesDefaultValue, ?description: string, ?title: string) =
            {
                DefaultValue = defaultValue
                Description = description
                Title = title
            }

    type CollectInputs'InputsType =
        | Email
        | Numeric
        | Phone
        | Selection
        | Signature
        | Text

    type CollectInputs'Inputs =
        {
            /// Customize the text which will be displayed while collecting this input
            [<Config.Form>]
            CustomText: CollectInputs'InputsCustomText option
            /// Indicate that this input is required, disabling the skip button
            [<Config.Form>]
            Required: bool option
            /// Options for the `selection` input
            [<Config.Form>]
            Selection: CollectInputs'InputsSelection option
            /// List of toggles to be displayed and customization for the toggles
            [<Config.Form>]
            Toggles: CollectInputs'InputsToggles list option
            /// The type of input to collect
            [<Config.Form>]
            Type: CollectInputs'InputsType option
        }

    type CollectInputs'Inputs with
        static member New(?customText: CollectInputs'InputsCustomText, ?required: bool, ?selection: CollectInputs'InputsSelection, ?toggles: CollectInputs'InputsToggles list, ?type': CollectInputs'InputsType) =
            {
                CustomText = customText
                Required = required
                Selection = selection
                Toggles = toggles
                Type = type'
            }

    type CollectInputsOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// List of inputs to be collected from the customer using the Reader. Maximum 5 inputs.
            [<Config.Form>]
            Inputs: CollectInputs'Inputs list
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
        }

    type CollectInputsOptions with
        static member New(inputs: CollectInputs'Inputs list, reader: string, ?expand: string list, ?metadata: Map<string, string>) =
            {
                Inputs = inputs
                Reader = reader
                Expand = expand
                Metadata = metadata
            }

    ///<p>Initiates an <a href="/docs/terminal/features/collect-inputs">input collection flow</a> on a Reader to display input forms and collect information from your customers.</p>
    let CollectInputs settings (options: CollectInputsOptions) =
        $"/v1/terminal/readers/{options.Reader}/collect_inputs"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

module TerminalReadersCollectPaymentMethod =

    type CollectPaymentMethod'CollectConfigAllowRedisplay =
        | Always
        | Limited
        | Unspecified

    type CollectPaymentMethod'CollectConfigTipping =
        {
            /// Amount used to calculate tip suggestions on tipping selection screen for this transaction. Must be a positive integer in the smallest currency unit (e.g., 100 cents to represent $1.00 or 100 to represent ¥100, a zero-decimal currency).
            [<Config.Form>]
            AmountEligible: int option
        }

    type CollectPaymentMethod'CollectConfigTipping with
        static member New(?amountEligible: int) =
            {
                AmountEligible = amountEligible
            }

    type CollectPaymentMethod'CollectConfig =
        {
            /// This field indicates whether this payment method can be shown again to its customer in a checkout flow. Stripe products such as Checkout and Elements use this field to determine whether a payment method can be shown as a saved payment method in a checkout flow.
            [<Config.Form>]
            AllowRedisplay: CollectPaymentMethod'CollectConfigAllowRedisplay option
            /// Enables cancel button on transaction screens.
            [<Config.Form>]
            EnableCustomerCancellation: bool option
            /// Override showing a tipping selection screen on this transaction.
            [<Config.Form>]
            SkipTipping: bool option
            /// Tipping configuration for this transaction.
            [<Config.Form>]
            Tipping: CollectPaymentMethod'CollectConfigTipping option
        }

    type CollectPaymentMethod'CollectConfig with
        static member New(?allowRedisplay: CollectPaymentMethod'CollectConfigAllowRedisplay, ?enableCustomerCancellation: bool, ?skipTipping: bool, ?tipping: CollectPaymentMethod'CollectConfigTipping) =
            {
                AllowRedisplay = allowRedisplay
                EnableCustomerCancellation = enableCustomerCancellation
                SkipTipping = skipTipping
                Tipping = tipping
            }

    type CollectPaymentMethodOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// Configuration overrides for this collection, such as tipping, surcharging, and customer cancellation settings.
            [<Config.Form>]
            CollectConfig: CollectPaymentMethod'CollectConfig option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// The ID of the PaymentIntent to collect a payment method for.
            [<Config.Form>]
            PaymentIntent: string
        }

    type CollectPaymentMethodOptions with
        static member New(paymentIntent: string, reader: string, ?collectConfig: CollectPaymentMethod'CollectConfig, ?expand: string list) =
            {
                PaymentIntent = paymentIntent
                Reader = reader
                CollectConfig = collectConfig
                Expand = expand
            }

    ///<p>Initiates a payment flow on a Reader and updates the PaymentIntent with card details before manual confirmation. See <a href="/docs/terminal/payments/collect-card-payment?terminal-sdk-platform=server-driven&process=inspect#collect-a-paymentmethod">Collecting a Payment method</a> for more details.</p>
    let CollectPaymentMethod settings (options: CollectPaymentMethodOptions) =
        $"/v1/terminal/readers/{options.Reader}/collect_payment_method"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

module TerminalReadersConfirmPaymentIntent =

    type ConfirmPaymentIntent'ConfirmConfig =
        {
            /// The URL to redirect your customer back to after they authenticate or cancel their payment on the payment method's app or site. If you'd prefer to redirect to a mobile application, you can alternatively supply an application URI scheme.
            [<Config.Form>]
            ReturnUrl: string option
        }

    type ConfirmPaymentIntent'ConfirmConfig with
        static member New(?returnUrl: string) =
            {
                ReturnUrl = returnUrl
            }

    type ConfirmPaymentIntentOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// Configuration overrides for this confirmation, such as surcharge settings and return URL.
            [<Config.Form>]
            ConfirmConfig: ConfirmPaymentIntent'ConfirmConfig option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// The ID of the PaymentIntent to confirm.
            [<Config.Form>]
            PaymentIntent: string
        }

    type ConfirmPaymentIntentOptions with
        static member New(paymentIntent: string, reader: string, ?confirmConfig: ConfirmPaymentIntent'ConfirmConfig, ?expand: string list) =
            {
                PaymentIntent = paymentIntent
                Reader = reader
                ConfirmConfig = confirmConfig
                Expand = expand
            }

    ///<p>Finalizes a payment on a Reader. See <a href="/docs/terminal/payments/collect-card-payment?terminal-sdk-platform=server-driven&process=inspect#confirm-the-paymentintent">Confirming a Payment</a> for more details.</p>
    let ConfirmPaymentIntent settings (options: ConfirmPaymentIntentOptions) =
        $"/v1/terminal/readers/{options.Reader}/confirm_payment_intent"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

module TerminalReadersProcessPaymentIntent =

    type ProcessPaymentIntent'ProcessConfigAllowRedisplay =
        | Always
        | Limited
        | Unspecified

    type ProcessPaymentIntent'ProcessConfigTipping =
        {
            /// Amount used to calculate tip suggestions on tipping selection screen for this transaction. Must be a positive integer in the smallest currency unit (e.g., 100 cents to represent $1.00 or 100 to represent ¥100, a zero-decimal currency).
            [<Config.Form>]
            AmountEligible: int option
        }

    type ProcessPaymentIntent'ProcessConfigTipping with
        static member New(?amountEligible: int) =
            {
                AmountEligible = amountEligible
            }

    type ProcessPaymentIntent'ProcessConfig =
        {
            /// This field indicates whether this payment method can be shown again to its customer in a checkout flow. Stripe products such as Checkout and Elements use this field to determine whether a payment method can be shown as a saved payment method in a checkout flow.
            [<Config.Form>]
            AllowRedisplay: ProcessPaymentIntent'ProcessConfigAllowRedisplay option
            /// Enables cancel button on transaction screens.
            [<Config.Form>]
            EnableCustomerCancellation: bool option
            /// The URL to redirect your customer back to after they authenticate or cancel their payment on the payment method's app or site. If you'd prefer to redirect to a mobile application, you can alternatively supply an application URI scheme.
            [<Config.Form>]
            ReturnUrl: string option
            /// Override showing a tipping selection screen on this transaction.
            [<Config.Form>]
            SkipTipping: bool option
            /// Tipping configuration for this transaction.
            [<Config.Form>]
            Tipping: ProcessPaymentIntent'ProcessConfigTipping option
        }

    type ProcessPaymentIntent'ProcessConfig with
        static member New(?allowRedisplay: ProcessPaymentIntent'ProcessConfigAllowRedisplay, ?enableCustomerCancellation: bool, ?returnUrl: string, ?skipTipping: bool, ?tipping: ProcessPaymentIntent'ProcessConfigTipping) =
            {
                AllowRedisplay = allowRedisplay
                EnableCustomerCancellation = enableCustomerCancellation
                ReturnUrl = returnUrl
                SkipTipping = skipTipping
                Tipping = tipping
            }

    type ProcessPaymentIntentOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// The ID of the PaymentIntent to process on the reader.
            [<Config.Form>]
            PaymentIntent: string
            /// Configuration overrides for this transaction, such as tipping and customer cancellation settings.
            [<Config.Form>]
            ProcessConfig: ProcessPaymentIntent'ProcessConfig option
        }

    type ProcessPaymentIntentOptions with
        static member New(paymentIntent: string, reader: string, ?expand: string list, ?processConfig: ProcessPaymentIntent'ProcessConfig) =
            {
                PaymentIntent = paymentIntent
                Reader = reader
                Expand = expand
                ProcessConfig = processConfig
            }

    ///<p>Initiates a payment flow on a Reader. See <a href="/docs/terminal/payments/collect-card-payment?terminal-sdk-platform=server-driven&process=immediately#process-payment">process the payment</a> for more details.</p>
    let ProcessPaymentIntent settings (options: ProcessPaymentIntentOptions) =
        $"/v1/terminal/readers/{options.Reader}/process_payment_intent"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

module TerminalReadersProcessSetupIntent =

    type ProcessSetupIntent'AllowRedisplay =
        | Always
        | Limited
        | Unspecified

    type ProcessSetupIntent'ProcessConfig =
        {
            /// Enables cancel button on transaction screens.
            [<Config.Form>]
            EnableCustomerCancellation: bool option
        }

    type ProcessSetupIntent'ProcessConfig with
        static member New(?enableCustomerCancellation: bool) =
            {
                EnableCustomerCancellation = enableCustomerCancellation
            }

    type ProcessSetupIntentOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// This field indicates whether this payment method can be shown again to its customer in a checkout flow. Stripe products such as Checkout and Elements use this field to determine whether a payment method can be shown as a saved payment method in a checkout flow.
            [<Config.Form>]
            AllowRedisplay: ProcessSetupIntent'AllowRedisplay
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Configuration overrides for this setup, such as MOTO and customer cancellation settings.
            [<Config.Form>]
            ProcessConfig: ProcessSetupIntent'ProcessConfig option
            /// The ID of the SetupIntent to process on the reader.
            [<Config.Form>]
            SetupIntent: string
        }

    type ProcessSetupIntentOptions with
        static member New(allowRedisplay: ProcessSetupIntent'AllowRedisplay, reader: string, setupIntent: string, ?expand: string list, ?processConfig: ProcessSetupIntent'ProcessConfig) =
            {
                AllowRedisplay = allowRedisplay
                Reader = reader
                SetupIntent = setupIntent
                Expand = expand
                ProcessConfig = processConfig
            }

    ///<p>Initiates a SetupIntent flow on a Reader. See <a href="/docs/terminal/features/saving-payment-details/save-directly">Save directly without charging</a> for more details.</p>
    let ProcessSetupIntent settings (options: ProcessSetupIntentOptions) =
        $"/v1/terminal/readers/{options.Reader}/process_setup_intent"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

module TerminalReadersRefundPayment =

    type RefundPayment'RefundPaymentConfig =
        {
            /// Enables cancel button on transaction screens.
            [<Config.Form>]
            EnableCustomerCancellation: bool option
        }

    type RefundPayment'RefundPaymentConfig with
        static member New(?enableCustomerCancellation: bool) =
            {
                EnableCustomerCancellation = enableCustomerCancellation
            }

    type RefundPaymentOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// A positive integer in __cents__ representing how much of this charge to refund.
            [<Config.Form>]
            Amount: int option
            /// ID of the Charge to refund.
            [<Config.Form>]
            Charge: string option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Set of [key-value pairs](https://docs.stripe.com/api/metadata) that you can attach to an object. This can be useful for storing additional information about the object in a structured format. Individual keys can be unset by posting an empty value to them. All keys can be unset by posting an empty value to `metadata`.
            [<Config.Form>]
            Metadata: Map<string, string> option
            /// ID of the PaymentIntent to refund.
            [<Config.Form>]
            PaymentIntent: string option
            /// Boolean indicating whether the application fee should be refunded when refunding this charge. If a full charge refund is given, the full application fee will be refunded. Otherwise, the application fee will be refunded in an amount proportional to the amount of the charge refunded. An application fee can be refunded only by the application that created the charge.
            [<Config.Form>]
            RefundApplicationFee: bool option
            /// Configuration overrides for this refund, such as customer cancellation settings.
            [<Config.Form>]
            RefundPaymentConfig: RefundPayment'RefundPaymentConfig option
            /// Boolean indicating whether the transfer should be reversed when refunding this charge. The transfer will be reversed proportionally to the amount being refunded (either the entire or partial amount). A transfer can be reversed only by the application that created the charge.
            [<Config.Form>]
            ReverseTransfer: bool option
        }

    type RefundPaymentOptions with
        static member New(reader: string, ?amount: int, ?charge: string, ?expand: string list, ?metadata: Map<string, string>, ?paymentIntent: string, ?refundApplicationFee: bool, ?refundPaymentConfig: RefundPayment'RefundPaymentConfig, ?reverseTransfer: bool) =
            {
                Reader = reader
                Amount = amount
                Charge = charge
                Expand = expand
                Metadata = metadata
                PaymentIntent = paymentIntent
                RefundApplicationFee = refundApplicationFee
                RefundPaymentConfig = refundPaymentConfig
                ReverseTransfer = reverseTransfer
            }

    ///<p>Initiates an in-person refund on a Reader. See <a href="/docs/terminal/payments/regional?integration-country=CA#refund-an-interac-payment">Refund an Interac Payment</a> for more details.</p>
    let RefundPayment settings (options: RefundPaymentOptions) =
        $"/v1/terminal/readers/{options.Reader}/refund_payment"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

module TerminalReadersSetReaderDisplay =

    type SetReaderDisplay'CartLineItems =
        {
            /// The price of the item in the [smallest currency unit](https://docs.stripe.com/currencies#zero-decimal).
            [<Config.Form>]
            Amount: int option
            /// The description or name of the item.
            [<Config.Form>]
            Description: string option
            /// The quantity of the line item being purchased.
            [<Config.Form>]
            Quantity: int option
        }

    type SetReaderDisplay'CartLineItems with
        static member New(?amount: int, ?description: string, ?quantity: int) =
            {
                Amount = amount
                Description = description
                Quantity = quantity
            }

    type SetReaderDisplay'Cart =
        {
            /// Three-letter [ISO currency code](https://www.iso.org/iso-4217-currency-codes.html), in lowercase. Must be a [supported currency](https://stripe.com/docs/currencies).
            [<Config.Form>]
            Currency: IsoTypes.IsoCurrencyCode option
            /// Array of line items to display.
            [<Config.Form>]
            LineItems: SetReaderDisplay'CartLineItems list option
            /// The amount of tax in the [smallest currency unit](https://docs.stripe.com/currencies#zero-decimal).
            [<Config.Form>]
            Tax: int option
            /// Total balance of cart due in the [smallest currency unit](https://docs.stripe.com/currencies#zero-decimal).
            [<Config.Form>]
            Total: int option
        }

    type SetReaderDisplay'Cart with
        static member New(?currency: IsoTypes.IsoCurrencyCode, ?lineItems: SetReaderDisplay'CartLineItems list, ?tax: int, ?total: int) =
            {
                Currency = currency
                LineItems = lineItems
                Tax = tax
                Total = total
            }

    type SetReaderDisplay'Type = | Cart

    type SetReaderDisplayOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// Cart details to display on the reader screen, including line items, amounts, and currency.
            [<Config.Form>]
            Cart: SetReaderDisplay'Cart option
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// Type of information to display. Only `cart` is currently supported.
            [<Config.Form>]
            Type: SetReaderDisplay'Type
        }

    type SetReaderDisplayOptions with
        static member New(reader: string, type': SetReaderDisplay'Type, ?cart: SetReaderDisplay'Cart, ?expand: string list) =
            {
                Reader = reader
                Type = type'
                Cart = cart
                Expand = expand
            }

    ///<p>Sets the reader display to show <a href="/docs/terminal/features/display">cart details</a>.</p>
    let SetReaderDisplay settings (options: SetReaderDisplayOptions) =
        $"/v1/terminal/readers/{options.Reader}/set_reader_display"
        |> RestApi.postAsync<_, TerminalReader> settings (Map.empty) options

module TerminalReadersPrintContent =

    type PrintContent'Type = | Image

    type PrintContentOptions =
        {
            /// Unique identifier for the object.
            [<Config.Path>]
            Reader: string
            /// Specifies which fields in the response should be expanded.
            [<Config.Form>]
            Expand: string list option
            /// The image file to print. Must be a PNG or JPEG not exceeding 100 kB in size. Use black and white images for best results. Specifications must follow RFC 2388, which defines file transfers for the `multipart/form-data` protocol.
            [<Config.Form>]
            Image: FileUpload
            /// The type of content to print. Currently supports `image`.
            [<Config.Form>]
            Type: PrintContent'Type
        }

    type PrintContentOptions with
        static member New(image: FileUpload, reader: string, type': PrintContent'Type, ?expand: string list) =
            {
                Image = image
                Reader = reader
                Type = type'
                Expand = expand
            }

    ///<p>Prints content on the reader's embedded printer. Send the PNG or JPEG image to print as <code>multipart/form-data</code>.</p>
    let PrintContent settings (options: PrintContentOptions) =
        $"/v1/terminal/readers/{options.Reader}/print_content"
        |> RestApi.postMultipartAsync<_, TerminalReader> settings (Map.empty) options

