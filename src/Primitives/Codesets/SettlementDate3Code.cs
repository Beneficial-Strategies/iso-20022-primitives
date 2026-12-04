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
[IsoId("_ZLSo6dp-Ed-ak6NoX_4Aeg_-69704193")]
[Description(@"Specifies the date of settlement, in coded form.")]
[DerivedFrom(typeof(SettlementDateV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<SettlementDate3Code>))]
public enum SettlementDate3Code
{
    /// <summary>
    /// Settlement takes place at the choice/option of the seller.
    /// Encoded/decoded by serializers as &quot;SELL&quot;.
    /// </summary>
    [EnumMember(Value = "SELL")]
    [IsoId("_nl220UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place at the choice/option of the seller.")]
    SellersOption = SettlementDateV2Code.SellersOption, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place as a result of a &quot;to be announced&quot; trade.
    /// Encoded/decoded by serializers as &quot;TBAT&quot;.
    /// </summary>
    [EnumMember(Value = "TBAT")]
    [IsoId("_nl2200WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place as a result of a ""to be announced"" trade.")]
    ToBeAnnouncedTrade = SettlementDateV2Code.ToBeAnnouncedTrade, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place when the financial instrument is distributed.
    /// Encoded/decoded by serializers as &quot;WDIS&quot;.
    /// </summary>
    [EnumMember(Value = "WDIS")]
    [IsoId("_nl221UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place when the financial instrument is distributed.")]
    WhenDistributed = SettlementDateV2Code.WhenDistributed, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place when the financial instrument is issued or distributed.
    /// Encoded/decoded by serializers as &quot;WHID&quot;.
    /// </summary>
    [EnumMember(Value = "WHID")]
    [IsoId("_nl2210WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place when the financial instrument is issued or distributed.")]
    WhenIssuedOrDistributed = SettlementDateV2Code.WhenIssuedOrDistributed, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement is to be done when the security is issued.
    /// Encoded/decoded by serializers as &quot;WISS&quot;.
    /// </summary>
    [EnumMember(Value = "WISS")]
    [IsoId("_nl222UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement is to be done when the security is issued.")]
    WhenIssued = SettlementDateV2Code.WhenIssued, // same ordinal as derivation source for type conversions
}
