// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common.Helpers;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NLog;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestCaseGeneratorDecapsulationVal : ITestCaseGeneratorWithPrep<TestGroup, TestCase>
{
    private readonly IOracle _oracle;

    // One case per disposition loaded in the group's DecapsulationExpectationProvider
    public int NumberOfTestCasesToGenerate { get; private set; }

    /// <summary>
    /// Creates the generator
    /// </summary>
    /// <param name="oracle">The oracle that sends each case to an Orleans grain</param>
    public TestCaseGeneratorDecapsulationVal(IOracle oracle)
    {
        _oracle = oracle;
    }

    /// <summary>
    /// Sets the number of cases to the number of case types the group loaded
    /// </summary>
    /// <param name="group">The group</param>
    /// <param name="isSample">Whether the vector set is a sample</param>
    public GenerateResponse PrepareGenerator(TestGroup group, bool isSample)
    {
        NumberOfTestCasesToGenerate = group.DecapsulationExpectationProvider.ExpectationCount;
        return new GenerateResponse();
    }

    /// <summary>
    /// Generates a decapsulation case of the next disposition in the group: a key pair, a ciphertext and the expected k
    /// </summary>
    /// <param name="group">The group, which gives the parameter set and the case types</param>
    /// <param name="isSample">Whether the vector set is a sample</param>
    /// <param name="caseNo">Index of the case in the group</param>
    public async Task<TestCaseGenerateResponse<TestGroup, TestCase>> GenerateAsync(TestGroup group, bool isSample, int caseNo = -1)
    {
        var testCase = new TestCase();

        var keyParam = new SMAUGTKeyGenParameters
        {
            ParameterSet = group.ParameterSet
        };

        try
        {
            var keyResult = await _oracle.GetSMAUGTKeyCaseAsync(keyParam);

            testCase.EncapsulationKey = keyResult.EncapsulationKey;
            testCase.DecapsulationKey = keyResult.DecapsulationKey;
        }
        catch (Exception ex)
        {
            ThisLogger.Error(ex);
            return new TestCaseGenerateResponse<TestGroup, TestCase>($"Error generating key: {ex.Message}");
        }

        var param = new SMAUGTDecapsulationParameters
        {
            ParameterSet = group.ParameterSet,
            Disposition = group.DecapsulationExpectationProvider.GetRandomReason(),
            EncapsulationKey = testCase.EncapsulationKey,
            DecapsulationKey = testCase.DecapsulationKey,
        };

        try
        {
            var result = await _oracle.GetSMAUGTDecapCaseAsync(param);

            testCase.Reason = EnumHelpers.GetEnumDescriptionFromEnum(param.Disposition);
            testCase.SharedKey = result.SharedKey;
            testCase.Ciphertext = result.Ciphertext;
            // Replaced by the grain for the m' mismatch dispositions, otherwise the same as in param
            testCase.EncapsulationKey = result.EncapsulationKey;
            testCase.DecapsulationKey = result.DecapsulationKey;

            return new TestCaseGenerateResponse<TestGroup, TestCase>(testCase);
        }
        catch (Exception ex)
        {
            ThisLogger.Error(ex);
            return new TestCaseGenerateResponse<TestGroup, TestCase>($"Error generating case: {ex.Message}");
        }
    }

    private static ILogger ThisLogger => LogManager.GetCurrentClassLogger();
}
