using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap
{
    public class TestGroupGeneratorEncapsulationAft : ITestGroupGeneratorAsync<Parameters, TestGroup, TestCase>
    {
        public Task<List<TestGroup>> BuildTestGroupsAsync(Parameters parameters)
        {
            var testGroups = new List<TestGroup>();
            
            if (parameters.Functions.Contains(XWINGFunction.Encapsulation))
            {
                testGroups.Add(new TestGroup
                {
                    TestType = "AFT",
                    Function = XWINGFunction.Encapsulation,
                });
            }
            
            return Task.FromResult(testGroups);
        }
    }
}
