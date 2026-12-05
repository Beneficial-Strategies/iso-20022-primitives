// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Identification or qualification of the type of amount.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_snyKwJp9Ee6bZt44gtg6XQ")]
[Description(@"Identification or qualification of the type of amount.")]
[DerivedFrom(typeof(TypeOfAmountCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<TypeOfAmount23Code>))]
public enum TypeOfAmount23Code
{
    /// <summary>
    /// Transaction amount that has been authorised.
    /// Encoded/decoded by serializers as &quot;AMTH&quot;.
    /// </summary>
    [EnumMember(Value = "AMTH")]
    [IsoId("_szUFUZp9Ee6bZt44gtg6XQ")]
    [Description(@"Transaction amount that has been authorised.")]
    AuthorisedAmount = TypeOfAmountCode.AuthorisedAmount, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Baggage related fees
    /// Encoded/decoded by serializers as &quot;BAGG&quot;.
    /// </summary>
    [EnumMember(Value = "BAGG")]
    [IsoId("_szUFU5p9Ee6bZt44gtg6XQ")]
    [Description(@"Baggage related fees")]
    Baggage = TypeOfAmountCode.Baggage, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Cargo Amount.
    /// Encoded/decoded by serializers as &quot;CARG&quot;.
    /// </summary>
    [EnumMember(Value = "CARG")]
    [IsoId("_szUFVZp9Ee6bZt44gtg6XQ")]
    [Description(@"Cargo Amount.")]
    Cargo = TypeOfAmountCode.Cargo, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount that has been charged to card account
    /// Encoded/decoded by serializers as &quot;CHTC&quot;.
    /// </summary>
    [EnumMember(Value = "CHTC")]
    [IsoId("_szUFV5p9Ee6bZt44gtg6XQ")]
    [Description(@"Amount that has been charged to card account")]
    ChargedToCard = TypeOfAmountCode.ChargedToCard, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount for club fee.
    /// Encoded/decoded by serializers as &quot;CLUB&quot;.
    /// </summary>
    [EnumMember(Value = "CLUB")]
    [IsoId("_szUFWZp9Ee6bZt44gtg6XQ")]
    [Description(@"Amount for club fee.")]
    ClubFee = TypeOfAmountCode.ClubFee, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Duty free amount
    /// Encoded/decoded by serializers as &quot;DUTY&quot;.
    /// </summary>
    [EnumMember(Value = "DUTY")]
    [IsoId("_szUFW5p9Ee6bZt44gtg6XQ")]
    [Description(@"Duty free amount")]
    DutyFree = TypeOfAmountCode.DutyFree, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Fee for exchanging a ticket (modifying an itinerary)
    /// Encoded/decoded by serializers as &quot;EXTK&quot;.
    /// </summary>
    [EnumMember(Value = "EXTK")]
    [IsoId("_szUsYZp9Ee6bZt44gtg6XQ")]
    [Description(@"Fee for exchanging a ticket (modifying an itinerary)")]
    ExchangeTicket = TypeOfAmountCode.ExchangeTicket, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Fee for exchanging a ticket (modifying an itinerary)
    /// Encoded/decoded by serializers as &quot;EXTF&quot;.
    /// </summary>
    [EnumMember(Value = "EXTF")]
    [IsoId("_szUsY5p9Ee6bZt44gtg6XQ")]
    [Description(@"Fee for exchanging a ticket (modifying an itinerary)")]
    ExchangeTicketFee = TypeOfAmountCode.ExchangeTicketFee, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Extra charges (for example,  minibar, etc.)
    /// Encoded/decoded by serializers as &quot;EXTR&quot;.
    /// </summary>
    [EnumMember(Value = "EXTR")]
    [IsoId("_szUsZZp9Ee6bZt44gtg6XQ")]
    [Description(@"Extra charges (for example,  minibar, etc.)")]
    Extra = TypeOfAmountCode.Extra, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount of fare
    /// Encoded/decoded by serializers as &quot;FARE&quot;.
    /// </summary>
    [EnumMember(Value = "FARE")]
    [IsoId("_szUsZ5p9Ee6bZt44gtg6XQ")]
    [Description(@"Amount of fare")]
    Fare = TypeOfAmountCode.Fare, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount of food and beverages
    /// Encoded/decoded by serializers as &quot;FDBV&quot;.
    /// </summary>
    [EnumMember(Value = "FDBV")]
    [IsoId("_szUsaZp9Ee6bZt44gtg6XQ")]
    [Description(@"Amount of food and beverages")]
    FoodBeverage = TypeOfAmountCode.FoodBeverage, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Insurance charges
    /// Encoded/decoded by serializers as &quot;INSU&quot;.
    /// </summary>
    [EnumMember(Value = "INSU")]
    [IsoId("_szUsa5p9Ee6bZt44gtg6XQ")]
    [Description(@"Insurance charges")]
    Insurance = TypeOfAmountCode.Insurance, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Miscellaneous charges not elsewhere defined
    /// Encoded/decoded by serializers as &quot;MISC&quot;.
    /// </summary>
    [EnumMember(Value = "MISC")]
    [IsoId("_szUsbZp9Ee6bZt44gtg6XQ")]
    [Description(@"Miscellaneous charges not elsewhere defined")]
    Miscellaneous = TypeOfAmountCode.Miscellaneous, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other type of amount defined at national level.
    /// Encoded/decoded by serializers as &quot;OTHN&quot;.
    /// </summary>
    [EnumMember(Value = "OTHN")]
    [IsoId("_szUsb5p9Ee6bZt44gtg6XQ")]
    [Description(@"Other type of amount defined at national level.")]
    OtherNational = TypeOfAmountCode.OtherNational, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other type of amount defined at private level.
    /// Encoded/decoded by serializers as &quot;OTHP&quot;.
    /// </summary>
    [EnumMember(Value = "OTHP")]
    [IsoId("_szUscZp9Ee6bZt44gtg6XQ")]
    [Description(@"Other type of amount defined at private level.")]
    OtherPrivate = TypeOfAmountCode.OtherPrivate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Pet carrier.
    /// Encoded/decoded by serializers as &quot;PETC&quot;.
    /// </summary>
    [EnumMember(Value = "PETC")]
    [IsoId("_szUsc5p9Ee6bZt44gtg6XQ")]
    [Description(@"Pet carrier.")]
    PetCarrier = TypeOfAmountCode.PetCarrier, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Phone charges
    /// Encoded/decoded by serializers as &quot;PHNE&quot;.
    /// </summary>
    [EnumMember(Value = "PHNE")]
    [IsoId("_szUsdZp9Ee6bZt44gtg6XQ")]
    [Description(@"Phone charges")]
    Phone = TypeOfAmountCode.Phone, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount of prepayment
    /// Encoded/decoded by serializers as &quot;PRPY&quot;.
    /// </summary>
    [EnumMember(Value = "PRPY")]
    [IsoId("_szUsd5p9Ee6bZt44gtg6XQ")]
    [Description(@"Amount of prepayment")]
    Prepayment = TypeOfAmountCode.Prepayment, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Total amount of charges
    /// Encoded/decoded by serializers as &quot;TOTL&quot;.
    /// </summary>
    [EnumMember(Value = "TOTL")]
    [IsoId("_szUseZp9Ee6bZt44gtg6XQ")]
    [Description(@"Total amount of charges")]
    Total = TypeOfAmountCode.Total, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tour order amount.
    /// Encoded/decoded by serializers as &quot;TOUR&quot;.
    /// </summary>
    [EnumMember(Value = "TOUR")]
    [IsoId("_szUse5p9Ee6bZt44gtg6XQ")]
    [Description(@"Tour order amount.")]
    TourOrder = TypeOfAmountCode.TourOrder, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount for an upgrade.
    /// Encoded/decoded by serializers as &quot;UPGD&quot;.
    /// </summary>
    [EnumMember(Value = "UPGD")]
    [IsoId("_szUsfZp9Ee6bZt44gtg6XQ")]
    [Description(@"Amount for an upgrade.")]
    Upgrade = TypeOfAmountCode.Upgrade, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ticket delivery amount.
    /// Encoded/decoded by serializers as &quot;TKDL&quot;.
    /// </summary>
    [EnumMember(Value = "TKDL")]
    [IsoId("_szUsf5p9Ee6bZt44gtg6XQ")]
    [Description(@"Ticket delivery amount.")]
    TicketDelivery = TypeOfAmountCode.TicketDelivery, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Fees.
    /// Encoded/decoded by serializers as &quot;FEES&quot;.
    /// </summary>
    [EnumMember(Value = "FEES")]
    [IsoId("_1-T1QZp9Ee6bZt44gtg6XQ")]
    [Description(@"Fees.")]
    Fees = TypeOfAmountCode.Fees, // same ordinal as derivation source for type conversions
}
