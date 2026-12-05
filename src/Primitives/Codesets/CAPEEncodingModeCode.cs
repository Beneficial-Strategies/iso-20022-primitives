// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Mode of data encoding supported by exchanges.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_RteK0JwSEe-lcJUzP43V5g")]
[Description(@"Mode of data encoding supported by exchanges.")]
[Derivations(typeof(CAPEEncodingMode1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<CAPEEncodingModeCode>))]
public enum CAPEEncodingModeCode
{
    /// <summary>
    /// Data exchanged with the protocol between both parties are encoded in XML.
    /// Encoded/decoded by serializers as &quot;XMLE&quot;.
    /// </summary>
    [EnumMember(Value = "XMLE")]
    [IsoId("_YjwGIJwSEe-lcJUzP43V5g")]
    [Description(@"Data exchanged with the protocol between both parties are encoded in XML.")]
    XMLEncoding = 1,

    /// <summary>
    /// Data exchanged with the protocol between both parties are encoded in JSON.
    /// Encoded/decoded by serializers as &quot;JSON&quot;.
    /// </summary>
    [EnumMember(Value = "JSON")]
    [IsoId("_cyPf0JwSEe-lcJUzP43V5g")]
    [Description(@"Data exchanged with the protocol between both parties are encoded in JSON.")]
    JSONEncoding,
}
