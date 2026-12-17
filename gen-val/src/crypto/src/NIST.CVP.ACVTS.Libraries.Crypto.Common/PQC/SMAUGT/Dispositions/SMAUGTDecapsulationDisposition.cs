// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Runtime.Serialization;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT.Dispositions;

/// <summary>
/// Decapsulation test case types. The values follow MLKEMDecapsulationDisposition; m' is the message mu' recovered by PKE.Dec.
/// </summary>
public enum SMAUGTDecapsulationDisposition
{
    [EnumMember(Value = "valid decapsulation")]
    None,

    [EnumMember(Value = "modified ciphertext")]
    ModifyCiphertext,

    [EnumMember(Value = "m' mismatch - off by one term")]
    DecryptMPrimeMismatchOffByOneTerm,

    [EnumMember(Value = "m' mismatch - off by one value in one term")]
    DecryptMPrimeMismatchOffByOneTermOffByOneValue,

    [EnumMember(Value = "m' mismatch - off by many terms")]
    DecryptMPrimeMismatchOffByManyTerms,

    [EnumMember(Value = "decrypt pass decapsulation fail")]
    DecryptPassDecapsulationFail,
}
