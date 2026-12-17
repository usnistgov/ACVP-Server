// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;

public class SMAUGTKeyGenParameters
{
    public SMAUGTParameterSet ParameterSet { get; set; }
    public SMAUGTEncapsulationKeyDisposition EncapDisposition { get; set; }
    public SMAUGTDecapsulationKeyDisposition DecapDisposition { get; set; }

    /// <summary>
    /// When above 1, the key-case grain draws new seeds until some HWT call of the key generation rejects at least
    /// this many samples. Used to make sure a keyGen group covers the HWT path with two or more rejections.
    /// </summary>
    public int MinHwtRejectionsInOneCall { get; set; }

    /// <summary>
    /// For a WrongLength key check case, whether the key is made one byte longer (true) or one byte shorter (false)
    /// </summary>
    public bool WrongLengthIsLonger { get; set; }
}
