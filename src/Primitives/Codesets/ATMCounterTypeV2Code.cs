// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of ATM cassette counters.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_vIwdyOe5Ee-Pt_xOOsdnTQ")]
[Description(@"Type of ATM cassette counters.")]
[Derivations(typeof(ATMCounterType2Code), typeof(ATMCounterType3Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMCounterTypeV2Code>))]
public enum ATMCounterTypeV2Code
{
    /// <summary>
    /// Counters since the last cut-off.
    /// Encoded/decoded by serializers as &quot;CTOF&quot;.
    /// </summary>
    [EnumMember(Value = "CTOF")]
    [IsoId("_vIwdzee5Ee-Pt_xOOsdnTQ")]
    [Description(@"Counters since the last cut-off.")]
    CutOff = 1,

    /// <summary>
    /// Counters since the last update by an operator on the ATM.
    /// Encoded/decoded by serializers as &quot;OPER&quot;.
    /// </summary>
    [EnumMember(Value = "OPER")]
    [IsoId("_vIwdzue5Ee-Pt_xOOsdnTQ")]
    [Description(@"Counters since the last update by an operator on the ATM.")]
    OperatorAdjust,

    /// <summary>
    /// Counters since the last counters inquiry.
    /// Encoded/decoded by serializers as &quot;INQU&quot;.
    /// </summary>
    [EnumMember(Value = "INQU")]
    [IsoId("_vIwdyee5Ee-Pt_xOOsdnTQ")]
    [Description(@"Counters since the last counters inquiry.")]
    CountersInquiry,

    /// <summary>
    /// Counters for a customer transaction.
    /// Encoded/decoded by serializers as &quot;CTXN&quot;.
    /// </summary>
    [EnumMember(Value = "CTXN")]
    [IsoId("_vIwdy-e5Ee-Pt_xOOsdnTQ")]
    [Description(@"Counters for a customer transaction.")]
    CustomerTransaction,

    /// <summary>
    /// Counters since the beginning of the business day.
    /// Encoded/decoded by serializers as &quot;BDAY&quot;.
    /// </summary>
    [EnumMember(Value = "BDAY")]
    [IsoId("_vIwdyue5Ee-Pt_xOOsdnTQ")]
    [Description(@"Counters since the beginning of the business day.")]
    BusinessDay,

    /// <summary>
    /// Counters as a result of some replenishment operation carried out by an operator (for example adding cash to a cash unit).
    /// Encoded/decoded by serializers as &quot;PRTN&quot;.
    /// </summary>
    [EnumMember(Value = "PRTN")]
    [IsoId("_vIwdz-e5Ee-Pt_xOOsdnTQ")]
    [Description(
        @"Counters as a result of some replenishment operation carried out by an operator (for example adding cash to a cash unit)."
    )]
    Operation,

    /// <summary>
    /// Counters since last replenishment point.
    /// Encoded/decoded by serializers as &quot;SLRP&quot;.
    /// </summary>
    [EnumMember(Value = "SLRP")]
    [IsoId("_vIwdzOe5Ee-Pt_xOOsdnTQ")]
    [Description(@"Counters since last replenishment point.")]
    SinceLastReplenishmentPoint,
}
