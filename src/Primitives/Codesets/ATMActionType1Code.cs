// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of action that could be run on a configuration.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_o92iQJwsEe-XpuX9q9xjLg")]
[Description(@"Type of action that could be run on a configuration.")]
[DerivedFrom(typeof(ATMActionTypeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMActionType1Code>))]
public enum ATMActionType1Code
{
    /// <summary>
    /// The received configuration must be applied.
    /// Encoded/decoded by serializers as &quot;APLY&quot;.
    /// </summary>
    [EnumMember(Value = "APLY")]
    [IsoId("_IV7A4aDZEe-MRKYsaX6JDg")]
    [Description(@"The received configuration must be applied.")]
    Apply = ATMActionTypeCode.Apply, // same ordinal as derivation source for type conversions

    /// <summary>
    /// There is no specific action required with the received configuration.
    /// Encoded/decoded by serializers as &quot;NONE&quot;.
    /// </summary>
    [EnumMember(Value = "NONE")]
    [IsoId("_IbFNsaDZEe-MRKYsaX6JDg")]
    [Description(@"There is no specific action required with the received configuration.")]
    None = ATMActionTypeCode.None, // same ordinal as derivation source for type conversions
}
