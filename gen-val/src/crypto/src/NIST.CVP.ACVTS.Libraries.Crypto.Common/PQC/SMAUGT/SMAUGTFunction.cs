// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Runtime.Serialization;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;

public enum SMAUGTFunction
{
    None,

    [EnumMember(Value = "encapsulation")]
    Encapsulation,

    [EnumMember(Value = "decapsulation")]
    Decapsulation,

    [EnumMember(Value = "encapsulationKeyCheck")]
    EncapsulationKeyCheck,

    [EnumMember(Value = "decapsulationKeyCheck")]
    DecapsulationKeyCheck,
}
