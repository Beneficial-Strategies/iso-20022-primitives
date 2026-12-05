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
[IsoId("_P-RX4JwvEe-XpuX9q9xjLg")]
[Description(@"Type of exchange supported by a host.")]
[DerivedFrom(typeof(CAPEExchangeModeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<CAPEExchangeMode1Code>))]
public enum CAPEExchangeMode1Code
{
    /// <summary>
    /// With this protocol, the communication is done through calls to API.
    /// Encoded/decoded by serializers as &quot;APIE&quot;.
    /// </summary>
    [EnumMember(Value = "APIE")]
    [IsoId("__XlXcaDZEe-MRKYsaX6JDg")]
    [Description(@"With this protocol, the communication is done through calls to API.")]
    ExchangeByAPI = CAPEExchangeModeCode.ExchangeByAPI, // same ordinal as derivation source for type conversions

    /// <summary>
    /// With this protocol, the communication is done through message exchanges.
    /// Encoded/decoded by serializers as &quot;MSGE&quot;.
    /// </summary>
    [EnumMember(Value = "MSGE")]
    [IsoId("__X6HkaDZEe-MRKYsaX6JDg")]
    [Description(@"With this protocol, the communication is done through message exchanges.")]
    ExchangeByMessage = CAPEExchangeModeCode.ExchangeByMessage, // same ordinal as derivation source for type conversions
}
