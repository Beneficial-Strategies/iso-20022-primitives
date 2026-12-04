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
[IsoId("_9hM1EJwtEe-XpuX9q9xjLg")]
[Description(@"Encoding type of the property.")]
[DerivedFrom(typeof(ATMPropertyTypeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMPropertyType1Code>))]
public enum ATMPropertyType1Code
{
    /// <summary>
    /// The property is encoded as a String.
    /// Encoded/decoded by serializers as &quot;STRG&quot;.
    /// </summary>
    [EnumMember(Value = "STRG")]
    [IsoId("_rMunsaDZEe-MRKYsaX6JDg")]
    [Description(@"The property is encoded as a String.")]
    String = ATMPropertyTypeCode.String, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The property is encoded as a Number.
    /// Encoded/decoded by serializers as &quot;NMBR&quot;.
    /// </summary>
    [EnumMember(Value = "NMBR")]
    [IsoId("_rgsFgaDZEe-MRKYsaX6JDg")]
    [Description(@"The property is encoded as a Number.")]
    Number = ATMPropertyTypeCode.Number, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The property is encoded as a Boolean.
    /// Encoded/decoded by serializers as &quot;BOOL&quot;.
    /// </summary>
    [EnumMember(Value = "BOOL")]
    [IsoId("_r1XVAaDZEe-MRKYsaX6JDg")]
    [Description(@"The property is encoded as a Boolean.")]
    Boolean = ATMPropertyTypeCode.Boolean, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The property is encoded in JSON.
    /// Encoded/decoded by serializers as &quot;JSON&quot;.
    /// </summary>
    [EnumMember(Value = "JSON")]
    [IsoId("_sJvCgaDZEe-MRKYsaX6JDg")]
    [Description(@"The property is encoded in JSON.")]
    JSON = ATMPropertyTypeCode.JSON, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The property is a CSV string representing a table of data.
    /// Encoded/decoded by serializers as &quot;CSVF&quot;.
    /// </summary>
    [EnumMember(Value = "CSVF")]
    [IsoId("_sXE68aDZEe-MRKYsaX6JDg")]
    [Description(@"The property is a CSV string representing a table of data.")]
    CSV = ATMPropertyTypeCode.CSV, // same ordinal as derivation source for type conversions
}
