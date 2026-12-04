// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Type of service to be offered for a customer at an ATM.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_mjSwEef2Ee-JzrdCAh_oOw")]
[Description(@"Type of service to be offered for a customer at an ATM.")]
[DerivedFrom(typeof(ATMServiceTypeV2Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ATMServiceType13Code>))]
public enum ATMServiceType13Code
{
    /// <summary>
    /// Request a full statement (that is a legal statement) related to a customer account.
    /// Encoded/decoded by serializers as &quot;ASTS&quot;.
    /// </summary>
    [EnumMember(Value = "ASTS")]
    [IsoId("_o18IIef2Ee-JzrdCAh_oOw")]
    [Description(
        @"Request a full statement (that is a legal statement) related to a customer account."
    )]
    AccountStatements = ATMServiceTypeV2Code.AccountStatements, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Balance inquiry.
    /// Encoded/decoded by serializers as &quot;BLCQ&quot;.
    /// </summary>
    [EnumMember(Value = "BLCQ")]
    [IsoId("_o18II-f2Ee-JzrdCAh_oOw")]
    [Description(@"Balance inquiry.")]
    BalanceInquiry = ATMServiceTypeV2Code.BalanceInquiry, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Modification of the card PIN value.
    /// Encoded/decoded by serializers as &quot;PINC&quot;.
    /// </summary>
    [EnumMember(Value = "PINC")]
    [IsoId("_o18IJef2Ee-JzrdCAh_oOw")]
    [Description(@"Modification of the card PIN value.")]
    PINChange = ATMServiceTypeV2Code.PINChange, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Standard withdrawal of items.
    /// Encoded/decoded by serializers as &quot;STDR&quot;.
    /// </summary>
    [EnumMember(Value = "STDR")]
    [IsoId("_o18IJ-f2Ee-JzrdCAh_oOw")]
    [Description(@"Standard withdrawal of items.")]
    StandardWithdrawal = ATMServiceTypeV2Code.StandardWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount and notes Values are pre-defined by the customer profile.
    /// Encoded/decoded by serializers as &quot;PRFL&quot;.
    /// </summary>
    [EnumMember(Value = "PRFL")]
    [IsoId("_o18IKef2Ee-JzrdCAh_oOw")]
    [Description(@"Amount and notes Values are pre-defined by the customer profile.")]
    ProfileWithdrawal = ATMServiceTypeV2Code.ProfileWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Withdrawal transaction was pre-authorised by another channel, for instance a mobile. The amount could be absent from the withdrawal request message.
    /// Encoded/decoded by serializers as &quot;PATH&quot;.
    /// </summary>
    [EnumMember(Value = "PATH")]
    [IsoId("_o18IK-f2Ee-JzrdCAh_oOw")]
    [Description(
        @"Withdrawal transaction was pre-authorised by another channel, for instance a mobile. The amount could be absent from the withdrawal request message."
    )]
    PreAuthorisedWithdrawal = ATMServiceTypeV2Code.PreAuthorisedWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Amount and notes values are chosen by the customer.
    /// Encoded/decoded by serializers as &quot;CHSN&quot;.
    /// </summary>
    [EnumMember(Value = "CHSN")]
    [IsoId("_o18ILef2Ee-JzrdCAh_oOw")]
    [Description(@"Amount and notes values are chosen by the customer.")]
    ChosenWithdrawal = ATMServiceTypeV2Code.ChosenWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Funds transfer between accounts belonging to the customer in the same bank.
    /// Encoded/decoded by serializers as &quot;TRFC&quot;.
    /// </summary>
    [EnumMember(Value = "TRFC")]
    [IsoId("_o18IL-f2Ee-JzrdCAh_oOw")]
    [Description(@"Funds transfer between accounts belonging to the customer in the same bank.")]
    CustomerTransfer = ATMServiceTypeV2Code.CustomerTransfer, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Funds transfer to another customer.
    /// Encoded/decoded by serializers as &quot;TRFI&quot;.
    /// </summary>
    [EnumMember(Value = "TRFI")]
    [IsoId("_o18IMef2Ee-JzrdCAh_oOw")]
    [Description(@"Funds transfer to another customer.")]
    InterCustomerTransfer = ATMServiceTypeV2Code.InterCustomerTransfer, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Making change between media types.
    /// Encoded/decoded by serializers as &quot;MCHG&quot;.
    /// </summary>
    [EnumMember(Value = "MCHG")]
    [IsoId("_o18IM-f2Ee-JzrdCAh_oOw")]
    [Description(@"Making change between media types.")]
    MakingChange = ATMServiceTypeV2Code.MakingChange, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Deposit of media items unverified by the ATM, for instance in an envelope.
    /// Encoded/decoded by serializers as &quot;DPSN&quot;.
    /// </summary>
    [EnumMember(Value = "DPSN")]
    [IsoId("_o18INef2Ee-JzrdCAh_oOw")]
    [Description(@"Deposit of media items unverified by the ATM, for instance in an envelope.")]
    NonVerifiedDeposit = ATMServiceTypeV2Code.NonVerifiedDeposit, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Resetting of a PIN.
    /// Encoded/decoded by serializers as &quot;PINR&quot;.
    /// </summary>
    [EnumMember(Value = "PINR")]
    [IsoId("_o18IN-f2Ee-JzrdCAh_oOw")]
    [Description(@"Resetting of a PIN.")]
    PINRecovery = ATMServiceTypeV2Code.PINRecovery, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Unblock the PIN.
    /// Encoded/decoded by serializers as &quot;PINU&quot;.
    /// </summary>
    [EnumMember(Value = "PINU")]
    [IsoId("_o18IOef2Ee-JzrdCAh_oOw")]
    [Description(@"Unblock the PIN.")]
    PINUnblock = ATMServiceTypeV2Code.PINUnblock, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Withdrawal authorised by a supervisor.
    /// Encoded/decoded by serializers as &quot;SPRV&quot;.
    /// </summary>
    [EnumMember(Value = "SPRV")]
    [IsoId("_o18IO-f2Ee-JzrdCAh_oOw")]
    [Description(@"Withdrawal authorised by a supervisor.")]
    SupervisedWithdrawal = ATMServiceTypeV2Code.SupervisedWithdrawal, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Deposit of media items verified by the ATM.
    /// Encoded/decoded by serializers as &quot;DPSV&quot;.
    /// </summary>
    [EnumMember(Value = "DPSV")]
    [IsoId("_o18IPef2Ee-JzrdCAh_oOw")]
    [Description(@"Deposit of media items verified by the ATM.")]
    VerifiedDeposit = ATMServiceTypeV2Code.VerifiedDeposit, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Funds transfer to pay a third party.
    /// Encoded/decoded by serializers as &quot;TRFP&quot;.
    /// </summary>
    [EnumMember(Value = "TRFP")]
    [IsoId("_o18IP-f2Ee-JzrdCAh_oOw")]
    [Description(@"Funds transfer to pay a third party.")]
    Payment = ATMServiceTypeV2Code.Payment, // same ordinal as derivation source for type conversions
}
