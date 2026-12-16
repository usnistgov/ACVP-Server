// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap.TestCaseExpectations;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestGroupGeneratorDecapsulationKeyCheckVal : ITestGroupGeneratorAsync<Parameters, TestGroup, TestCase>
{
    /// <summary>
    /// One decapsulation key check VAL group for each registered parameter set, with its case types loaded
    /// </summary>
    /// <param name="parameters">The registration</param>
    public Task<List<TestGroup>> BuildTestGroupsAsync(Parameters parameters)
    {
        var testGroups = new List<TestGroup>();

        foreach (var parameterSet in parameters.ParameterSets.Distinct())
        {
            testGroups.Add(new TestGroup
            {
                TestType = "VAL",
                Function = SMAUGTFunction.DecapsulationKeyCheck,
                ParameterSet = parameterSet,
                DecapsulationKeyExpectationProvider = new DecapsulationKeyExpectationProvider()
            });
        }

        return Task.FromResult(testGroups);
    }
}
