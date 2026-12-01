using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;
using NLog;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2
{
    public class TestCaseGenerator : ITestCaseGeneratorWithPrep<TestGroup, TestCase>
    {
        public int NumberOfTestCasesToGenerate => 15;
        
        private readonly IOracle _oracle;
        private ShuffleQueue<int> _entropyInputLengths;
        private ShuffleQueue<int> _persoStringLengths;
        private ShuffleQueue<int> _additionalInputLengths;
        private ShuffleQueue<int> _outputLengths;
        
        public TestCaseGenerator(IOracle oracle)
        {
            _oracle = oracle;
        }
        
        public GenerateResponse PrepareGenerator(TestGroup group, bool isSample)
        {
            var entropyInputList = new List<int>();
            entropyInputList.AddRange(group.EntropyInputLength.GetDomainMinMaxAsEnumerable());
            entropyInputList.AddRange(group.EntropyInputLength.GetRandomValues(_ => true, NumberOfTestCasesToGenerate - 2));
            _entropyInputLengths = new ShuffleQueue<int>(entropyInputList);
            
            var persoStringList = new List<int>();
            persoStringList.AddRange(group.PersonalizationStringLength.GetDomainMinMaxAsEnumerable());
            persoStringList.AddRange(group.PersonalizationStringLength.GetRandomValues(_ => true, NumberOfTestCasesToGenerate - 2));
            _persoStringLengths = new ShuffleQueue<int>(persoStringList);
            
            var additionalInputList = new List<int>();
            additionalInputList.AddRange(group.AdditionalInputLen.GetDomainMinMaxAsEnumerable());
            additionalInputList.AddRange(group.AdditionalInputLen.GetRandomValues(_ => true, NumberOfTestCasesToGenerate - 2));
            _additionalInputLengths = new ShuffleQueue<int>(additionalInputList);
            
            // Different boundaries to catch all orientations of output length from the underlying Xof without looking it up
            var outputList = new List<int>();
            outputList.AddRange(group.ReturnedBitsLen.GetDomainMinMaxAsEnumerable());
            outputList.AddRange(group.ReturnedBitsLen.GetRandomValues(l => l is < 128, 3));
            outputList.AddRange(group.ReturnedBitsLen.GetRandomValues(l => l is >= 128 and < 256, 3));
            outputList.AddRange(group.ReturnedBitsLen.GetRandomValues(l => l is >= 256 and < 512, 3));
            outputList.AddRange(group.ReturnedBitsLen.GetRandomValues(l => l is >= 512 and < 1024, 3));
            outputList.AddRange(group.ReturnedBitsLen.GetRandomValues(l => l is >= 1024, 1));
            _outputLengths = new ShuffleQueue<int>(outputList);

            return new GenerateResponse();
        }
        
        public async Task<TestCaseGenerateResponse<TestGroup, TestCase>> GenerateAsync(TestGroup group, bool isSample, int caseNo = 0)
        {
            try
            {
                var param = new DrbgParameters
                {
                    Xof = group.Xof,
                    ReseedImplemented = group.Reseed,
                    EntropyInputLen = _entropyInputLengths.Pop(),
                    AdditionalInputLen = _additionalInputLengths.Pop(),
                    PersoStringLen = _persoStringLengths.Pop(),
                    ReturnedBitsLen = _outputLengths.Pop()
                };
                
                var oracleResult = await _oracle.GetXofDrbgCaseAsync(param);

                var testCase = new TestCase
                {
                    EntropyInput = oracleResult.EntropyInput,
                    PersonalizationString = oracleResult.PersoString,
                    OtherInput = oracleResult.OtherInput,
                    ReturnedBits = oracleResult.ReturnedBits,
                    OutputLength = param.ReturnedBitsLen
                };

                return new TestCaseGenerateResponse<TestGroup, TestCase>(testCase);
            }
            catch (Exception ex)
            {
                ThisLogger.Error(ex);
                return new TestCaseGenerateResponse<TestGroup, TestCase>("Failed to generate. " + ex.Message);
            }
        }
        
        private static ILogger ThisLogger => LogManager.GetCurrentClassLogger();
    }
}
