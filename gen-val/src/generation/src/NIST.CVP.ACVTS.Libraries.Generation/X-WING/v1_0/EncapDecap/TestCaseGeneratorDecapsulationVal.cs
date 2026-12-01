using System;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING;
using NLog;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap
{
    public class TestCaseGeneratorDecapsulationVal : ITestCaseGeneratorAsync<TestGroup, TestCase>
    {
        private readonly IOracle _oracle;
    
        // Set up to use 5 of each possible disposition
        public int NumberOfTestCasesToGenerate => 15;

        public TestCaseGeneratorDecapsulationVal(IOracle oracle)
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

            var param = new XWINGDecapsulationParameters
            {
                Disposition = group.DecapsulationExpectationProvider.GetRandomReason(),
                EncapsulationKey = testCase.EncapsulationKey,
                DecapsulationKey = testCase.DecapsulationKey,
            };

            try
            {
                var result = await _oracle.GetXWINGDecapCaseAsync(param);
            
                testCase.Reason = param.Disposition; 
                testCase.SharedSecret = result.SharedSecret;
                testCase.Ciphertext = result.Ciphertext;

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
} 
