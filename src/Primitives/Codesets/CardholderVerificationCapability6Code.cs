// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Capability of verifying the cardholder's identity or authenticity.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_cXnnsWP0EfCX7uJiAWHfoQ")]
[Description(@"Capability of verifying the cardholder's identity or authenticity.")]
[DerivedFrom(typeof(CardholderVerificationCapabilityCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<CardholderVerificationCapability6Code>))]
public enum CardholderVerificationCapability6Code
{
    /// <summary>
    /// Account based digital signature.
    /// Encoded/decoded by serializers as &quot;APKI&quot;.
    /// </summary>
    [EnumMember(Value = "APKI")]
    [IsoId("_caD3sWP0EfCX7uJiAWHfoQ")]
    [Description(@"Account based digital signature.")]
    AccountDigitalSignature = CardholderVerificationCapabilityCode.AccountDigitalSignature, // same ordinal as derivation source for type conversions

    /// <summary>
    /// No cardholder verification capability.
    /// Encoded/decoded by serializers as &quot;NOVF&quot;.
    /// </summary>
    [EnumMember(Value = "NOVF")]
    [IsoId("_caD3s2P0EfCX7uJiAWHfoQ")]
    [Description(@"No cardholder verification capability.")]
    NoCapabilities = CardholderVerificationCapabilityCode.NoCapabilities, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Offline biographics.
    /// Encoded/decoded by serializers as &quot;FBIG&quot;.
    /// </summary>
    [EnumMember(Value = "FBIG")]
    [IsoId("_caD3tWP0EfCX7uJiAWHfoQ")]
    [Description(@"Offline biographics.")]
    OfflineBiographics = CardholderVerificationCapabilityCode.OfflineBiographics, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Offline biometrics.
    /// Encoded/decoded by serializers as &quot;FBIO&quot;.
    /// </summary>
    [EnumMember(Value = "FBIO")]
    [IsoId("_caD3t2P0EfCX7uJiAWHfoQ")]
    [Description(@"Offline biometrics.")]
    OfflineBiometrics = CardholderVerificationCapabilityCode.OfflineBiometrics, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Offline digital signature analysis.
    /// Encoded/decoded by serializers as &quot;FDSG&quot;.
    /// </summary>
    [EnumMember(Value = "FDSG")]
    [IsoId("_caD3uWP0EfCX7uJiAWHfoQ")]
    [Description(@"Offline digital signature analysis.")]
    OfflineDigitalSignature = CardholderVerificationCapabilityCode.OfflineDigitalSignature, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Offline PIN in clear (Personal Identification Number).
    /// Encoded/decoded by serializers as &quot;FCPN&quot;.
    /// </summary>
    [EnumMember(Value = "FCPN")]
    [IsoId("_caD3u2P0EfCX7uJiAWHfoQ")]
    [Description(@"Offline PIN in clear (Personal Identification Number).")]
    OfflinePINClear = CardholderVerificationCapabilityCode.OfflinePINClear, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Offline PIN encrypted (Personal Identification Number).
    /// Encoded/decoded by serializers as &quot;FEPN&quot;.
    /// </summary>
    [EnumMember(Value = "FEPN")]
    [IsoId("_caD3vWP0EfCX7uJiAWHfoQ")]
    [Description(@"Offline PIN encrypted (Personal Identification Number).")]
    OfflinePINEncrypted = CardholderVerificationCapabilityCode.OfflinePINEncrypted, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Online biometrics.
    /// Encoded/decoded by serializers as &quot;NBIO&quot;.
    /// </summary>
    [EnumMember(Value = "NBIO")]
    [IsoId("_caD3v2P0EfCX7uJiAWHfoQ")]
    [Description(@"Online biometrics.")]
    OnLineBiometrics = CardholderVerificationCapabilityCode.OnLineBiometrics, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Online PIN (Personal Identification Number).
    /// Encoded/decoded by serializers as &quot;NPIN&quot;.
    /// </summary>
    [EnumMember(Value = "NPIN")]
    [IsoId("_caD3wWP0EfCX7uJiAWHfoQ")]
    [Description(@"Online PIN (Personal Identification Number).")]
    OnLinePIN = CardholderVerificationCapabilityCode.OnLinePIN, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Handwritten signature verification
    /// Encoded/decoded by serializers as &quot;SIGN&quot;.
    /// </summary>
    [EnumMember(Value = "SIGN")]
    [IsoId("_caD3x2P0EfCX7uJiAWHfoQ")]
    [Description(@"Handwritten signature verification")]
    Signature = CardholderVerificationCapabilityCode.Signature, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Cardholder verification capability unspecified.
    /// Encoded/decoded by serializers as &quot;UNSP&quot;.
    /// </summary>
    [EnumMember(Value = "UNSP")]
    [IsoId("_caD3yWP0EfCX7uJiAWHfoQ")]
    [Description(@"Cardholder verification capability unspecified.")]
    Unspecified = CardholderVerificationCapabilityCode.Unspecified, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Recognition by voice.
    /// Encoded/decoded by serializers as &quot;VORN&quot;.
    /// </summary>
    [EnumMember(Value = "VORN")]
    [IsoId("_caD3y2P0EfCX7uJiAWHfoQ")]
    [Description(@"Recognition by voice.")]
    VoiceRecognition = CardholderVerificationCapabilityCode.VoiceRecognition, // same ordinal as derivation source for type conversions

    /// <summary>
    /// PKI (Public Key Infrastructure) based digital signature.
    /// Encoded/decoded by serializers as &quot;PKIS&quot;.
    /// </summary>
    [EnumMember(Value = "PKIS")]
    [IsoId("_caD3zWP0EfCX7uJiAWHfoQ")]
    [Description(@"PKI (Public Key Infrastructure) based digital signature.")]
    PKISignature = CardholderVerificationCapabilityCode.PKISignature, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Device has no pin entry capability.
    /// Encoded/decoded by serializers as &quot;NOPN&quot;.
    /// </summary>
    [EnumMember(Value = "NOPN")]
    [IsoId("_caD3z2P0EfCX7uJiAWHfoQ")]
    [Description(@"Device has no pin entry capability.")]
    NoPINEntry = CardholderVerificationCapabilityCode.NoPINEntry, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Device has no online pin entry capability.
    /// Encoded/decoded by serializers as &quot;NOOP&quot;.
    /// </summary>
    [EnumMember(Value = "NOOP")]
    [IsoId("_caD30WP0EfCX7uJiAWHfoQ")]
    [Description(@"Device has no online pin entry capability.")]
    NoOnLinePINEntry = CardholderVerificationCapabilityCode.NoOnLinePINEntry, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other cardholder verification capabilities.
    /// Encoded/decoded by serializers as &quot;OTHR&quot;.
    /// </summary>
    [EnumMember(Value = "OTHR")]
    [IsoId("_MvJ4MX3WEfCmC4yYaU27Kg")]
    [Description(@"Other cardholder verification capabilities.")]
    Other = CardholderVerificationCapabilityCode.Other, // same ordinal as derivation source for type conversions
}
