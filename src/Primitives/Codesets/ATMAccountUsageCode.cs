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
[IsoId("_X_tFQJwPEe-lcJUzP43V5g")]
[Description(@"Type of usage for an account.")]
[Derivations(typeof(ATMAccountUsage1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMAccountUsageCode>))]
public enum ATMAccountUsageCode
{
    /// <summary>
    /// Source account.
    /// Encoded/decoded by serializers as &quot;SRCE&quot;.
    /// </summary>
    [EnumMember(Value = "SRCE")]
    [IsoId("_fBXxMJwPEe-lcJUzP43V5g")]
    [Description(@"Source account.")]
    Source = 1,

    /// <summary>
    /// Destination account.
    /// Encoded/decoded by serializers as &quot;DSTN&quot;.
    /// </summary>
    [EnumMember(Value = "DSTN")]
    [IsoId("_jPySYJwPEe-lcJUzP43V5g")]
    [Description(@"Destination account.")]
    Destination,

    /// <summary>
    /// Can be both the source and the destination account.
    /// Encoded/decoded by serializers as &quot;BOTH&quot;.
    /// </summary>
    [EnumMember(Value = "BOTH")]
    [IsoId("_neRFAJwPEe-lcJUzP43V5g")]
    [Description(@"Can be both the source and the destination account.")]
    Both,
}
