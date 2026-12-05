// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Specifies the specific type of tax applicable to a transaction.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_2VkXUZqAEe6bZt44gtg6XQ")]
[Description(@"Specifies the specific type of tax applicable to a transaction.")]
[DerivedFrom(typeof(AddendumTaxTypeCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<AddendumTaxType3Code>))]
public enum AddendumTaxType3Code
{
    /// <summary>
    /// Total of all applicable taxes
    /// Encoded/decoded by serializers as &quot;TOTL&quot;.
    /// </summary>
    [EnumMember(Value = "TOTL")]
    [IsoId("_2bq_UZqAEe6bZt44gtg6XQ")]
    [Description(@"Total of all applicable taxes")]
    TotalTaxes = AddendumTaxTypeCode.TotalTaxes, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax is an alternative minimum tax.
    /// Encoded/decoded by serializers as &quot;ALMI&quot;.
    /// </summary>
    [EnumMember(Value = "ALMI")]
    [IsoId("_2bq_U5qAEe6bZt44gtg6XQ")]
    [Description(@"Tax is an alternative minimum tax.")]
    AlternativeMinimumTax = AddendumTaxTypeCode.AlternativeMinimumTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Assessment
    /// Encoded/decoded by serializers as &quot;ASNT&quot;.
    /// </summary>
    [EnumMember(Value = "ASNT")]
    [IsoId("_2bq_VZqAEe6bZt44gtg6XQ")]
    [Description(@"Assessment")]
    Assessment = AddendumTaxTypeCode.Assessment, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax imposed on non-American Indian businesses for the privilege of conducting business on an American Indian Reservation
    /// Encoded/decoded by serializers as &quot;BPTX&quot;.
    /// </summary>
    [EnumMember(Value = "BPTX")]
    [IsoId("_2bq_V5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax imposed on non-American Indian businesses for the privilege of conducting business on an American Indian Reservation"
    )]
    BusinessPrivilegeTax = AddendumTaxTypeCode.BusinessPrivilegeTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax is on a capital gain (realised and unrealised), that is, the profit that is gained from the sale of a financial instrument.
    /// Encoded/decoded by serializers as &quot;KAPA&quot;.
    /// </summary>
    [EnumMember(Value = "KAPA")]
    [IsoId("_2bq_WZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax is on a capital gain (realised and unrealised), that is, the profit that is gained from the sale of a financial instrument."
    )]
    CapitalGainTax = AddendumTaxTypeCode.CapitalGainTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax recovery is due to capital loss.
    /// Encoded/decoded by serializers as &quot;NKAP&quot;.
    /// </summary>
    [EnumMember(Value = "NKAP")]
    [IsoId("_2bq_W5qAEe6bZt44gtg6XQ")]
    [Description(@"Tax recovery is due to capital loss.")]
    CapitalLossCredit = AddendumTaxTypeCode.CapitalLossCredit, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Levied by a city government against the periodic fee paid by a customer in return for the right to use the property of another party.
    /// Encoded/decoded by serializers as &quot;CRTX&quot;.
    /// </summary>
    [EnumMember(Value = "CRTX")]
    [IsoId("_2bq_XZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Levied by a city government against the periodic fee paid by a customer in return for the right to use the property of another party."
    )]
    CityRentalTax = AddendumTaxTypeCode.CityRentalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Sales tax imposed by a city
    /// Encoded/decoded by serializers as &quot;CSTX&quot;.
    /// </summary>
    [EnumMember(Value = "CSTX")]
    [IsoId("_2bq_X5qAEe6bZt44gtg6XQ")]
    [Description(@"Sales tax imposed by a city")]
    CitySalesTax = AddendumTaxTypeCode.CitySalesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Service tax imposed by a city
    /// Encoded/decoded by serializers as &quot;CITX&quot;.
    /// </summary>
    [EnumMember(Value = "CITX")]
    [IsoId("_2bq_YZqAEe6bZt44gtg6XQ")]
    [Description(@"Service tax imposed by a city")]
    CityTax = AddendumTaxTypeCode.CityTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax that is levied on goods and services purchased by customers, and is added to the retail price.
    /// Encoded/decoded by serializers as &quot;COAX&quot;.
    /// </summary>
    [EnumMember(Value = "COAX")]
    [IsoId("_2bq_Y5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax that is levied on goods and services purchased by customers, and is added to the retail price."
    )]
    ConsumptionTax = AddendumTaxTypeCode.ConsumptionTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Service tax imposed by a County or Parish
    /// Encoded/decoded by serializers as &quot;CPST&quot;.
    /// </summary>
    [EnumMember(Value = "CPST")]
    [IsoId("_2bq_ZZqAEe6bZt44gtg6XQ")]
    [Description(@"Service tax imposed by a County or Parish")]
    CountyParishSalesTax = AddendumTaxTypeCode.CountyParishSalesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Levied by a county government against the periodic fee paid by a customer in return for the right to use the property of another party.
    /// Encoded/decoded by serializers as &quot;CORT&quot;.
    /// </summary>
    [EnumMember(Value = "CORT")]
    [IsoId("_2bq_Z5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Levied by a county government against the periodic fee paid by a customer in return for the right to use the property of another party."
    )]
    CountyRentalTax = AddendumTaxTypeCode.CountyRentalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Service tax levied by a county
    /// Encoded/decoded by serializers as &quot;COTX&quot;.
    /// </summary>
    [EnumMember(Value = "COTX")]
    [IsoId("_2bq_aZqAEe6bZt44gtg6XQ")]
    [Description(@"Service tax levied by a county")]
    CountyTax = AddendumTaxTypeCode.CountyTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on imports or exports by a country's customs authority.
    /// Encoded/decoded by serializers as &quot;CUST&quot;.
    /// </summary>
    [EnumMember(Value = "CUST")]
    [IsoId("_2bq_a5qAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied on imports or exports by a country's customs authority.")]
    CustomsTax = AddendumTaxTypeCode.CustomsTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Default Labour Tax
    /// Encoded/decoded by serializers as &quot;DLTX&quot;.
    /// </summary>
    [EnumMember(Value = "DLTX")]
    [IsoId("_2bq_bZqAEe6bZt44gtg6XQ")]
    [Description(@"Default Labour Tax")]
    DefaultLabourTax = AddendumTaxTypeCode.DefaultLabourTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// A tax levied on goods that typically though not exclusively transit across a geographic border.
    /// Encoded/decoded by serializers as &quot;DUTY&quot;.
    /// </summary>
    [EnumMember(Value = "DUTY")]
    [IsoId("_2bq_b5qAEe6bZt44gtg6XQ")]
    [Description(
        @"A tax levied on goods that typically though not exclusively transit across a geographic border."
    )]
    Duty = AddendumTaxTypeCode.Duty, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied by a city to recover the cost of providing telephone emergency assistance service (for example, 112, 911, 999).
    /// Encoded/decoded by serializers as &quot;EMIT&quot;.
    /// </summary>
    [EnumMember(Value = "EMIT")]
    [IsoId("_2bq_cZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied by a city to recover the cost of providing telephone emergency assistance service (for example, 112, 911, 999)."
    )]
    EmergencyAssistanceCityTax = AddendumTaxTypeCode.EmergencyAssistanceCityTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied by a county to recover the cost of providing telephone emergency assistance service (for example, 112, 911, 999).
    /// Encoded/decoded by serializers as &quot;EMUT&quot;.
    /// </summary>
    [EnumMember(Value = "EMUT")]
    [IsoId("_2bq_c5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied by a county to recover the cost of providing telephone emergency assistance service (for example, 112, 911, 999)."
    )]
    EmergencyAssistanceCountyTax = AddendumTaxTypeCode.EmergencyAssistanceCountyTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Usage tax levied to recover the cost of telephone emergency assistance service (for example, 112, 911, 999).
    /// Encoded/decoded by serializers as &quot;EMET&quot;.
    /// </summary>
    [EnumMember(Value = "EMET")]
    [IsoId("_2bq_dZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Usage tax levied to recover the cost of telephone emergency assistance service (for example, 112, 911, 999)."
    )]
    EmergencyAssistanceExciseTax = AddendumTaxTypeCode.EmergencyAssistanceExciseTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied by a state to recover the cost of providing telephone emergency assistance service (for example, 112, 911, 999).
    /// Encoded/decoded by serializers as &quot;EMST&quot;.
    /// </summary>
    [EnumMember(Value = "EMST")]
    [IsoId("_2bq_d5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied by a state to recover the cost of providing telephone emergency assistance service (for example, 112, 911, 999)."
    )]
    EmergencyAssistanceStateTax = AddendumTaxTypeCode.EmergencyAssistanceStateTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied to recover the cost of providing telephone emergency assistance service (for example,112, 911, 999).
    /// Encoded/decoded by serializers as &quot;EMRT&quot;.
    /// </summary>
    [EnumMember(Value = "EMRT")]
    [IsoId("_2bq_eZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied to recover the cost of providing telephone emergency assistance service (for example,112, 911, 999)."
    )]
    EmergencyAssistanceTax = AddendumTaxTypeCode.EmergencyAssistanceTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax applied to the utility and petroleum industries.
    /// Encoded/decoded by serializers as &quot;ENTX&quot;.
    /// </summary>
    [EnumMember(Value = "ENTX")]
    [IsoId("_2bq_e5qAEe6bZt44gtg6XQ")]
    [Description(@"Tax applied to the utility and petroleum industries.")]
    EnergyTax = AddendumTaxTypeCode.EnergyTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied by a state to recover the cost of providing enhanced telephone emergency assistance services (for example, 112, 911, 999) such as automatic call identification.
    /// Encoded/decoded by serializers as &quot;ESET&quot;.
    /// </summary>
    [EnumMember(Value = "ESET")]
    [IsoId("_2bq_fZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied by a state to recover the cost of providing enhanced telephone emergency assistance services (for example, 112, 911, 999) such as automatic call identification."
    )]
    EnhancedEmergencyAssistanceStateExciseTax = AddendumTaxTypeCode.EnhancedEmergencyAssistanceStateExciseTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on activities which are considered to have negative impacts on an environment.
    /// Encoded/decoded by serializers as &quot;ENVT&quot;.
    /// </summary>
    [EnumMember(Value = "ENVT")]
    [IsoId("_2bq_f5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied on activities which are considered to have negative impacts on an environment."
    )]
    EnvironmentalTax = AddendumTaxTypeCode.EnvironmentalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Part of an investor's subscription amount that is held by the fund in order to pay incentive / performance fees at the end of the fiscal year.
    /// Encoded/decoded by serializers as &quot;EQUL&quot;.
    /// </summary>
    [EnumMember(Value = "EQUL")]
    [IsoId("_2bq_gZqAEe6bZt44gtg6XQ")]
    [Description(@"Part of an investor's subscription amount that is held by the fund in order to pay incentive / performance fees at the end of the fiscal year.")]
    Equalisation = AddendumTaxTypeCode.Equalisation, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Equipment Tax
    /// Encoded/decoded by serializers as &quot;EQTX&quot;.
    /// </summary>
    [EnumMember(Value = "EQTX")]
    [IsoId("_2bq_g5qAEe6bZt44gtg6XQ")]
    [Description(@"Equipment Tax")]
    EquipmentTax = AddendumTaxTypeCode.EquipmentTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax withheld at source in the framework of the European Directive on taxation of savings in the form of interest payments.
    /// Encoded/decoded by serializers as &quot;EUTR&quot;.
    /// </summary>
    [EnumMember(Value = "EUTR")]
    [IsoId("_2bq_hZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax withheld at source in the framework of the European Directive on taxation of savings in the form of interest payments."
    )]
    EUTaxRetention = AddendumTaxTypeCode.EUTaxRetention, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Executing broker's commission amount.
    /// Encoded/decoded by serializers as &quot;EXEC&quot;.
    /// </summary>
    [EnumMember(Value = "EXEC")]
    [IsoId("_2bq_h5qAEe6bZt44gtg6XQ")]
    [Description(@"Executing broker's commission amount.")]
    ExecutingBrokerCommission = AddendumTaxTypeCode.ExecutingBrokerCommission, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Excise tax levied by a federal government.
    /// Encoded/decoded by serializers as &quot;FEXT&quot;.
    /// </summary>
    [EnumMember(Value = "FEXT")]
    [IsoId("_2bq_j5qAEe6bZt44gtg6XQ")]
    [Description(@"Excise tax levied by a federal government.")]
    FederalExciseTax = AddendumTaxTypeCode.FederalExciseTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Federal or National Sales Tax.
    /// Encoded/decoded by serializers as &quot;FNST&quot;.
    /// </summary>
    [EnumMember(Value = "FNST")]
    [IsoId("_2bq_kZqAEe6bZt44gtg6XQ")]
    [Description(@"Federal or National Sales Tax.")]
    FederalNationalSalesTax = AddendumTaxTypeCode.FederalNationalSalesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Usage tax levied by federal (US and Canadian) government.
    /// Encoded/decoded by serializers as &quot;FETX&quot;.
    /// </summary>
    [EnumMember(Value = "FETX")]
    [IsoId("_2bq_k5qAEe6bZt44gtg6XQ")]
    [Description(@"Usage tax levied by federal (US and Canadian) government.")]
    FederalTax = AddendumTaxTypeCode.FederalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Federal Value-Added Tax (GST).
    /// Encoded/decoded by serializers as &quot;FVAT&quot;.
    /// </summary>
    [EnumMember(Value = "FVAT")]
    [IsoId("_2bq_lZqAEe6bZt44gtg6XQ")]
    [Description(@"Federal Value-Added Tax (GST).")]
    FederalValueAddedTax = AddendumTaxTypeCode.FederalValueAddedTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Federal Value-Added Tax (GST) on Services
    /// Encoded/decoded by serializers as &quot;FVTS&quot;.
    /// </summary>
    [EnumMember(Value = "FVTS")]
    [IsoId("_2bq_l5qAEe6bZt44gtg6XQ")]
    [Description(@"Federal Value-Added Tax (GST) on Services")]
    FederalValueAddedTaxOnServices = AddendumTaxTypeCode.FederalValueAddedTaxOnServices, // same ordinal as derivation source for type conversions

