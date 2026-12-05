// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Indicates the date of settlement in coded form.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_ZLI34dp-Ed-ak6NoX_4Aeg_1141279698")]
[Description(@"Indicates the date of settlement in coded form.")]
[DerivedFrom(typeof(SettlementDateV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<SettlementDate2Code>))]
public enum SettlementDate2Code
{
    /// <summary>
    /// Settlement takes place under the standard rules applicable to the market and instrument.
    /// Encoded/decoded by serializers as &quot;REGU&quot;.
    /// </summary>
    [EnumMember(Value = "REGU")]
    [IsoId("_pLyS0UWrEe6RZYUnHXjemQ")]
    [Description(
        @"Settlement takes place under the standard rules applicable to the market and instrument."
    )]
    Regular = SettlementDateV2Code.Regular, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date.
    /// Encoded/decoded by serializers as &quot;CASH&quot;.
    /// </summary>
    [EnumMember(Value = "CASH")]
    [IsoId("_pLyS00WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date.")]
    Cash = SettlementDateV2Code.Cash, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the day after trade date.
    /// Encoded/decoded by serializers as &quot;NXTD&quot;.
    /// </summary>
    [EnumMember(Value = "NXTD")]
    [IsoId("_pLyS1UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the day after trade date.")]
    NextDay = SettlementDateV2Code.NextDay, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus one business day.
    /// Encoded/decoded by serializers as &quot;TONE&quot;.
    /// </summary>
    [EnumMember(Value = "TONE")]
    [IsoId("_pLyS10WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus one business day.")]
    TPlusOne = SettlementDateV2Code.TPlusOne, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus two business days.
    /// Encoded/decoded by serializers as &quot;TTWO&quot;.
    /// </summary>
    [EnumMember(Value = "TTWO")]
    [IsoId("_pLyS2UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus two business days.")]
    TPlusTwo = SettlementDateV2Code.TPlusTwo, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus three business days.
    /// Encoded/decoded by serializers as &quot;TTRE&quot;.
    /// </summary>
    [EnumMember(Value = "TTRE")]
    [IsoId("_pLyS20WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus three business days.")]
    TPlusThree = SettlementDateV2Code.TPlusThree, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus four business days.
    /// Encoded/decoded by serializers as &quot;TFOR&quot;.
    /// </summary>
    [EnumMember(Value = "TFOR")]
    [IsoId("_pLyS3UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus four business days.")]
    TPlusFour = SettlementDateV2Code.TPlusFour, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus five business days.
    /// Encoded/decoded by serializers as &quot;TFIV&quot;.
    /// </summary>
    [EnumMember(Value = "TFIV")]
    [IsoId("_pLyS30WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus five business days.")]
    TPlusFive = SettlementDateV2Code.TPlusFive, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place at the choice/option of the seller.
    /// Encoded/decoded by serializers as &quot;SELL&quot;.
    /// </summary>
    [EnumMember(Value = "SELL")]
    [IsoId("_pLyS4UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place at the choice/option of the seller.")]
    SellersOption = SettlementDateV2Code.SellersOption, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus six or more business days.
    /// Encoded/decoded by serializers as &quot;FUTU&quot;.
    /// </summary>
    [EnumMember(Value = "FUTU")]
    [IsoId("_pLyS40WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus six or more business days.")]
    Future = SettlementDateV2Code.Future, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Transfer is to be effected as soon as possible.
    /// Encoded/decoded by serializers as &quot;ASAP&quot;.
    /// </summary>
    [EnumMember(Value = "ASAP")]
    [IsoId("_pLyS5UWrEe6RZYUnHXjemQ")]
    [Description(@"Transfer is to be effected as soon as possible.")]
    AsSoonAsPossible = SettlementDateV2Code.AsSoonAsPossible, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Transfer is to be effected at the end of the contract.
    /// Encoded/decoded by serializers as &quot;ENDC&quot;.
    /// </summary>
    [EnumMember(Value = "ENDC")]
    [IsoId("_pLyS50WrEe6RZYUnHXjemQ")]
    [Description(@"Transfer is to be effected at the end of the contract.")]
    AtEndOfContract = SettlementDateV2Code.AtEndOfContract, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place when the financial instrument is issued by the issuer.
    /// Encoded/decoded by serializers as &quot;WHIF&quot;.
    /// </summary>
    [EnumMember(Value = "WHIF")]
    [IsoId("_pLyS6UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place when the financial instrument is issued by the issuer.")]
    WhenAndIfIssued = SettlementDateV2Code.WhenAndIfIssued, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place when the financial instrument is distributed.
    /// Encoded/decoded by serializers as &quot;WDIS&quot;.
    /// </summary>
    [EnumMember(Value = "WDIS")]
    [IsoId("_pLyS60WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place when the financial instrument is distributed.")]
    WhenDistributed = SettlementDateV2Code.WhenDistributed, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place when the financial instrument is issued or distributed.
    /// Encoded/decoded by serializers as &quot;WHID&quot;.
    /// </summary>
    [EnumMember(Value = "WHID")]
    [IsoId("_pLyS7UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place when the financial instrument is issued or distributed.")]
    WhenIssuedOrDistributed = SettlementDateV2Code.WhenIssuedOrDistributed, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place as a result of a &quot;to be announced&quot; trade.
    /// Encoded/decoded by serializers as &quot;TBAT&quot;.
    /// </summary>
    [EnumMember(Value = "TBAT")]
    [IsoId("_pLyS70WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place as a result of a ""to be announced"" trade.")]
    ToBeAnnouncedTrade = SettlementDateV2Code.ToBeAnnouncedTrade, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place at the end of the month.
    /// Encoded/decoded by serializers as &quot;MONT&quot;.
    /// </summary>
    [EnumMember(Value = "MONT")]
    [IsoId("_pLyS8UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place at the end of the month.")]
    EndOfMonth = SettlementDateV2Code.EndOfMonth, // same ordinal as derivation source for type conversions
}
