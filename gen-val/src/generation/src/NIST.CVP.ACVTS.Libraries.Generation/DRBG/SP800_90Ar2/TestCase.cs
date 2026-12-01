using System.Collections.Generic;
using Newtonsoft.Json;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2
{
    public class TestCase : ITestCase<TestGroup, TestCase>
    {
        public int TestCaseId { get; set; }
        
        [JsonIgnore]
        public bool? TestPassed => true;
        
        [JsonIgnore]
        public bool Deferred => false;
        
        public TestGroup ParentGroup { get; set; }
        
        [JsonProperty(PropertyName = "entropyInput")]
        public BitString EntropyInput { get; set; }
        
        [JsonProperty(PropertyName = "persoString")]
        public BitString PersonalizationString { get; set; }
        
        [JsonProperty(PropertyName = "otherInput")]
        public List<OtherInput> OtherInput { get; set; } = [];
        
        [JsonProperty(PropertyName = "outputLength")]
        public int OutputLength { get; set; }
        
        [JsonProperty(PropertyName = "returnedBits")]
        public BitString ReturnedBits { get; set; }
    }
}
