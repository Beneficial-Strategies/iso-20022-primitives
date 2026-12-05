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
[IsoId("_gRYNcZxEEe-Jl6tBAvMHqA")]
[Description(@"Describes the type of service selected by the customer.")]
[DerivedFrom(typeof(ATMServiceTypeV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMServiceType11Code>))]
public enum ATMServiceType11Code
{
    /// <summary>
    /// Funds transfer between accounts belonging to the customer in the same bank.
    /// Encoded/decoded by serializers as &quot;TRFC&quot;.
    /// </summary>
    [EnumMember(Value = "TRFC")]
    [IsoId("_fRf0see6Ee-AuZFZ3aE3Cg")]
    [Description(@"Funds transfer between accounts belonging to the customer in the same bank.")]
    CustomerTransfer = ATMServiceTypeV2Code.CustomerTransfer, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Funds transfer to another customer.
    /// Encoded/decoded by serializers as &quot;TRFI&quot;.
    /// </summary>
    [EnumMember(Value = "TRFI")]
    [IsoId("_fRf0s-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Funds transfer to another customer.")]
    InterCustomerTransfer = ATMServiceTypeV2Code.InterCustomerTransfer, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Funds transfer to pay a third party.
    /// Encoded/decoded by serializers as &quot;TRFP&quot;.
    /// </summary>
    [EnumMember(Value = "TRFP")]
    [IsoId("_fRf0tee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Funds transfer to pay a third party.")]
    Payment = ATMServiceTypeV2Code.Payment, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Request a full statement (that is a legal statement) related to a customer account.
    /// Encoded/decoded by serializers as &quot;ASTS&quot;.
    /// </summary>
    [EnumMember(Value = "ASTS")]
    [IsoId("_fRf0t-e6Ee-AuZFZ3aE3Cg")]
    [Description(
        @"Request a full statement (that is a legal statement) related to a customer account."
    )]
    AccountStatements = ATMServiceTypeV2Code.AccountStatements, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Balance inquiry.
    /// Encoded/decoded by serializers as &quot;BLCQ&quot;.
    /// </summary>
    [EnumMember(Value = "BLCQ")]
    [IsoId("_fRf0uee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Balance inquiry.")]
    BalanceInquiry = ATMServiceTypeV2Code.BalanceInquiry, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Verification of the card.
    /// Encoded/decoded by serializers as &quot;CDVF&quot;.
    /// </summary>
    [EnumMember(Value = "CDVF")]
    [IsoId("_fRf0u-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Verification of the card.")]
    CardVerification = ATMServiceTypeV2Code.CardVerification, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount and notes values are chosen by the customer.
    /// Encoded/decoded by serializers as &quot;CHSN&quot;.
    /// </summary>
    [EnumMember(Value = "CHSN")]
    [IsoId("_fRf0vee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Amount and notes values are chosen by the customer.")]
    ChosenWithdrawal = ATMServiceTypeV2Code.ChosenWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ask for customer profile with eventualy related account information.
    /// Encoded/decoded by serializers as &quot;CMPF&quot;.
    /// </summary>
    [EnumMember(Value = "CMPF")]
    [IsoId("_fRf0v-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Ask for customer profile with eventualy related account information.")]
    CustomerProfile = ATMServiceTypeV2Code.CustomerProfile, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ask to a DCC service provider to qualify the currency conversion for the card.
    /// Encoded/decoded by serializers as &quot;DCCS&quot;.
    /// </summary>
    [EnumMember(Value = "DCCS")]
    [IsoId("_fRf0wee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Ask to a DCC service provider to qualify the currency conversion for the card.")]
    DynamicCurrencyConversion = ATMServiceTypeV2Code.DynamicCurrencyConversion, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ask for exchange rate for the ongoing deposit transaction.
    /// Encoded/decoded by serializers as &quot;XRTD&quot;.
    /// </summary>
    [EnumMember(Value = "XRTD")]
    [IsoId("_fRf0w-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Ask for exchange rate for the ongoing deposit transaction.")]
    ExchangeRateDeposit = ATMServiceTypeV2Code.ExchangeRateDeposit, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ask for exchange rate for the ongoing withdrawal transaction.
    /// Encoded/decoded by serializers as &quot;XRTW&quot;.
    /// </summary>
    [EnumMember(Value = "XRTW")]
    [IsoId("_fRf0xee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Ask for exchange rate for the ongoing withdrawal transaction.")]
    ExchangeRateWithdrawal = ATMServiceTypeV2Code.ExchangeRateWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Making change between media types.
    /// Encoded/decoded by serializers as &quot;MCHG&quot;.
    /// </summary>
    [EnumMember(Value = "MCHG")]
    [IsoId("_fRf0x-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Making change between media types.")]
    MakingChange = ATMServiceTypeV2Code.MakingChange, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Deposit of media items unverified by the ATM, for instance in an envelope.
    /// Encoded/decoded by serializers as &quot;DPSN&quot;.
    /// </summary>
    [EnumMember(Value = "DPSN")]
    [IsoId("_fRf0yee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Deposit of media items unverified by the ATM, for instance in an envelope.")]
    NonVerifiedDeposit = ATMServiceTypeV2Code.NonVerifiedDeposit, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Modification of the card PIN value.
    /// Encoded/decoded by serializers as &quot;PINC&quot;.
    /// </summary>
    [EnumMember(Value = "PINC")]
    [IsoId("_fRf0y-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Modification of the card PIN value.")]
    PINChange = ATMServiceTypeV2Code.PINChange, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Resetting of a PIN.
    /// Encoded/decoded by serializers as &quot;PINR&quot;.
    /// </summary>
    [EnumMember(Value = "PINR")]
    [IsoId("_fRf0zee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Resetting of a PIN.")]
    PINRecovery = ATMServiceTypeV2Code.PINRecovery, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Unblock the PIN.
    /// Encoded/decoded by serializers as &quot;PINU&quot;.
    /// </summary>
    [EnumMember(Value = "PINU")]
    [IsoId("_fRf0z-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Unblock the PIN.")]
    PINUnblock = ATMServiceTypeV2Code.PINUnblock, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Withdrawal transaction was pre-authorised by another channel, for instance a mobile. The amount could be absent from the withdrawal request message.
    /// Encoded/decoded by serializers as &quot;PATH&quot;.
    /// </summary>
    [EnumMember(Value = "PATH")]
    [IsoId("_fRf00ee6Ee-AuZFZ3aE3Cg")]
    [Description(
        @"Withdrawal transaction was pre-authorised by another channel, for instance a mobile. The amount could be absent from the withdrawal request message."
    )]
    PreAuthorisedWithdrawal = ATMServiceTypeV2Code.PreAuthorisedWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount and notes Values are pre-defined by the customer profile.
    /// Encoded/decoded by serializers as &quot;PRFL&quot;.
    /// </summary>
    [EnumMember(Value = "PRFL")]
    [IsoId("_fRf00-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Amount and notes Values are pre-defined by the customer profile.")]
    ProfileWithdrawal = ATMServiceTypeV2Code.ProfileWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Select the EMV applications allowed by the acquirer.
    /// Encoded/decoded by serializers as &quot;EMVS&quot;.
    /// </summary>
    [EnumMember(Value = "EMVS")]
    [IsoId("_fRf01ee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Select the EMV applications allowed by the acquirer.")]
    SelectEMVApplication = ATMServiceTypeV2Code.SelectEMVApplication, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Standard withdrawal of items.
    /// Encoded/decoded by serializers as &quot;STDR&quot;.
    /// </summary>
    [EnumMember(Value = "STDR")]
    [IsoId("_fRf01-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Standard withdrawal of items.")]
    StandardWithdrawal = ATMServiceTypeV2Code.StandardWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Withdrawal authorised by a supervisor.
    /// Encoded/decoded by serializers as &quot;SPRV&quot;.
    /// </summary>
    [EnumMember(Value = "SPRV")]
    [IsoId("_fRf02ee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Withdrawal authorised by a supervisor.")]
    SupervisedWithdrawal = ATMServiceTypeV2Code.SupervisedWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Deposit of media items verified by the ATM.
    /// Encoded/decoded by serializers as &quot;DPSV&quot;.
    /// </summary>
    [EnumMember(Value = "DPSV")]
    [IsoId("_fRf02-e6Ee-AuZFZ3aE3Cg")]
    [Description(@"Deposit of media items verified by the ATM.")]
    VerifiedDeposit = ATMServiceTypeV2Code.VerifiedDeposit, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Download accounts associated to the customer card.
    /// Encoded/decoded by serializers as &quot;ACCD&quot;.
    /// </summary>
    [EnumMember(Value = "ACCD")]
    [IsoId("_fRf03ee6Ee-AuZFZ3aE3Cg")]
    [Description(@"Download accounts associated to the customer card.")]
    AccountDownload = ATMServiceTypeV2Code.AccountDownload, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Request a mini-statement (i.e. partial statement) related to a customer account.
    /// Encoded/decoded by serializers as &quot;MINI&quot;.
    /// </summary>
    [EnumMember(Value = "MINI")]
    [IsoId("_fRf03-e6Ee-AuZFZ3aE3Cg")]
    [Description(
        @"Request a mini-statement (i.e. partial statement) related to a customer account."
    )]
    MiniStatement = ATMServiceTypeV2Code.MiniStatement, // same ordinal as derivation source for type conversions
}
