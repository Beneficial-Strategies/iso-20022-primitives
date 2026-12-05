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
[IsoId("_A_-cgZxDEe-Jl6tBAvMHqA")]
[Description(@"Type of ATM cassette counters.")]
[DerivedFrom(typeof(ATMCounterTypeV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMCounterType3Code>))]
public enum ATMCounterType3Code
{
    /// <summary>
    /// Counters since the last counters inquiry.
    /// Encoded/decoded by serializers as &quot;INQU&quot;.
    /// </summary>
    [EnumMember(Value = "INQU")]
    [IsoId("_dX8Tcef5Ee-WxJHuD6vKTw")]
    [Description(@"Counters since the last counters inquiry.")]
    CountersInquiry = ATMCounterTypeV2Code.CountersInquiry, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Counters for a customer transaction.
    /// Encoded/decoded by serializers as &quot;CTXN&quot;.
    /// </summary>
    [EnumMember(Value = "CTXN")]
    [IsoId("_dX8Tc-f5Ee-WxJHuD6vKTw")]
    [Description(@"Counters for a customer transaction.")]
    CustomerTransaction = ATMCounterTypeV2Code.CustomerTransaction, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Counters since the last cut-off.
    /// Encoded/decoded by serializers as &quot;CTOF&quot;.
    /// </summary>
    [EnumMember(Value = "CTOF")]
    [IsoId("_dX8Tdef5Ee-WxJHuD6vKTw")]
    [Description(@"Counters since the last cut-off.")]
    CutOff = ATMCounterTypeV2Code.CutOff, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Counters since the beginning of the business day.
    /// Encoded/decoded by serializers as &quot;BDAY&quot;.
    /// </summary>
    [EnumMember(Value = "BDAY")]
    [IsoId("_dX8Td-f5Ee-WxJHuD6vKTw")]
    [Description(@"Counters since the beginning of the business day.")]
    BusinessDay = ATMCounterTypeV2Code.BusinessDay, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Counters as a result of some replenishment operation carried out by an operator (for example adding cash to a cash unit).
    /// Encoded/decoded by serializers as &quot;PRTN&quot;.
    /// </summary>
    [EnumMember(Value = "PRTN")]
    [IsoId("_dX8Teef5Ee-WxJHuD6vKTw")]
    [Description(
        @"Counters as a result of some replenishment operation carried out by an operator (for example adding cash to a cash unit)."
    )]
    Operation = ATMCounterTypeV2Code.Operation, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Counters since the last update by an operator on the ATM.
    /// Encoded/decoded by serializers as &quot;OPER&quot;.
    /// </summary>
    [EnumMember(Value = "OPER")]
    [IsoId("_dX8Te-f5Ee-WxJHuD6vKTw")]
    [Description(@"Counters since the last update by an operator on the ATM.")]
    OperatorAdjust = ATMCounterTypeV2Code.OperatorAdjust, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Counters since last replenishment point.
    /// Encoded/decoded by serializers as &quot;SLRP&quot;.
    /// </summary>
    [EnumMember(Value = "SLRP")]
    [IsoId("_dX8Tfef5Ee-WxJHuD6vKTw")]
    [Description(@"Counters since last replenishment point.")]
    SinceLastReplenishmentPoint = ATMCounterTypeV2Code.SinceLastReplenishmentPoint, // same ordinal as derivation source for type conversions
}
