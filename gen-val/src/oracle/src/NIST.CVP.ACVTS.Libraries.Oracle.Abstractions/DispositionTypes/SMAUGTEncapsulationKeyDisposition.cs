// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Runtime.Serialization;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

/// <summary>
/// Encapsulation key check test case types. Annex A.2 checks only the length of ek: q is a power of two, so every
/// packed coefficient is already in range and a key of the wrong length is the only key the check rejects.
/// </summary>
public enum SMAUGTEncapsulationKeyDisposition
{
    [EnumMember(Value = "valid encapsulation key")]
    None,

    [EnumMember(Value = "encapsulation key of wrong length")]
    WrongLength,
}
