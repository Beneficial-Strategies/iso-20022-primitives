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
[IsoId("_FSeXUIAGEe-DNerJibcigw")]
[Description(@"Specifies the type of Dutch auction.")]
[Derivations(typeof(DutchAuctionType1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<DutchAuctionTypeCode>))]
public enum DutchAuctionTypeCode
{
    /// <summary>
    /// All instructions are accepted at the same price (issuer bid).
    /// Encoded/decoded by serializers as &quot;MDFD&quot;.
    /// </summary>
    [EnumMember(Value = "MDFD")]
    [IsoId("_UCfZkIAHEe-DNerJibcigw")]
    [Description(@"All instructions are accepted at the same price (issuer bid).")]
    Modified = 1,

    /// <summary>
    /// All instructions are accepted at the instructed price (offering bid).
    /// Encoded/decoded by serializers as &quot;UNMD&quot;.
    /// </summary>
    [EnumMember(Value = "UNMD")]
    [IsoId("_YErcoIAHEe-DNerJibcigw")]
    [Description(@"All instructions are accepted at the instructed price (offering bid).")]
    Unmodified,
}
