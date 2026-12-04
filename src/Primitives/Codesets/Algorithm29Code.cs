// Copyright 2026 Jeff Ward, Beneficial Strategies. Usage subject to license of enclosing library.

using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BeneficialStrategies.Iso20022.Codesets;

/// <summary>
/// Cryptographic algorithms for digital signatures.
/// </summary>
[DataContract]
[Serializable]
[IsoId("_wBMu0Y8SEe6r6f2NSkdeiA")]
[Description(@"Cryptographic algorithms for digital signatures.")]
[DerivedFrom(typeof(AlgorithmCode))]
[JsonConverter(typeof(Iso20022EnumJsonConverter<Algorithm29Code>))]
public enum Algorithm29Code
{
    /// <summary>
    /// Signature algorithms with RSA, using SHA-256 digest algorithm - (ASN.1 Object Identifier: sha256WithRSAEncryption).
    /// Encoded/decoded by serializers as &quot;ERS2&quot;.
    /// </summary>
    [EnumMember(Value = "ERS2")]
    [IsoId("_wJpgMY8SEe6r6f2NSkdeiA")]
    [Description(@"Signature algorithms with RSA, using SHA-256 digest algorithm - (ASN.1 Object Identifier: sha256WithRSAEncryption).")]
    SHA256WithRSA = AlgorithmCode.SHA256WithRSA, // same ordinal as derivation source for type conversions

