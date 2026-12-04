// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the reason why the corporate actio notification advice has a rejected status.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_4aB4cFvBEe6gDOpEK7Q4ig")]
[Description(
    @"Specifies the reason why the corporate actio notification advice has a rejected status."
)]
[DerivedFrom(typeof(RejectionReasonV3Code))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<RejectionReason80Code>))]
public enum RejectionReason80Code
{
    /// <summary>
    /// Effective date is after the payment date.
    /// Encoded/decoded by serializers as &quot;PDAY&quot;.
    /// </summary>
    [EnumMember(Value = "PDAY")]
    [IsoId("_fTSBAVvCEe6gDOpEK7Q4ig")]
    [Description(@"Effective date is after the payment date.")]
    EffectiveDayAfterPaymentDate = RejectionReasonV3Code.EffectiveDayAfterPaymentDate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Validation of the advice/instruction/request failed.
    /// Encoded/decoded by serializers as &quot;FAIL&quot;.
    /// </summary>
    [EnumMember(Value = "FAIL")]
    [IsoId("_foI2slvCEe6gDOpEK7Q4ig")]
    [Description(@"Validation of the advice/instruction/request failed.")]
    FailedValidation = RejectionReasonV3Code.FailedValidation, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Gross amount is less than net amount.
    /// Encoded/decoded by serializers as &quot;GAMN&quot;.
    /// </summary>
    [EnumMember(Value = "GAMN")]
    [IsoId("_gNY40lvCEe6gDOpEK7Q4ig")]
    [Description(@"Gross amount is less than net amount.")]
    GrossAmountLessThanNetAmount = RejectionReasonV3Code.GrossAmountLessThanNetAmount, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Certification has not been filled in.
    /// Encoded/decoded by serializers as &quot;MCER&quot;.
    /// </summary>
    [EnumMember(Value = "MCER")]
    [IsoId("_hlAzElvCEe6gDOpEK7Q4ig")]
    [Description(@"Certification has not been filled in.")]
    MissingCertification = RejectionReasonV3Code.MissingCertification, // same ordinal as derivation source for type conversions

