using System.Collections.Generic;
using Newtonsoft.Json;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Math.Domain;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2
{
    public class TestGroup : ITestGroup<TestGroup, TestCase>
    {
        public int TestGroupId { get; set; }
        public string TestType { get; set; }

        [JsonIgnore]
        public XofFunction Xof { get; set; }
        
        [JsonIgnore]
        public bool Reseed { get; set; }
        
        [JsonIgnore]
        public MathDomain EntropyInputLength { get; set; }
        
        [JsonIgnore]
        public MathDomain PersonalizationStringLength { get; set; }

        [JsonIgnore]
        public MathDomain AdditionalInputLen { get; set; }

        [JsonIgnore]
        public MathDomain ReturnedBitsLen { get; set; }
        
        public List<TestCase> Tests { get; set; } = [];
    }
}
