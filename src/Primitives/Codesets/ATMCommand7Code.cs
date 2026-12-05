// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of command performed by the ATM.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_dWn-cZxCEe-Jl6tBAvMHqA")]
[Description(@"Type of command performed by the ATM.")]
[DerivedFrom(typeof(ATMCommandCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMCommand7Code>))]
public enum ATMCommand7Code
{
    /// <summary>
    /// Provide the ATM counters, resetting those that are applicable.
    /// Encoded/decoded by serializers as &quot;ABAL&quot;.
    /// </summary>
    [EnumMember(Value = "ABAL")]
    [IsoId("_dYEI4ZxCEe-Jl6tBAvMHqA")]
    [Description(@"Provide the ATM counters, resetting those that are applicable.")]
    ATMBalance = ATMCommandCode.ATMBalance, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Status of the ATM required by the ATM manager.
    /// Encoded/decoded by serializers as &quot;ASTS&quot;.
    /// </summary>
    [EnumMember(Value = "ASTS")]
    [IsoId("_dYEI45xCEe-Jl6tBAvMHqA")]
    [Description(@"Status of the ATM required by the ATM manager.")]
    ATMStatusUpdate = ATMCommandCode.ATMStatusUpdate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Update the ATM configuration parameters.
    /// Encoded/decoded by serializers as &quot;CFGT&quot;.
    /// </summary>
    [EnumMember(Value = "CFGT")]
    [IsoId("_dYEI5ZxCEe-Jl6tBAvMHqA")]
    [Description(@"Update the ATM configuration parameters.")]
    ConfigurationUpdate = ATMCommandCode.ConfigurationUpdate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Request the value of the ATM counters.
    /// Encoded/decoded by serializers as &quot;CCNT&quot;.
    /// </summary>
    [EnumMember(Value = "CCNT")]
    [IsoId("_dYEI55xCEe-Jl6tBAvMHqA")]
    [Description(@"Request the value of the ATM counters.")]
    CountersInquiry = ATMCommandCode.CountersInquiry, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Perform a disconnection followed by a reconnection.
    /// Encoded/decoded by serializers as &quot;DISC&quot;.
    /// </summary>
    [EnumMember(Value = "DISC")]
    [IsoId("_dYEI6ZxCEe-Jl6tBAvMHqA")]
    [Description(@"Perform a disconnection followed by a reconnection.")]
    Disconnect = ATMCommandCode.Disconnect, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Activate cryptographic keys.
    /// Encoded/decoded by serializers as &quot;KACT&quot;.
    /// </summary>
    [EnumMember(Value = "KACT")]
    [IsoId("_dYEI65xCEe-Jl6tBAvMHqA")]
    [Description(@"Activate cryptographic keys.")]
    KeyActivation = ATMCommandCode.KeyActivation, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Deactivate cryptographic keys.
    /// Encoded/decoded by serializers as &quot;KDAC&quot;.
    /// </summary>
    [EnumMember(Value = "KDAC")]
    [IsoId("_dYEI7ZxCEe-Jl6tBAvMHqA")]
    [Description(@"Deactivate cryptographic keys.")]
    KeyDeactivation = ATMCommandCode.KeyDeactivation, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Start a cryptographic key download.
    /// Encoded/decoded by serializers as &quot;KDWL&quot;.
    /// </summary>
    [EnumMember(Value = "KDWL")]
    [IsoId("_dYEI75xCEe-Jl6tBAvMHqA")]
    [Description(@"Start a cryptographic key download.")]
    KeyDownload = ATMCommandCode.KeyDownload, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Remove cryptographic keys.
    /// Encoded/decoded by serializers as &quot;KRMV&quot;.
    /// </summary>
    [EnumMember(Value = "KRMV")]
    [IsoId("_dYEI8ZxCEe-Jl6tBAvMHqA")]
    [Description(@"Remove cryptographic keys.")]
    KeyRemove = ATMCommandCode.KeyRemove, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Update the configuration of the hardware security module on the ATM.
    /// Encoded/decoded by serializers as &quot;SCFU&quot;.
    /// </summary>
    [EnumMember(Value = "SCFU")]
    [IsoId("_dYEI85xCEe-Jl6tBAvMHqA")]
    [Description(@"Update the configuration of the hardware security module on the ATM.")]
    SecurityDeviceConfigurationUpdate = ATMCommandCode.SecurityDeviceConfigurationUpdate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Update the security scheme of the hardware security module on the ATM.
    /// Encoded/decoded by serializers as &quot;SSCU&quot;.
    /// </summary>
    [EnumMember(Value = "SSCU")]
    [IsoId("_dYEI9ZxCEe-Jl6tBAvMHqA")]
    [Description(@"Update the security scheme of the hardware security module on the ATM.")]
    SecurityDeviceSchemeUpdate = ATMCommandCode.SecurityDeviceSchemeUpdate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Update the status of the hardware security module on the ATM.
    /// Encoded/decoded by serializers as &quot;SSTU&quot;.
    /// </summary>
    [EnumMember(Value = "SSTU")]
    [IsoId("_dYEI95xCEe-Jl6tBAvMHqA")]
    [Description(@"Update the status of the hardware security module on the ATM.")]
    SecurityDeviceStatusUpdate = ATMCommandCode.SecurityDeviceStatusUpdate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Send a specific message to initiate a process.
    /// Encoded/decoded by serializers as &quot;SNDM&quot;.
    /// </summary>
    [EnumMember(Value = "SNDM")]
    [IsoId("_dYEI-ZxCEe-Jl6tBAvMHqA")]
    [Description(@"Send a specific message to initiate a process.")]
    SendMessage = ATMCommandCode.SendMessage, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Replace an existing key using a Higher Level Authority (HLA) key. In the TR34 scheme this would be used to implement a HLA Rebind operation.
    /// Encoded/decoded by serializers as &quot;HKCG&quot;.
    /// </summary>
    [EnumMember(Value = "HKCG")]
    [IsoId("_dYEI-5xCEe-Jl6tBAvMHqA")]
    [Description(
        @"Replace an existing key using a Higher Level Authority (HLA) key. In the TR34 scheme this would be used to implement a HLA Rebind operation."
    )]
    HLAKeyReplace = ATMCommandCode.HLAKeyReplace, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Remove a cryptographic key using a Higher Level Authority key (HLA). In the TR34 scheme this would be used to implement a HLA Unbind operation.
    /// Encoded/decoded by serializers as &quot;HKRV&quot;.
    /// </summary>
    [EnumMember(Value = "HKRV")]
    [IsoId("_dYEI_ZxCEe-Jl6tBAvMHqA")]
    [Description(
        @"Remove a cryptographic key using a Higher Level Authority key (HLA). In the TR34 scheme this would be used to implement a HLA Unbind operation."
    )]
    HLAKeyRemove = ATMCommandCode.HLAKeyRemove, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Replaces an existing cryptographic key. In a TR34 scheme this would be used to implement a Rebind operation.
    /// Encoded/decoded by serializers as &quot;KCHG&quot;.
    /// </summary>
    [EnumMember(Value = "KCHG")]
    [IsoId("_dYEI_5xCEe-Jl6tBAvMHqA")]
    [Description(
        @"Replaces an existing cryptographic key. In a TR34 scheme this would be used to implement a Rebind operation."
    )]
    KeyReplace = ATMCommandCode.KeyReplace, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Send a ReconciliationRequest message.
    /// Encoded/decoded by serializers as &quot;RREQ&quot;.
    /// </summary>
    [EnumMember(Value = "RREQ")]
    [IsoId("_VrWNEaDdEe-MRKYsaX6JDg")]
    [Description(@"Send a ReconciliationRequest message.")]
    ReconciliationRequest = ATMCommandCode.ReconciliationRequest, // same ordinal as derivation source for type conversions
}
