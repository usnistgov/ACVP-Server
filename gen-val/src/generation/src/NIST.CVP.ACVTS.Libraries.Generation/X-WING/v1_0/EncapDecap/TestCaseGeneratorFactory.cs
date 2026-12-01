using System;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap
{
    public class TestCaseGeneratorFactory : ITestCaseGeneratorFactoryAsync<TestGroup, TestCase>
    {
        private readonly IOracle _oracle;

        public TestCaseGeneratorFactory(IOracle oracle)
        {
            _oracle = oracle;
        }

        public ITestCaseGeneratorAsync<TestGroup, TestCase> GetCaseGenerator(TestGroup testGroup)
        {
            return testGroup.Function switch
            {
                XWINGFunction.Encapsulation => new TestCaseGeneratorEncapsulationAft(_oracle),
                XWINGFunction.Decapsulation => new TestCaseGeneratorDecapsulationVal(_oracle),
             
                _ => throw new ArgumentException("Invalid test type")
            };
        }
    }
} 
