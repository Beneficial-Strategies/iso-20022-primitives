// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the type of Dutch auction.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_h1z_gIAHEe-DNerJibcigw")]
[Description(@"Specifies the type of Dutch auction.")]
[DerivedFrom(typeof(DutchAuctionTypeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<DutchAuctionType1Code>))]
public enum DutchAuctionType1Code
{
    /// <summary>
    /// All instructions are accepted at the same price (issuer bid).
    /// Encoded/decoded by serializers as &quot;MDFD&quot;.
    /// </summary>
    [EnumMember(Value = "MDFD")]
    [IsoId("_lU3gUYAHEe-DNerJibcigw")]
    [Description(@"All instructions are accepted at the same price (issuer bid).")]
    Modified = DutchAuctionTypeCode.Modified, // same ordinal as derivation source for type conversions

    /// <summary>
    /// All instructions are accepted at the instructed price (offering bid).
    /// Encoded/decoded by serializers as &quot;UNMD&quot;.
    /// </summary>
    [EnumMember(Value = "UNMD")]
    [IsoId("_lYy-EYAHEe-DNerJibcigw")]
    [Description(@"All instructions are accepted at the instructed price (offering bid).")]
    Unmodified = DutchAuctionTypeCode.Unmodified, // same ordinal as derivation source for type conversions
}
