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
[IsoId("_5csYcKD8Ee-4O7NbwmwJkQ")]
[Description(@"Specifies whether the redemption event announcement refers to certificates held only at depository or outside of depository.")]
[DerivedFrom(typeof(RedemptionAnnouncementNoticeTypeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<RedemptionAnnouncementNoticeType1Code>))]
public enum RedemptionAnnouncementNoticeType1Code
{
    /// <summary>
    /// Event announcement will refer only to certificates held at the depository.  Used for Redemption events only.
    /// Encoded/decoded by serializers as &quot;DEPT&quot;.
    /// </summary>
    [EnumMember(Value = "DEPT")]
    [IsoId("_7adFoaD8Ee-4O7NbwmwJkQ")]
    [Description(@"Event announcement will refer only to certificates held at the depository.  Used for Redemption events only.")]
    Depository = RedemptionAnnouncementNoticeTypeCode.Depository, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Event announcement will refer to certificates held outside of depository.
    /// Encoded/decoded by serializers as &quot;UNVL&quot;.
    /// </summary>
    [EnumMember(Value = "UNVL")]
    [IsoId("_7iNTcqD8Ee-4O7NbwmwJkQ")]
    [Description(@"Event announcement will refer to certificates held outside of depository.")]
    Universal = RedemptionAnnouncementNoticeTypeCode.Universal, // same ordinal as derivation source for type conversions
}
