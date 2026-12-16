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

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.KeyGen;

public class TestCaseGenerator : ITestCaseGeneratorAsync<TestGroup, TestCase>
{
    private readonly IOracle _oracle;

    // Rejection sampling happens only in HWT. Per key generation, two or more rejections in one HWT call occur with
    // probability 4.04% / 5.99% / 7.91% (k = 2 / 3 / 4), so 112 / 75 / 56 random cases cover that path with
    // probability 99%. Every group uses 112 cases, and the first case is drawn until it takes that path, so the path
    // is always covered. An HWT failure (ExpandS retry, 2^-334.6 per HWT call) is out of reach and is tested in the crypto
    // unit tests instead. Each case records its rejections in the internal projection.
    public int NumberOfTestCasesToGenerate => 112;

    private const int FirstCaseMinHwtRejectionsInOneCall = 2;

    /// <summary>
    /// Creates the generator
    /// </summary>
    /// <param name="oracle">The oracle that sends each case to an Orleans grain</param>
    public TestCaseGenerator(IOracle oracle)
    {
        _oracle = oracle;
    }

    /// <summary>
    /// Generates one keyGen case: the seeds and the key pair they give. The first case of a group asks for a key
    /// with at least two rejections in one HWT call
    /// </summary>
    /// <param name="group">The group, which gives the parameter set</param>
    /// <param name="isSample">Whether the vector set is a sample</param>
    /// <param name="caseNo">Index of the case in the group</param>
    public async Task<TestCaseGenerateResponse<TestGroup, TestCase>> GenerateAsync(TestGroup group, bool isSample, int caseNo = -1)
    {
        var param = new SMAUGTKeyGenParameters
        {
            ParameterSet = group.ParameterSet,
            MinHwtRejectionsInOneCall = caseNo == 0 ? FirstCaseMinHwtRejectionsInOneCall : 0
        };

        try
        {
            var result = await _oracle.GetSMAUGTKeyCaseAsync(param);

            return new TestCaseGenerateResponse<TestGroup, TestCase>(new TestCase
            {
                SeedD = result.SeedD,
                Seed = result.Seed,
                EncapsulationKey = result.EncapsulationKey,
                DecapsulationKey = result.DecapsulationKey,
                HwtRejections = result.HwtRejections
            });
        }
        catch (Exception ex)
        {
            ThisLogger.Error(ex);
            return new TestCaseGenerateResponse<TestGroup, TestCase>($"Error generating key: {ex.Message}");
        }
    }

    private static ILogger ThisLogger => LogManager.GetCurrentClassLogger();
}
