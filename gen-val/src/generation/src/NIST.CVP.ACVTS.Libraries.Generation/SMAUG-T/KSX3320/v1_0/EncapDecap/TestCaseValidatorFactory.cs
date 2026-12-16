// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestCaseValidatorFactory : ITestCaseValidatorFactoryAsync<TestVectorSet, TestGroup, TestCase>
{
    /// <summary>
    /// One validator for each case of the vector set, chosen by the group's function
    /// </summary>
    /// <param name="testVectorSet">The expected results</param>
    public List<ITestCaseValidatorAsync<TestGroup, TestCase>> GetValidators(TestVectorSet testVectorSet)
    {
        var list = new List<ITestCaseValidatorAsync<TestGroup, TestCase>>();

        foreach (var group in testVectorSet.TestGroups)
        {
            foreach (var test in group.Tests)
            {
                list.Add(group.Function switch
                {
                    SMAUGTFunction.Encapsulation => new TestCaseValidatorEncapsulationAft(test),
                    SMAUGTFunction.Decapsulation => new TestCaseValidatorDecapsulationVal(test),
                    SMAUGTFunction.EncapsulationKeyCheck => new TestCaseValidatorKeyCheck(test),
                    SMAUGTFunction.DecapsulationKeyCheck => new TestCaseValidatorKeyCheck(test),

                    _ => throw new ArgumentOutOfRangeException()
                });
            }
        }

        return list;
    }
}
