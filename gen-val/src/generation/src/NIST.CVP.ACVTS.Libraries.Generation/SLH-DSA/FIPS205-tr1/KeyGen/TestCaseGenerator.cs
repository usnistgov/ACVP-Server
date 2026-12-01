using System;
using System.Linq;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SLH_DSA;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SLH_DSA;
using NLog;

namespace NIST.CVP.ACVTS.Libraries.Generation.SLH_DSA.FIPS205_tr1.KeyGen;

public class TestCaseGenerator : ITestCaseGeneratorWithPrep<TestGroup, TestCase>
{
    private readonly IOracle _oracle;

    public int NumberOfTestCasesToGenerate { get; private set; } = 10;

    public TestCaseGenerator(IOracle oracle)
    {
        _oracle = oracle;
    }

    public GenerateResponse PrepareGenerator(TestGroup group, bool isSample)
    {
        // The parameter sets defined in SP800-230 take 30-50 minutes to generate (vs a few seconds for FIPS 205). Only
        // generate 5 test cases for the SP800-230 parameter sets.
        if (Sp800_230ParameterSets.SP800_230_PARAMETER_SETS.Contains(group.ParameterSet))
        {
            NumberOfTestCasesToGenerate = 5;
        }

        return new GenerateResponse();
    }

    public async Task<TestCaseGenerateResponse<TestGroup, TestCase>> GenerateAsync(TestGroup group, bool isSample, int caseNo = -1)
    {
        var param = new SLHDSAKeyGenParameters { SlhdsaParameterSet = group.ParameterSet };

        try
        {
            var result = await _oracle.GetSLHDSAKeyCaseAsync(param);

            return new TestCaseGenerateResponse<TestGroup, TestCase>(new TestCase
            {
                SKSeed = result.SKSeed,
                SKPrf = result.SKPrf,
                PKSeed = result.PKSeed,
                PrivateKey = result.PrivateKey,
                PublicKey = result.PublicKey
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
