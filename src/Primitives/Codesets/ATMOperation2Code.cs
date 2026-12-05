// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of logical or physical operation on an ATM.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_BNSDQZxEEe-Jl6tBAvMHqA")]
[Description(@"Type of logical or physical operation on an ATM.")]
[DerivedFrom(typeof(ATMOperationCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMOperation2Code>))]
public enum ATMOperation2Code
{
    /// <summary>
    /// Adjust logical counters of the cassette.
    /// Encoded/decoded by serializers as &quot;ADJU&quot;.
    /// </summary>
    [EnumMember(Value = "ADJU")]
    [IsoId("_BOMpQZxEEe-Jl6tBAvMHqA")]
    [Description(@"Adjust logical counters of the cassette.")]
    Adjust = ATMOperationCode.Adjust, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Add physically media to cassette.
    /// Encoded/decoded by serializers as &quot;INSR&quot;.
    /// </summary>
    [EnumMember(Value = "INSR")]
    [IsoId("_BOMpQ5xEEe-Jl6tBAvMHqA")]
    [Description(@"Add physically media to cassette.")]
    InsertMedia = ATMOperationCode.InsertMedia, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Loading cassette.
    /// Encoded/decoded by serializers as &quot;LOAD&quot;.
    /// </summary>
    [EnumMember(Value = "LOAD")]
    [IsoId("_BOMpRZxEEe-Jl6tBAvMHqA")]
    [Description(@"Loading cassette.")]
    Loading = ATMOperationCode.Loading, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Substract physically media from cassette.
    /// Encoded/decoded by serializers as &quot;REMV&quot;.
    /// </summary>
    [EnumMember(Value = "REMV")]
    [IsoId("_BOMpR5xEEe-Jl6tBAvMHqA")]
    [Description(@"Substract physically media from cassette.")]
    RemoveMedia = ATMOperationCode.RemoveMedia, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Unloading cassette.
    /// Encoded/decoded by serializers as &quot;UNLD&quot;.
    /// </summary>
    [EnumMember(Value = "UNLD")]
    [IsoId("_BOMpSZxEEe-Jl6tBAvMHqA")]
    [Description(@"Unloading cassette.")]
    Unloading = ATMOperationCode.Unloading, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Remotely updating an ATM counter.
    /// Encoded/decoded by serializers as &quot;RCUP&quot;.
    /// </summary>
    [EnumMember(Value = "RCUP")]
    [IsoId("_VdwnkaDeEe-MRKYsaX6JDg")]
    [Description(@"Remotely updating an ATM counter.")]
    RemoteCounterUpdate = ATMOperationCode.RemoteCounterUpdate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Unload all cassettes, and load a new set of cassettes to replace these. The Cassette structures determines what was removed and what was added.
    /// Encoded/decoded by serializers as &quot;SWAP&quot;.
    /// </summary>
    [EnumMember(Value = "SWAP")]
    [IsoId("_7QjVwajeEe--FqfI7l8ySw")]
    [Description(
        @"Unload all cassettes, and load a new set of cassettes to replace these. The Cassette structures determines what was removed and what was added."
    )]
    Swap = ATMOperationCode.Swap, // same ordinal as derivation source for type conversions
}