    /// <summary>
    /// USA Federal Insurance Contributions Act tax levied to assist in the funding of Medicare.
    /// Encoded/decoded by serializers as &quot;FIMT&quot;.
    /// </summary>
    [EnumMember(Value = "FIMT")]
    [IsoId("_2bq_mZqAEe6bZt44gtg6XQ")]
    [Description(
        @"USA Federal Insurance Contributions Act tax levied to assist in the funding of Medicare."
    )]
    FICAMedicareTax = AddendumTaxTypeCode.FICAMedicareTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// USA Federal Insurance Contributions Act tax levied to assist in the funding of social security.
    /// Encoded/decoded by serializers as &quot;FSST&quot;.
    /// </summary>
    [EnumMember(Value = "FSST")]
    [IsoId("_2bq_m5qAEe6bZt44gtg6XQ")]
    [Description(
        @"USA Federal Insurance Contributions Act tax levied to assist in the funding of social security."
    )]
    FICASocialSecurityTax = AddendumTaxTypeCode.FICASocialSecurityTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// USA Federal Insurance Contributions Act tax.
    /// Encoded/decoded by serializers as &quot;FICA&quot;.
    /// </summary>
    [EnumMember(Value = "FICA")]
    [IsoId("_2bq_nZqAEe6bZt44gtg6XQ")]
    [Description(@"USA Federal Insurance Contributions Act tax.")]
    FICATax = AddendumTaxTypeCode.FICATax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied by a municipality, on certain types of businesses for the right to exist as a legal entity and conduct business in a particular jurisdiction.
    /// Encoded/decoded by serializers as &quot;FRTX&quot;.
    /// </summary>
    [EnumMember(Value = "FRTX")]
    [IsoId("_2bq_n5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied by a municipality, on certain types of businesses for the right to exist as a legal entity and conduct business in a particular jurisdiction."
    )]
    FranchiseTax = AddendumTaxTypeCode.FranchiseTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Fuel Spill Tax.
    /// Encoded/decoded by serializers as &quot;FSTX&quot;.
    /// </summary>
    [EnumMember(Value = "FSTX")]
    [IsoId("_2bq_oZqAEe6bZt44gtg6XQ")]
    [Description(@"Fuel Spill Tax.")]
    FuelSpillTax = AddendumTaxTypeCode.FuelSpillTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// USA federal tax levied on certain types of businesses to provide funding for cleanup of hazardous waste sites.
    /// Encoded/decoded by serializers as &quot;FSFT&quot;.
    /// </summary>
    [EnumMember(Value = "FSFT")]
    [IsoId("_2bq_o5qAEe6bZt44gtg6XQ")]
    [Description(
        @"USA federal tax levied on certain types of businesses to provide funding for cleanup of hazardous waste sites."
    )]
    FuelSuperFundTax = AddendumTaxTypeCode.FuelSuperFundTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Value Added Tax calculated at the full tax rate.
    /// Encoded/decoded by serializers as &quot;FUVT&quot;.
    /// </summary>
    [EnumMember(Value = "FUVT")]
    [IsoId("_2bq_pZqAEe6bZt44gtg6XQ")]
    [Description(@"Value Added Tax calculated at the full tax rate.")]
    FullVAT = AddendumTaxTypeCode.FullVAT, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax that is levied on assets given to individuals prior to the death of the donor. Gift tax is designed to ensure the integrity of the inheritance tax, preventing the pre-death transfer of wealth.
    /// Encoded/decoded by serializers as &quot;GIFT&quot;.
    /// </summary>
    [EnumMember(Value = "GIFT")]
    [IsoId("_2bq_p5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax that is levied on assets given to individuals prior to the death of the donor. Gift tax is designed to ensure the integrity of the inheritance tax, preventing the pre-death transfer of wealth."
    )]
    GiftTax = AddendumTaxTypeCode.GiftTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Goods and Services Tax - Canadian value-added tax.
    /// Encoded/decoded by serializers as &quot;GCAT&quot;.
    /// </summary>
    [EnumMember(Value = "GCAT")]
    [IsoId("_2bq_qZqAEe6bZt44gtg6XQ")]
    [Description(@"Goods and Services Tax - Canadian value-added tax.")]
    GoodsAndServicesTax = AddendumTaxTypeCode.GoodsAndServicesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Gross Receipts Tax.
    /// Encoded/decoded by serializers as &quot;GRTX&quot;.
    /// </summary>
    [EnumMember(Value = "GRTX")]
    [IsoId("_2bq_q5qAEe6bZt44gtg6XQ")]
    [Description(@"Gross Receipts Tax.")]
    GrossReceiptsTax = AddendumTaxTypeCode.GrossReceiptsTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Value Added Tax calculated at the half tax rate.
    /// Encoded/decoded by serializers as &quot;HVAT&quot;.
    /// </summary>
    [EnumMember(Value = "HVAT")]
    [IsoId("_2bq_rZqAEe6bZt44gtg6XQ")]
    [Description(@"Value Added Tax calculated at the half tax rate.")]
    HalfVAT = AddendumTaxTypeCode.HalfVAT, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax assessed to assist the handicapped.
    /// Encoded/decoded by serializers as &quot;HATX&quot;.
    /// </summary>
    [EnumMember(Value = "HATX")]
    [IsoId("_2bq_r5qAEe6bZt44gtg6XQ")]
    [Description(@"Tax assessed to assist the handicapped.")]
    HandicapTax = AddendumTaxTypeCode.HandicapTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Harmonized Sales Tax (HST).
    /// Encoded/decoded by serializers as &quot;HSTX&quot;.
    /// </summary>
    [EnumMember(Value = "HSTX")]
    [IsoId("_2bq_sZqAEe6bZt44gtg6XQ")]
    [Description(@"Harmonized Sales Tax (HST).")]
    HarmonizedSalesTax = AddendumTaxTypeCode.HarmonizedSalesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on entities that produce, store, treat, transport or otherwise manage hazardous wastes and materials.
    /// Encoded/decoded by serializers as &quot;HWTX&quot;.
    /// </summary>
    [EnumMember(Value = "HWTX")]
    [IsoId("_2bq_s5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied on entities that produce, store, treat, transport or otherwise manage hazardous wastes and materials."
    )]
    HazardousWasteTax = AddendumTaxTypeCode.HazardousWasteTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax that is payable at the time of death on any items (money or otherwise), where ownership changes either upon death or within a legally specified number of years before death.
    /// Encoded/decoded by serializers as &quot;INHT&quot;.
    /// </summary>
    [EnumMember(Value = "INHT")]
    [IsoId("_2bq_tZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax that is payable at the time of death on any items (money or otherwise), where ownership changes either upon death or within a legally specified number of years before death."
    )]
    InheritanceTax = AddendumTaxTypeCode.InheritanceTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on the sum of all earnings/revenues accrued since the last dividend distribution.
    /// Encoded/decoded by serializers as &quot;INPO&quot;.
    /// </summary>
    [EnumMember(Value = "INPO")]
    [IsoId("_2bq_t5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied on the sum of all earnings/revenues accrued since the last dividend distribution."
    )]
    InterimProfitTax = AddendumTaxTypeCode.InterimProfitTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Labour by Trade Tax
    /// Encoded/decoded by serializers as &quot;LTTX&quot;.
    /// </summary>
    [EnumMember(Value = "LTTX")]
    [IsoId("_2bq_uZqAEe6bZt44gtg6XQ")]
    [Description(@"Labour by Trade Tax")]
    LabourByTradeTax = AddendumTaxTypeCode.LabourByTradeTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Federal tax levied in the USA to fund the clean-up activities associated with leaking underground storage tanks.
    /// Encoded/decoded by serializers as &quot;FLST&quot;.
    /// </summary>
    [EnumMember(Value = "FLST")]
    [IsoId("_2bq_u5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Federal tax levied in the USA to fund the clean-up activities associated with leaking underground storage tanks."
    )]
    LeakyUndergroundStorageTankTax = AddendumTaxTypeCode.LeakyUndergroundStorageTankTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied by a government agency for the granting of a license to conduct an activity, such as driving a car, operating a business, selling liquor, hunting, or practicing certain vocations.
    /// Encoded/decoded by serializers as &quot;LITX&quot;.
    /// </summary>
    [EnumMember(Value = "LITX")]
    [IsoId("_2bq_vZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied by a government agency for the granting of a license to conduct an activity, such as driving a car, operating a business, selling liquor, hunting, or practicing certain vocations."
    )]
    LicenseTax = AddendumTaxTypeCode.LicenseTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Local broker's commission amount.
    /// Encoded/decoded by serializers as &quot;LOCO&quot;.
    /// </summary>
    [EnumMember(Value = "LOCO")]
    [IsoId("_2bq_v5qAEe6bZt44gtg6XQ")]
    [Description(@"Local broker's commission amount.")]
    LocalBrokerCommission = AddendumTaxTypeCode.LocalBrokerCommission, // same ordinal as derivation source for type conversions

