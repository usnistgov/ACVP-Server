using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap.TestCaseExpectations;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap
{
    public class TestGroupGeneratorDecapsulationVal : ITestGroupGeneratorAsync<Parameters, TestGroup, TestCase>
    {
        public Task<List<TestGroup>> BuildTestGroupsAsync(Parameters parameters)
        {
            var testGroups = new List<TestGroup>();
            
            if (parameters.Functions.Contains(XWINGFunction.Decapsulation))
            {
                var testGroup = new TestGroup
                {
                    TestType = "VAL",
                    Function = XWINGFunction.Decapsulation,
                    DecapsulationExpectationProvider = new DecapsulationExpectationProvider()
                };

                testGroups.Add(testGroup);
            }
            
            return Task.FromResult(testGroups);
        }
    }
}
