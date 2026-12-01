using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.EncapDecap
{
    public static class TestDataMother
    {
        public static TestVectorSet GetTestVectorSet(bool includeEncap = false, bool includeDecap = false)
        {
            var tvs = new TestVectorSet
            {
                VectorSetId = 1,
                Algorithm   = "X-WING",
                Mode        = "encapDecap",
                Revision    = "1.0",
                IsSample    = true,
                TestGroups  = []
            };

            if (includeEncap)
            {
                var encapGroup = new TestGroup
                {
                    TestGroupId = 10,
                    TestType    = "AFT",
                    Function    = XWINGFunction.Encapsulation,
                    Tests       = []
                };

                var encapTest = new TestCase
                {
                    TestCaseId = 100,
                    ParentGroup = encapGroup,
                    EncapsulationKey = new BitString([0x01, 0x02]),
                    Ciphertext = new BitString([0xAA]),
                    SharedSecret = new BitString([0xBB]),
                    Eseed = new BitString([0xCC])
                };

                encapGroup.Tests.Add(encapTest);
                tvs.TestGroups.Add(encapGroup);
            }

            if (includeDecap)
            {
                var decapGroup = new TestGroup
                {
                    TestGroupId = 20,
                    TestType    = "VAL",
                    Function    = XWINGFunction.Decapsulation,
                    Tests       = []
                };

                var decapTest = new TestCase
                {
                    TestCaseId = 200,
                    ParentGroup = decapGroup,
                    DecapsulationKey = new BitString([0x07, 0x08]),
                    Ciphertext = new BitString([0xDD]),
                    SharedSecret = new BitString([0xEE]),
                    Reason = XWINGDecapsulationDisposition.None
                };
                
                decapGroup.Tests.Add(decapTest);
                tvs.TestGroups.Add(decapGroup);
            }

            return tvs;
        }
    }
}
