// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the time an event occurred relative to an implied date.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_XwY_MLbwEeaqL_M7XFD7PQ")]
[Description(@"Specifies the time an event occurred relative to an implied date.")]
[DerivedFrom(typeof(SettlementDateV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<SettlementDate6Code>))]
public enum SettlementDate6Code
{
    /// <summary>
    /// Settlement takes place on the trade date plus five business days.
    /// Encoded/decoded by serializers as &quot;TFIV&quot;.
    /// </summary>
    [EnumMember(Value = "TFIV")]
    [IsoId("_iAg-8UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus five business days.")]
    TPlusFive = SettlementDateV2Code.TPlusFive, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus four business days.
    /// Encoded/decoded by serializers as &quot;TFOR&quot;.
    /// </summary>
    [EnumMember(Value = "TFOR")]
    [IsoId("_iAg-80WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus four business days.")]
    TPlusFour = SettlementDateV2Code.TPlusFour, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus one business day.
    /// Encoded/decoded by serializers as &quot;TONE&quot;.
    /// </summary>
    [EnumMember(Value = "TONE")]
    [IsoId("_iAg-9UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus one business day.")]
    TPlusOne = SettlementDateV2Code.TPlusOne, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus three business days.
    /// Encoded/decoded by serializers as &quot;TTRE&quot;.
    /// </summary>
    [EnumMember(Value = "TTRE")]
    [IsoId("_iAg-90WrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus three business days.")]
    TPlusThree = SettlementDateV2Code.TPlusThree, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place on the trade date plus two business days.
    /// Encoded/decoded by serializers as &quot;TTWO&quot;.
    /// </summary>
    [EnumMember(Value = "TTWO")]
    [IsoId("_iAg--UWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place on the trade date plus two business days.")]
    TPlusTwo = SettlementDateV2Code.TPlusTwo, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Event occurs on the same day or at time T.
    /// Encoded/decoded by serializers as &quot;SAMD&quot;.
    /// </summary>
    [EnumMember(Value = "SAMD")]
    [IsoId("_iAg--0WrEe6RZYUnHXjemQ")]
    [Description(@"Event occurs on the same day or at time T.")]
    SameDay = SettlementDateV2Code.SameDay, // same ordinal as derivation source for type conversions
}
