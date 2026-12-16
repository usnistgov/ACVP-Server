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
/// Decapsulation key check test case types. Annex A.3 checks only the length of dk; dk carries no hash of ek to compare.
/// </summary>
public enum SMAUGTDecapsulationKeyDisposition
{
    [EnumMember(Value = "valid decapsulation key")]
    None,

    [EnumMember(Value = "decapsulation key of wrong length")]
    WrongLength,
}
