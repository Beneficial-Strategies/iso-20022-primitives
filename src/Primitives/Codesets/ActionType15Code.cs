// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of action to be performed by the point of interaction (POI).
/// </summary>
[DataContract]
[Serializable]
[IsoId("_nJzoYZxFEe-Jl6tBAvMHqA")]
[Description(@"Type of action to be performed by the point of interaction (POI).")]
[DerivedFrom(typeof(ActionTypeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ActionType15Code>))]
public enum ActionType15Code
{
    /// <summary>
    /// Server busy, try later.
    /// Encoded/decoded by serializers as &quot;BUSY&quot;.
    /// </summary>
    [EnumMember(Value = "BUSY")]
    [IsoId("_nK4mcZxFEe-Jl6tBAvMHqA")]
    [Description(@"Server busy, try later.")]
    Busy = ActionTypeCode.Busy, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Capture the card.
    /// Encoded/decoded by serializers as &quot;CPTR&quot;.
    /// </summary>
    [EnumMember(Value = "CPTR")]
    [IsoId("_nK4mc5xFEe-Jl6tBAvMHqA")]
    [Description(@"Capture the card.")]
    CaptureCard = ActionTypeCode.CaptureCard, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Message to display, print or log.
    /// Encoded/decoded by serializers as &quot;DISP&quot;.
    /// </summary>
    [EnumMember(Value = "DISP")]
    [IsoId("_nK5NgZxFEe-Jl6tBAvMHqA")]
    [Description(@"Message to display, print or log.")]
    DisplayMessage = ActionTypeCode.DisplayMessage, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Payment application cannot propose to the merchant an override of the payment transaction.
    /// Encoded/decoded by serializers as &quot;NOVR&quot;.
    /// </summary>
    [EnumMember(Value = "NOVR")]
    [IsoId("_nK5Ng5xFEe-Jl6tBAvMHqA")]
    [Description(
        @"Payment application cannot propose to the merchant an override of the payment transaction."
    )]
    ForbidOverride = ActionTypeCode.ForbidOverride, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Additional identification required (passport, ID card, etc.).
    /// Encoded/decoded by serializers as &quot;RQID&quot;.
    /// </summary>
    [EnumMember(Value = "RQID")]
    [IsoId("_nK5NhZxFEe-Jl6tBAvMHqA")]
    [Description(@"Additional identification required (passport, ID card, etc.).")]
    IdentificationRequired = ActionTypeCode.IdentificationRequired, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Last PIN (Personal Identification Number) try.
    /// Encoded/decoded by serializers as &quot;PINL&quot;.
    /// </summary>
    [EnumMember(Value = "PINL")]
    [IsoId("_nK5Nh5xFEe-Jl6tBAvMHqA")]
    [Description(@"Last PIN (Personal Identification Number) try.")]
    PINLastTry = ActionTypeCode.PINLastTry, // same ordinal as derivation source for type conversions

