// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class ParameterBuilder
{
    private readonly Parameters _param = new()
    {
        // Default values that satisfy the validator
        Algorithm = "SMAUG-T",
        Mode = "EncapDecap",
        Revision = "KSX3320",
        ParameterSets = [SMAUGTParameterSet.SMAUG_T_MODE_1],
        Functions = [SMAUGTFunction.Encapsulation]
    };

    /// <summary>
    /// Sets the parameter sets of the registration
    /// </summary>
    public ParameterBuilder WithParameterSets(SMAUGTParameterSet[] parameterSets)
    {
        _param.ParameterSets = parameterSets;
        return this;
    }

    /// <summary>
    /// Sets the functions of the registration
    /// </summary>
    public ParameterBuilder WithFunctions(SMAUGTFunction[] functions)
    {
        _param.Functions = functions;
        return this;
    }

    /// <summary>
    /// Sets the revision of the registration
    /// </summary>
    public ParameterBuilder WithRevision(string revision)
    {
        _param.Revision = revision;
        return this;
    }

    /// <summary>
    /// The registration with the values set so far
    /// </summary>
    public Parameters Build()
    {
        return _param;
    }
}
