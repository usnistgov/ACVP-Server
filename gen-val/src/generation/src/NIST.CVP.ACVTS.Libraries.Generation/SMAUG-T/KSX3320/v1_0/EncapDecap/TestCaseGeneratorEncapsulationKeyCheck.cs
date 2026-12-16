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
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NLog;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestCaseGeneratorEncapsulationKeyCheck : ITestCaseGeneratorAsync<TestGroup, TestCase>
{
    private readonly IOracle _oracle;

    public int NumberOfTestCasesToGenerate => 10;

    /// <summary>
    /// Creates the generator
    /// </summary>
    /// <param name="oracle">The oracle that sends each case to an Orleans grain</param>
    public TestCaseGeneratorEncapsulationKeyCheck(IOracle oracle)
    {
        _oracle = oracle;
    }

    /// <summary>
    /// Generates an encapsulation key check case of the next disposition in the group, with a shorter or longer ek for a wrong length
    /// </summary>
    /// <param name="group">The group, which gives the parameter set and the case types</param>
    /// <param name="isSample">Whether the vector set is a sample</param>
    /// <param name="caseNo">Index of the case in the group</param>
    public async Task<TestCaseGenerateResponse<TestGroup, TestCase>> GenerateAsync(TestGroup group, bool isSample, int caseNo = -1)
    {
        var provider = group.EncapsulationKeyExpectationProvider;
        var disposition = provider.GetRandomReason();

        var keyParam = new SMAUGTKeyGenParameters
        {
            ParameterSet = group.ParameterSet,
            EncapDisposition = disposition,
            WrongLengthIsLonger = disposition == SMAUGTEncapsulationKeyDisposition.WrongLength && provider.WrongLengthDirections.GetNextIsLonger()
        };

        try
        {
            var keyResult = await _oracle.GetSMAUGTEncapKeyCheckCaseAsync(keyParam);

            var testCase = new TestCase
            {
                EncapsulationKey = keyResult.EncapsulationKey,
                DecapsulationKey = keyResult.DecapsulationKey,
                Reason = EnumHelpers.GetEnumDescriptionFromEnum(keyParam.EncapDisposition),
                TestPassed = keyParam.EncapDisposition == SMAUGTEncapsulationKeyDisposition.None
            };

            return new TestCaseGenerateResponse<TestGroup, TestCase>(testCase);
        }
        catch (Exception ex)
        {
            ThisLogger.Error(ex);
            return new TestCaseGenerateResponse<TestGroup, TestCase>($"Error generating key: {ex.Message}");
        }
    }

    private static ILogger ThisLogger => LogManager.GetCurrentClassLogger();
}
