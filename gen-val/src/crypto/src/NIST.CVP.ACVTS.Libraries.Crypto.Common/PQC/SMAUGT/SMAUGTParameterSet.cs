// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Runtime.Serialization;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;

public enum SMAUGTParameterSet
{
    None,

    /// <summary>
    /// MODE = 1
    /// </summary>
    [EnumMember(Value = "SMAUG-T-MODE-1")]
    SMAUG_T_MODE_1,

    /// <summary>
    /// MODE = 3
    /// </summary>
    [EnumMember(Value = "SMAUG-T-MODE-3")]
    SMAUG_T_MODE_3,

    /// <summary>
    /// MODE = 5
    /// </summary>
    [EnumMember(Value = "SMAUG-T-MODE-5")]
    SMAUG_T_MODE_5,

    /// <summary>
    /// MODE = T (TiMER), which encodes the message with D2Ecd/D2Dcd
    /// </summary>
    [EnumMember(Value = "SMAUG-T-MODE-T")]
    SMAUG_T_MODE_T
}
