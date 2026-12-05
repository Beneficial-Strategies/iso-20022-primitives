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
[IsoId("_icvJMJwtEe-XpuX9q9xjLg")]
[Description(@"Type of result after a media processing.")]
[DerivedFrom(typeof(ATMMediaStatusCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMMediaStatus1Code>))]
public enum ATMMediaStatus1Code
{
    /// <summary>
    /// Item (such as a check) has been accepted.
    /// Encoded/decoded by serializers as &quot;ACPT&quot;.
    /// </summary>
    [EnumMember(Value = "ACPT")]
    [IsoId("_neHA4aDZEe-MRKYsaX6JDg")]
    [Description(@"Item (such as a check) has been accepted.")]
    Accepted = ATMMediaStatusCode.Accepted, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Item (such as a check) has been rejected.
    /// Encoded/decoded by serializers as &quot;REJT&quot;.
    /// </summary>
    [EnumMember(Value = "REJT")]
    [IsoId("_ni7PcaDZEe-MRKYsaX6JDg")]
    [Description(@"Item (such as a check) has been rejected.")]
    Rejected = ATMMediaStatusCode.Rejected, // same ordinal as derivation source for type conversions
}
