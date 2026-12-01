using System;
using System.Collections.Generic;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap
{
    public class TestCaseValidatorFactory : ITestCaseValidatorFactoryAsync<TestVectorSet, TestGroup, TestCase>
    {
        public List<ITestCaseValidatorAsync<TestGroup, TestCase>> GetValidators(TestVectorSet testVectorSet)
        {
            var list = new List<ITestCaseValidatorAsync<TestGroup, TestCase>>();

            foreach (var group in testVectorSet.TestGroups.Select(g => g))
            {
                foreach (var test in group.Tests.Select(t => t))
                {
                    list.Add(group.Function switch
                    {
                        XWINGFunction.Encapsulation => new TestCaseValidatorEncapsulationAft(test),
                        XWINGFunction.Decapsulation => new TestCaseValidatorDecapsulationVal(test),
                    
                        _ => throw new ArgumentOutOfRangeException()
                    });
                }
            }

            return list;
        }
    }
}
