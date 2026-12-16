// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NLog;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestCaseGeneratorEncapsulationAft : ITestCaseGeneratorAsync<TestGroup, TestCase>
{
    private readonly IOracle _oracle;

    public int NumberOfTestCasesToGenerate => 25;

    /// <summary>
    /// Creates the generator
    /// </summary>
    /// <param name="oracle">The oracle that sends each case to an Orleans grain</param>
    public TestCaseGeneratorEncapsulationAft(IOracle oracle)
    {
        _oracle = oracle;
    }

    /// <summary>
    /// Generates an encapsulation case: a key pair, a random message m, and the expected c and k
    /// </summary>
    /// <param name="group">The group, which gives the parameter set</param>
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

        try
        {
            var encapParam = new SMAUGTEncapsulationParameters
            {
                ParameterSet = group.ParameterSet,
                EncapsulationKey = testCase.EncapsulationKey
            };

            var encapResult = await _oracle.GetSMAUGTEncapCaseAsync(encapParam);

            testCase.Ciphertext = encapResult.Ciphertext;
            testCase.SharedKey = encapResult.SharedKey;
            testCase.Mu = encapResult.Mu;
        }
        catch (Exception ex)
        {
            ThisLogger.Error(ex);
            return new TestCaseGenerateResponse<TestGroup, TestCase>($"Error encapsulating: {ex.Message}");
        }

        return new TestCaseGenerateResponse<TestGroup, TestCase>(testCase);
    }

    private static ILogger ThisLogger => LogManager.GetCurrentClassLogger();
}
