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
[IsoId("_JVxyAJwQEe-lcJUzP43V5g")]
[Description(@"Status of a cassette in an ATM.")]
[Derivations(typeof(ATMCassetteStatus1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMCassetteStatusCode>))]
public enum ATMCassetteStatusCode
{
    /// <summary>
    /// The cash unit is in a good state.
    /// Encoded/decoded by serializers as &quot;CUOK&quot;.
    /// </summary>
    [EnumMember(Value = "CUOK")]
    [IsoId("_QMLCEJwQEe-lcJUzP43V5g")]
    [Description(@"The cash unit is in a good state.")]
    Ok = 1,

    /// <summary>
    /// The cash unit is full.
    /// Encoded/decoded by serializers as &quot;CUFL&quot;.
    /// </summary>
    [EnumMember(Value = "CUFL")]
    [IsoId("_UajuEJwQEe-lcJUzP43V5g")]
    [Description(@"The cash unit is full.")]
    Full,

    /// <summary>
    /// The cash unit is high, that is it has reached or exceeded the threshold defined for this cassette.
    /// Encoded/decoded by serializers as &quot;CUHG&quot;.
    /// </summary>
    [EnumMember(Value = "CUHG")]
    [IsoId("_YpDHwJwQEe-lcJUzP43V5g")]
    [Description(
        @"The cash unit is high, that is it has reached or exceeded the threshold defined for this cassette."
    )]
    High,

    /// <summary>
    /// The cash unit is low, that is it has reached or is below the threshold defined for this cassette.
    /// Encoded/decoded by serializers as &quot;CULW&quot;.
    /// </summary>
    [EnumMember(Value = "CULW")]
    [IsoId("_c3mL0JwQEe-lcJUzP43V5g")]
    [Description(
        @"The cash unit is low, that is it has reached or is below the threshold defined for this cassette."
    )]
    Low,

    /// <summary>
    /// The cash unit is empty.
    /// Encoded/decoded by serializers as &quot;CUMT&quot;.
    /// </summary>
    [EnumMember(Value = "CUMT")]
    [IsoId("_hGIo0JwQEe-lcJUzP43V5g")]
    [Description(@"The cash unit is empty.")]
    Empty,

    /// <summary>
    /// The cash unit is inoperative.
    /// Encoded/decoded by serializers as &quot;CUNP&quot;.
    /// </summary>
    [EnumMember(Value = "CUNP")]
    [IsoId("_lUp3sJwQEe-lcJUzP43V5g")]
    [Description(@"The cash unit is inoperative.")]
    Inoperative,

    /// <summary>
    /// The cash unit is missing.
    /// Encoded/decoded by serializers as &quot;CUMS&quot;.
    /// </summary>
    [EnumMember(Value = "CUMS")]
    [IsoId("_pjG1IJwQEe-lcJUzP43V5g")]
    [Description(@"The cash unit is missing.")]
    Missing,

    /// <summary>
    /// The values of this cash unit are not available.
    /// Encoded/decoded by serializers as &quot;CUNA&quot;.
    /// </summary>
    [EnumMember(Value = "CUNA")]
    [IsoId("_txh9YJwQEe-lcJUzP43V5g")]
    [Description(@"The values of this cash unit are not available.")]
    NotAvailable,

    /// <summary>
    /// There are no reference values available for this cash unit.
    /// Encoded/decoded by serializers as &quot;CUNR&quot;.
    /// </summary>
    [EnumMember(Value = "CUNR")]
    [IsoId("_x__h4JwQEe-lcJUzP43V5g")]
    [Description(@"There are no reference values available for this cash unit.")]
    NoReference,

    /// <summary>
    /// The device has been inserted when the device was not in an exchange state.
    /// Encoded/decoded by serializers as &quot;CUMP&quot;.
    /// </summary>
    [EnumMember(Value = "CUMP")]
    [IsoId("_2OdGYJwQEe-lcJUzP43V5g")]
    [Description(@"The device has been inserted when the device was not in an exchange state.")]
    Manipulated,
}
