// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the tenor of the interest rate index (when the interest rate is paid out).
/// </summary>
[DataContract]
[Serializable]
[IsoId("_mDriYI9GEeqMo4JxiuZGSw")]
[Description(
    @"Specifies the tenor of the interest rate index (when the interest rate is paid out)."
)]
[DerivedFrom(typeof(InterestRateIndexTenorCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<InterestRateIndexTenor2Code>))]
public enum InterestRateIndexTenor2Code
{
    /// <summary>
    /// Tenor is IntraDay.
    /// Encoded/decoded by serializers as &quot;INDA&quot;.
    /// </summary>
    [EnumMember(Value = "INDA")]
    [IsoId("_VBfZMUM5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is IntraDay.")]
    IntraDay = InterestRateIndexTenorCode.IntraDay, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tenor is 1 month.
    /// Encoded/decoded by serializers as &quot;MNTH&quot;.
    /// </summary>
    [EnumMember(Value = "MNTH")]
    [IsoId("_VBfZM0M5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is 1 month.")]
    Month1 = InterestRateIndexTenorCode.Month1, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tenor is 12 months.
    /// Encoded/decoded by serializers as &quot;YEAR&quot;.
    /// </summary>
    [EnumMember(Value = "YEAR")]
    [IsoId("_VBfZNUM5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is 12 months.")]
    Month12 = InterestRateIndexTenorCode.Month12, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tenor is 2 months.
    /// Encoded/decoded by serializers as &quot;TOMN&quot;.
    /// </summary>
    [EnumMember(Value = "TOMN")]
    [IsoId("_VBfZN0M5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is 2 months.")]
    Month2 = InterestRateIndexTenorCode.Month2, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tenor is 3 months.
    /// Encoded/decoded by serializers as &quot;QUTR&quot;.
    /// </summary>
    [EnumMember(Value = "QUTR")]
    [IsoId("_VBfZOUM5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is 3 months.")]
    Month3 = InterestRateIndexTenorCode.Month3, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tenor is 4 months.
    /// Encoded/decoded by serializers as &quot;FOMN&quot;.
    /// </summary>
    [EnumMember(Value = "FOMN")]
    [IsoId("_VBfZO0M5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is 4 months.")]
    Month4 = InterestRateIndexTenorCode.Month4, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tenor is 6 months.
    /// Encoded/decoded by serializers as &quot;SEMI&quot;.
    /// </summary>
    [EnumMember(Value = "SEMI")]
    [IsoId("_VBfZPUM5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is 6 months.")]
    Month6 = InterestRateIndexTenorCode.Month6, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tenor is overnght.
    /// Encoded/decoded by serializers as &quot;OVNG&quot;.
    /// </summary>
    [EnumMember(Value = "OVNG")]
    [IsoId("_VBfZP0M5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is overnght.")]
    Overnight = InterestRateIndexTenorCode.Overnight, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tenor is 1 week.
    /// Encoded/decoded by serializers as &quot;WEEK&quot;.
    /// </summary>
    [EnumMember(Value = "WEEK")]
    [IsoId("_VBfZQUM5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is 1 week.	")]
    Week1 = InterestRateIndexTenorCode.Week1, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tenor is 2 weeks.
    /// Encoded/decoded by serializers as &quot;TOWK&quot;.
    /// </summary>
    [EnumMember(Value = "TOWK")]
    [IsoId("_VBfZQ0M5Ee6lWqcTT5RPJA")]
    [Description(@"Tenor is 2 weeks.")]
    Week2 = InterestRateIndexTenorCode.Week2, // same ordinal as derivation source for type conversions
}