    /// <summary>
    /// All applicable sales taxes levied by taxing authorities below the state level. Used only for sales tax.
    /// Encoded/decoded by serializers as &quot;LSTX&quot;.
    /// </summary>
    [EnumMember(Value = "LSTX")]
    [IsoId("_2bq_x5qAEe6bZt44gtg6XQ")]
    [Description(
        @"All applicable sales taxes levied by taxing authorities below the state level. Used only for sales tax."
    )]
    LocalSalesTax = AddendumTaxTypeCode.LocalSalesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Service tax levied by a local government or taxation agency. Not a sales tax.
    /// Encoded/decoded by serializers as &quot;LOCL&quot;.
    /// </summary>
    [EnumMember(Value = "LOCL")]
    [IsoId("_2bq_yZqAEe6bZt44gtg6XQ")]
    [Description(@"Service tax levied by a local government or taxation agency. Not a sales tax.")]
    LocalTax = AddendumTaxTypeCode.LocalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ad valorem tax levied on products or services that are deemed to be non-essential or unneeded.
    /// Encoded/decoded by serializers as &quot;LUTX&quot;.
    /// </summary>
    [EnumMember(Value = "LUTX")]
    [IsoId("_2bq_y5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Ad valorem tax levied on products or services that are deemed to be non-essential or unneeded."
    )]
    LuxuryTax = AddendumTaxTypeCode.LuxuryTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Material Tax
    /// Encoded/decoded by serializers as &quot;MATX&quot;.
    /// </summary>
    [EnumMember(Value = "MATX")]
    [IsoId("_2bq_zZqAEe6bZt44gtg6XQ")]
    [Description(@"Material Tax")]
    MaterialTax = AddendumTaxTypeCode.MaterialTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Metropolitan Transit Tax
    /// Encoded/decoded by serializers as &quot;METX&quot;.
    /// </summary>
    [EnumMember(Value = "METX")]
    [IsoId("_2bq_z5qAEe6bZt44gtg6XQ")]
    [Description(@"Metropolitan Transit Tax")]
    MetropolitanTransitTax = AddendumTaxTypeCode.MetropolitanTransitTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Minimum Tax
    /// Encoded/decoded by serializers as &quot;MITX&quot;.
    /// </summary>
    [EnumMember(Value = "MITX")]
    [IsoId("_2bq_0ZqAEe6bZt44gtg6XQ")]
    [Description(@"Minimum Tax")]
    MinimumTax = AddendumTaxTypeCode.MinimumTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Service tax imposed by a municipality.
    /// Encoded/decoded by serializers as &quot;MUTX&quot;.
    /// </summary>
    [EnumMember(Value = "MUTX")]
    [IsoId("_2bq_05qAEe6bZt44gtg6XQ")]
    [Description(@"Service tax imposed by a municipality.")]
    MunicipalTax = AddendumTaxTypeCode.MunicipalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Mutually Defined
    /// Encoded/decoded by serializers as &quot;MUDE&quot;.
    /// </summary>
    [EnumMember(Value = "MUDE")]
    [IsoId("_2bq_1ZqAEe6bZt44gtg6XQ")]
    [Description(@"Mutually Defined")]
    MutuallyDefinedTax = AddendumTaxTypeCode.MutuallyDefinedTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax is a country, national, or federal tax usually levied by the custodian.
    /// Encoded/decoded by serializers as &quot;COUN&quot;.
    /// </summary>
    [EnumMember(Value = "COUN")]
    [IsoId("_2bq_15qAEe6bZt44gtg6XQ")]
    [Description(@"Tax is a country, national, or federal tax usually levied by the custodian.")]
    NationalFederalTax = AddendumTaxTypeCode.NationalFederalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax is a national tax.
    /// Encoded/decoded by serializers as &quot;NATI&quot;.
    /// </summary>
    [EnumMember(Value = "NATI")]
    [IsoId("_2bq_35qAEe6bZt44gtg6XQ")]
    [Description(@"Tax is a national tax.")]
    NationalTax = AddendumTaxTypeCode.NationalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied for the privelage of occupying space for home or rental for a fixed period of time, as determined by a taxing authority.
    /// Encoded/decoded by serializers as &quot;OCTX&quot;.
    /// </summary>
    [EnumMember(Value = "OCTX")]
    [IsoId("_2bq_4ZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied for the privelage of occupying space for home or rental for a fixed period of time, as determined by a taxing authority."
    )]
    OccupancyTax = AddendumTaxTypeCode.OccupancyTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Type of gross receipts tax imposed for the privilege of carrying on a business, trade or profession.
    /// Encoded/decoded by serializers as &quot;OPTX&quot;.
    /// </summary>
    [EnumMember(Value = "OPTX")]
    [IsoId("_2bq_45qAEe6bZt44gtg6XQ")]
    [Description(
        @"Type of gross receipts tax imposed for the privilege of carrying on a business, trade or profession."
    )]
    OccupationalTax = AddendumTaxTypeCode.OccupationalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other type of tax not elsewhere classified.
    /// Encoded/decoded by serializers as &quot;OTHR&quot;.
    /// </summary>
    [EnumMember(Value = "OTHR")]
    [IsoId("_2bq_5ZqAEe6bZt44gtg6XQ")]
    [Description(@"Other type of tax not elsewhere classified.")]
    Other = AddendumTaxTypeCode.Other, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other national use defined value
    /// Encoded/decoded by serializers as &quot;OTHN&quot;.
    /// </summary>
    [EnumMember(Value = "OTHN")]
    [IsoId("_2bq_55qAEe6bZt44gtg6XQ")]
    [Description(@"Other national use defined value")]
    OtherNational = AddendumTaxTypeCode.OtherNational, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other private use defined value
    /// Encoded/decoded by serializers as &quot;OTHP&quot;.
    /// </summary>
    [EnumMember(Value = "OTHP")]
    [IsoId("_2bq_6ZqAEe6bZt44gtg6XQ")]
    [Description(@"Other private use defined value")]
    OtherPrivate = AddendumTaxTypeCode.OtherPrivate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Other taxes
    /// Encoded/decoded by serializers as &quot;OTTX&quot;.
    /// </summary>
    [EnumMember(Value = "OTTX")]
    [IsoId("_2bq_65qAEe6bZt44gtg6XQ")]
    [Description(@"Other taxes")]
    OtherTaxes = AddendumTaxTypeCode.OtherTaxes, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on a payment.
    /// Encoded/decoded by serializers as &quot;LEVY&quot;.
    /// </summary>
    [EnumMember(Value = "LEVY")]
    [IsoId("_2bq_7ZqAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied on a payment.")]
    PaymentLevyTax = AddendumTaxTypeCode.PaymentLevyTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Post-threshold Tax
    /// Encoded/decoded by serializers as &quot;POTX&quot;.
    /// </summary>
    [EnumMember(Value = "POTX")]
    [IsoId("_2bq_9ZqAEe6bZt44gtg6XQ")]
    [Description(@"Post-threshold Tax")]
    PostThresholdTax = AddendumTaxTypeCode.PostThresholdTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Pre-threshold tax
    /// Encoded/decoded by serializers as &quot;PRTX&quot;.
    /// </summary>
    [EnumMember(Value = "PRTX")]
    [IsoId("_2bq_95qAEe6bZt44gtg6XQ")]
    [Description(@"Pre-threshold tax")]
    PreThresholdTax = AddendumTaxTypeCode.PreThresholdTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on products and services
    /// Encoded/decoded by serializers as &quot;PSTX&quot;.
    /// </summary>
    [EnumMember(Value = "PSTX")]
    [IsoId("_2bq_-ZqAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied on products and services")]
    ProductAndServicesTax = AddendumTaxTypeCode.ProductAndServicesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Ad valorem property tax levied on real or personal property by local government units such as counties, municipalities, school districts, and special taxing districts.
    /// Encoded/decoded by serializers as &quot;PPTX&quot;.
    /// </summary>
    [EnumMember(Value = "PPTX")]
    [IsoId("_2bq_-5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Ad valorem property tax levied on real or personal property by local government units such as counties, municipalities, school districts, and special taxing districts."
    )]
    PropertyTax = AddendumTaxTypeCode.PropertyTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Provincial tax
    /// Encoded/decoded by serializers as &quot;PROV&quot;.
    /// </summary>
    [EnumMember(Value = "PROV")]
    [IsoId("_2bq__ZqAEe6bZt44gtg6XQ")]
    [Description(@"Provincial tax")]
    ProvincialTax = AddendumTaxTypeCode.ProvincialTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Canadian tax levied to fund public care and education.
    /// Encoded/decoded by serializers as &quot;PHET&quot;.
    /// </summary>
    [EnumMember(Value = "PHET")]
    [IsoId("_2bq__5qAEe6bZt44gtg6XQ")]
    [Description(@"Canadian tax levied to fund public care and education.")]
    PublicHealthAndEducationTax = AddendumTaxTypeCode.PublicHealthAndEducationTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Quebec Sales Tax (QST)
    /// Encoded/decoded by serializers as &quot;QUST&quot;.
    /// </summary>
    [EnumMember(Value = "QUST")]
    [IsoId("_2brAAZqAEe6bZt44gtg6XQ")]
    [Description(@"Quebec Sales Tax (QST)")]
    QuebecSalesTax = AddendumTaxTypeCode.QuebecSalesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Room City
    /// Encoded/decoded by serializers as &quot;ROCI&quot;.
    /// </summary>
    [EnumMember(Value = "ROCI")]
    [IsoId("_2brAA5qAEe6bZt44gtg6XQ")]
    [Description(@"Room City")]
    RoomCity = AddendumTaxTypeCode.RoomCity, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Room Country Subdivision1
    /// Encoded/decoded by serializers as &quot;RCSB&quot;.
    /// </summary>
    [EnumMember(Value = "RCSB")]
    [IsoId("_2brABZqAEe6bZt44gtg6XQ")]
    [Description(@"Room Country Subdivision1")]
    RoomCountrySubdivision1 = AddendumTaxTypeCode.RoomCountrySubdivision1, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Room Country Subdivision2
    /// Encoded/decoded by serializers as &quot;RCSD&quot;.
    /// </summary>
    [EnumMember(Value = "RCSD")]
    [IsoId("_2brAB5qAEe6bZt44gtg6XQ")]
    [Description(@"Room Country Subdivision2")]
    RoomCountrySubdivision2 = AddendumTaxTypeCode.RoomCountrySubdivision2, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Room Tax
    /// Encoded/decoded by serializers as &quot;ROTX&quot;.
    /// </summary>
    [EnumMember(Value = "ROTX")]
    [IsoId("_2brACZqAEe6bZt44gtg6XQ")]
    [Description(@"Room Tax")]
    RoomTax = AddendumTaxTypeCode.RoomTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Room VAT
    /// Encoded/decoded by serializers as &quot;RVAT&quot;.
    /// </summary>
    [EnumMember(Value = "RVAT")]
    [IsoId("_2brAC5qAEe6bZt44gtg6XQ")]
    [Description(@"Room VAT")]
    RoomVAT = AddendumTaxTypeCode.RoomVAT, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Room Visitor
    /// Encoded/decoded by serializers as &quot;ROVI&quot;.
    /// </summary>
    [EnumMember(Value = "ROVI")]
    [IsoId("_2brADZqAEe6bZt44gtg6XQ")]
    [Description(@"Room Visitor")]
    RoomVisitor = AddendumTaxTypeCode.RoomVisitor, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied for the use of equipment and service provided
    /// Encoded/decoded by serializers as &quot;SAUT&quot;.
    /// </summary>
    [EnumMember(Value = "SAUT")]
    [IsoId("_2brAD5qAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied for the use of equipment and service provided")]
    SalesAndUseTax = AddendumTaxTypeCode.SalesAndUseTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied by taxing authority for schools
    /// Encoded/decoded by serializers as &quot;SCTX&quot;.
    /// </summary>
    [EnumMember(Value = "SCTX")]
    [IsoId("_2brAEZqAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied by taxing authority for schools")]
    SchoolTax = AddendumTaxTypeCode.SchoolTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Secondary Percentage Tax
    /// Encoded/decoded by serializers as &quot;SPTX&quot;.
    /// </summary>
    [EnumMember(Value = "SPTX")]
    [IsoId("_2brAE5qAEe6bZt44gtg6XQ")]
    [Description(@"Secondary Percentage Tax")]
    SecondaryPercentageTax = AddendumTaxTypeCode.SecondaryPercentageTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Stadium Tax
    /// Encoded/decoded by serializers as &quot;STTA&quot;.
    /// </summary>
    [EnumMember(Value = "STTA")]
    [IsoId("_2brAFZqAEe6bZt44gtg6XQ")]
    [Description(@"Stadium Tax")]
    StadiumTax = AddendumTaxTypeCode.StadiumTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on certain types of documents and transactions.
    /// Encoded/decoded by serializers as &quot;STAM&quot;.
    /// </summary>
    [EnumMember(Value = "STAM")]
    [IsoId("_2brAF5qAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied on certain types of documents and transactions.")]
    StampDuty = AddendumTaxTypeCode.StampDuty, // same ordinal as derivation source for type conversions

