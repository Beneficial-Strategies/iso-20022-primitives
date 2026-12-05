// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Describes the type of inquiry selected by the customer or the ATM.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_G3sL4ZxFEe-Jl6tBAvMHqA")]
[Description(@"Describes the type of inquiry selected by the customer or the ATM.")]
[DerivedFrom(typeof(ATMServiceTypeV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMServiceType12Code>))]
public enum ATMServiceType12Code
{
    /// <summary>
    /// Request a full statement (that is a legal statement) related to a customer account.
    /// Encoded/decoded by serializers as &quot;ASTS&quot;.
    /// </summary>
    [EnumMember(Value = "ASTS")]
    [IsoId("_YN9ggOe6Ee-AuZFZ3aE3Cg")]
    [Description(
        @"Request a full statement (that is a legal statement) related to a customer account."
    )]
    AccountStatements = ATMServiceTypeV2Code.AccountStatements, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Verification of the card.
    /// Encoded/decoded by serializers as &quot;CDVF&quot;.
    /// </summary>
    [EnumMember(Value = "CDVF")]
    [IsoId("_YN9ggue6Ee-AuZFZ3aE3Cg")]
    [Description(@"Verification of the card.")]
    CardVerification = ATMServiceTypeV2Code.CardVerification, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ask to a DCC service provider to qualify the currency conversion for the card.
    /// Encoded/decoded by serializers as &quot;DCCS&quot;.
    /// </summary>
    [EnumMember(Value = "DCCS")]
    [IsoId("_YN9ghOe6Ee-AuZFZ3aE3Cg")]
    [Description(@"Ask to a DCC service provider to qualify the currency conversion for the card.")]
    DynamicCurrencyConversion = ATMServiceTypeV2Code.DynamicCurrencyConversion, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ask for exchange rate for the ongoing deposit transaction.
    /// Encoded/decoded by serializers as &quot;XRTD&quot;.
    /// </summary>
    [EnumMember(Value = "XRTD")]
    [IsoId("_YN9ghue6Ee-AuZFZ3aE3Cg")]
    [Description(@"Ask for exchange rate for the ongoing deposit transaction.")]
    ExchangeRateDeposit = ATMServiceTypeV2Code.ExchangeRateDeposit, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ask for exchange rate for the ongoing withdrawal transaction.
    /// Encoded/decoded by serializers as &quot;XRTW&quot;.
    /// </summary>
    [EnumMember(Value = "XRTW")]
    [IsoId("_YN9giOe6Ee-AuZFZ3aE3Cg")]
    [Description(@"Ask for exchange rate for the ongoing withdrawal transaction.")]
    ExchangeRateWithdrawal = ATMServiceTypeV2Code.ExchangeRateWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Select the EMV applications allowed by the acquirer.
    /// Encoded/decoded by serializers as &quot;EMVS&quot;.
    /// </summary>
    [EnumMember(Value = "EMVS")]
    [IsoId("_YN9giue6Ee-AuZFZ3aE3Cg")]
    [Description(@"Select the EMV applications allowed by the acquirer.")]
    SelectEMVApplication = ATMServiceTypeV2Code.SelectEMVApplication, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ask for customer profile with eventualy related account information.
    /// Encoded/decoded by serializers as &quot;CMPF&quot;.
    /// </summary>
    [EnumMember(Value = "CMPF")]
    [IsoId("_YN9gjOe6Ee-AuZFZ3aE3Cg")]
    [Description(@"Ask for customer profile with eventualy related account information.")]
    CustomerProfile = ATMServiceTypeV2Code.CustomerProfile, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Balance inquiry.
    /// Encoded/decoded by serializers as &quot;BLCQ&quot;.
    /// </summary>
    [EnumMember(Value = "BLCQ")]
    [IsoId("_YN9gjue6Ee-AuZFZ3aE3Cg")]
    [Description(@"Balance inquiry.")]
    BalanceInquiry = ATMServiceTypeV2Code.BalanceInquiry, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Download accounts associated to the customer card.
    /// Encoded/decoded by serializers as &quot;ACCD&quot;.
    /// </summary>
    [EnumMember(Value = "ACCD")]
    [IsoId("_YN9gkOe6Ee-AuZFZ3aE3Cg")]
    [Description(@"Download accounts associated to the customer card.")]
    AccountDownload = ATMServiceTypeV2Code.AccountDownload, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Request a mini-statement (i.e. partial statement) related to a customer account.
    /// Encoded/decoded by serializers as &quot;MINI&quot;.
    /// </summary>
    [EnumMember(Value = "MINI")]
    [IsoId("_YN9gkue6Ee-AuZFZ3aE3Cg")]
    [Description(
        @"Request a mini-statement (i.e. partial statement) related to a customer account."
    )]
    MiniStatement = ATMServiceTypeV2Code.MiniStatement, // same ordinal as derivation source for type conversions
}
