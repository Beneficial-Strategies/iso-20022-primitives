// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies DTCC (The Depository Trust and Clearing Corporation) specific options.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_cs5H4YbsEe--EK81FcmyRA")]
[Description(@"Specifies DTCC (The Depository Trust and Clearing Corporation) specific options.")]
[DerivedFrom(typeof(ExtendedOptionFeatureCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<ExtendedOptionFeature2Code>))]
public enum ExtendedOptionFeature2Code
{
    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for the Foreign Tax Relief service at DTC. Option to select unfavourable tax rate. The Foreign Tax Unfavourable option is the default option.
    /// Encoded/decoded by serializers as &quot;FORU&quot;.
    /// </summary>
    [EnumMember(Value = "FORU")]
    [IsoId("_c0WawYbsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for the Foreign Tax Relief service at DTC. Option to select unfavourable tax rate. The Foreign Tax Unfavourable option is the default option.")]
    ForeignTaxUnfavorable = ExtendedOptionFeatureCode.ForeignTaxUnfavorable, // same ordinal as derivation source for type conversions

    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for the Foreign Tax Relief service at DTC. An election into this option ensures the participant receives their payment at a favourable tax withholding rate.
    /// Encoded/decoded by serializers as &quot;FORF&quot;.
    /// </summary>
    [EnumMember(Value = "FORF")]
    [IsoId("_c0Waw4bsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for the Foreign Tax Relief service at DTC. An election into this option ensures the participant receives their payment at a favourable tax withholding rate.")]
    ForeignTaxFavorable = ExtendedOptionFeatureCode.ForeignTaxFavorable, // same ordinal as derivation source for type conversions

    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for the Foreign Tax Relief service at DTC. An election into this option ensures the participant is exempt from any tax withholding.
    /// Encoded/decoded by serializers as &quot;FORX&quot;.
    /// </summary>
    [EnumMember(Value = "FORX")]
    [IsoId("_c0WaxYbsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for the Foreign Tax Relief service at DTC. An election into this option ensures the participant is exempt from any tax withholding.")]
    ForeignTaxExempt = ExtendedOptionFeatureCode.ForeignTaxExempt, // same ordinal as derivation source for type conversions

    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for both the Dividend Reinvestment and Foreign Tax services at DTC. Participants electing this option will receive additional shares and the tax withholding on those shares will be at the unfavourable tax rate.
    /// Encoded/decoded by serializers as &quot;DRPU&quot;.
    /// </summary>
    [EnumMember(Value = "DRPU")]
    [IsoId("_c0Wax4bsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for both the Dividend Reinvestment and Foreign Tax services at DTC. Participants electing this option will receive additional shares and the tax withholding on those shares will be at the unfavourable tax rate.")]
    DRIPUnfavorable = ExtendedOptionFeatureCode.DRIPUnfavorable, // same ordinal as derivation source for type conversions

    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for both the Dividend Reinvestment and Foreign Tax Relief services at DTC. Participants electing this option will receive additional shares and the tax withholding on those shares will be at the favourable tax rate.
    /// Encoded/decoded by serializers as &quot;DRPF&quot;.
    /// </summary>
    [EnumMember(Value = "DRPF")]
    [IsoId("_c0WayYbsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for both the Dividend Reinvestment and Foreign Tax Relief services at DTC. Participants electing this option will receive additional shares and the tax withholding on those shares will be at the favourable tax rate.")]
    DRIPFavorable = ExtendedOptionFeatureCode.DRIPFavorable, // same ordinal as derivation source for type conversions

    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for both the Dividend Reinvestment and the Foreign Tax Relief services at DTC. Participants electing this option will receive additional shares and will be exempt from any tax withholding.
    /// Encoded/decoded by serializers as &quot;DRPX&quot;.
    /// </summary>
    [EnumMember(Value = "DRPX")]
    [IsoId("_c0Way4bsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for both the Dividend Reinvestment and the Foreign Tax Relief services at DTC. Participants electing this option will receive additional shares and will be exempt from any tax withholding.")]
    DRIPExempt = ExtendedOptionFeatureCode.DRIPExempt, // same ordinal as derivation source for type conversions

    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for Foreign Currency Payment service at DTC. Participants electing this option will receive their distribution in the foreign currency instructed.
    /// Encoded/decoded by serializers as &quot;FCPP&quot;.
    /// </summary>
    [EnumMember(Value = "FCPP")]
    [IsoId("_c0WazYbsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for Foreign Currency Payment service at DTC. Participants electing this option will receive their distribution in the foreign currency instructed.")]
    ForeignCurrencyPayment = ExtendedOptionFeatureCode.ForeignCurrencyPayment, // same ordinal as derivation source for type conversions

    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for both the Foreign Currency and Foreign Tax services at DTC. Participants electing this option will receive their distribution in a foreign currency and the tax withholding on that distribution will be subject to unfavourable tax withholding.
    /// Encoded/decoded by serializers as &quot;FCPU&quot;.
    /// </summary>
    [EnumMember(Value = "FCPU")]
    [IsoId("_c0Waz4bsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for both the Foreign Currency and Foreign Tax services at DTC. Participants electing this option will receive their distribution in a foreign currency and the tax withholding on that distribution will be subject to unfavourable tax withholding.")]
    ForeignCurrencyPaymentUnfavorable = ExtendedOptionFeatureCode.ForeignCurrencyPaymentUnfavorable, // same ordinal as derivation source for type conversions

    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for both the Foreign Currency and Foreign Tax services at DTC. Participants electing the option will receive their distribution in foreign currency and the tax withholding on that distribution will be subject to favourable tax withholding.
    /// Encoded/decoded by serializers as &quot;FCPF&quot;.
    /// </summary>
    [EnumMember(Value = "FCPF")]
    [IsoId("_c0Wa0YbsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for both the Foreign Currency and Foreign Tax services at DTC. Participants electing the option will receive their distribution in foreign currency and the tax withholding on that distribution will be subject to favourable tax withholding.")]
    ForeignCurrencyPaymentFavorable = ExtendedOptionFeatureCode.ForeignCurrencyPaymentFavorable, // same ordinal as derivation source for type conversions

    /// <summary>
    /// DTC (The Depository Trust Company) only option. The event and security are eligible for both the Foreign Currency and Foreign Tax services at DTC. Participants electing this option will receive their distribution in a foreign currency and will be exempt from any tax withholding.
    /// Encoded/decoded by serializers as &quot;FCPX&quot;.
    /// </summary>
    [EnumMember(Value = "FCPX")]
    [IsoId("_c0Wa04bsEe--EK81FcmyRA")]
    [Description(@"DTC (The Depository Trust Company) only option. The event and security are eligible for both the Foreign Currency and Foreign Tax services at DTC. Participants electing this option will receive their distribution in a foreign currency and will be exempt from any tax withholding.")]
    ForeignCurrencyPaymentExempt = ExtendedOptionFeatureCode.ForeignCurrencyPaymentExempt, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Indicates option in which holders must not provide a shareholder number if provided will be rejected.
    /// Encoded/decoded by serializers as &quot;NSHR&quot;.
    /// </summary>
    [EnumMember(Value = "NSHR")]
    [IsoId("_efaOYYbsEe--EK81FcmyRA")]
    [Description(
        @"Indicates option in which holders must not provide a shareholder number if provided will be rejected."
    )]
    ShareholderNumberNotAllowed = ExtendedOptionFeatureCode.ShareholderNumberNotAllowed, // same ordinal as derivation source for type conversions
}
