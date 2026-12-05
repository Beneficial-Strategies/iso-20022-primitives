// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the date of settlement, in coded form.
/// </summary>
[DataContract]
[Serializable]
[IsoId("__wR-c9ojEeC60axPepSq7g_1940950548")]
[Description(@"Specifies the date of settlement, in coded form.")]
[DerivedFrom(typeof(SettlementDateV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<SettlementDate5Code>))]
public enum SettlementDate5Code
{
    /// <summary>
    /// Settlement takes place under the standard rules applicable to the market and instrument.
    /// Encoded/decoded by serializers as &quot;REGU&quot;.
    /// </summary>
    [EnumMember(Value = "REGU")]
    [IsoId("_jUXzgUWrEe6RZYUnHXjemQ")]
    [Description(
        @"Settlement takes place under the standard rules applicable to the market and instrument."
    )]
    Regular = SettlementDateV2Code.Regular, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date.
    /// Encoded/decoded by serializers as &quot;CASH&quot;.
    /// </summary>
    [EnumMember(Value = "CASH")]
    [IsoId("_jUXzg0WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date.")]
    Cash = SettlementDateV2Code.Cash, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the day after trade date.
    /// Encoded/decoded by serializers as &quot;NXTD&quot;.
    /// </summary>
    [EnumMember(Value = "NXTD")]
    [IsoId("_jUXzhUWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the day after trade date.")]
    NextDay = SettlementDateV2Code.NextDay, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus one business day.
    /// Encoded/decoded by serializers as &quot;TONE&quot;.
    /// </summary>
    [EnumMember(Value = "TONE")]
    [IsoId("_jUXzh0WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus one business day.")]
    TPlusOne = SettlementDateV2Code.TPlusOne, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus two business days.
    /// Encoded/decoded by serializers as &quot;TTWO&quot;.
    /// </summary>
    [EnumMember(Value = "TTWO")]
    [IsoId("_jUXziUWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus two business days.")]
    TPlusTwo = SettlementDateV2Code.TPlusTwo, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus three business days.
    /// Encoded/decoded by serializers as &quot;TTRE&quot;.
    /// </summary>
    [EnumMember(Value = "TTRE")]
    [IsoId("_jUXzi0WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus three business days.")]
    TPlusThree = SettlementDateV2Code.TPlusThree, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus four business days.
    /// Encoded/decoded by serializers as &quot;TFOR&quot;.
    /// </summary>
    [EnumMember(Value = "TFOR")]
    [IsoId("_jUXzjUWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus four business days.")]
    TPlusFour = SettlementDateV2Code.TPlusFour, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus five business days.
    /// Encoded/decoded by serializers as &quot;TFIV&quot;.
    /// </summary>
    [EnumMember(Value = "TFIV")]
    [IsoId("_jUXzj0WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus five business days.")]
    TPlusFive = SettlementDateV2Code.TPlusFive, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place at the choice/option of the seller.
    /// Encoded/decoded by serializers as &quot;SELL&quot;.
    /// </summary>
    [EnumMember(Value = "SELL")]
    [IsoId("_jUXzkUWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place at the choice/option of the seller.")]
    SellersOption = SettlementDateV2Code.SellersOption, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place when the financial instrument is distributed.
    /// Encoded/decoded by serializers as &quot;WDIS&quot;.
    /// </summary>
    [EnumMember(Value = "WDIS")]
    [IsoId("_jUXzk0WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place when the financial instrument is distributed.")]
    WhenDistributed = SettlementDateV2Code.WhenDistributed, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place when the financial instrument is issued or distributed.
    /// Encoded/decoded by serializers as &quot;WHID&quot;.
    /// </summary>
    [EnumMember(Value = "WHID")]
    [IsoId("_jUXzlUWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place when the financial instrument is issued or distributed.")]
    WhenIssuedOrDistributed = SettlementDateV2Code.WhenIssuedOrDistributed, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place as a result of a &quot;to be announced&quot; trade.
    /// Encoded/decoded by serializers as &quot;TBAT&quot;.
    /// </summary>
    [EnumMember(Value = "TBAT")]
    [IsoId("_jUXzl0WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place as a result of a ""to be announced"" trade.")]
    ToBeAnnouncedTrade = SettlementDateV2Code.ToBeAnnouncedTrade, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement is to be done when the security is issued.
    /// Encoded/decoded by serializers as &quot;WISS&quot;.
    /// </summary>
    [EnumMember(Value = "WISS")]
    [IsoId("_jUXzmUWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement is to be done when the security is issued.")]
    WhenIssued = SettlementDateV2Code.WhenIssued, // same ordinal as derivation source for type conversions
}
