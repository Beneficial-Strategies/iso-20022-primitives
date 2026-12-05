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
[IsoId("_y3ltsJwPEe-lcJUzP43V5g")]
[Description(@"Type of action that could be run on a configuration.")]
[Derivations(typeof(ATMActionType1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMActionTypeCode>))]
public enum ATMActionTypeCode
{
    /// <summary>
    /// The received configuration must be applied.
    /// Encoded/decoded by serializers as &quot;APLY&quot;.
    /// </summary>
    [EnumMember(Value = "APLY")]
    [IsoId("_5t-9wJwPEe-lcJUzP43V5g")]
    [Description(@"The received configuration must be applied.")]
    Apply = 1,

    /// <summary>
    /// There is no specific action required with the received configuration.
    /// Encoded/decoded by serializers as &quot;NONE&quot;.
    /// </summary>
    [EnumMember(Value = "NONE")]
    [IsoId("_98aGAJwPEe-lcJUzP43V5g")]
    [Description(@"There is no specific action required with the received configuration.")]
    None,
}
