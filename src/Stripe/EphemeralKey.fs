namespace Stripe.EphemeralKey

open System.Text.Json.Serialization
open FunStripe
open System

/// Ephemeral keys give the SDKs (like Stripe's mobile SDKs and Issuing Elements) temporary, scoped access to a specific
/// resource, such as a Customer, Issuing Card, or Identity VerificationSession, without exposing your secret API key.
/// Related guides: [Using Issuing Elements](https://docs.stripe.com/issuing/elements).
[<System.CodeDom.Compiler.GeneratedCode("FunStripe", "3.4.0")>]
type EphemeralKey =
    {
        /// Time at which the object was created. Measured in seconds since the Unix epoch.
        Created: DateTime
        /// Time at which the key will expire. Measured in seconds since the Unix epoch.
        Expires: DateTime
        /// Unique identifier for the object.
        Id: string
        /// If the object exists in live mode, the value is `true`. Otherwise, the value is `false`, including for objects in a sandbox.
        Livemode: bool
        /// The key's secret. You can use this value to make authorized requests to the Stripe API.
        Secret: string option
    }

type EphemeralKey with
    static member New(created: DateTime, expires: DateTime, id: string, livemode: bool, ?secret: string) =
        {
            Created = created
            Expires = expires
            Id = id
            Livemode = livemode
            Secret = secret
        }

module EphemeralKey =
    ///String representing the object's type. Objects of the same type share the same value.
    let object = "ephemeral_key"

