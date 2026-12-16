// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;

public class SMAUGTEncapsulationResult
{
    /// <summary>
    /// Message mu, 32 bytes (16 bytes for TiMER)
    /// </summary>
    public BitString Mu { get; set; }
    public BitString SharedKey { get; set; }
    public BitString Ciphertext { get; set; }

    // Only set by the decapsulation case grain: the key pair of the case, which the m' mismatch dispositions replace
    public BitString EncapsulationKey { get; set; }
    public BitString DecapsulationKey { get; set; }
}
