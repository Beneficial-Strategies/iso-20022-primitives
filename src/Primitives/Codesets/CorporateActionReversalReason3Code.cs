// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the reason why a reversal of payment is taking place in corporate action processing.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_XAJKUYCzEe-3UrLQHGsjgQ")]
[Description(
    @"Specifies the reason why a reversal of payment is taking place in corporate action processing."
)]
[DerivedFrom(typeof(CorporateActionReversalReasonV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<CorporateActionReversalReason3Code>))]
public enum CorporateActionReversalReason3Code
{
    /// <summary>
    /// Difference in day count basis.
    /// Encoded/decoded by serializers as &quot;DCBD&quot;.
    /// </summary>
    [EnumMember(Value = "DCBD")]
    [IsoId("_XHOCsYCzEe-3UrLQHGsjgQ")]
    [Description(@"Difference in day count basis.")]
    DayCountBasisDifference = CorporateActionReversalReasonV2Code.DayCountBasisDifference, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Funds have not been received.
    /// Encoded/decoded by serializers as &quot;FNRC&quot;.
    /// </summary>
    [EnumMember(Value = "FNRC")]
    [IsoId("_XHOCs4CzEe-3UrLQHGsjgQ")]
    [Description(@"Funds have not been received.")]
    FundsNotReceived = CorporateActionReversalReasonV2Code.FundsNotReceived, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Entitlement date is incorrect.
    /// Encoded/decoded by serializers as &quot;IRED&quot;.
    /// </summary>
    [EnumMember(Value = "IRED")]
    [IsoId("_XHOCtYCzEe-3UrLQHGsjgQ")]
    [Description(@"Entitlement date is incorrect.")]
    IncorrectEntitlementDate = CorporateActionReversalReasonV2Code.IncorrectEntitlementDate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Event level tax rate is incorrect.
    /// Encoded/decoded by serializers as &quot;IETR&quot;.
    /// </summary>
    [EnumMember(Value = "IETR")]
    [IsoId("_XHOCt4CzEe-3UrLQHGsjgQ")]
    [Description(@"Event level tax rate is incorrect.")]
    IncorrectEventLevelTaxRate = CorporateActionReversalReasonV2Code.IncorrectEventLevelTaxRate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Payment currency is incorrect.
    /// Encoded/decoded by serializers as &quot;IPCU&quot;.
    /// </summary>
    [EnumMember(Value = "IPCU")]
    [IsoId("_XHOCuYCzEe-3UrLQHGsjgQ")]
    [Description(@"Payment currency is incorrect.")]
    IncorrectPaymentCurrency = CorporateActionReversalReasonV2Code.IncorrectPaymentCurrency, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Price is incorrect.
    /// Encoded/decoded by serializers as &quot;IPRI&quot;.
    /// </summary>
    [EnumMember(Value = "IPRI")]
    [IsoId("_XHOCu4CzEe-3UrLQHGsjgQ")]
    [Description(@"Price is incorrect.")]
    IncorrectPrice = CorporateActionReversalReasonV2Code.IncorrectPrice, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Value date is incorrect.
    /// Encoded/decoded by serializers as &quot;IVAD&quot;.
    /// </summary>
    [EnumMember(Value = "IVAD")]
    [IsoId("_XHOCvYCzEe-3UrLQHGsjgQ")]
    [Description(@"Value date is incorrect.")]
    IncorrectValueDate = CorporateActionReversalReasonV2Code.IncorrectValueDate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Payment is not due.
    /// Encoded/decoded by serializers as &quot;UPAY&quot;.
    /// </summary>
    [EnumMember(Value = "UPAY")]
    [IsoId("_XHOCwYCzEe-3UrLQHGsjgQ")]
    [Description(@"Payment is not due.")]
    UnduePayment = CorporateActionReversalReasonV2Code.UnduePayment, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other
    /// Encoded/decoded by serializers as &quot;OTHR&quot;.
    /// </summary>
    [EnumMember(Value = "OTHR")]
    [IsoId("_yZQDgYYkEe-haozGYc1X7Q")]
    [Description(@"Other")]
    Other = CorporateActionReversalReasonV2Code.Other, // same ordinal as derivation source for type conversions
}
