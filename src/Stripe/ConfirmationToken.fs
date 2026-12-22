namespace Stripe.ConfirmationToken

open System.Text.Json.Serialization
open FunStripe
open System
open Stripe.FundingInstructions
open Stripe.PaymentMethod
open Stripe.ThreeDSecure

[<Struct; System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
type ConfirmationTokenSetupFutureUsage =
    | OffSession
    | OnSession

/// This hash contains details about the online acceptance.
type ConfirmationTokensResourceMandateDataResourceCustomerAcceptanceResourceOnline =
    {
        /// The IP address from which the Mandate was accepted by the customer.
        IpAddress: string option
        /// The user agent of the browser from which the Mandate was accepted by the customer.
        UserAgent: string option
    }

type ConfirmationTokensResourceMandateDataResourceCustomerAcceptanceResourceOnline with
    static member New(ipAddress: string option, userAgent: string option) =
        {
            IpAddress = ipAddress
            UserAgent = userAgent
        }

/// This hash contains details about the customer acceptance of the Mandate.
type ConfirmationTokensResourceMandateDataResourceCustomerAcceptance =
    {
        /// If this is a Mandate accepted online, this hash contains details about the online acceptance.
        Online: ConfirmationTokensResourceMandateDataResourceCustomerAcceptanceResourceOnline option
        /// The type of customer acceptance information included with the Mandate.
        Type: string
    }

type ConfirmationTokensResourceMandateDataResourceCustomerAcceptance with
    static member New(online: ConfirmationTokensResourceMandateDataResourceCustomerAcceptanceResourceOnline option, ``type``: string) =
        {
            Online = online
            Type = ``type``
        }

/// Data used for generating a Mandate.
type ConfirmationTokensResourceMandateData =
    { CustomerAcceptance: ConfirmationTokensResourceMandateDataResourceCustomerAcceptance }

type ConfirmationTokensResourceMandateData with
    static member New(customerAcceptance: ConfirmationTokensResourceMandateDataResourceCustomerAcceptance) =
        {
            CustomerAcceptance = customerAcceptance
        }

/// Installment configuration for payments.
type ConfirmationTokensResourcePaymentMethodOptionsResourceCardResourceInstallment =
    { Plan: PaymentMethodDetailsCardInstallmentsPlan option }

type ConfirmationTokensResourcePaymentMethodOptionsResourceCardResourceInstallment with
    static member New(?plan: PaymentMethodDetailsCardInstallmentsPlan) =
        {
            Plan = plan
        }

/// This hash contains the card payment method options.
type ConfirmationTokensResourcePaymentMethodOptionsResourceCard =
    {
        /// The `cvc_update` Token collected from the Payment Element.
        CvcToken: string option
        Installments: ConfirmationTokensResourcePaymentMethodOptionsResourceCardResourceInstallment option
    }

type ConfirmationTokensResourcePaymentMethodOptionsResourceCard with
    static member New(cvcToken: string option, ?installments: ConfirmationTokensResourcePaymentMethodOptionsResourceCardResourceInstallment) =
        {
            CvcToken = cvcToken
            Installments = installments
        }

/// Payment-method-specific configuration
type ConfirmationTokensResourcePaymentMethodOptions =
    {
        /// This hash contains the card payment method options.
        Card: ConfirmationTokensResourcePaymentMethodOptionsResourceCard option
    }

type ConfirmationTokensResourcePaymentMethodOptions with
    static member New(card: ConfirmationTokensResourcePaymentMethodOptionsResourceCard option) =
        {
            Card = card
        }

type ConfirmationTokenPaymentMethodPreviewCardBrand =
    | Amex
    | CartesBancaires
    | Diners
    | Discover
    | EftposAu
    | Jcb
    | Link
    | Mastercard
    | Unionpay
    | Visa
    | Unknown

[<Struct>]
type ConfirmationTokenPaymentMethodPreviewCardFunding =
    | Credit
    | Debit
    | Prepaid
    | Unknown

[<Struct>]
type ConfirmationTokenPaymentMethodPreviewCardRegulatedStatus =
    | Regulated
    | Unregulated

type ConfirmationTokenPaymentMethodPreviewCardWalletLink =
    { ConfirmationTokenPaymentMethodPreviewCardWalletLink: string option }

type ConfirmationTokenPaymentMethodPreviewCardWalletLink with
    static member New(?confirmationTokenPaymentMethodPreviewCardWalletLink: string option) =
        {
            ConfirmationTokenPaymentMethodPreviewCardWalletLink = confirmationTokenPaymentMethodPreviewCardWalletLink |> Option.flatten
        }

type ConfirmationTokenPaymentMethodPreviewCardWalletType =
    | AmexExpressCheckout
    | ApplePay
    | GooglePay
    | Link
    | Masterpass
    | SamsungPay
    | VisaCheckout

type ConfirmationTokenPaymentMethodPreviewCardWallet =
    {
        AmexExpressCheckout: PaymentMethodCardWalletAmexExpressCheckout option
        ApplePay: PaymentMethodCardWalletApplePay option
        /// (For tokenized numbers only.) The last four digits of the device account number.
        [<JsonPropertyName("dynamic_last4")>]
        DynamicLast4: string option
        GooglePay: PaymentMethodCardWalletGooglePay option
        Link: ConfirmationTokenPaymentMethodPreviewCardWalletLink option
        Masterpass: PaymentMethodCardWalletMasterpass option
        SamsungPay: PaymentMethodCardWalletSamsungPay option
        /// The type of the card wallet, one of `amex_express_checkout`, `apple_pay`, `google_pay`, `masterpass`, `samsung_pay`, `visa_checkout`, or `link`. An additional hash is included on the Wallet subhash with a name matching this value. It contains additional information specific to the card wallet type.
        Type: ConfirmationTokenPaymentMethodPreviewCardWalletType
        VisaCheckout: PaymentMethodCardWalletVisaCheckout option
    }

type ConfirmationTokenPaymentMethodPreviewCardWallet with
    static member New(dynamicLast4: string option, ``type``: ConfirmationTokenPaymentMethodPreviewCardWalletType, ?amexExpressCheckout: PaymentMethodCardWalletAmexExpressCheckout, ?applePay: PaymentMethodCardWalletApplePay, ?googlePay: PaymentMethodCardWalletGooglePay, ?link: ConfirmationTokenPaymentMethodPreviewCardWalletLink, ?masterpass: PaymentMethodCardWalletMasterpass, ?samsungPay: PaymentMethodCardWalletSamsungPay, ?visaCheckout: PaymentMethodCardWalletVisaCheckout) =
        {
            DynamicLast4 = dynamicLast4
            Type = ``type``
            AmexExpressCheckout = amexExpressCheckout
            ApplePay = applePay
            GooglePay = googlePay
            Link = link
            Masterpass = masterpass
            SamsungPay = samsungPay
            VisaCheckout = visaCheckout
        }

type ConfirmationTokenPaymentMethodPreviewCard =
    {
        /// Card brand. Can be `amex`, `cartes_bancaires`, `diners`, `discover`, `eftpos_au`, `jcb`, `link`, `mastercard`, `unionpay`, `visa` or `unknown`.
        Brand: ConfirmationTokenPaymentMethodPreviewCardBrand
        /// Checks on Card address and CVC if provided.
        Checks: PaymentMethodCardChecks option
        /// Two-letter ISO code representing the country of the card. You could use this attribute to get a sense of the international breakdown of cards you've collected.
        Country: IsoTypes.IsoCountryCode option
        /// A high-level description of the type of cards issued in this range. (For internal use only and not typically available in standard API requests.)
        Description: string option
        /// The brand to use when displaying the card, this accounts for customer's brand choice on dual-branded cards. Can be `american_express`, `cartes_bancaires`, `diners_club`, `discover`, `eftpos_australia`, `interac`, `jcb`, `mastercard`, `union_pay`, `visa`, or `other` and may contain more values in the future.
        DisplayBrand: string option
        /// Two-digit number representing the card's expiration month.
        ExpMonth: int
        /// Four-digit number representing the card's expiration year.
        ExpYear: int
        /// Uniquely identifies this particular card number. You can use this attribute to check whether two customers who’ve signed up with you are using the same card number, for example. For payment methods that tokenize card information (Apple Pay, Google Pay), the tokenized number might be provided instead of the underlying card number.
        /// *As of May 1, 2021, card fingerprint in India for Connect changed to allow two fingerprints for the same card---one for India and one for the rest of the world.*
        Fingerprint: string option
        /// Card funding type. Can be `credit`, `debit`, `prepaid`, or `unknown`.
        Funding: ConfirmationTokenPaymentMethodPreviewCardFunding
        /// Details of the original PaymentMethod that created this object.
        GeneratedFrom: PaymentMethodCardGeneratedCard option
        /// Issuer identification number of the card. (For internal use only and not typically available in standard API requests.)
        Iin: string option
        /// The name of the card's issuing bank. (For internal use only and not typically available in standard API requests.)
        Issuer: string option
        /// The last four digits of the card.
        [<JsonPropertyName("last4")>]
        Last4: string
        /// Contains information about card networks that can be used to process the payment.
        Networks: Networks option
        /// Status of a card based on the card issuer.
        RegulatedStatus: ConfirmationTokenPaymentMethodPreviewCardRegulatedStatus option
        /// Contains details on how this Card may be used for 3D Secure authentication.
        ThreeDSecureUsage: ThreeDSecureUsage option
        /// If this Card is part of a card wallet, this contains the details of the card wallet.
        Wallet: ConfirmationTokenPaymentMethodPreviewCardWallet option
    }

type ConfirmationTokenPaymentMethodPreviewCard with
    static member New(brand: ConfirmationTokenPaymentMethodPreviewCardBrand, checks: PaymentMethodCardChecks option, country: IsoTypes.IsoCountryCode option, displayBrand: string option, expMonth: int, expYear: int, funding: ConfirmationTokenPaymentMethodPreviewCardFunding, generatedFrom: PaymentMethodCardGeneratedCard option, last4: string, networks: Networks option, regulatedStatus: ConfirmationTokenPaymentMethodPreviewCardRegulatedStatus option, threeDSecureUsage: ThreeDSecureUsage option, wallet: ConfirmationTokenPaymentMethodPreviewCardWallet option, ?description: string option, ?fingerprint: string option, ?iin: string option, ?issuer: string option) =
        {
            Brand = brand
            Checks = checks
            Country = country
            DisplayBrand = displayBrand
            ExpMonth = expMonth
            ExpYear = expYear
            Funding = funding
            GeneratedFrom = generatedFrom
            Last4 = last4
            Networks = networks
            RegulatedStatus = regulatedStatus
            ThreeDSecureUsage = threeDSecureUsage
            Wallet = wallet
            Description = description |> Option.flatten
            Fingerprint = fingerprint |> Option.flatten
            Iin = iin |> Option.flatten
            Issuer = issuer |> Option.flatten
        }

type ConfirmationTokenPaymentMethodPreviewLink =
    {
        /// Account owner's email address.
        Email: string option
        /// [Deprecated] This is a legacy parameter that no longer has any function.
        PersistentToken: string option
    }

type ConfirmationTokenPaymentMethodPreviewLink with
    static member New(email: string option, ?persistentToken: string) =
        {
            Email = email
            PersistentToken = persistentToken
        }

[<Struct>]
type ConfirmationTokensResourcePaymentMethodPreviewAllowRedisplay =
    | Always
    | Limited
    | Unspecified

type ConfirmationTokensResourcePaymentMethodPreviewType =
    | AcssDebit
    | Affirm
    | AfterpayClearpay
    | Alipay
    | Alma
    | AmazonPay
    | AuBecsDebit
    | BacsDebit
    | Bancontact
    | Billie
    | Bizum
    | Blik
    | Boleto
    | Card
    | CardPresent
    | Cashapp
    | Crypto
    | Custom
    | CustomerBalance
    | Eps
    | Fpx
    | Giropay
    | Grabpay
    | Ideal
    | InteracPresent
    | KakaoPay
    | Klarna
    | Konbini
    | KrCard
    | Link
    | MbWay
    | Mobilepay
    | Multibanco
    | NaverPay
    | NzBankAccount
    | Oxxo
    | [<JsonPropertyName("p24")>] P24
    | PayByBank
    | Payco
    | Paynow
    | Paypal
    | Paypay
    | Payto
    | Pix
    | Promptpay
    | RevolutPay
    | SamsungPay
    | Satispay
    | Scalapay
    | SepaDebit
    | Sequra
    | Sofort
    | Sunbit
    | Swish
    | Twint
    | Upi
    | UsBankAccount
    | WechatPay
    | Wero
    | Zip

/// Details of the PaymentMethod collected by Payment Element
type ConfirmationTokensResourcePaymentMethodPreview =
    {
        AcssDebit: PaymentMethodAcssDebit option
        Affirm: PaymentMethodAffirm option
        AfterpayClearpay: PaymentMethodAfterpayClearpay option
        Alipay: PaymentFlowsPrivatePaymentMethodsAlipay option
        /// This field indicates whether this payment method can be shown again to its customer in a checkout flow. Stripe products such as Checkout and Elements use this field to determine whether a payment method can be shown as a saved payment method in a checkout flow. The field defaults to “unspecified”.
        AllowRedisplay: ConfirmationTokensResourcePaymentMethodPreviewAllowRedisplay option
        Alma: PaymentMethodAlma option
        AmazonPay: PaymentMethodAmazonPay option
        AuBecsDebit: PaymentMethodAuBecsDebit option
        BacsDebit: PaymentMethodBacsDebit option
        Bancontact: PaymentMethodBancontact option
        Billie: PaymentMethodBillie option
        BillingDetails: BillingDetails
        Bizum: PaymentMethodBizum option
        Blik: PaymentMethodBlik option
        Boleto: PaymentMethodBoleto option
        Card: ConfirmationTokenPaymentMethodPreviewCard option
        CardPresent: PaymentMethodCardPresent option
        Cashapp: PaymentMethodCashapp option
        Crypto: PaymentMethodCrypto option
        /// The ID of the Customer to which this PaymentMethod is saved. This will not be set when the PaymentMethod has not been saved to a Customer.
        Customer: StripeId<Markers.Customer> option
        CustomerAccount: string option
        CustomerBalance: PaymentMethodCustomerBalance option
        Eps: PaymentMethodEps option
        Fpx: PaymentMethodFpx option
        Giropay: PaymentMethodGiropay option
        Grabpay: PaymentMethodGrabpay option
        Ideal: PaymentMethodIdeal option
        InteracPresent: PaymentMethodInteracPresent option
        KakaoPay: PaymentMethodKakaoPay option
        Klarna: PaymentMethodKlarna option
        Konbini: PaymentMethodKonbini option
        KrCard: PaymentMethodKrCard option
        Link: ConfirmationTokenPaymentMethodPreviewLink option
        MbWay: PaymentMethodMbWay option
        Mobilepay: PaymentMethodMobilepay option
        Multibanco: PaymentMethodMultibanco option
        NaverPay: PaymentMethodNaverPay option
        NzBankAccount: PaymentMethodNzBankAccount option
        Oxxo: PaymentMethodOxxo option
        [<JsonPropertyName("p24")>]
        P24: PaymentMethodP24 option
        PayByBank: PaymentMethodPayByBank option
        Payco: PaymentMethodPayco option
        Paynow: PaymentMethodPaynow option
        Paypal: PaymentMethodPaypal option
        Paypay: PaymentMethodPaypay option
        Payto: PaymentMethodPayto option
        Pix: PaymentMethodPix option
        Promptpay: PaymentMethodPromptpay option
        RevolutPay: PaymentMethodRevolutPay option
        SamsungPay: PaymentMethodSamsungPay option
        Satispay: PaymentMethodSatispay option
        Scalapay: PaymentMethodScalapay option
        SepaDebit: PaymentMethodSepaDebit option
        Sequra: PaymentMethodSequra option
        Sofort: PaymentMethodSofort option
        Sunbit: PaymentMethodSunbit option
        Swish: PaymentMethodSwish option
        Twint: PaymentMethodTwint option
        /// The type of the PaymentMethod. An additional hash is included on the PaymentMethod with a name matching this value. It contains additional information specific to the PaymentMethod type.
        Type: ConfirmationTokensResourcePaymentMethodPreviewType
        Upi: PaymentMethodUpi option
        UsBankAccount: PaymentMethodUsBankAccount option
        WechatPay: PaymentMethodWechatPay option
        Wero: PaymentMethodWero option
        Zip: PaymentMethodZip option
    }

type ConfirmationTokensResourcePaymentMethodPreview with
    static member New(billingDetails: BillingDetails, customer: StripeId<Markers.Customer> option, customerAccount: string option, ``type``: ConfirmationTokensResourcePaymentMethodPreviewType, ?acssDebit: PaymentMethodAcssDebit, ?affirm: PaymentMethodAffirm, ?afterpayClearpay: PaymentMethodAfterpayClearpay, ?alipay: PaymentFlowsPrivatePaymentMethodsAlipay, ?allowRedisplay: ConfirmationTokensResourcePaymentMethodPreviewAllowRedisplay, ?alma: PaymentMethodAlma, ?amazonPay: PaymentMethodAmazonPay, ?auBecsDebit: PaymentMethodAuBecsDebit, ?bacsDebit: PaymentMethodBacsDebit, ?bancontact: PaymentMethodBancontact, ?billie: PaymentMethodBillie, ?bizum: PaymentMethodBizum, ?blik: PaymentMethodBlik, ?boleto: PaymentMethodBoleto, ?card: ConfirmationTokenPaymentMethodPreviewCard, ?cardPresent: PaymentMethodCardPresent, ?cashapp: PaymentMethodCashapp, ?crypto: PaymentMethodCrypto, ?customerBalance: PaymentMethodCustomerBalance, ?eps: PaymentMethodEps, ?fpx: PaymentMethodFpx, ?giropay: PaymentMethodGiropay, ?grabpay: PaymentMethodGrabpay, ?ideal: PaymentMethodIdeal, ?interacPresent: PaymentMethodInteracPresent, ?kakaoPay: PaymentMethodKakaoPay, ?klarna: PaymentMethodKlarna, ?konbini: PaymentMethodKonbini, ?krCard: PaymentMethodKrCard, ?link: ConfirmationTokenPaymentMethodPreviewLink, ?mbWay: PaymentMethodMbWay, ?mobilepay: PaymentMethodMobilepay, ?multibanco: PaymentMethodMultibanco, ?naverPay: PaymentMethodNaverPay, ?nzBankAccount: PaymentMethodNzBankAccount, ?oxxo: PaymentMethodOxxo, ?p24: PaymentMethodP24, ?payByBank: PaymentMethodPayByBank, ?payco: PaymentMethodPayco, ?paynow: PaymentMethodPaynow, ?paypal: PaymentMethodPaypal, ?paypay: PaymentMethodPaypay, ?payto: PaymentMethodPayto, ?pix: PaymentMethodPix, ?promptpay: PaymentMethodPromptpay, ?revolutPay: PaymentMethodRevolutPay, ?samsungPay: PaymentMethodSamsungPay, ?satispay: PaymentMethodSatispay, ?scalapay: PaymentMethodScalapay, ?sepaDebit: PaymentMethodSepaDebit, ?sequra: PaymentMethodSequra, ?sofort: PaymentMethodSofort, ?sunbit: PaymentMethodSunbit, ?swish: PaymentMethodSwish, ?twint: PaymentMethodTwint, ?upi: PaymentMethodUpi, ?usBankAccount: PaymentMethodUsBankAccount, ?wechatPay: PaymentMethodWechatPay, ?wero: PaymentMethodWero, ?zip: PaymentMethodZip) =
        {
            BillingDetails = billingDetails
            Customer = customer
            CustomerAccount = customerAccount
            Type = ``type``
            AcssDebit = acssDebit
            Affirm = affirm
            AfterpayClearpay = afterpayClearpay
            Alipay = alipay
            AllowRedisplay = allowRedisplay
            Alma = alma
            AmazonPay = amazonPay
            AuBecsDebit = auBecsDebit
            BacsDebit = bacsDebit
            Bancontact = bancontact
            Billie = billie
            Bizum = bizum
            Blik = blik
            Boleto = boleto
            Card = card
            CardPresent = cardPresent
            Cashapp = cashapp
            Crypto = crypto
            CustomerBalance = customerBalance
            Eps = eps
            Fpx = fpx
            Giropay = giropay
            Grabpay = grabpay
            Ideal = ideal
            InteracPresent = interacPresent
            KakaoPay = kakaoPay
            Klarna = klarna
            Konbini = konbini
            KrCard = krCard
            Link = link
            MbWay = mbWay
            Mobilepay = mobilepay
            Multibanco = multibanco
            NaverPay = naverPay
            NzBankAccount = nzBankAccount
            Oxxo = oxxo
            P24 = p24
            PayByBank = payByBank
            Payco = payco
            Paynow = paynow
            Paypal = paypal
            Paypay = paypay
            Payto = payto
            Pix = pix
            Promptpay = promptpay
            RevolutPay = revolutPay
            SamsungPay = samsungPay
            Satispay = satispay
            Scalapay = scalapay
            SepaDebit = sepaDebit
            Sequra = sequra
            Sofort = sofort
            Sunbit = sunbit
            Swish = swish
            Twint = twint
            Upi = upi
            UsBankAccount = usBankAccount
            WechatPay = wechatPay
            Wero = wero
            Zip = zip
        }

type ConfirmationTokensResourceShipping =
    {
        Address: Address
        /// Recipient name.
        Name: string
        /// Recipient phone (including extension).
        Phone: string option
    }

type ConfirmationTokensResourceShipping with
    static member New(address: Address, name: string, phone: string option) =
        {
            Address = address
            Name = name
            Phone = phone
        }

/// ConfirmationTokens help transport client side data collected by Stripe JS over
/// to your server for confirming a PaymentIntent or SetupIntent. If the confirmation
/// is successful, values present on the ConfirmationToken are written onto the Intent.
/// If unused, the ConfirmationToken expires 12 hours after creation.
/// To learn more about how to use ConfirmationToken, visit the related guides:
/// - [Finalize payments on the server](https://docs.stripe.com/payments/finalize-payments-on-the-server)
/// - [Build two-step confirmation](https://docs.stripe.com/payments/build-a-two-step-confirmation).
type ConfirmationToken =
    {
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        Created: DateTime
        /// Time at which this ConfirmationToken expires and can no longer be used to confirm a PaymentIntent or SetupIntent. If unused, the ConfirmationToken expires 12 hours after creation.
        ExpiresAt: DateTime option
        /// Unique identifier for the object.
        Id: string
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        /// Data used for generating a Mandate.
        MandateData: ConfirmationTokensResourceMandateData option
        /// Set of key-value pairs that you can attach to an object. This can be useful for storing additional information about the object in a structured format.
        Metadata: Map<string, string> option
        /// ID of the PaymentIntent that this ConfirmationToken was used to confirm, or null if this ConfirmationToken has not yet been used.
        PaymentIntent: string option
        /// Payment-method-specific configuration for this ConfirmationToken.
        PaymentMethodOptions: ConfirmationTokensResourcePaymentMethodOptions option
        /// Payment details collected by the Payment Element, used to create a PaymentMethod when a PaymentIntent or SetupIntent is confirmed with this ConfirmationToken.
        PaymentMethodPreview: ConfirmationTokensResourcePaymentMethodPreview option
        /// Return URL used to confirm the Intent.
        ReturnUrl: string option
        /// Indicates that you intend to make future payments with this ConfirmationToken's payment method.
        /// The presence of this property will [attach the payment method](https://docs.stripe.com/payments/save-during-payment) to the PaymentIntent's Customer, if present, after the PaymentIntent is confirmed and any required actions from the user are complete.
        SetupFutureUsage: ConfirmationTokenSetupFutureUsage option
        /// ID of the SetupIntent that this ConfirmationToken was used to confirm, or null if this ConfirmationToken has not yet been used.
        SetupIntent: string option
        /// Shipping information collected on this ConfirmationToken.
        Shipping: ConfirmationTokensResourceShipping option
        /// Indicates whether the Stripe SDK is used to handle confirmation flow. Defaults to `true` on ConfirmationToken.
        UseStripeSdk: bool
    }

type ConfirmationToken with
    static member New(created: DateTime, expiresAt: DateTime option, id: string, livemode: bool, metadata: Map<string, string> option, paymentIntent: string option, paymentMethodOptions: ConfirmationTokensResourcePaymentMethodOptions option, paymentMethodPreview: ConfirmationTokensResourcePaymentMethodPreview option, returnUrl: string option, setupFutureUsage: ConfirmationTokenSetupFutureUsage option, setupIntent: string option, shipping: ConfirmationTokensResourceShipping option, useStripeSdk: bool, ?mandateData: ConfirmationTokensResourceMandateData option) =
        {
            Created = created
            ExpiresAt = expiresAt
            Id = id
            Livemode = livemode
            Metadata = metadata
            PaymentIntent = paymentIntent
            PaymentMethodOptions = paymentMethodOptions
            PaymentMethodPreview = paymentMethodPreview
            ReturnUrl = returnUrl
            SetupFutureUsage = setupFutureUsage
            SetupIntent = setupIntent
            Shipping = shipping
            UseStripeSdk = useStripeSdk
            MandateData = mandateData |> Option.flatten
        }

module ConfirmationToken =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "confirmation_token"

