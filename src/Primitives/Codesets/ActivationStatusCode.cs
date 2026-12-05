// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies an activation code.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_Q5L702UbEeqD74HFvnU-AA")]
[Description(@"Specifies an activation code.")]
[Derivations(typeof(ActivationStatus2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ActivationStatusCode>))]
public enum ActivationStatusCode
{
    /// <summary>
    /// MIRS is activated.
    /// Encoded/decoded by serializers as &quot;ACTI&quot;.
    /// </summary>
    [EnumMember(Value = "ACTI")]
    [IsoId("_Q5L71WUbEeqD74HFvnU-AA")]
    [Description(@"MIRS is activated.")]
    Activated = 1,

    /// <summary>
    /// MIRS is deactivated.
    /// Encoded/decoded by serializers as &quot;DEAC&quot;.
    /// </summary>
    [EnumMember(Value = "DEAC")]
    [IsoId("_Q5L71GUbEeqD74HFvnU-AA")]
    [Description(@"MIRS is deactivated.")]
    Deactivated,

    /// <summary>
    /// The configuration download was successful and is now awaiting a future activation date.
    /// Encoded/decoded by serializers as &quot;WACT&quot;.
    /// </summary>
    [EnumMember(Value = "WACT")]
    [IsoId("_fjf6UsEQEe-MiKrW3VQ1Sg")]
    [Description(
        @"The configuration download was successful and is now awaiting a future activation date."
    )]
    AwaitingActivation,

    /// <summary>
    /// The configuration update has failed.
    /// Encoded/decoded by serializers as &quot;FAIL&quot;.
    /// </summary>
    [EnumMember(Value = "FAIL")]
    [IsoId("_fjf6U8EQEe-MiKrW3VQ1Sg")]
    [Description(@"The configuration update has failed.")]
    Fail,
}
