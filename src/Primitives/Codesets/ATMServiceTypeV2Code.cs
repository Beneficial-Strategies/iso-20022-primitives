// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Describes the type of transaction available for a customer on an ATM.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_cM532ue5Ee-Pt_xOOsdnTQ")]
[Description(@"Describes the type of transaction available for a customer on an ATM.")]
[Derivations(typeof(ATMServiceType11Code), typeof(ATMServiceType12Code), typeof(ATMServiceType13Code), typeof(ATMServiceType1Code), typeof(ATMServiceType5Code), typeof(ATMServiceType6Code), typeof(ATMServiceType7Code), typeof(ATMServiceType9Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMServiceTypeV2Code>))]
public enum ATMServiceTypeV2Code
{
    /// <summary>
    /// Amount and notes values are chosen by the customer.
    /// Encoded/decoded by serializers as &quot;CHSN&quot;.
    /// </summary>
    [EnumMember(Value = "CHSN")]
    [IsoId("_cM6e2ee5Ee-Pt_xOOsdnTQ")]
    [Description(@"Amount and notes values are chosen by the customer.")]
    ChosenWithdrawal = 1,

    /// <summary>
    /// Withdrawal transaction was pre-authorised by another channel, for instance a mobile. The amount could be absent from the withdrawal request message.
    /// Encoded/decoded by serializers as &quot;PATH&quot;.
    /// </summary>
    [EnumMember(Value = "PATH")]
    [IsoId("_cM7F5ee5Ee-Pt_xOOsdnTQ")]
    [Description(
        @"Withdrawal transaction was pre-authorised by another channel, for instance a mobile. The amount could be absent from the withdrawal request message."
    )]
    PreAuthorisedWithdrawal,

    /// <summary>
    /// Amount and notes Values are pre-defined by the customer profile.
    /// Encoded/decoded by serializers as &quot;PRFL&quot;.
    /// </summary>
    [EnumMember(Value = "PRFL")]
    [IsoId("_cM6e0ee5Ee-Pt_xOOsdnTQ")]
    [Description(@"Amount and notes Values are pre-defined by the customer profile.")]
    ProfileWithdrawal,

    /// <summary>
    /// Standard withdrawal of items.
    /// Encoded/decoded by serializers as &quot;STDR&quot;.
    /// </summary>
    [EnumMember(Value = "STDR")]
    [IsoId("_cM7F6ee5Ee-Pt_xOOsdnTQ")]
    [Description(@"Standard withdrawal of items.")]
    StandardWithdrawal,

    /// <summary>
    /// Withdrawal authorised by a supervisor.
    /// Encoded/decoded by serializers as &quot;SPRV&quot;.
    /// </summary>
    [EnumMember(Value = "SPRV")]
    [IsoId("_cM7F4Oe5Ee-Pt_xOOsdnTQ")]
    [Description(@"Withdrawal authorised by a supervisor.")]
    SupervisedWithdrawal,

    /// <summary>
    /// Modification of the card PIN value.
    /// Encoded/decoded by serializers as &quot;PINC&quot;.
    /// </summary>
    [EnumMember(Value = "PINC")]
    [IsoId("_cM6e3Oe5Ee-Pt_xOOsdnTQ")]
    [Description(@"Modification of the card PIN value.")]
    PINChange,

    /// <summary>
    /// Resetting of a PIN.
    /// Encoded/decoded by serializers as &quot;PINR&quot;.
    /// </summary>
    [EnumMember(Value = "PINR")]
    [IsoId("_cM6e1Oe5Ee-Pt_xOOsdnTQ")]
    [Description(@"Resetting of a PIN.")]
    PINRecovery,

    /// <summary>
    /// Unblock the PIN.
    /// Encoded/decoded by serializers as &quot;PINU&quot;.
    /// </summary>
    [EnumMember(Value = "PINU")]
    [IsoId("_cM7F5-e5Ee-Pt_xOOsdnTQ")]
    [Description(@"Unblock the PIN.")]
    PINUnblock,

    /// <summary>
    /// Request a full statement (that is a legal statement) related to a customer account.
    /// Encoded/decoded by serializers as &quot;ASTS&quot;.
    /// </summary>
    [EnumMember(Value = "ASTS")]
    [IsoId("_cM6e2Oe5Ee-Pt_xOOsdnTQ")]
    [Description(
        @"Request a full statement (that is a legal statement) related to a customer account."
    )]
    AccountStatements,

    /// <summary>
    /// Verification of the card.
    /// Encoded/decoded by serializers as &quot;CDVF&quot;.
    /// </summary>
    [EnumMember(Value = "CDVF")]
    [IsoId("_cM6e0-e5Ee-Pt_xOOsdnTQ")]
    [Description(@"Verification of the card.")]
    CardVerification,

    /// <summary>
    /// Ask for customer profile with eventualy related account information.
    /// Encoded/decoded by serializers as &quot;CMPF&quot;.
    /// </summary>
    [EnumMember(Value = "CMPF")]
    [IsoId("_cM7F4-e5Ee-Pt_xOOsdnTQ")]
    [Description(@"Ask for customer profile with eventualy related account information.")]
    CustomerProfile,

    /// <summary>
    /// Ask to a DCC service provider to qualify the currency conversion for the card.
    /// Encoded/decoded by serializers as &quot;DCCS&quot;.
    /// </summary>
    [EnumMember(Value = "DCCS")]
    [IsoId("_cM7F4ue5Ee-Pt_xOOsdnTQ")]
    [Description(@"Ask to a DCC service provider to qualify the currency conversion for the card.")]
    DynamicCurrencyConversion,

