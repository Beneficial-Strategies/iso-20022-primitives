// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies if the value for money section is filled in the current EMT posting. When used in reference to MiFID, this is in the scope of the European MiFID Template (EMT) reference 09030.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_qAHkoCuSEe6GGqp7D_oKtA")]
[Description(@"Specifies if the value for money section is filled in the current EMT posting. When used in reference to MiFID, this is in the scope of the European MiFID Template (EMT) reference 09030.")]
[Derivations(typeof(EMTDataReportingVFMUKType1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<EMTDataReportingVFMUKTypeCode>))]
public enum EMTDataReportingVFMUKTypeCode
{
    /// <summary>
    /// Value for money data is being provided.
    /// Encoded/decoded by serializers as &quot;YSCO&quot;.
    /// </summary>
    [EnumMember(Value = "YSCO")]
    [IsoId("_1gPY4CuSEe6GGqp7D_oKtA")]
    [Description(@"Value for money data is being provided.")]
    Yes = 1,
}
