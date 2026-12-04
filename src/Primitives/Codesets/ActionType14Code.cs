// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Action associated with a result.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_xfeDoXHGEe60F8I8TAMKmg")]
[Description(@"Action associated with a result.")]
[DerivedFrom(typeof(ActionTypeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ActionType14Code>))]
public enum ActionType14Code
{
    /// <summary>
    /// Contact card issuer.
    /// Encoded/decoded by serializers as &quot;CNTI&quot;.
    /// </summary>
    [EnumMember(Value = "CNTI")]
    [IsoId("_xr7yUXHGEe60F8I8TAMKmg")]
    [Description(@"Contact card issuer.")]
    ContactIssuer = ActionTypeCode.ContactIssuer, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Refer to card issuer's special conditions.
    /// Encoded/decoded by serializers as &quot;CNIS&quot;.
    /// </summary>
    [EnumMember(Value = "CNIS")]
    [IsoId("_xr7yU3HGEe60F8I8TAMKmg")]
    [Description(@"Refer to card issuer's special conditions.")]
    ContactIssuerSpecialConditions = ActionTypeCode.ContactIssuerSpecialConditions, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Contact acquirer.
    /// Encoded/decoded by serializers as &quot;CNTA&quot;.
    /// </summary>
    [EnumMember(Value = "CNTA")]
    [IsoId("_xr7yVXHGEe60F8I8TAMKmg")]
    [Description(@"Contact acquirer.")]
    ContactAcquirer = ActionTypeCode.ContactAcquirer, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Card acceptor to call acquirer's security department.
    /// Encoded/decoded by serializers as &quot;CNAS&quot;.
    /// </summary>
    [EnumMember(Value = "CNAS")]
    [IsoId("_xr7yV3HGEe60F8I8TAMKmg")]
    [Description(@"Card acceptor to call acquirer's security department.")]
    ContactAcquirerSecurity = ActionTypeCode.ContactAcquirerSecurity, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Capture the card.
    /// Encoded/decoded by serializers as &quot;CPTR&quot;.
    /// </summary>
    [EnumMember(Value = "CPTR")]
    [IsoId("_xr7yWXHGEe60F8I8TAMKmg")]
    [Description(@"Capture the card.")]
    CaptureCard = ActionTypeCode.CaptureCard, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Additional verification of cardholder required.
    /// Encoded/decoded by serializers as &quot;CHDV&quot;.
    /// </summary>
    [EnumMember(Value = "CHDV")]
    [IsoId("_xr7yW3HGEe60F8I8TAMKmg")]
    [Description(@"Additional verification of cardholder required.")]
    CardholderVerification = ActionTypeCode.CardholderVerification, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Manage account as a VIP one.
    /// Encoded/decoded by serializers as &quot;VIPM&quot;.
    /// </summary>
    [EnumMember(Value = "VIPM")]
    [IsoId("_xr7yXXHGEe60F8I8TAMKmg")]
    [Description(@"Manage account as a VIP one.")]
    VIPAccountManagement = ActionTypeCode.VIPAccountManagement, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Track provided in the response must be updated on the card.
    /// Encoded/decoded by serializers as &quot;TRCK&quot;.
    /// </summary>
    [EnumMember(Value = "TRCK")]
    [IsoId("_xr7yX3HGEe60F8I8TAMKmg")]
    [Description(@"Track provided in the response must be updated on the card.")]
    UpdateTrack = ActionTypeCode.UpdateTrack, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Transaction to be re-entered.
    /// Encoded/decoded by serializers as &quot;TRXR&quot;.
    /// </summary>
    [EnumMember(Value = "TRXR")]
    [IsoId("_xr7yYXHGEe60F8I8TAMKmg")]
    [Description(@"Transaction to be re-entered.")]
    ReEnterTransaction = ActionTypeCode.ReEnterTransaction, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other action defined at national level.
    /// Encoded/decoded by serializers as &quot;OTHN&quot;.
    /// </summary>
    [EnumMember(Value = "OTHN")]
    [IsoId("_xr7yY3HGEe60F8I8TAMKmg")]
    [Description(@"Other action defined at national level.")]
    OtherNational = ActionTypeCode.OtherNational, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other action defined at private level
    /// Encoded/decoded by serializers as &quot;OTHP&quot;.
    /// </summary>
    [EnumMember(Value = "OTHP")]
    [IsoId("_xr7yZXHGEe60F8I8TAMKmg")]
    [Description(@"Other action defined at private level")]
    OtherPrivate = ActionTypeCode.OtherPrivate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Signature required.
    /// Encoded/decoded by serializers as &quot;SIGN&quot;.
    /// </summary>
    [EnumMember(Value = "SIGN")]
    [IsoId("_xr7yZ3HGEe60F8I8TAMKmg")]
    [Description(@"Signature required.")]
    Signature = ActionTypeCode.Signature, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Activate device or service.
    /// Encoded/decoded by serializers as &quot;ACTV&quot;.
    /// </summary>
    [EnumMember(Value = "ACTV")]
    [IsoId("_-_WJIXHGEe60F8I8TAMKmg")]
    [Description(@"Activate device or service.")]
    Activate = ActionTypeCode.Activate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Deactivate device or service.
    /// Encoded/decoded by serializers as &quot;DEAC&quot;.
    /// </summary>
    [EnumMember(Value = "DEAC")]
    [IsoId("__zPEMXHGEe60F8I8TAMKmg")]
    [Description(@"Deactivate device or service.")]
    Deactivate = ActionTypeCode.Deactivate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Message to display, print or log.
    /// Encoded/decoded by serializers as &quot;DISP&quot;.
    /// </summary>
    [EnumMember(Value = "DISP")]
    [IsoId("_Aj8IYXHHEe60F8I8TAMKmg")]
    [Description(@"Message to display, print or log.")]
    DisplayMessage = ActionTypeCode.DisplayMessage, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Update a data file.
    /// Encoded/decoded by serializers as &quot;FUPD&quot;.
    /// </summary>
    [EnumMember(Value = "FUPD")]
    [IsoId("_Bgbl0XHHEe60F8I8TAMKmg")]
    [Description(@"Update a data file.")]
    FileUpdate = ActionTypeCode.FileUpdate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Print a message.
    /// Encoded/decoded by serializers as &quot;PRNT&quot;.
    /// </summary>
    [EnumMember(Value = "PRNT")]
    [IsoId("_CjLcQXHHEe60F8I8TAMKmg")]
    [Description(@"Print a message.")]
    PrintMessage = ActionTypeCode.PrintMessage, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Send a message.
    /// Encoded/decoded by serializers as &quot;SNDM&quot;.
    /// </summary>
    [EnumMember(Value = "SNDM")]
    [IsoId("_DE4bIXHHEe60F8I8TAMKmg")]
    [Description(@"Send a message.")]
    SendMessage = ActionTypeCode.SendMessage, // same ordinal as derivation source for type conversions
}
