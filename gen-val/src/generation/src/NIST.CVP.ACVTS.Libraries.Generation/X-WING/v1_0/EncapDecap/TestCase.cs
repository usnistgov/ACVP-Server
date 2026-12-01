using Newtonsoft.Json;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap
{
    public class TestCase : ITestCase<TestGroup, TestCase>
    {
        public int TestCaseId { get; set; }
        public TestGroup ParentGroup { get; set; }
        public bool? TestPassed { get; set; }
        public bool Deferred { get; }
    
        [JsonProperty(PropertyName = "pk")]
        public BitString EncapsulationKey { get; set;}

        [JsonProperty(PropertyName = "dk")]
        public BitString DecapsulationKey { get; set; }
    
        [JsonProperty(PropertyName = "ct")]
        public BitString Ciphertext { get; set; }

        [JsonProperty(PropertyName = "ss")] 
        public BitString SharedSecret { get; set; }
        
        [JsonProperty(PropertyName = "eseed" )]
        public BitString Eseed { get; set; }
        
        public XWINGDecapsulationDisposition Reason { get; set; } 
    }
}