    /// <summary>
    /// The DEPRECATED Signature algorithms with RSA (PKCS #1 version 2.1), using SHA-1 digest algorithm - (ASN.1 Object Identifier: sha1WithRSAEncryption).
    /// Encoded/decoded by serializers as &quot;ERS1&quot;.
    /// </summary>
    [EnumMember(Value = "ERS1")]
    [IsoId("_wJpgM48SEe6r6f2NSkdeiA")]
    [Description(@"The DEPRECATED Signature algorithms with RSA (PKCS #1 version 2.1), using SHA-1 digest algorithm - (ASN.1 Object Identifier: sha1WithRSAEncryption).")]
    SHA1WithRSA = AlgorithmCode.SHA1WithRSA, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Signature algorithm with Appendix, Probabilistic Signature Scheme (PKCS #1 version 2.1), - (ASN.1 Object Identifier: id-RSASSA-PSS).
    /// Encoded/decoded by serializers as &quot;RPSS&quot;.
    /// </summary>
    [EnumMember(Value = "RPSS")]
    [IsoId("_wJpgNY8SEe6r6f2NSkdeiA")]
    [Description(@"Signature algorithm with Appendix, Probabilistic Signature Scheme (PKCS #1 version 2.1), - (ASN.1 Object Identifier: id-RSASSA-PSS).")]
    RSASSA_PSS = AlgorithmCode.RSASSA_PSS, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Signature algorithms with RSA, using SHA3-256 digest algorithm. (ASN.1 Object Identifier: id-rsassa-pkcs1-v1-5-with-sha3-256).
    /// Encoded/decoded by serializers as &quot;ERS3&quot;.
    /// </summary>
    [EnumMember(Value = "ERS3")]
    [IsoId("_wJpgN48SEe6r6f2NSkdeiA")]
    [Description(@"Signature algorithms with RSA, using SHA3-256 digest algorithm. (ASN.1 Object Identifier: id-rsassa-pkcs1-v1-5-with-sha3-256).")]
    SHA3_256WithRSA = AlgorithmCode.SHA3_256WithRSA, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ED32&quot;.
    /// </summary>
    [EnumMember(Value = "ED32")]
    [IsoId("_wJpgOY8SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm."
    )]
    EcdsaSha3_256 = AlgorithmCode.EcdsaSha3_256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ED33&quot;.
    /// </summary>
    [EnumMember(Value = "ED33")]
    [IsoId("_wJpgO48SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm."
    )]
    EcdsaSha3_384 = AlgorithmCode.EcdsaSha3_384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ED35&quot;.
    /// </summary>
    [EnumMember(Value = "ED35")]
    [IsoId("_wJpgPY8SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm."
    )]
    EcdsaSha3_512 = AlgorithmCode.EcdsaSha3_512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ED23&quot;.
    /// </summary>
    [EnumMember(Value = "ED23")]
    [IsoId("_wJpgP48SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm."
    )]
    EcdsaSha384 = AlgorithmCode.EcdsaSha384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ED25&quot;.
    /// </summary>
    [EnumMember(Value = "ED25")]
    [IsoId("_wJpgQY8SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm."
    )]
    EcdsaSha512 = AlgorithmCode.EcdsaSha512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ES22&quot;.
    /// </summary>
    [EnumMember(Value = "ES22")]
    [IsoId("_wJpgQ48SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm."
    )]
    EcsdsaSha256 = AlgorithmCode.EcsdsaSha256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ES32&quot;.
    /// </summary>
    [EnumMember(Value = "ES32")]
    [IsoId("_wJpgRY8SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm."
    )]
    EcsdaSha3_256 = AlgorithmCode.EcsdaSha3_256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ES33&quot;.
    /// </summary>
    [EnumMember(Value = "ES33")]
    [IsoId("_wJpgR48SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm."
    )]
    EcsdsaSha3_384 = AlgorithmCode.EcsdsaSha3_384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ES35&quot;.
    /// </summary>
    [EnumMember(Value = "ES35")]
    [IsoId("_wJpgSY8SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm."
    )]
    EcsdsaSha3_512 = AlgorithmCode.EcsdsaSha3_512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ES23&quot;.
    /// </summary>
    [EnumMember(Value = "ES23")]
    [IsoId("_wJpgS48SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm."
    )]
    EcsdsaSha384 = AlgorithmCode.EcsdsaSha384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ES25&quot;.
    /// </summary>
    [EnumMember(Value = "ES25")]
    [IsoId("_wJqHQY8SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Schnorr Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm."
    )]
    EcsdsaSha512 = AlgorithmCode.EcsdsaSha512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;ED22&quot;.
    /// </summary>
    [EnumMember(Value = "ED22")]
    [IsoId("_wJqHQ48SEe6r6f2NSkdeiA")]
    [Description(
        @"Elliptic Curve Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm."
    )]
    EcdsaSha256 = AlgorithmCode.EcdsaSha256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EF32&quot;.
    /// </summary>
    [EnumMember(Value = "EF32")]
    [IsoId("_ZKTZMZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm."
    )]
    EcfsdaSha3_256 = AlgorithmCode.EcfsdaSha3_256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EF22&quot;.
    /// </summary>
    [EnumMember(Value = "EF22")]
    [IsoId("_aW2r4ZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm."
    )]
    EcfsdsaSha256 = AlgorithmCode.EcfsdsaSha256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EF33&quot;.
    /// </summary>
    [EnumMember(Value = "EF33")]
    [IsoId("_aYCXoZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm."
    )]
    EcfsdsaSha3_384 = AlgorithmCode.EcfsdsaSha3_384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA3-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EF35&quot;.
    /// </summary>
    [EnumMember(Value = "EF35")]
    [IsoId("_a5k-cZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA3-512 Digest Algorithm."
    )]
    EcfsdsaSha3_512 = AlgorithmCode.EcfsdsaSha3_512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EF23&quot;.
    /// </summary>
    [EnumMember(Value = "EF23")]
    [IsoId("_biSkQZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm."
    )]
    EcfsdsaSha384 = AlgorithmCode.EcfsdsaSha384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EO33&quot;.
    /// </summary>
    [EnumMember(Value = "EO33")]
    [IsoId("_cEJUIZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm."
    )]
    EcosdsaSha3_384 = AlgorithmCode.EcosdsaSha3_384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EF25&quot;.
    /// </summary>
    [EnumMember(Value = "EF25")]
    [IsoId("_ctVbEZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Full Schnorr Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm."
    )]
    EcfsdsaSha512 = AlgorithmCode.EcfsdsaSha512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EO32&quot;.
    /// </summary>
    [EnumMember(Value = "EO32")]
    [IsoId("_dOm8IZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm."
    )]
    EcosdaSha3_256 = AlgorithmCode.EcosdaSha3_256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EO22&quot;.
    /// </summary>
    [EnumMember(Value = "EO22")]
    [IsoId("_dXGw0ZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm."
    )]
    EcosdsaSha256 = AlgorithmCode.EcosdsaSha256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA3-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EO35&quot;.
    /// </summary>
    [EnumMember(Value = "EO35")]
    [IsoId("_d8vNcZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA3-512 Digest Algorithm."
    )]
    EcosdsaSha3_512 = AlgorithmCode.EcosdsaSha3_512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EO23&quot;.
    /// </summary>
    [EnumMember(Value = "EO23")]
    [IsoId("_eFT6oZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm."
    )]
    EcosdsaSha384 = AlgorithmCode.EcosdsaSha384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;EO25&quot;.
    /// </summary>
    [EnumMember(Value = "EO25")]
    [IsoId("_e0wakZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Elliptic Curve Optimised Schnorr Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm."
    )]
    EcosdsaSha512 = AlgorithmCode.EcosdsaSha512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Edward Curve Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;DD22&quot;.
    /// </summary>
    [EnumMember(Value = "DD22")]
    [IsoId("_hJdBEZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Edward Curve Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm."
    )]
    EddsaSha256 = AlgorithmCode.EddsaSha256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Edward Curve Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;DD32&quot;.
    /// </summary>
    [EnumMember(Value = "DD32")]
    [IsoId("_hrv10ZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Edward Curve Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm."
    )]
    EddsaSha3_256 = AlgorithmCode.EddsaSha3_256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Edward Curve Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;DD33&quot;.
    /// </summary>
    [EnumMember(Value = "DD33")]
    [IsoId("_hs33MZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Edward Curve Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm."
    )]
    EddsaSha3_384 = AlgorithmCode.EddsaSha3_384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Edward Curve Digital Signature Algorithm coupled with SHA3-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;DD35&quot;.
    /// </summary>
    [EnumMember(Value = "DD35")]
    [IsoId("_h1UokZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Edward Curve Digital Signature Algorithm coupled with SHA3-512 Digest Algorithm."
    )]
    EddsaSha3_512 = AlgorithmCode.EddsaSha3_512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Edward Curve Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;DD23&quot;.
    /// </summary>
    [EnumMember(Value = "DD23")]
    [IsoId("_iW6SsZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Edward Curve Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm."
    )]
    EddsaSha384 = AlgorithmCode.EddsaSha384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// Edward Curve Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;DD25&quot;.
    /// </summary>
    [EnumMember(Value = "DD25")]
    [IsoId("_i_hx4ZWtEe6FeYYOKs6hxw")]
    [Description(
        @"Edward Curve Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm."
    )]
    EddsaSha512 = AlgorithmCode.EddsaSha512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;SM22&quot;.
    /// </summary>
    [EnumMember(Value = "SM22")]
    [IsoId("_k_llIZWtEe6FeYYOKs6hxw")]
    [Description(
        @"ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA2-256 Digest Algorithm."
    )]
    SM2Sha256 = AlgorithmCode.SM2Sha256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;SM33&quot;.
    /// </summary>
    [EnumMember(Value = "SM33")]
    [IsoId("_ljEssZWtEe6FeYYOKs6hxw")]
    [Description(
        @"ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA3-384 Digest Algorithm."
    )]
    SM2Sha3_384 = AlgorithmCode.SM2Sha3_384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;SM32&quot;.
    /// </summary>
    [EnumMember(Value = "SM32")]
    [IsoId("_mNpTsZWtEe6FeYYOKs6hxw")]
    [Description(
        @"ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA3-256 Digest Algorithm."
    )]
    SM2Sha3_256 = AlgorithmCode.SM2Sha3_256, // same ordinal as derivation source for type conversions

    /// <summary>
    /// ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA3-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;SM35&quot;.
    /// </summary>
    [EnumMember(Value = "SM35")]
    [IsoId("_mvSoMZWtEe6FeYYOKs6hxw")]
    [Description(
        @"ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA3-512 Digest Algorithm."
    )]
    SM2Sha3_512 = AlgorithmCode.SM2Sha3_512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;SM23&quot;.
    /// </summary>
    [EnumMember(Value = "SM23")]
    [IsoId("_mwds4ZWtEe6FeYYOKs6hxw")]
    [Description(
        @"ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA2-384 Digest Algorithm."
    )]
    SM2Sha384 = AlgorithmCode.SM2Sha384, // same ordinal as derivation source for type conversions

    /// <summary>
    /// ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;SM25&quot;.
    /// </summary>
    [EnumMember(Value = "SM25")]
    [IsoId("_m8unQZWtEe6FeYYOKs6hxw")]
    [Description(
        @"ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with SHA2-512 Digest Algorithm."
    )]
    SM2Sha512 = AlgorithmCode.SM2Sha512, // same ordinal as derivation source for type conversions

    /// <summary>
    /// ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with ShangMi3 Digest Algorithm.
    /// Encoded/decoded by serializers as &quot;S2S3&quot;.
    /// </summary>
    [EnumMember(Value = "S2S3")]
    [IsoId("_nfxC4ZWtEe6FeYYOKs6hxw")]
    [Description(
        @"ShangMi2 Elliptic Curve Digital Signature Algorithm coupled with ShangMi3 Digest Algorithm."
    )]
    SM2SM3 = AlgorithmCode.SM2SM3, // same ordinal as derivation source for type conversions
}
