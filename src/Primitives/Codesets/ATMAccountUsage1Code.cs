// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of usage for an account.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_NguewJwsEe-XpuX9q9xjLg")]
[Description(@"Type of usage for an account.")]
[DerivedFrom(typeof(ATMAccountUsageCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMAccountUsage1Code>))]
public enum ATMAccountUsage1Code
{
    /// <summary>
    /// Can be both the source and the destination account.
    /// Encoded/decoded by serializers as &quot;BOTH&quot;.
    /// </summary>
    [EnumMember(Value = "BOTH")]
    [IsoId("_8Z560aDYEe-MRKYsaX6JDg")]
    [Description(@"Can be both the source and the destination account.")]
    Both = ATMAccountUsageCode.Both, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Destination account.
    /// Encoded/decoded by serializers as &quot;DSTN&quot;.
    /// </summary>
    [EnumMember(Value = "DSTN")]
    [IsoId("_8iHboaDYEe-MRKYsaX6JDg")]
    [Description(@"Destination account.")]
    Destination = ATMAccountUsageCode.Destination, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Source account.
    /// Encoded/decoded by serializers as &quot;SRCE&quot;.
    /// </summary>
    [EnumMember(Value = "SRCE")]
    [IsoId("_8s9ZsaDYEe-MRKYsaX6JDg")]
    [Description(@"Source account.")]
    Source = ATMAccountUsageCode.Source, // same ordinal as derivation source for type conversions
}
