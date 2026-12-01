using System;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING;
using NLog;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap
{
    public class TestCaseGeneratorEncapsulationAft : ITestCaseGeneratorAsync<TestGroup, TestCase>
    {
        private readonly IOracle _oracle;
        public int NumberOfTestCasesToGenerate => 25;

        public TestCaseGeneratorEncapsulationAft(IOracle oracle)
        {
            _oracle = oracle;
        }

        public async Task<TestCaseGenerateResponse<TestGroup, TestCase>> GenerateAsync(TestGroup group, bool isSample, int caseNo = -1)
        {
            var testCase = new TestCase();

            // There are no parameters, but just in case some are added later
            var keyParam = new XWINGKeyGenParameters();

            try
            {
                var keyResult = await _oracle.GetXWINGKeyCaseAsync(keyParam);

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
                var encapParam = new XWINGEncapsulationParameters
                {
                    EncapsulationKey = testCase.EncapsulationKey
                };

                var encapResult = await _oracle.GetXWINGEncapCaseAsync(encapParam);

                testCase.Ciphertext = encapResult.Ciphertext;
                testCase.SharedSecret = encapResult.SharedSecret;
                testCase.Eseed = encapResult.Eseed;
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
}
