using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;
using NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Domain;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.DRBG.SP800_90Ar2
{
    public static class TestDataMother
    {
        public static TestVectorSet GetTestGroups(int groups = 1)
        {
            var tvs = new TestVectorSet { TestGroups = [] };

            for (int i = 0; i < groups; i++)
            {
                var tg = new TestGroup
                {
                    TestGroupId = i + 1,
                    TestType = "AFT",
                    Xof = XofFunction.SHAKE_256,
                    Reseed = true,
                    EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                    PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                    AdditionalInputLen = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                    ReturnedBitsLen = new MathDomain().AddSegment(new ValueDomainSegment(256))
                };

                var tc = new TestCase
                {
                    TestCaseId = 1,
                    EntropyInput = new BitString("AA"),
                    PersonalizationString = new BitString("BB"),
                    OtherInput =
                    [
                        new OtherInput { AdditionalInput = new BitString("CC"), EntropyInput = new BitString("DD"), IntendedUse = "test" }
                    ],
                    ReturnedBits = new BitString("EE"),
                    ParentGroup = tg
                };

                tg.Tests = [tc];
                tvs.TestGroups.Add(tg);
            }

            return tvs;
        }
    }
}