    /// <summary>
    /// Ask for exchange rate for the ongoing deposit transaction.
    /// Encoded/decoded by serializers as &quot;XRTD&quot;.
    /// </summary>
    [EnumMember(Value = "XRTD")]
    [IsoId("_cM6e2ue5Ee-Pt_xOOsdnTQ")]
    [Description(@"Ask for exchange rate for the ongoing deposit transaction.")]
    ExchangeRateDeposit,

    /// <summary>
    /// Ask for exchange rate for the ongoing withdrawal transaction.
    /// Encoded/decoded by serializers as &quot;XRTW&quot;.
    /// </summary>
    [EnumMember(Value = "XRTW")]
    [IsoId("_cM6e1ue5Ee-Pt_xOOsdnTQ")]
    [Description(@"Ask for exchange rate for the ongoing withdrawal transaction.")]
    ExchangeRateWithdrawal,

    /// <summary>
    /// Select the EMV applications allowed by the acquirer.
    /// Encoded/decoded by serializers as &quot;EMVS&quot;.
    /// </summary>
    [EnumMember(Value = "EMVS")]
    [IsoId("_cM7F4ee5Ee-Pt_xOOsdnTQ")]
    [Description(@"Select the EMV applications allowed by the acquirer.")]
    SelectEMVApplication,

    /// <summary>
    /// Balance inquiry.
    /// Encoded/decoded by serializers as &quot;BLCQ&quot;.
    /// </summary>
    [EnumMember(Value = "BLCQ")]
    [IsoId("_cM6e1ee5Ee-Pt_xOOsdnTQ")]
    [Description(@"Balance inquiry.")]
    BalanceInquiry,

    /// <summary>
    /// Deposit of items.
    /// Encoded/decoded by serializers as &quot;DPST&quot;.
    /// </summary>
    [EnumMember(Value = "DPST")]
    [IsoId("_cM6e2-e5Ee-Pt_xOOsdnTQ")]
    [Description(@"Deposit of items.")]
    Deposit,

    /// <summary>
    /// Making change between media types.
    /// Encoded/decoded by serializers as &quot;MCHG&quot;.
    /// </summary>
    [EnumMember(Value = "MCHG")]
    [IsoId("_cM6e1-e5Ee-Pt_xOOsdnTQ")]
    [Description(@"Making change between media types.")]
    MakingChange,

    /// <summary>
    /// Deposit of media items unverified by the ATM, for instance in an envelope.
    /// Encoded/decoded by serializers as &quot;DPSN&quot;.
    /// </summary>
    [EnumMember(Value = "DPSN")]
    [IsoId("_cM7F6ue5Ee-Pt_xOOsdnTQ")]
    [Description(@"Deposit of media items unverified by the ATM, for instance in an envelope.")]
    NonVerifiedDeposit,

    /// <summary>
    /// Deposit of media items verified by the ATM.
    /// Encoded/decoded by serializers as &quot;DPSV&quot;.
    /// </summary>
    [EnumMember(Value = "DPSV")]
    [IsoId("_cM7F5Oe5Ee-Pt_xOOsdnTQ")]
    [Description(@"Deposit of media items verified by the ATM.")]
    VerifiedDeposit,

    /// <summary>
    /// Funds transfer between accounts belonging to the customer in the same bank.
    /// Encoded/decoded by serializers as &quot;TRFC&quot;.
    /// </summary>
    [EnumMember(Value = "TRFC")]
    [IsoId("_cM7F5ue5Ee-Pt_xOOsdnTQ")]
    [Description(@"Funds transfer between accounts belonging to the customer in the same bank.")]
    CustomerTransfer,

    /// <summary>
    /// Funds transfer to another customer.
    /// Encoded/decoded by serializers as &quot;TRFI&quot;.
    /// </summary>
    [EnumMember(Value = "TRFI")]
    [IsoId("_cM7F6Oe5Ee-Pt_xOOsdnTQ")]
    [Description(@"Funds transfer to another customer.")]
    InterCustomerTransfer,

    /// <summary>
    /// Funds transfer to pay a third party.
    /// Encoded/decoded by serializers as &quot;TRFP&quot;.
    /// </summary>
    [EnumMember(Value = "TRFP")]
    [IsoId("_cM6e0ue5Ee-Pt_xOOsdnTQ")]
    [Description(@"Funds transfer to pay a third party.")]
    Payment,

    /// <summary>
    /// Request a mini-statement (i.e. partial statement) related to a customer account.
    /// Encoded/decoded by serializers as &quot;MINI&quot;.
    /// </summary>
    [EnumMember(Value = "MINI")]
    [IsoId("_cM6e0Oe5Ee-Pt_xOOsdnTQ")]
    [Description(
        @"Request a mini-statement (i.e. partial statement) related to a customer account."
    )]
    MiniStatement,

    /// <summary>
    /// Download accounts associated to the customer card.
    /// Encoded/decoded by serializers as &quot;ACCD&quot;.
    /// </summary>
    [EnumMember(Value = "ACCD")]
    [IsoId("_cM7F6-e5Ee-Pt_xOOsdnTQ")]
    [Description(@"Download accounts associated to the customer card.")]
    AccountDownload,
}
