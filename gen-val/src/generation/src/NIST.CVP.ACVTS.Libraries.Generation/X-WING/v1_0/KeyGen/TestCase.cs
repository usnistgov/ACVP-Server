using Newtonsoft.Json;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen
{
    public class TestCase : ITestCase<TestGroup, TestCase>
    {
        public int TestCaseId { get; set; }
        public TestGroup ParentGroup { get; set; }
        public bool? TestPassed { get; }
        public bool Deferred { get; }

        [JsonProperty(PropertyName = "pk")]
        public BitString EncapsulationKey { get; set; }
    
        [JsonProperty(PropertyName = "dk")]
        public BitString DecapsulationKey { get; set; }
        
        [JsonProperty(PropertyName = "seed")]
        public BitString SkSeed { get; set; } 
    }
}
