namespace Stripe.Issuing

open System.Text.Json.Serialization
open FunStripe
open System

[<System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
type IssuingNetworkTokenAddress =
    {
        /// The street address of the cardholder tokenizing the card.
        [<JsonPropertyName("line1")>]
        Line1: string
        /// The postal code of the cardholder tokenizing the card.
        PostalCode: string
    }

type IssuingNetworkTokenAddress with
    static member New(line1: string, postalCode: string) =
        {
            Line1 = line1
            PostalCode = postalCode
        }

[<Struct>]
type IssuingNetworkTokenDeviceType =
    | Other
    | Phone
    | Watch

type IssuingNetworkTokenDevice =
    {
        /// An obfuscated ID derived from the device ID.
        DeviceFingerprint: string option
        /// The IP address of the device at provisioning time.
        IpAddress: string option
        /// The geographic latitude/longitude coordinates of the device at provisioning time. The format is [+-]decimal/[+-]decimal.
        Location: string option
        /// The name of the device used for tokenization.
        Name: string option
        /// The phone number of the device used for tokenization.
        PhoneNumber: string option
        /// The type of device used for tokenization.
        Type: IssuingNetworkTokenDeviceType option
    }

type IssuingNetworkTokenDevice with
    static member New(?deviceFingerprint: string, ?ipAddress: string, ?location: string, ?name: string, ?phoneNumber: string, ?``type``: IssuingNetworkTokenDeviceType) =
        {
            DeviceFingerprint = deviceFingerprint
            IpAddress = ipAddress
            Location = location
            Name = name
            PhoneNumber = phoneNumber
            Type = ``type``
        }

type IssuingNetworkTokenMastercard =
    {
        /// A unique reference ID from Mastercard to represent the card account number.
        CardReferenceId: string option
        /// The network-unique identifier for the token.
        TokenReferenceId: string
        /// The ID of the entity requesting tokenization, specific to Mastercard.
        TokenRequestorId: string
        /// The name of the entity requesting tokenization, if known. This is directly provided from Mastercard.
        TokenRequestorName: string option
    }

type IssuingNetworkTokenMastercard with
    static member New(tokenReferenceId: string, tokenRequestorId: string, ?cardReferenceId: string, ?tokenRequestorName: string) =
        {
            TokenReferenceId = tokenReferenceId
            TokenRequestorId = tokenRequestorId
            CardReferenceId = cardReferenceId
            TokenRequestorName = tokenRequestorName
        }

[<Struct>]
type IssuingNetworkTokenNetworkDataType =
    | Mastercard
    | Visa

type IssuingNetworkTokenVisa =
    {
        /// A unique reference ID from Visa to represent the card account number.
        CardReferenceId: string option
        /// The network-unique identifier for the token.
        TokenReferenceId: string
        /// The ID of the entity requesting tokenization, specific to Visa.
        TokenRequestorId: string
        /// Degree of risk associated with the token between `01` and `99`, with higher number indicating higher risk. A `00` value indicates the token was not scored by Visa.
        TokenRiskScore: string option
    }

type IssuingNetworkTokenVisa with
    static member New(cardReferenceId: string option, tokenReferenceId: string, tokenRequestorId: string, ?tokenRiskScore: string) =
        {
            CardReferenceId = cardReferenceId
            TokenReferenceId = tokenReferenceId
            TokenRequestorId = tokenRequestorId
            TokenRiskScore = tokenRiskScore
        }

[<Struct>]
type IssuingNetworkTokenWalletProviderCardNumberSource =
    | App
    | Manual
    | OnFile
    | Other

type IssuingNetworkTokenWalletProviderReasonCodes =
    | AccountCardTooNew
    | AccountRecentlyChanged
    | AccountTooNew
    | AccountTooNewSinceLaunch
    | AdditionalDevice
    | DataExpired
    | [<JsonPropertyName("defer_id_v_decision")>] DeferIdVDecision
    | DeviceRecentlyLost
    | GoodActivityHistory
    | HasSuspendedTokens
    | HighRisk
    | InactiveAccount
    | LongAccountTenure
    | LowAccountScore
    | LowDeviceScore
    | LowPhoneNumberScore
    | NetworkServiceError
    | OutsideHomeTerritory
    | ProvisioningCardholderMismatch
    | ProvisioningDeviceAndCardholderMismatch
    | ProvisioningDeviceMismatch
    | SameDeviceNoPriorAuthentication
    | SameDeviceSuccessfulPriorAuthentication
    | SoftwareUpdate
    | SuspiciousActivity
    | TooManyDifferentCardholders
    | TooManyRecentAttempts
    | TooManyRecentTokens

[<Struct>]
type IssuingNetworkTokenWalletProviderSuggestedDecision =
    | Approve
    | Decline
    | RequireAuth

type IssuingNetworkTokenWalletProvider =
    {
        /// The wallet provider-given account ID of the digital wallet the token belongs to.
        AccountId: string option
        /// An evaluation on the trustworthiness of the wallet account between 1 and 5. A higher score indicates more trustworthy.
        AccountTrustScore: int option
        /// The method used for tokenizing a card.
        CardNumberSource: IssuingNetworkTokenWalletProviderCardNumberSource option
        CardholderAddress: IssuingNetworkTokenAddress option
        /// The name of the cardholder tokenizing the card.
        CardholderName: string option
        /// An evaluation on the trustworthiness of the device. A higher score indicates more trustworthy.
        DeviceTrustScore: int option
        /// The hashed email address of the cardholder's account with the wallet provider.
        HashedAccountEmailAddress: string option
        /// The reasons for suggested tokenization given by the card network.
        ReasonCodes: IssuingNetworkTokenWalletProviderReasonCodes list option
        /// The recommendation on responding to the tokenization request.
        SuggestedDecision: IssuingNetworkTokenWalletProviderSuggestedDecision option
        /// The version of the standard for mapping reason codes followed by the wallet provider.
        SuggestedDecisionVersion: string option
    }

type IssuingNetworkTokenWalletProvider with
    static member New(?accountId: string, ?accountTrustScore: int, ?cardNumberSource: IssuingNetworkTokenWalletProviderCardNumberSource, ?cardholderAddress: IssuingNetworkTokenAddress, ?cardholderName: string, ?deviceTrustScore: int, ?hashedAccountEmailAddress: string, ?reasonCodes: IssuingNetworkTokenWalletProviderReasonCodes list, ?suggestedDecision: IssuingNetworkTokenWalletProviderSuggestedDecision, ?suggestedDecisionVersion: string) =
        {
            AccountId = accountId
            AccountTrustScore = accountTrustScore
            CardNumberSource = cardNumberSource
            CardholderAddress = cardholderAddress
            CardholderName = cardholderName
            DeviceTrustScore = deviceTrustScore
            HashedAccountEmailAddress = hashedAccountEmailAddress
            ReasonCodes = reasonCodes
            SuggestedDecision = suggestedDecision
            SuggestedDecisionVersion = suggestedDecisionVersion
        }

type IssuingNetworkTokenNetworkData =
    {
        Device: IssuingNetworkTokenDevice option
        Mastercard: IssuingNetworkTokenMastercard option
        /// The network that the token is associated with. An additional hash is included with a name matching this value, containing tokenization data specific to the card network.
        Type: IssuingNetworkTokenNetworkDataType
        Visa: IssuingNetworkTokenVisa option
        WalletProvider: IssuingNetworkTokenWalletProvider option
    }

type IssuingNetworkTokenNetworkData with
    static member New(``type``: IssuingNetworkTokenNetworkDataType, ?device: IssuingNetworkTokenDevice, ?mastercard: IssuingNetworkTokenMastercard, ?visa: IssuingNetworkTokenVisa, ?walletProvider: IssuingNetworkTokenWalletProvider) =
        {
            Type = ``type``
            Device = device
            Mastercard = mastercard
            Visa = visa
            WalletProvider = walletProvider
        }

[<Struct>]
type IssuingPhysicalBundleFeaturesCardLogo =
    | Optional
    | Required
    | Unsupported

[<Struct>]
type IssuingPhysicalBundleFeaturesCarrierText =
    | Optional
    | Required
    | Unsupported

[<Struct>]
type IssuingPhysicalBundleFeaturesSecondLine =
    | Optional
    | Required
    | Unsupported

type IssuingPhysicalBundleFeatures =
    {
        /// The policy for how to use card logo images in a card design with this physical bundle.
        CardLogo: IssuingPhysicalBundleFeaturesCardLogo
        /// The policy for how to use carrier letter text in a card design with this physical bundle.
        CarrierText: IssuingPhysicalBundleFeaturesCarrierText
        /// The policy for how to use a second line on a card with this physical bundle.
        SecondLine: IssuingPhysicalBundleFeaturesSecondLine
    }

type IssuingPhysicalBundleFeatures with
    static member New(cardLogo: IssuingPhysicalBundleFeaturesCardLogo, carrierText: IssuingPhysicalBundleFeaturesCarrierText, secondLine: IssuingPhysicalBundleFeaturesSecondLine) =
        {
            CardLogo = cardLogo
            CarrierText = carrierText
            SecondLine = secondLine
        }

[<Struct>]
type IssuingPhysicalBundleStatus =
    | Active
    | Inactive
    | Review

[<Struct>]
type IssuingPhysicalBundleType =
    | Custom
    | Standard

/// A Physical Bundle represents the bundle of physical items - card stock, carrier letter, and envelope - that is shipped to a cardholder when you create a physical card.
type IssuingPhysicalBundle =
    {
        Features: IssuingPhysicalBundleFeatures
        /// Unique identifier for the object.
        Id: string
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        /// Friendly display name.
        Name: string
        /// Whether this physical bundle can be used to create cards.
        Status: IssuingPhysicalBundleStatus
        /// Whether this physical bundle is a standard Stripe offering or custom-made for you.
        Type: IssuingPhysicalBundleType
    }

type IssuingPhysicalBundle with
    static member New(features: IssuingPhysicalBundleFeatures, id: string, livemode: bool, name: string, status: IssuingPhysicalBundleStatus, ``type``: IssuingPhysicalBundleType) =
        {
            Features = features
            Id = id
            Livemode = livemode
            Name = name
            Status = status
            Type = ``type``
        }

module IssuingPhysicalBundle =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "issuing.physical_bundle"

