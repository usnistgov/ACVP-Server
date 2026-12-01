using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2
{
    public class TestVectorSet : ITestVectorSet<TestGroup, TestCase>
    {
        public int VectorSetId { get; set; }
        public string Algorithm { get; set; } = "xofDRBG";
        public string Mode { get; set; }
        public string Revision { get; set; } = "SP800-90Ar2";
        public bool IsSample { get; set; }
        public List<TestGroup> TestGroups { get; set; } = [];
    }
}
