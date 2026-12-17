// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;

public class SMAUGTKeyPairResult
{
    /// <summary>
    /// Implicit-rejection seed d, stored in the decapsulation key
    /// </summary>
    public BitString SeedD { get; set; }

    /// <summary>
    /// Seed given to PKE.KeyGen
    /// </summary>
    public BitString Seed { get; set; }

    public BitString EncapsulationKey { get; set; }
    public BitString DecapsulationKey { get; set; }

    /// <summary>
    /// Rejections RejSampleMod made in each HWT call of the key generation, one entry per polynomial of s
    /// </summary>
    public int[] HwtRejections { get; set; }
}
