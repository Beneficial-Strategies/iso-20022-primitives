// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of media inside an ATM cassette.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_gekxYZxDEe-Jl6tBAvMHqA")]
[Description(@"Type of media inside an ATM cassette.")]
[DerivedFrom(typeof(ATMMediaTypeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMMediaType4Code>))]
public enum ATMMediaType4Code
{
    /// <summary>
    /// Card media.
    /// Encoded/decoded by serializers as &quot;CARD&quot;.
    /// </summary>
    [EnumMember(Value = "CARD")]
    [IsoId("_gftZ0ZxDEe-Jl6tBAvMHqA")]
    [Description(@"Card media.")]
    Cards = ATMMediaTypeCode.Cards, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Coin media.
    /// Encoded/decoded by serializers as &quot;COIN&quot;.
    /// </summary>
    [EnumMember(Value = "COIN")]
    [IsoId("_gftZ05xDEe-Jl6tBAvMHqA")]
    [Description(@"Coin media.")]
    Coins = ATMMediaTypeCode.Coins, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Non fixed value of the media, for instance gold, silver.
    /// Encoded/decoded by serializers as &quot;CMDT&quot;.
    /// </summary>
    [EnumMember(Value = "CMDT")]
    [IsoId("_gftZ1ZxDEe-Jl6tBAvMHqA")]
    [Description(@"Non fixed value of the media, for instance gold, silver.")]
    Commodity = ATMMediaTypeCode.Commodity, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Coupon media.
    /// Encoded/decoded by serializers as &quot;CPNS&quot;.
    /// </summary>
    [EnumMember(Value = "CPNS")]
    [IsoId("_gftZ15xDEe-Jl6tBAvMHqA")]
    [Description(@"Coupon media.")]
    Coupons = ATMMediaTypeCode.Coupons, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Bank note media.
    /// Encoded/decoded by serializers as &quot;NOTE&quot;.
    /// </summary>
    [EnumMember(Value = "NOTE")]
    [IsoId("_gftZ2ZxDEe-Jl6tBAvMHqA")]
    [Description(@"Bank note media.")]
    Notes = ATMMediaTypeCode.Notes, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Stamp media.
    /// Encoded/decoded by serializers as &quot;STMP&quot;.
    /// </summary>
    [EnumMember(Value = "STMP")]
    [IsoId("_gftZ25xDEe-Jl6tBAvMHqA")]
    [Description(@"Stamp media.")]
    Stamps = ATMMediaTypeCode.Stamps, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Undetermined medias.
    /// Encoded/decoded by serializers as &quot;UDTM&quot;.
    /// </summary>
    [EnumMember(Value = "UDTM")]
    [IsoId("_gftZ3ZxDEe-Jl6tBAvMHqA")]
    [Description(@"Undetermined medias.")]
    Undetermined = ATMMediaTypeCode.Undetermined, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Check media.
    /// Encoded/decoded by serializers as &quot;CHCK&quot;.
    /// </summary>
    [EnumMember(Value = "CHCK")]
    [IsoId("_gftZ35xDEe-Jl6tBAvMHqA")]
    [Description(@"Check media.")]
    Check = ATMMediaTypeCode.Check, // same ordinal as derivation source for type conversions

    /// <summary>
    /// One envelope containing unknown amounts of unknown items.
    /// Encoded/decoded by serializers as &quot;ENVP&quot;.
    /// </summary>
    [EnumMember(Value = "ENVP")]
    [IsoId("_GknCAaDeEe-MRKYsaX6JDg")]
    [Description(@"One envelope containing unknown amounts of unknown items.")]
    Envelope = ATMMediaTypeCode.Envelope, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Multiple items either outside of envelope or in multiple envelopes.
    /// Encoded/decoded by serializers as &quot;MLTP&quot;.
    /// </summary>
    [EnumMember(Value = "MLTP")]
    [IsoId("_HOGq8aDeEe-MRKYsaX6JDg")]
    [Description(@"Multiple items either outside of envelope or in multiple envelopes.")]
    Multiple = ATMMediaTypeCode.Multiple, // same ordinal as derivation source for type conversions
}
