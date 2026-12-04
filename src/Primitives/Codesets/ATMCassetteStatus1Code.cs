// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Status of a cassette in an ATM.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_ECkFwJwtEe-XpuX9q9xjLg")]
[Description(@"Status of a cassette in an ATM.")]
[DerivedFrom(typeof(ATMCassetteStatusCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMCassetteStatus1Code>))]
public enum ATMCassetteStatus1Code
{
    /// <summary>
    /// The cash unit is in a good state.
    /// Encoded/decoded by serializers as &quot;CUOK&quot;.
    /// </summary>
    [EnumMember(Value = "CUOK")]
    [IsoId("_R7sBQaDZEe-MRKYsaX6JDg")]
    [Description(@"The cash unit is in a good state.")]
    Ok = ATMCassetteStatusCode.Ok, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The cash unit is full.
    /// Encoded/decoded by serializers as &quot;CUFL&quot;.
    /// </summary>
    [EnumMember(Value = "CUFL")]
    [IsoId("_SblCQaDZEe-MRKYsaX6JDg")]
    [Description(@"The cash unit is full.")]
    Full = ATMCassetteStatusCode.Full, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The cash unit is high, that is it has reached or exceeded the threshold defined for this cassette.
    /// Encoded/decoded by serializers as &quot;CUHG&quot;.
    /// </summary>
    [EnumMember(Value = "CUHG")]
    [IsoId("_aoVoUaDZEe-MRKYsaX6JDg")]
    [Description(
        @"The cash unit is high, that is it has reached or exceeded the threshold defined for this cassette."
    )]
    High = ATMCassetteStatusCode.High, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The cash unit is low, that is it has reached or is below the threshold defined for this cassette.
    /// Encoded/decoded by serializers as &quot;CULW&quot;.
    /// </summary>
    [EnumMember(Value = "CULW")]
    [IsoId("_bdXy4aDZEe-MRKYsaX6JDg")]
    [Description(
        @"The cash unit is low, that is it has reached or is below the threshold defined for this cassette."
    )]
    Low = ATMCassetteStatusCode.Low, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The cash unit is empty.
    /// Encoded/decoded by serializers as &quot;CUMT&quot;.
    /// </summary>
    [EnumMember(Value = "CUMT")]
    [IsoId("_cIKcUaDZEe-MRKYsaX6JDg")]
    [Description(@"The cash unit is empty.")]
    Empty = ATMCassetteStatusCode.Empty, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The cash unit is inoperative.
    /// Encoded/decoded by serializers as &quot;CUNP&quot;.
    /// </summary>
    [EnumMember(Value = "CUNP")]
    [IsoId("_dBuhkaDZEe-MRKYsaX6JDg")]
    [Description(@"The cash unit is inoperative.")]
    Inoperative = ATMCassetteStatusCode.Inoperative, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The cash unit is missing.
    /// Encoded/decoded by serializers as &quot;CUMS&quot;.
    /// </summary>
    [EnumMember(Value = "CUMS")]
    [IsoId("_dnYzYaDZEe-MRKYsaX6JDg")]
    [Description(@"The cash unit is missing.")]
    Missing = ATMCassetteStatusCode.Missing, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The values of this cash unit are not available.
    /// Encoded/decoded by serializers as &quot;CUNA&quot;.
    /// </summary>
    [EnumMember(Value = "CUNA")]
    [IsoId("_eHWs4aDZEe-MRKYsaX6JDg")]
    [Description(@"The values of this cash unit are not available.")]
    NotAvailable = ATMCassetteStatusCode.NotAvailable, // same ordinal as derivation source for type conversions

    /// <summary>
    /// There are no reference values available for this cash unit.
    /// Encoded/decoded by serializers as &quot;CUNR&quot;.
    /// </summary>
    [EnumMember(Value = "CUNR")]
    [IsoId("_e2bZYaDZEe-MRKYsaX6JDg")]
    [Description(@"There are no reference values available for this cash unit.")]
    NoReference = ATMCassetteStatusCode.NoReference, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The device has been inserted when the device was not in an exchange state.
    /// Encoded/decoded by serializers as &quot;CUMP&quot;.
    /// </summary>
    [EnumMember(Value = "CUMP")]
    [IsoId("_fIqY4aDZEe-MRKYsaX6JDg")]
    [Description(@"The device has been inserted when the device was not in an exchange state.")]
    Manipulated = ATMCassetteStatusCode.Manipulated, // same ordinal as derivation source for type conversions
}
