// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Describes the delivery or custody arrangement for the underlying foreign exchange.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_FdBcAO3uEe6nAu63uIo75Q")]
[Description(@"Describes the delivery or custody arrangement for the underlying foreign exchange.")]
[DerivedFrom(typeof(DeliveryTypeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<DeliveryType4Code>))]
public enum DeliveryType4Code
{
    /// <summary>
    /// Indicates that a custodian bank or international clearing organization acts as an intermediary between the two parties to the repo.
    /// Encoded/decoded by serializers as &quot;TRIP&quot;.
    /// </summary>
    [EnumMember(Value = "TRIP")]
    [IsoId("_dgT14e3uEe6nAu63uIo75Q")]
    [Description(
        @"Indicates that a custodian bank or international clearing organization acts as an intermediary between the two parties to the repo."
    )]
    Triparty = DeliveryTypeCode.Triparty, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Indicates that the delivery is a Payment versus Payment.
    /// Encoded/decoded by serializers as &quot;PVSP&quot;.
    /// </summary>
    [EnumMember(Value = "PVSP")]
    [IsoId("_dl6Hke3uEe6nAu63uIo75Q")]
    [Description(@"Indicates that the delivery is a Payment versus Payment.")]
    PaymentVsPayment = DeliveryTypeCode.PaymentVsPayment, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Indicates that the collateral pledged by the (cash) borrower is not actually delivered to the cash lender. Rather, it is placed in an internal account (&quot;held in custody&quot;) by the borrower, for the lender, throughout the duration of the trade.
    /// Encoded/decoded by serializers as &quot;HOIC&quot;.
    /// </summary>
    [EnumMember(Value = "HOIC")]
    [IsoId("_drE7ce3uEe6nAu63uIo75Q")]
    [Description(@"Indicates that the collateral pledged by the (cash) borrower is not actually delivered to the cash lender. Rather, it is placed in an internal account (""held in custody"") by the borrower, for the lender, throughout the duration of the trade.")]
    HoldInCustody = DeliveryTypeCode.HoldInCustody, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Indicates the delivery is free of payment.
    /// Encoded/decoded by serializers as &quot;FREE&quot;.
    /// </summary>
    [EnumMember(Value = "FREE")]
    [IsoId("_dv2twe3uEe6nAu63uIo75Q")]
    [Description(@"Indicates the delivery is free of payment.")]
    Free = DeliveryTypeCode.Free, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Indicates that the delivery is against payment.
    /// Encoded/decoded by serializers as &quot;AGPM&quot;.
    /// </summary>
    [EnumMember(Value = "AGPM")]
    [IsoId("_d1FMAe3uEe6nAu63uIo75Q")]
    [Description(@"Indicates that the delivery is against payment.")]
    AgainstPayment = DeliveryTypeCode.AgainstPayment, // same ordinal as derivation source for type conversions
}
