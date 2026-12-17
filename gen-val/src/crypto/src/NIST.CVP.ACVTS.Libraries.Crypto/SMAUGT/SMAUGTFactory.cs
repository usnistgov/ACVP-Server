// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT;

public class SMAUGTFactory
{
    private readonly IShaFactory _shaFactory;

    /// <summary>
    /// Creates a factory that hands its hash factory to every SMAUG-T instance it makes
    /// </summary>
    /// <param name="shaFactory">Factory for the hash and XOF instances</param>
    public SMAUGTFactory(IShaFactory shaFactory)
    {
        _shaFactory = shaFactory;
    }

    /// <summary>
    /// Returns a SMAUG-T instance for a parameter set
    /// </summary>
    /// <param name="parameterSet">The parameter set (MODE = 1, 3, 5 or T)</param>
    public ISMAUGT GetSmaugt(SMAUGTParameterSet parameterSet)
    {
        var param = new SMAUGTParameters(parameterSet);
        return new SMAUGT(param, _shaFactory);
    }
}