    /// <summary>
    /// State and Local Sales Tax
    /// Encoded/decoded by serializers as &quot;SLST&quot;.
    /// </summary>
    [EnumMember(Value = "SLST")]
    [IsoId("_2brAGZqAEe6bZt44gtg6XQ")]
    [Description(@"State and Local Sales Tax")]
    StateAndLocalSalesTax = AddendumTaxTypeCode.StateAndLocalSalesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// State and local tax levies, exclusive of state and local sales tax.
    /// Encoded/decoded by serializers as &quot;SLTX&quot;.
    /// </summary>
    [EnumMember(Value = "SLTX")]
    [IsoId("_2brAG5qAEe6bZt44gtg6XQ")]
    [Description(@"State and local tax levies, exclusive of state and local sales tax.")]
    StateAndLocalTax = AddendumTaxTypeCode.StateAndLocalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Usage tax imposed by state or provincial government authorities.
    /// Encoded/decoded by serializers as &quot;SETX&quot;.
    /// </summary>
    [EnumMember(Value = "SETX")]
    [IsoId("_2brAHZqAEe6bZt44gtg6XQ")]
    [Description(@"Usage tax imposed by state or provincial government authorities.")]
    StateExciseTax = AddendumTaxTypeCode.StateExciseTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Sales tax levied by a State or Province that excludes sales or excise taxes.
    /// Encoded/decoded by serializers as &quot;STPT&quot;.
    /// </summary>
    [EnumMember(Value = "STPT")]
    [IsoId("_2brAH5qAEe6bZt44gtg6XQ")]
    [Description(@"Sales tax levied by a State or Province that excludes sales or excise taxes.")]
    StateOrProvincialTax = AddendumTaxTypeCode.StateOrProvincialTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// State or Provincial tax on services
    /// Encoded/decoded by serializers as &quot;SPTS&quot;.
    /// </summary>
    [EnumMember(Value = "SPTS")]
    [IsoId("_2brAIZqAEe6bZt44gtg6XQ")]
    [Description(@"State or Provincial tax on services")]
    StateOrProvincialTaxOnServices = AddendumTaxTypeCode.StateOrProvincialTaxOnServices, // same ordinal as derivation source for type conversions

