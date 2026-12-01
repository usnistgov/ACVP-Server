using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen;
using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.KeyGen
{
    public static class TestDataMother
    {
        public static TestVectorSet GetTestVectorSet()
        {
            var tg = new TestGroup
            {
                TestGroupId = 1,
                TestType    = "AFT",
                ParameterSet = "XWING-128",
                Tests = []
            };

            var tc = new TestCase
            {
                TestCaseId = 10,
                ParentGroup = tg,
                SkSeed           = new BitString([0x01, 0x02]),
                EncapsulationKey = new BitString([0xAA]),
                DecapsulationKey = new BitString([0xBB])
            };

            tg.Tests.Add(tc);

            return new TestVectorSet
            {
                VectorSetId = 100,
                TestGroups = [tg]
            };
        }

        // Helper for the validator‑factory test: two groups, each with two test cases.
        public static TestVectorSet GetTestVectorSetWithTwoGroupsAndTwoTests()
        {
            var groups = new List<TestGroup>();

            for (int g = 0; g < 2; g++)
            {
                var tg = new TestGroup
                {
                    TestGroupId = g + 1,
                    TestType    = "AFT",
                    ParameterSet = "XWING-128",
                    Tests = []
                };

                for (int t = 0; t < 2; t++)
                {
                    var tc = new TestCase
                    {
                        TestCaseId = (g * 2) + t + 1,
                        ParentGroup = tg,
                        SkSeed           = new BitString([0x01, 0x02]),
                        EncapsulationKey = new BitString([0xAA]),
                        DecapsulationKey = new BitString([0xBB])
                    };
                    tg.Tests.Add(tc);
                }

                groups.Add(tg);
            }

            return new TestVectorSet
            {
                VectorSetId = 200,
                TestGroups = groups
            };
        }
    }
}
