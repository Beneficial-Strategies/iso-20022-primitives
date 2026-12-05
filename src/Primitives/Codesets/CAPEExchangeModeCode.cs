// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of exchange supported by a host.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_oLkIgJwSEe-lcJUzP43V5g")]
[Description(@"Type of exchange supported by a host.")]
[Derivations(typeof(CAPEExchangeMode1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<CAPEExchangeModeCode>))]
public enum CAPEExchangeModeCode
{
    /// <summary>
    /// With this protocol, the communication is done through message exchanges.
    /// Encoded/decoded by serializers as &quot;MSGE&quot;.
    /// </summary>
    [EnumMember(Value = "MSGE")]
    [IsoId("_vB9_oJwSEe-lcJUzP43V5g")]
    [Description(@"With this protocol, the communication is done through message exchanges.")]
    ExchangeByMessage = 1,

    /// <summary>
    /// With this protocol, the communication is done through calls to API.
    /// Encoded/decoded by serializers as &quot;APIE&quot;.
    /// </summary>
    [EnumMember(Value = "APIE")]
    [IsoId("_zQWroJwSEe-lcJUzP43V5g")]
    [Description(@"With this protocol, the communication is done through calls to API.")]
    ExchangeByAPI,
}