    /// <summary>
    /// One option must be marked as the default.
    /// Encoded/decoded by serializers as &quot;DFLT&quot;.
    /// </summary>
    [EnumMember(Value = "DFLT")]
    [IsoId("_iZT90lvCEe6gDOpEK7Q4ig")]
    [Description(@"One option must be marked as the default.")]
    MissingDefaultOption = RejectionReasonV3Code.MissingDefaultOption, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Resulting amount is not allowed without an exchange rate.
    /// Encoded/decoded by serializers as &quot;XRAT&quot;.
    /// </summary>
    [EnumMember(Value = "XRAT")]
    [IsoId("_jP2kQlvCEe6gDOpEK7Q4ig")]
    [Description(@"Resulting amount is not allowed without an exchange rate.")]
    MissingExchangeRate = RejectionReasonV3Code.MissingExchangeRate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Second option is mandatory.
    /// Encoded/decoded by serializers as &quot;SECO&quot;.
    /// </summary>
    [EnumMember(Value = "SECO")]
    [IsoId("_kILTYlvCEe6gDOpEK7Q4ig")]
    [Description(@"Second option is mandatory.")]
    MissingOption = RejectionReasonV3Code.MissingOption, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Period ending date or code is missing.
    /// Encoded/decoded by serializers as &quot;ENDP&quot;.
    /// </summary>
    [EnumMember(Value = "ENDP")]
    [IsoId("_mOJhYlvCEe6gDOpEK7Q4ig")]
    [Description(@"Period ending date or code is missing.")]
    MissingPeriodEndDate = RejectionReasonV3Code.MissingPeriodEndDate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Period starting date or code is missing.
    /// Encoded/decoded by serializers as &quot;STAR&quot;.
    /// </summary>
    [EnumMember(Value = "STAR")]
    [IsoId("_mX1B0lvCEe6gDOpEK7Q4ig")]
    [Description(@"Period starting date or code is missing.")]
    MissingPeriodStartDate = RejectionReasonV3Code.MissingPeriodStartDate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Resulting amount must be filled in as exchange rate is present.
    /// Encoded/decoded by serializers as &quot;RESU&quot;.
    /// </summary>
    [EnumMember(Value = "RESU")]
    [IsoId("_nbVGMlvCEe6gDOpEK7Q4ig")]
    [Description(@"Resulting amount must be filled in as exchange rate is present.")]
    MissingResultingAmount = RejectionReasonV3Code.MissingResultingAmount, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Agent has no access to the service.
    /// Encoded/decoded by serializers as &quot;NOAC&quot;.
    /// </summary>
    [EnumMember(Value = "NOAC")]
    [IsoId("_oiaDAlvCEe6gDOpEK7Q4ig")]
    [Description(@"Agent has no access to the service.")]
    NoAccessToService = RejectionReasonV3Code.NoAccessToService, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Party is not active.
    /// Encoded/decoded by serializers as &quot;NPAT&quot;.
    /// </summary>
    [EnumMember(Value = "NPAT")]
    [IsoId("_rCv40lvCEe6gDOpEK7Q4ig")]
    [Description(@"Party is not active.")]
    NonActiveParty = RejectionReasonV3Code.NonActiveParty, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Security is not eligible.
    /// Encoded/decoded by serializers as &quot;ELIG&quot;.
    /// </summary>
    [EnumMember(Value = "ELIG")]
    [IsoId("_rs63MlvCEe6gDOpEK7Q4ig")]
    [Description(@"Security is not eligible.")]
    NonEligibleSecurity = RejectionReasonV3Code.NonEligibleSecurity, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Date is not a business day for the security market.
    /// Encoded/decoded by serializers as &quot;BDAY&quot;.
    /// </summary>
    [EnumMember(Value = "BDAY")]
    [IsoId("_sl2DQlvCEe6gDOpEK7Q4ig")]
    [Description(@"Date is not a business day for the security market.")]
    NotBusinessDay = RejectionReasonV3Code.NotBusinessDay, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Party is not defined as an agent.
    /// Encoded/decoded by serializers as &quot;AGID&quot;.
    /// </summary>
    [EnumMember(Value = "AGID")]
    [IsoId("_uYbbMlvCEe6gDOpEK7Q4ig")]
    [Description(@"Party is not defined as an agent.")]
    NotDefinedAgent = RejectionReasonV3Code.NotDefinedAgent, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Disperse security is not eligible in the (ICSD) service provider owner.
    /// Encoded/decoded by serializers as &quot;DISP&quot;.
    /// </summary>
    [EnumMember(Value = "DISP")]
    [IsoId("_vamC0lvCEe6gDOpEK7Q4ig")]
    [Description(@"Disperse security is not eligible in the (ICSD) service provider owner.")]
    NotEligibleDisperseSecurity = RejectionReasonV3Code.NotEligibleDisperseSecurity, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Period ending date is before period starting date.
    /// Encoded/decoded by serializers as &quot;PERI&quot;.
    /// </summary>
    [EnumMember(Value = "PERI")]
    [IsoId("_xJ6EUlvCEe6gDOpEK7Q4ig")]
    [Description(@"Period ending date is before period starting date.")]
    PeriodEndDateBeforeStartDate = RejectionReasonV3Code.PeriodEndDateBeforeStartDate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Record date is after payment date.
    /// Encoded/decoded by serializers as &quot;RDTE&quot;.
    /// </summary>
    [EnumMember(Value = "RDTE")]
    [IsoId("_1Xna4lvCEe6gDOpEK7Q4ig")]
    [Description(@"Record date is after payment date.")]
    RecordDateAfterPaymentDate = RejectionReasonV3Code.RecordDateAfterPaymentDate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Accrued interest is not applicable for this type of security.
    /// Encoded/decoded by serializers as &quot;ACRU&quot;.
    /// </summary>
    [EnumMember(Value = "ACRU")]
    [IsoId("_2rgrslvCEe6gDOpEK7Q4ig")]
    [Description(@"Accrued interest is not applicable for this type of security.")]
    UnexpectedAccruedInterest = RejectionReasonV3Code.UnexpectedAccruedInterest, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Value date is before payment date.
    /// Encoded/decoded by serializers as &quot;VALU&quot;.
    /// </summary>
    [EnumMember(Value = "VALU")]
    [IsoId("_3f9nclvCEe6gDOpEK7Q4ig")]
    [Description(@"Value date is before payment date.")]
    ValueDateBeforePaymentDate = RejectionReasonV3Code.ValueDateBeforePaymentDate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Security type does not match with the type of corporate action.
    /// Encoded/decoded by serializers as &quot;SECT&quot;.
    /// </summary>
    [EnumMember(Value = "SECT")]
    [IsoId("_4vPeAlvCEe6gDOpEK7Q4ig")]
    [Description(@"Security type does not match with the type of corporate action.")]
    WrongSecurityType = RejectionReasonV3Code.WrongSecurityType, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Proration rate is missing.
    /// Encoded/decoded by serializers as &quot;PROR&quot;.
    /// </summary>
    [EnumMember(Value = "PROR")]
    [IsoId("_8oY50lvCEe6gDOpEK7Q4ig")]
    [Description(@"Proration rate is missing.")]
    MissingProrationRate = RejectionReasonV3Code.MissingProrationRate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Bid interval is missing.
    /// Encoded/decoded by serializers as &quot;BIDI&quot;.
    /// </summary>
    [EnumMember(Value = "BIDI")]
    [IsoId("_-s3TAlvCEe6gDOpEK7Q4ig")]
    [Description(@"Bid interval is missing.")]
    MissingBidInterval = RejectionReasonV3Code.MissingBidInterval, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Minimum price is missing.
    /// Encoded/decoded by serializers as &quot;MINP&quot;.
    /// </summary>
    [EnumMember(Value = "MINP")]
    [IsoId("__ymMAVvCEe6gDOpEK7Q4ig")]
    [Description(@"Minimum price is missing.")]
    MissingMinimumPrice = RejectionReasonV3Code.MissingMinimumPrice, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Maximum price is missing.
    /// Encoded/decoded by serializers as &quot;MAXP&quot;.
    /// </summary>
    [EnumMember(Value = "MAXP")]
    [IsoId("_APNPglvDEe6gDOpEK7Q4ig")]
    [Description(@"Maximum price is missing.")]
    MissingMaximumPrice = RejectionReasonV3Code.MissingMaximumPrice, // same ordinal as derivation source for type conversions

