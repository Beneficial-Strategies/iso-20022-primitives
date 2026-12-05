// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Indicates the date of settlement in coded form.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_ZK_t9tp-Ed-ak6NoX_4Aeg_581713028")]
[Description(@"Indicates the date of settlement in coded form.")]
[DerivedFrom(typeof(SettlementDateV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<SettlementDate1Code>))]
public enum SettlementDate1Code
{
    /// <summary>
    /// Transfer is to be effected as soon as possible.
    /// Encoded/decoded by serializers as &quot;ASAP&quot;.
    /// </summary>
    [EnumMember(Value = "ASAP")]
    [IsoId("_qeiUIUWrEe6RZYUnHXjemQ")]
    [Description(@"Transfer is to be effected as soon as possible.")]
    AsSoonAsPossible = SettlementDateV2Code.AsSoonAsPossible, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Transfer is to be effected at the end of the contract.
    /// Encoded/decoded by serializers as &quot;ENDC&quot;.
    /// </summary>
    [EnumMember(Value = "ENDC")]
    [IsoId("_qeiUI0WrEe6RZYUnHXjemQ")]
    [Description(@"Transfer is to be effected at the end of the contract.")]
    AtEndOfContract = SettlementDateV2Code.AtEndOfContract, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Settlement takes place when the financial instrument is issued by the issuer.
    /// Encoded/decoded by serializers as &quot;WHIF&quot;.
    /// </summary>
    [EnumMember(Value = "WHIF")]
    [IsoId("_qeiUJUWrEe6RZYUnHXjemQ")]
    [Description(@"Settlement takes place when the financial instrument is issued by the issuer.")]
    WhenAndIfIssued = SettlementDateV2Code.WhenAndIfIssued, // same ordinal as derivation source for type conversions
}
