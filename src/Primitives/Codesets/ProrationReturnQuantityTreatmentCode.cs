// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Indicates how prorated instructions will be handled when the prorated entitlement results in less than the minimum denomination.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_TBRWcHGzEe6S2Llv74R19w")]
[Description(
    @"Indicates how prorated instructions will be handled when the prorated entitlement results in less than the minimum denomination."
)]
[Derivations(typeof(ProrationReturnQuantityTreatment1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ProrationReturnQuantityTreatmentCode>))]
public enum ProrationReturnQuantityTreatmentCode
{
    /// <summary>
    /// Prorated instructions which result in less than the minimum denominations will be accepted in full.
    /// Encoded/decoded by serializers as &quot;ACPT&quot;.
    /// </summary>
    [EnumMember(Value = "ACPT")]
    [IsoId("_iw5RAHGzEe6S2Llv74R19w")]
    [Description(
        @"Prorated instructions which result in less than the minimum denominations will be accepted in full."
    )]
    Accept = 1,

    /// <summary>
    /// Prorated instructions which result in less than the minimum denominations will be rejected in full.
    /// Encoded/decoded by serializers as &quot;REJT&quot;.
    /// </summary>
    [EnumMember(Value = "REJT")]
    [IsoId("_pKX7kHGzEe6S2Llv74R19w")]
    [Description(
        @"Prorated instructions which result in less than the minimum denominations will be rejected in full."
    )]
    Reject,

    /// <summary>
    /// Prorated instructions which result in less than the minimum denominations will be adjusted up.
    /// Encoded/decoded by serializers as &quot;ADJT&quot;.
    /// </summary>
    [EnumMember(Value = "ADJT")]
    [IsoId("_vooYcHGzEe6S2Llv74R19w")]
    [Description(
        @"Prorated instructions which result in less than the minimum denominations will be adjusted up."
    )]
    Adjust,
}