    /// <summary>
    /// First bid increment is missing.
    /// Encoded/decoded by serializers as &quot;FIRS&quot;.
    /// </summary>
    [EnumMember(Value = "FIRS")]
    [IsoId("_AuzVklvDEe6gDOpEK7Q4ig")]
    [Description(@"First bid increment is missing.")]
    MissingFirstBidIncrement = RejectionReasonV3Code.MissingFirstBidIncrement, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Last bid increment is missing.
    /// Encoded/decoded by serializers as &quot;LAST&quot;.
    /// </summary>
    [EnumMember(Value = "LAST")]
    [IsoId("_BOY0kVvDEe6gDOpEK7Q4ig")]
    [Description(@"Last bid increment is missing.")]
    MissingLastBidIncrement = RejectionReasonV3Code.MissingLastBidIncrement, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Oversubscription price is missing.
    /// Encoded/decoded by serializers as &quot;OVPR&quot;.
    /// </summary>
    [EnumMember(Value = "OVPR")]
    [IsoId("_Da6WglvDEe6gDOpEK7Q4ig")]
    [Description(@"Oversubscription price is missing.")]
    MissingOversubscriptionPrice = RejectionReasonV3Code.MissingOversubscriptionPrice, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Oversubscription charge flag is missing.
    /// Encoded/decoded by serializers as &quot;OVCH&quot;.
    /// </summary>
    [EnumMember(Value = "OVCH")]
    [IsoId("_D422wlvDEe6gDOpEK7Q4ig")]
    [Description(@"Oversubscription charge flag is missing.")]
    MissingOversubscriptionChargeFlag = RejectionReasonV3Code.MissingOversubscriptionChargeFlag, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Oversubscription flag is missing.
    /// Encoded/decoded by serializers as &quot;OVFL&quot;.
    /// </summary>
    [EnumMember(Value = "OVFL")]
    [IsoId("_EaY2glvDEe6gDOpEK7Q4ig")]
    [Description(@"Oversubscription flag is missing.")]
    MissingOversubscriptionFlag = RejectionReasonV3Code.MissingOversubscriptionFlag, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Rights transferrable flag is missing.
    /// Encoded/decoded by serializers as &quot;RITR&quot;.
    /// </summary>
    [EnumMember(Value = "RITR")]
    [IsoId("_FWlZAlvDEe6gDOpEK7Q4ig")]
    [Description(@"Rights transferrable flag is missing.")]
    MissingRightsTransferrableFlag = RejectionReasonV3Code.MissingRightsTransferrableFlag, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Solicitation dealer fee flag is missing.
    /// Encoded/decoded by serializers as &quot;SFEE&quot;.
    /// </summary>
    [EnumMember(Value = "SFEE")]
    [IsoId("_LiXl0lvDEe6gDOpEK7Q4ig")]
    [Description(@"Solicitation dealer fee flag is missing.")]
    MissingSolicitationDealerFeeFlag = RejectionReasonV3Code.MissingSolicitationDealerFeeFlag, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Back end odd lot quantity is missing.
    /// Encoded/decoded by serializers as &quot;BACK&quot;.
    /// </summary>
    [EnumMember(Value = "BACK")]
    [IsoId("_MUu24lvDEe6gDOpEK7Q4ig")]
    [Description(@"Back end odd lot quantity is missing.")]
    MissingBackEndOddLotQuantity = RejectionReasonV3Code.MissingBackEndOddLotQuantity, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Conditional tenders accepted flag is missing.
    /// Encoded/decoded by serializers as &quot;COND&quot;.
    /// </summary>
    [EnumMember(Value = "COND")]
    [IsoId("_NaBrAlvDEe6gDOpEK7Q4ig")]
    [Description(@"Conditional tenders accepted flag is missing.")]
    MissingConditionalTendersAcceptedFlag = RejectionReasonV3Code.MissingConditionalTendersAcceptedFlag, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Full conditional flag is missing.
    /// Encoded/decoded by serializers as &quot;MFCF&quot;.
    /// </summary>
    [EnumMember(Value = "MFCF")]
    [IsoId("_OVemolvDEe6gDOpEK7Q4ig")]
    [Description(@"Full conditional flag is missing.")]
    MissingFullConditionalFlag = RejectionReasonV3Code.MissingFullConditionalFlag, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Odd lot priority flag is missing.
    /// Encoded/decoded by serializers as &quot;ODLT&quot;.
    /// </summary>
    [EnumMember(Value = "ODLT")]
    [IsoId("_QHLNwlvDEe6gDOpEK7Q4ig")]
    [Description(@"Odd lot priority flag is missing.")]
    MissingOddLotPriorityFlag = RejectionReasonV3Code.MissingOddLotPriorityFlag, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Proration rounding indicator is missing.
    /// Encoded/decoded by serializers as &quot;MPRI&quot;.
    /// </summary>
    [EnumMember(Value = "MPRI")]
    [IsoId("_RrT6AlvDEe6gDOpEK7Q4ig")]
    [Description(@"Proration rounding indicator is missing.")]
    MissingProrationRoundingIndicator = RejectionReasonV3Code.MissingProrationRoundingIndicator, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Protect charge indicator is missing.
    /// Encoded/decoded by serializers as &quot;PRCH&quot;.
    /// </summary>
    [EnumMember(Value = "PRCH")]
    [IsoId("_SYKY8lvDEe6gDOpEK7Q4ig")]
    [Description(@"Protect charge indicator is missing.")]
    MissingProtectChargeIndicator = RejectionReasonV3Code.MissingProtectChargeIndicator, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Subscription price is missing.
    /// Encoded/decoded by serializers as &quot;SUPR&quot;.
    /// </summary>
    [EnumMember(Value = "SUPR")]
    [IsoId("_TR1L4lvDEe6gDOpEK7Q4ig")]
    [Description(@"Subscription price is missing.")]
    MissingSubscriptionPrice = RejectionReasonV3Code.MissingSubscriptionPrice, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Subscription charge flag is missing.
    /// Encoded/decoded by serializers as &quot;SUCH&quot;.
    /// </summary>
    [EnumMember(Value = "SUCH")]
    [IsoId("_UM1bklvDEe6gDOpEK7Q4ig")]
    [Description(@"Subscription charge flag is missing.")]
    MissingSubscriptionChargeFlag = RejectionReasonV3Code.MissingSubscriptionChargeFlag, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Unspecified price allowed is missing.
    /// Encoded/decoded by serializers as &quot;UNSP&quot;.
    /// </summary>
    [EnumMember(Value = "UNSP")]
    [IsoId("_VS32klvDEe6gDOpEK7Q4ig")]
    [Description(@"Unspecified price allowed is missing.")]
    MissingUnspecifiedPriceAllowed = RejectionReasonV3Code.MissingUnspecifiedPriceAllowed, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Cash rate is missing.
    /// Encoded/decoded by serializers as &quot;CSRT&quot;.
    /// </summary>
    [EnumMember(Value = "CSRT")]
    [IsoId("_ZiX84lvDEe6gDOpEK7Q4ig")]
    [Description(@"Cash rate is missing.")]
    MissingCashRate = RejectionReasonV3Code.MissingCashRate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Securities rate is missing.
    /// Encoded/decoded by serializers as &quot;SERT&quot;.
    /// </summary>
    [EnumMember(Value = "SERT")]
    [IsoId("_abmD4lvDEe6gDOpEK7Q4ig")]
    [Description(@"Securities rate is missing.")]
    MissingSecuritiesRate = RejectionReasonV3Code.MissingSecuritiesRate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Payout type is missing.
    /// Encoded/decoded by serializers as &quot;PTYP&quot;.
    /// </summary>
    [EnumMember(Value = "PTYP")]
    [IsoId("_brK1YlvDEe6gDOpEK7Q4ig")]
    [Description(@"Payout type is missing.")]
    MissingPayoutType = RejectionReasonV3Code.MissingPayoutType, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Cash in lieu price is missing.
    /// Encoded/decoded by serializers as &quot;CINL&quot;.
    /// </summary>
    [EnumMember(Value = "CINL")]
    [IsoId("_diuM4VvDEe6gDOpEK7Q4ig")]
    [Description(@"Cash in lieu price is missing.")]
    MissingCashInLieuPrice = RejectionReasonV3Code.MissingCashInLieuPrice, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Disbursed security identification is missing.
    /// Encoded/decoded by serializers as &quot;MDIS&quot;.
    /// </summary>
    [EnumMember(Value = "MDIS")]
    [IsoId("_jYGr4VvDEe6gDOpEK7Q4ig")]
    [Description(@"Disbursed security identification is missing.")]
    MissingDisbursedSecurityIdentification = RejectionReasonV3Code.MissingDisbursedSecurityIdentification, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Disbursed security identification is missing.
    /// Encoded/decoded by serializers as &quot;IDIS&quot;.
    /// </summary>
    [EnumMember(Value = "IDIS")]
    [IsoId("_k-LR0lvDEe6gDOpEK7Q4ig")]
    [Description(@"Disbursed security identification is missing.")]
    InvalidDisbursedSecurityIdentification = RejectionReasonV3Code.InvalidDisbursedSecurityIdentification, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Fractional disposition is missing.
    /// Encoded/decoded by serializers as &quot;FRAC&quot;.
    /// </summary>
    [EnumMember(Value = "FRAC")]
    [IsoId("_mGchclvDEe6gDOpEK7Q4ig")]
    [Description(@"Fractional disposition is missing.")]
    MissingFractionalDisposition = RejectionReasonV3Code.MissingFractionalDisposition, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Price basis is missing.
    /// Encoded/decoded by serializers as &quot;PBAS&quot;.
    /// </summary>
    [EnumMember(Value = "PBAS")]
    [IsoId("_nQ9MwlvDEe6gDOpEK7Q4ig")]
    [Description(@"Price basis is missing.")]
    MissingPriceBasis = RejectionReasonV3Code.MissingPriceBasis, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Rounding factor is missing.
    /// Encoded/decoded by serializers as &quot;ROUN&quot;.
    /// </summary>
    [EnumMember(Value = "ROUN")]
    [IsoId("_oIiVAlvDEe6gDOpEK7Q4ig")]
    [Description(@"Rounding factor is missing.")]
    MissingRoudingFactor = RejectionReasonV3Code.MissingRoudingFactor, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Issuer agent is missing.
    /// Encoded/decoded by serializers as &quot;ISSR&quot;.
    /// </summary>
    [EnumMember(Value = "ISSR")]
    [IsoId("_pg5PElvDEe6gDOpEK7Q4ig")]
    [Description(@"Issuer agent is missing.")]
    MissingIssuerAgent = RejectionReasonV3Code.MissingIssuerAgent, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Issuer agent contact information is invalid or missing.
    /// Encoded/decoded by serializers as &quot;ISSC&quot;.
    /// </summary>
    [EnumMember(Value = "ISSC")]
    [IsoId("_sevgQlvDEe6gDOpEK7Q4ig")]
    [Description(@"Issuer agent contact information is invalid or missing.")]
    InvalidOrMissingIssuerAgentContactInformation = RejectionReasonV3Code.InvalidOrMissingIssuerAgentContactInformation, // same ordinal as derivation source for type conversions
}