    /// <summary>
    /// PIN (Personal Identification Number) is wrong, retry a PIN verification.
    /// Encoded/decoded by serializers as &quot;PINR&quot;.
    /// </summary>
    [EnumMember(Value = "PINR")]
    [IsoId("_nK5NiZxFEe-Jl6tBAvMHqA")]
    [Description(@"PIN (Personal Identification Number) is wrong, retry a PIN verification.")]
    PINRetry = ActionTypeCode.PINRetry, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Print a message.
    /// Encoded/decoded by serializers as &quot;PRNT&quot;.
    /// </summary>
    [EnumMember(Value = "PRNT")]
    [IsoId("_nK5Ni5xFEe-Jl6tBAvMHqA")]
    [Description(@"Print a message.")]
    PrintMessage = ActionTypeCode.PrintMessage, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Referral has to be performed.
    /// Encoded/decoded by serializers as &quot;RFRL&quot;.
    /// </summary>
    [EnumMember(Value = "RFRL")]
    [IsoId("_nK5NjZxFEe-Jl6tBAvMHqA")]
    [Description(@"Referral has to be performed.")]
    Referral = ActionTypeCode.Referral, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Request additional data through a displayed text and request confirmation by an attendant.
    /// Encoded/decoded by serializers as &quot;RQDT&quot;.
    /// </summary>
    [EnumMember(Value = "RQDT")]
    [IsoId("_nK5Nj5xFEe-Jl6tBAvMHqA")]
    [Description(
        @"Request additional data through a displayed text and request confirmation by an attendant."
    )]
    RequestData = ActionTypeCode.RequestData, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ask the cardholder to accept the currency conversion.
    /// Encoded/decoded by serializers as &quot;DCCQ&quot;.
    /// </summary>
    [EnumMember(Value = "DCCQ")]
    [IsoId("_nK5NkZxFEe-Jl6tBAvMHqA")]
    [Description(@"Ask the cardholder to accept the currency conversion.")]
    AcceptCurrencyConversion = ActionTypeCode.AcceptCurrencyConversion, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Fall-forward from contactless to chip card transaction required.
    /// Encoded/decoded by serializers as &quot;FLFW&quot;.
    /// </summary>
    [EnumMember(Value = "FLFW")]
    [IsoId("_nK5Nk5xFEe-Jl6tBAvMHqA")]
    [Description(@"Fall-forward from contactless to chip card transaction required.")]
    FallForward = ActionTypeCode.FallForward, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Request Cardholder Authentification through PIN insertion.
    /// Encoded/decoded by serializers as &quot;PINQ&quot;.
    /// </summary>
    [EnumMember(Value = "PINQ")]
    [IsoId("_nK5NlZxFEe-Jl6tBAvMHqA")]
    [Description(@"Request Cardholder Authentification through PIN insertion.")]
    PINRequest = ActionTypeCode.PINRequest, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Request Cardholder Authentification according to the ConsumerDeviceCardholderVerificationMethod.
    /// Encoded/decoded by serializers as &quot;CDCV&quot;.
    /// </summary>
    [EnumMember(Value = "CDCV")]
    [IsoId("_nK5Nl5xFEe-Jl6tBAvMHqA")]
    [Description(
        @"Request Cardholder Authentification according to the ConsumerDeviceCardholderVerificationMethod."
    )]
    ConsumerDeviceCardholderVerificationMethod = ActionTypeCode.ConsumerDeviceCardholderVerificationMethod, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Additional authentication of cardholder required.
    /// Encoded/decoded by serializers as &quot;CHDA&quot;.
    /// </summary>
    [EnumMember(Value = "CHDA")]
    [IsoId("_nK5NmZxFEe-Jl6tBAvMHqA")]
    [Description(@"Additional authentication of cardholder required.")]
    CardholderAuthentication = ActionTypeCode.CardholderAuthentication, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Recurring transactions is no more allowed for this card and for all merchants.
    /// Encoded/decoded by serializers as &quot;STAR&quot;.
    /// </summary>
    [EnumMember(Value = "STAR")]
    [IsoId("_nK5Nm5xFEe-Jl6tBAvMHqA")]
    [Description(@"Recurring transactions is no more allowed for this card and for all merchants.")]
    StopAllRecurring = ActionTypeCode.StopAllRecurring, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Cardholder has revocated this recurring transaction for this merchant.
    /// Encoded/decoded by serializers as &quot;STOR&quot;.
    /// </summary>
    [EnumMember(Value = "STOR")]
    [IsoId("_nK5NnZxFEe-Jl6tBAvMHqA")]
    [Description(@"Cardholder has revocated this recurring transaction for this merchant.")]
    StopOneRecurring = ActionTypeCode.StopOneRecurring, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Indicates that the account was updated and should be taken into account for future authorisation.
    /// Encoded/decoded by serializers as &quot;ACUP&quot;.
    /// </summary>
    [EnumMember(Value = "ACUP")]
    [IsoId("_nK5Nn5xFEe-Jl6tBAvMHqA")]
    [Description(
        @"Indicates that the account was updated and should be taken into account for future authorisation."
    )]
    AccountUpdate = ActionTypeCode.AccountUpdate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Indicates that the authorization should be resubmitted at a later time.
    /// Encoded/decoded by serializers as &quot;TALT&quot;.
    /// </summary>
    [EnumMember(Value = "TALT")]
    [IsoId("_nK5NoZxFEe-Jl6tBAvMHqA")]
    [Description(@"Indicates that the authorization should be resubmitted at a later time.")]
    TryAgainLater = ActionTypeCode.TryAgainLater, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Indicates that this account shouldn't be used anymore.
    /// Encoded/decoded by serializers as &quot;DNTA&quot;.
    /// </summary>
    [EnumMember(Value = "DNTA")]
    [IsoId("_nK5No5xFEe-Jl6tBAvMHqA")]
    [Description(@"Indicates that this account shouldn't be used anymore.")]
    DoNotTryAgain = ActionTypeCode.DoNotTryAgain, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Reference used to process the transaction has been created for this transaction and shouldn't be used for additional transactions.
    /// Encoded/decoded by serializers as &quot;NCOF&quot;.
    /// </summary>
    [EnumMember(Value = "NCOF")]
    [IsoId("_c4Rb4aDfEe-MRKYsaX6JDg")]
    [Description(@"Reference used to process the transaction has been created for this transaction and shouldn't be used for additional transactions.")]
    CardOnFileNotSupported = ActionTypeCode.CardOnFileNotSupported, // same ordinal as derivation source for type conversions
}
