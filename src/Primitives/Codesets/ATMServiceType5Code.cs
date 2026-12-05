// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Describes the type of service selected by the customer.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_dWX-kYrAEeSgLpgNvMAP2g")]
[Description(@"Describes the type of service selected by the customer.")]
[DerivedFrom(typeof(ATMServiceTypeV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMServiceType5Code>))]
public enum ATMServiceType5Code
{
    /// <summary>
    /// Modification of the card PIN value.
    /// Encoded/decoded by serializers as &quot;PINC&quot;.
    /// </summary>
    [EnumMember(Value = "PINC")]
    [IsoId("_djyvg4rAEeSgLpgNvMAP2g")]
    [Description(@"Modification of the card PIN value.")]
    PINChange = ATMServiceTypeV2Code.PINChange, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Resetting of a PIN.
    /// Encoded/decoded by serializers as &quot;PINR&quot;.
    /// </summary>
    [EnumMember(Value = "PINR")]
    [IsoId("_djyvhYrAEeSgLpgNvMAP2g")]
    [Description(@"Resetting of a PIN.")]
    PINRecovery = ATMServiceTypeV2Code.PINRecovery, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Unblock the PIN.
    /// Encoded/decoded by serializers as &quot;PINU&quot;.
    /// </summary>
    [EnumMember(Value = "PINU")]
    [IsoId("_djyvh4rAEeSgLpgNvMAP2g")]
    [Description(@"Unblock the PIN.")]
    PINUnblock = ATMServiceTypeV2Code.PINUnblock, // same ordinal as derivation source for type conversions
}
