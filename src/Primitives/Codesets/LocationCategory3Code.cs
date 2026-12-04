// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Indicates the type of integration of the POI terminal in the sale environment.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_0dI9wJX5EeWMQt4mOczoDw")]
[Description(@"Indicates the type of integration of the POI terminal in the sale environment.")]
[DerivedFrom(typeof(LocationCategoryV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<LocationCategory3Code>))]
public enum LocationCategory3Code
{
    /// <summary>
    /// Indoor terminal.
    /// Encoded/decoded by serializers as &quot;INDR&quot;.
    /// </summary>
    [EnumMember(Value = "INDR")]
    [IsoId("_1c0kIdSZEe6Zr5qdudbTCQ")]
    [Description(@"Indoor terminal.")]
    Indoor = LocationCategoryV2Code.Indoor, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Terminal incorporated in the pump dispensing petrol.
    /// Encoded/decoded by serializers as &quot;IPMP&quot;.
    /// </summary>
    [EnumMember(Value = "IPMP")]
    [IsoId("_1c1LMdSZEe6Zr5qdudbTCQ")]
    [Description(@"Terminal incorporated in the pump dispensing petrol.")]
    InsidePump = LocationCategoryV2Code.InsidePump, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Multiple terminals linked to a unique sale terminal.
    /// Encoded/decoded by serializers as &quot;MPOI&quot;.
    /// </summary>
    [EnumMember(Value = "MPOI")]
    [IsoId("_1c1LM9SZEe6Zr5qdudbTCQ")]
    [Description(@"Multiple terminals linked to a unique sale terminal.")]
    MultiplePOITerminal = LocationCategoryV2Code.MultiplePOITerminal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Outdoor terminal serving several petrol pumps.
    /// Encoded/decoded by serializers as &quot;MPMP&quot;.
    /// </summary>
    [EnumMember(Value = "MPMP")]
    [IsoId("_1c1LNdSZEe6Zr5qdudbTCQ")]
    [Description(@"Outdoor terminal serving several petrol pumps.")]
    MultiplePump = LocationCategoryV2Code.MultiplePump, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Terminal serving multiple sale terminals.
    /// Encoded/decoded by serializers as &quot;MSLE&quot;.
    /// </summary>
    [EnumMember(Value = "MSLE")]
    [IsoId("_1c1LN9SZEe6Zr5qdudbTCQ")]
    [Description(@"Terminal serving multiple sale terminals.")]
    MultipleSaleTerminal = LocationCategoryV2Code.MultipleSaleTerminal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Terminal linked to a unique sale terminal.
    /// Encoded/decoded by serializers as &quot;SSLE&quot;.
    /// </summary>
    [EnumMember(Value = "SSLE")]
    [IsoId("_1c1LOdSZEe6Zr5qdudbTCQ")]
    [Description(@"Terminal linked to a unique sale terminal.")]
    SingleSaleTerminal = LocationCategoryV2Code.SingleSaleTerminal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Terminal integrated in a vending machine.
    /// Encoded/decoded by serializers as &quot;VNDG&quot;.
    /// </summary>
    [EnumMember(Value = "VNDG")]
    [IsoId("_1c1LO9SZEe6Zr5qdudbTCQ")]
    [Description(@"Terminal integrated in a vending machine.")]
    VendingMachine = LocationCategoryV2Code.VendingMachine, // same ordinal as derivation source for type conversions
}
