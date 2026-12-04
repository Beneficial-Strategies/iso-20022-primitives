// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the status of a service request.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_eXhhcvF5EemQ7oqCO5NTQw")]
[Description(@"Specifies the status of a service request.")]
[Derivations(typeof(ServiceRequestStatus1Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ServiceRequestStatusCode>))]
public enum ServiceRequestStatusCode
{
    /// <summary>
    /// Service request has been rejected.
    /// Encoded/decoded by serializers as &quot;RJCT&quot;.
    /// </summary>
    [EnumMember(Value = "RJCT")]
    [IsoId("_eXhhgfF5EemQ7oqCO5NTQw")]
    [Description(@"Service request has been rejected.")]
    Rejected = 1,

    /// <summary>
    /// Service request is accepted.
    /// Encoded/decoded by serializers as &quot;ACPT&quot;.
    /// </summary>
    [EnumMember(Value = "ACPT")]
    [IsoId("_eXhhgPF5EemQ7oqCO5NTQw")]
    [Description(@"Service request is accepted.")]
    Accepted,
}
