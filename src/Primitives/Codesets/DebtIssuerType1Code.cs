// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the debt issuer type for debt.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_rfkXEYrTEe-RMan1tLkKgA")]
[Description(@"Specifies the debt issuer type for debt.")]
[DerivedFrom(typeof(ProductTypeV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<DebtIssuerType1Code>))]
public enum DebtIssuerType1Code
{
    /// <summary>
    /// Identifies categories of instruments issued by corporates.
    /// Encoded/decoded by serializers as &quot;CORP&quot;.
    /// </summary>
    [EnumMember(Value = "CORP")]
    [IsoId("_v974cYrWEe-RMan1tLkKgA")]
    [Description(@"Identifies categories of instruments issued by corporates.")]
    Corporate = ProductTypeV2Code.Corporate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Identifies categories of securities issued by states and local governments.
    /// Encoded/decoded by serializers as &quot;MUNI&quot;.
    /// </summary>
    [EnumMember(Value = "MUNI")]
    [IsoId("_0YrlcYrWEe-RMan1tLkKgA")]
    [Description(@"Identifies categories of securities issued by states and local governments.")]
    Municipal = ProductTypeV2Code.Municipal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Firms or governments may issue bonds for special projects or through special purpose vehicles. These bonds are tied to a specific project, such as an infrastructure build. The bond proceeds are then used to finance that project, and the coupon payments and principal are paid out through the project’s revenue.
    /// Encoded/decoded by serializers as &quot;SPVS&quot;.
    /// </summary>
    [EnumMember(Value = "SPVS")]
    [IsoId("_VTtcEYrXEe-RMan1tLkKgA")]
    [Description(@"Firms or governments may issue bonds for special projects or through special purpose vehicles. These bonds are tied to a specific project, such as an infrastructure build. The bond proceeds are then used to finance that project, and the coupon payments and principal are paid out through the project’s revenue.")]
    SpecialProjectsAndSpecialPurposeVehicles = ProductTypeV2Code.SpecialProjectsAndSpecialPurposeVehicles, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Supranational entities refer to global entities that are not based in a specific nation. More specifically, a supranational entity has members that exist in multiple countries. Examples of supranational entities that issue bonds are the World Bank or the European Investment Bank. Like government bonds, these bonds are typically quite highly rated.
    /// A supranational entity may issue bonds to fund its operations, and pay out coupon payments through operational revenue.
    /// Encoded/decoded by serializers as &quot;SUPR&quot;.
    /// </summary>
    [EnumMember(Value = "SUPR")]
    [IsoId("_VuLKgYrXEe-RMan1tLkKgA")]
    [Description(@"Supranational entities refer to global entities that are not based in a specific nation. More specifically, a supranational entity has members that exist in multiple countries. Examples of supranational entities that issue bonds are the World Bank or the European Investment Bank. Like government bonds, these bonds are typically quite highly rated.

A supranational entity may issue bonds to fund its operations, and pay out coupon payments through operational revenue.")]
    SupranationalEntities = ProductTypeV2Code.SupranationalEntities, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Asset type is sovereign.
    /// Encoded/decoded by serializers as &quot;SVGN&quot;.
    /// </summary>
    [EnumMember(Value = "SVGN")]
    [IsoId("_DeIsMYrYEe-RMan1tLkKgA")]
    [Description(@"Asset type is sovereign.")]
    Sovereign = ProductTypeV2Code.Sovereign, // same ordinal as derivation source for type conversions
}
