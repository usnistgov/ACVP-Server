// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestGroupGeneratorFactory : ITestGroupGeneratorFactory<Parameters, TestGroup, TestCase>
{
    /// <summary>
    /// The group generators for the registration: one for each requested function
    /// </summary>
    /// <param name="parameters">The registration</param>
    public IEnumerable<ITestGroupGeneratorAsync<Parameters, TestGroup, TestCase>> GetTestGroupGenerators(Parameters parameters)
    {
        var list = new HashSet<ITestGroupGeneratorAsync<Parameters, TestGroup, TestCase>>();

        if (parameters.Functions.Contains(SMAUGTFunction.Decapsulation))
        {
            list.Add(new TestGroupGeneratorDecapsulationVal());
        }

        if (parameters.Functions.Contains(SMAUGTFunction.Encapsulation))
        {
            list.Add(new TestGroupGeneratorEncapsulationAft());
        }

        if (parameters.Functions.Contains(SMAUGTFunction.EncapsulationKeyCheck))
        {
            list.Add(new TestGroupGeneratorEncapsulationKeyCheckVal());
        }

        if (parameters.Functions.Contains(SMAUGTFunction.DecapsulationKeyCheck))
        {
            list.Add(new TestGroupGeneratorDecapsulationKeyCheckVal());
        }

        return list;
    }
}
