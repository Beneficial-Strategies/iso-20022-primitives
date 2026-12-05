// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of result after a media processing.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_Bn0yYJwREe-lcJUzP43V5g")]
[Description(@"Type of result after a media processing.")]
[Derivations(typeof(ATMMediaStatus1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMMediaStatusCode>))]
public enum ATMMediaStatusCode
{
    /// <summary>
    /// Item (such as a check) has been accepted.
    /// Encoded/decoded by serializers as &quot;ACPT&quot;.
    /// </summary>
    [EnumMember(Value = "ACPT")]
    [IsoId("_IeUJEJwREe-lcJUzP43V5g")]
    [Description(@"Item (such as a check) has been accepted.")]
    Accepted = 1,

    /// <summary>
    /// Item (such as a check) has been rejected.
    /// Encoded/decoded by serializers as &quot;REJT&quot;.
    /// </summary>
    [EnumMember(Value = "REJT")]
    [IsoId("_Msn8kJwREe-lcJUzP43V5g")]
    [Description(@"Item (such as a check) has been rejected.")]
    Rejected,
}
