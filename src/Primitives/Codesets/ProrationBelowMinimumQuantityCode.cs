// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the type of proration when below the minimum quantity to instruct.
/// </summary>
[DataContract]
[Serializable]
[IsoId("__9T08IC_Ee-eGe8fbP3Zug")]
[Description(@"Specifies the type of proration when below the minimum quantity to instruct.")]
[Derivations(
    typeof(ProrationBelowMinimumQuantity1Code),
    typeof(ProrationBelowMinimumQuantity2Code)
)]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ProrationBelowMinimumQuantityCode>))]
public enum ProrationBelowMinimumQuantityCode
{
    /// <summary>
    /// Instructions will be accepted in full (with their original quantity of securities instructed).
    /// Encoded/decoded by serializers as &quot;FULL&quot;.
    /// </summary>
    [EnumMember(Value = "FULL")]
    [IsoId("_t3fpoIDAEe-eGe8fbP3Zug")]
    [Description(@"Instructions will be accepted in full (with their original quantity of securities instructed).")]
    AcceptedInFull = 1,

    /// <summary>
    /// Instructions will be accepted but rounded up or down to the specified minimum multiple quantity to instruct according to the value of the disposition of fraction indicator.
    /// Encoded/decoded by serializers as &quot;MILT&quot;.
    /// </summary>
    [EnumMember(Value = "MILT")]
    [IsoId("_4RN2gIDAEe-eGe8fbP3Zug")]
    [Description(@"Instructions will be accepted but rounded up or down to the specified minimum multiple quantity to instruct according to the value of the disposition of fraction indicator.")]
    MultipleQuantity,

    /// <summary>
    /// Instructions will be accepted but prorated to the minimum quantity to instruct.
    /// Encoded/decoded by serializers as &quot;MIEX&quot;.
    /// </summary>
    [EnumMember(Value = "MIEX")]
    [IsoId("_9fM-UIDAEe-eGe8fbP3Zug")]
    [Description(
        @"Instructions will be accepted but prorated to the minimum quantity to instruct."
    )]
    MinimumQuantity,

    /// <summary>
    /// Instructions will be rejected.
    /// Encoded/decoded by serializers as &quot;REJT&quot;.
    /// </summary>
    [EnumMember(Value = "REJT")]
    [IsoId("_AqVdkIDBEe-eGe8fbP3Zug")]
    [Description(@"Instructions will be rejected.")]
    Rejected,

    /// <summary>
    /// Processing of instructions prorated below the minimum quantity to instruct is unknown.
    /// Encoded/decoded by serializers as &quot;UKWN&quot;.
    /// </summary>
    [EnumMember(Value = "UKWN")]
    [IsoId("_Dg2XsIDBEe-eGe8fbP3Zug")]
    [Description(
        @"Processing of instructions prorated below the minimum quantity to instruct is unknown."
    )]
    Unknown,

    /// <summary>
    /// Instructions will be accepted but rounded down to the specified minimum multiple quantity to instruct.
    /// Encoded/decoded by serializers as &quot;MILD&quot;.
    /// </summary>
    [EnumMember(Value = "MILD")]
    [IsoId("_4eeOUKj4EfCG_LQaXOxwew")]
    [Description(@"Instructions will be accepted but rounded down to the specified minimum multiple quantity to instruct.")]
    RoundDown,

    /// <summary>
    /// Instructions will be accepted but rounded up to the specified minimum multiple quantity to instruct.
    /// Encoded/decoded by serializers as &quot;MILU&quot;.
    /// </summary>
    [EnumMember(Value = "MILU")]
    [IsoId("_8Zjj0Kj4EfCG_LQaXOxwew")]
    [Description(@"Instructions will be accepted but rounded up to the specified minimum multiple quantity to instruct.")]
    RoundUp,
}
