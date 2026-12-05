// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Status of a configuration.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_Z1bfsJwuEe-XpuX9q9xjLg")]
[Description(@"Status of a configuration.")]
[DerivedFrom(typeof(ActivationStatusCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ActivationStatus2Code>))]
public enum ActivationStatus2Code
{
    /// <summary>
    /// The configuration download was successful and is now awaiting a future activation date.
    /// Encoded/decoded by serializers as &quot;WACT&quot;.
    /// </summary>
    [EnumMember(Value = "WACT")]
    [IsoId("_mV40IcEQEe-MiKrW3VQ1Sg")]
    [Description(
        @"The configuration download was successful and is now awaiting a future activation date."
    )]
    AwaitingActivation = ActivationStatusCode.AwaitingActivation, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The configuration update has failed.
    /// Encoded/decoded by serializers as &quot;FAIL&quot;.
    /// </summary>
    [EnumMember(Value = "FAIL")]
    [IsoId("_mV40I8EQEe-MiKrW3VQ1Sg")]
    [Description(@"The configuration update has failed.")]
    Fail = ActivationStatusCode.Fail, // same ordinal as derivation source for type conversions
}
