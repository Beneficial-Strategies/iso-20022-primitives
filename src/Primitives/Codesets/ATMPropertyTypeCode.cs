// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Encoding type of the property.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_YGA2sJwREe-lcJUzP43V5g")]
[Description(@"Encoding type of the property.")]
[Derivations(typeof(ATMPropertyType1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMPropertyTypeCode>))]
public enum ATMPropertyTypeCode
{
    /// <summary>
    /// The property is encoded as a String.
    /// Encoded/decoded by serializers as &quot;STRG&quot;.
    /// </summary>
    [EnumMember(Value = "STRG")]
    [IsoId("_e8XqgJwREe-lcJUzP43V5g")]
    [Description(@"The property is encoded as a String.")]
    String = 1,

    /// <summary>
    /// The property is encoded as a Number.
    /// Encoded/decoded by serializers as &quot;NMBR&quot;.
    /// </summary>
    [EnumMember(Value = "NMBR")]
    [IsoId("_jKsFEJwREe-lcJUzP43V5g")]
    [Description(@"The property is encoded as a Number.")]
    Number,

    /// <summary>
    /// The property is encoded as a Boolean.
    /// Encoded/decoded by serializers as &quot;BOOL&quot;.
    /// </summary>
    [EnumMember(Value = "BOOL")]
    [IsoId("_nZH0YJwREe-lcJUzP43V5g")]
    [Description(@"The property is encoded as a Boolean.")]
    Boolean,

    /// <summary>
    /// The property is encoded in JSON.
    /// Encoded/decoded by serializers as &quot;JSON&quot;.
    /// </summary>
    [EnumMember(Value = "JSON")]
    [IsoId("_rnmnAJwREe-lcJUzP43V5g")]
    [Description(@"The property is encoded in JSON.")]
    JSON,

    /// <summary>
    /// The property is a CSV string representing a table of data.
    /// Encoded/decoded by serializers as &quot;CSVF&quot;.
    /// </summary>
    [EnumMember(Value = "CSVF")]
    [IsoId("_v2AhIJwREe-lcJUzP43V5g")]
    [Description(@"The property is a CSV string representing a table of data.")]
    CSV,
}
