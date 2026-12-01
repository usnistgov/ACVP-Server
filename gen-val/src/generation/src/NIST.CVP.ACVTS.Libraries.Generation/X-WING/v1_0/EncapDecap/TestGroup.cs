using System.Collections.Generic;
using Newtonsoft.Json;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap.TestCaseExpectations;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap
{
    public class TestGroup : ITestGroup<TestGroup, TestCase>
    {
        public int TestGroupId { get; set; }
        public string TestType { get; set; }
        
        public XWINGFunction Function { get; set; }
        
        public List<TestCase> Tests { get; set; } = [];
        
        [JsonIgnore]
        public DecapsulationExpectationProvider DecapsulationExpectationProvider { get; init; }
    } 
}
