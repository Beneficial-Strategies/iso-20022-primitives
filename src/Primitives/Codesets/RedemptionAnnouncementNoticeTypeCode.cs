// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies whether the redemption event announcement refers to certificates held only at depository or outside of depository.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_V1N_IKD7Ee-4O7NbwmwJkQ")]
[Description(@"Specifies whether the redemption event announcement refers to certificates held only at depository or outside of depository.")]
[Derivations(typeof(RedemptionAnnouncementNoticeType1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<RedemptionAnnouncementNoticeTypeCode>))]
public enum RedemptionAnnouncementNoticeTypeCode
{
    /// <summary>
    /// Event announcement will refer to certificates held outside of depository.
    /// Encoded/decoded by serializers as &quot;UNVL&quot;.
    /// </summary>
    [EnumMember(Value = "UNVL")]
    [IsoId("_FpUi0KD8Ee-4O7NbwmwJkQ")]
    [Description(@"Event announcement will refer to certificates held outside of depository.")]
    Universal = 1,

    /// <summary>
    /// Event announcement will refer only to certificates held at the depository.  Used for Redemption events only.
    /// Encoded/decoded by serializers as &quot;DEPT&quot;.
    /// </summary>
    [EnumMember(Value = "DEPT")]
    [IsoId("_Q04cUKD8Ee-4O7NbwmwJkQ")]
    [Description(@"Event announcement will refer only to certificates held at the depository.  Used for Redemption events only.")]
    Depository,
}