    /// <summary>
    /// State or Provincial Fuel Tax
    /// Encoded/decoded by serializers as &quot;SPFT&quot;.
    /// </summary>
    [EnumMember(Value = "SPFT")]
    [IsoId("_2brAI5qAEe6bZt44gtg6XQ")]
    [Description(@"State or Provincial Fuel Tax")]
    StateProvincialFuelTax = AddendumTaxTypeCode.StateProvincialFuelTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// State or Provincial Tax on Goods
    /// Encoded/decoded by serializers as &quot;SPTG&quot;.
    /// </summary>
    [EnumMember(Value = "SPTG")]
    [IsoId("_2brAJZqAEe6bZt44gtg6XQ")]
    [Description(@"State or Provincial Tax on Goods")]
    StateProvincialTaxOnGoods = AddendumTaxTypeCode.StateProvincialTaxOnGoods, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied by a state government against a periodic fee paid by a customer in return for the right to use the property of another party.
    /// Encoded/decoded by serializers as &quot;SRTX&quot;.
    /// </summary>
    [EnumMember(Value = "SRTX")]
    [IsoId("_2brAJ5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied by a state government against a periodic fee paid by a customer in return for the right to use the property of another party."
    )]
    StateRentalTax = AddendumTaxTypeCode.StateRentalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// State Sales Tax
    /// Encoded/decoded by serializers as &quot;SSTX&quot;.
    /// </summary>
    [EnumMember(Value = "SSTX")]
    [IsoId("_2brAKZqAEe6bZt44gtg6XQ")]
    [Description(@"State Sales Tax")]
    StateSalesTax = AddendumTaxTypeCode.StateSalesTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// State tax.
    /// Encoded/decoded by serializers as &quot;STAT&quot;.
    /// </summary>
    [EnumMember(Value = "STAT")]
    [IsoId("_2brAK5qAEe6bZt44gtg6XQ")]
    [Description(@"State tax.")]
    StateTax = AddendumTaxTypeCode.StateTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// State Tax on Specific Labour
    /// Encoded/decoded by serializers as &quot;STSL&quot;.
    /// </summary>
    [EnumMember(Value = "STSL")]
    [IsoId("_2brALZqAEe6bZt44gtg6XQ")]
    [Description(@"State Tax on Specific Labour")]
    StateTaxOnSpecificLabour = AddendumTaxTypeCode.StateTaxOnSpecificLabour, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied by a stock exchange.
    /// Encoded/decoded by serializers as &quot;STEX&quot;.
    /// </summary>
    [EnumMember(Value = "STEX")]
    [IsoId("_2brAL5qAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied by a stock exchange.")]
    StockExchangeTax = AddendumTaxTypeCode.StockExchangeTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Surtax
    /// Encoded/decoded by serializers as &quot;SUTX&quot;.
    /// </summary>
    [EnumMember(Value = "SUTX")]
    [IsoId("_2brAN5qAEe6bZt44gtg6XQ")]
    [Description(@"Surtax")]
    Surtax = AddendumTaxTypeCode.Surtax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Direct reduction of an individual's tax liability.
    /// Encoded/decoded by serializers as &quot;CTAX&quot;.
    /// </summary>
    [EnumMember(Value = "CTAX")]
    [IsoId("_2brAOZqAEe6bZt44gtg6XQ")]
    [Description(@"Direct reduction of an individual's tax liability.")]
    TaxCredit = AddendumTaxTypeCode.TaxCredit, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Excise tax levied to recover the cost of providing Telecommunications Device for the Deaf (TDD) Equipment.
    /// Encoded/decoded by serializers as &quot;TDDT&quot;.
    /// </summary>
    [EnumMember(Value = "TDDT")]
    [IsoId("_2brAO5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Excise tax levied to recover the cost of providing Telecommunications Device for the Deaf (TDD) Equipment."
    )]
    TDDServiceExciseTax = AddendumTaxTypeCode.TDDServiceExciseTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on telecommunications companies for the right to provide services. May be a usage or excise tax.
    /// Encoded/decoded by serializers as &quot;TELT&quot;.
    /// </summary>
    [EnumMember(Value = "TELT")]
    [IsoId("_2brAPZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied on telecommunications companies for the right to provide services. May be a usage or excise tax."
    )]
    TelecommunicationsTax = AddendumTaxTypeCode.TelecommunicationsTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Threshold Tax
    /// Encoded/decoded by serializers as &quot;THTX&quot;.
    /// </summary>
    [EnumMember(Value = "THTX")]
    [IsoId("_2brAP5qAEe6bZt44gtg6XQ")]
    [Description(@"Threshold Tax")]
    ThresholdTax = AddendumTaxTypeCode.ThresholdTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on a transaction.
    /// Encoded/decoded by serializers as &quot;TRAX&quot;.
    /// </summary>
    [EnumMember(Value = "TRAX")]
    [IsoId("_2brAQZqAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied on a transaction.")]
    TransactionTax = AddendumTaxTypeCode.TransactionTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on a transfer.
    /// Encoded/decoded by serializers as &quot;TRAN&quot;.
    /// </summary>
    [EnumMember(Value = "TRAN")]
    [IsoId("_2brASZqAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied on a transfer.")]
    TransferTax = AddendumTaxTypeCode.TransferTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Unspecified tax type
    /// Encoded/decoded by serializers as &quot;UNSP&quot;.
    /// </summary>
    [EnumMember(Value = "UNSP")]
    [IsoId("_2brAUZqAEe6bZt44gtg6XQ")]
    [Description(@"Unspecified tax type")]
    Unspecified = AddendumTaxTypeCode.Unspecified, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on consumers by a city or county for the use of natural gas.
    /// Encoded/decoded by serializers as &quot;UUTX&quot;.
    /// </summary>
    [EnumMember(Value = "UUTX")]
    [IsoId("_2brAU5qAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied on consumers by a city or county for the use of natural gas.")]
    UtilityUsersTax = AddendumTaxTypeCode.UtilityUsersTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Value added tax
    /// Encoded/decoded by serializers as &quot;VATA&quot;.
    /// </summary>
    [EnumMember(Value = "VATA")]
    [IsoId("_2brAVZqAEe6bZt44gtg6XQ")]
    [Description(@"Value added tax")]
    ValueAddedTax = AddendumTaxTypeCode.ValueAddedTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax for which a zero rate applies.
    /// Encoded/decoded by serializers as &quot;VATB&quot;.
    /// </summary>
    [EnumMember(Value = "VATB")]
    [IsoId("_2brAXZqAEe6bZt44gtg6XQ")]
    [Description(@"Tax for which a zero rate applies.")]
    ValueAddedTaxOfZeroRate = AddendumTaxTypeCode.ValueAddedTaxOfZeroRate, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied only when the value of assets or categories of assets owned by an entity are above a given limit as defined by the tax authority. Wealth tax is not linked to income.
    /// Encoded/decoded by serializers as &quot;WTAX&quot;.
    /// </summary>
    [EnumMember(Value = "WTAX")]
    [IsoId("_2brAX5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Tax levied only when the value of assets or categories of assets owned by an entity are above a given limit as defined by the tax authority. Wealth tax is not linked to income."
    )]
    WealthTax = AddendumTaxTypeCode.WealthTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Well Service
    /// Encoded/decoded by serializers as &quot;WESV&quot;.
    /// </summary>
    [EnumMember(Value = "WESV")]
    [IsoId("_2brAYZqAEe6bZt44gtg6XQ")]
    [Description(@"Well Service")]
    WellService = AddendumTaxTypeCode.WellService, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Rate at which the income will be withheld by the jurisdiction in which the income was originally paid, for which relief at source and/or reclaim may be possible.
    /// Encoded/decoded by serializers as &quot;WITF&quot;.
    /// </summary>
    [EnumMember(Value = "WITF")]
    [IsoId("_2brAY5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Rate at which the income will be withheld by the jurisdiction in which the income was originally paid, for which relief at source and/or reclaim may be possible."
    )]
    WithholdingOfForeignTax = AddendumTaxTypeCode.WithholdingOfForeignTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Rate at which the income will be withheld by the jurisdiction in which the account owner is located, for which relief at source and/or reclaim may be possible.
    /// Encoded/decoded by serializers as &quot;WITL&quot;.
    /// </summary>
    [EnumMember(Value = "WITL")]
    [IsoId("_2brAZZqAEe6bZt44gtg6XQ")]
    [Description(
        @"Rate at which the income will be withheld by the jurisdiction in which the account owner is located, for which relief at source and/or reclaim may be possible."
    )]
    WithholdingOfLocalTax = AddendumTaxTypeCode.WithholdingOfLocalTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Income tax withheld or deducted from the amount due to the recipient, and paid to the government by the payer rather than the recipient. May apply to salaries, interest, and other types of proceeds.
    /// Encoded/decoded by serializers as &quot;WITH&quot;.
    /// </summary>
    [EnumMember(Value = "WITH")]
    [IsoId("_2brAZ5qAEe6bZt44gtg6XQ")]
    [Description(
        @"Income tax withheld or deducted from the amount due to the recipient, and paid to the government by the payer rather than the recipient. May apply to salaries, interest, and other types of proceeds."
    )]
    WithholdingTax = AddendumTaxTypeCode.WithholdingTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Tax levied on non-room expenditures.
    /// Encoded/decoded by serializers as &quot;TNRT&quot;.
    /// </summary>
    [EnumMember(Value = "TNRT")]
    [IsoId("_2brAaZqAEe6bZt44gtg6XQ")]
    [Description(@"Tax levied on non-room expenditures.")]
    TotalNonRoomTax = AddendumTaxTypeCode.TotalNonRoomTax, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Departure Tax
    /// Encoded/decoded by serializers as &quot;DPTX&quot;.
    /// </summary>
    [EnumMember(Value = "DPTX")]
    [IsoId("_8suGoZqAEe6bZt44gtg6XQ")]
    [Description(@"Departure Tax")]
    DepartureTax = AddendumTaxTypeCode.DepartureTax, // same ordinal as derivation source for type conversions
}
