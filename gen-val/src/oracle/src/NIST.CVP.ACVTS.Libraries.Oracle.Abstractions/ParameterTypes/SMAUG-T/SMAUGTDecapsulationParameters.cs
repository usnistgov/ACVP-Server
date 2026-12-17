// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT.Dispositions;
using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;

public class SMAUGTDecapsulationParameters
{
    public SMAUGTParameterSet ParameterSet { get; set; }
    public BitString EncapsulationKey { get; set; }
    public SMAUGTDecapsulationDisposition Disposition { get; set; }
    public BitString DecapsulationKey { get; set; }
}
