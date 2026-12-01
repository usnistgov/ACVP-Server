using System.Linq;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.KeyGen
{
    [TestFixture, UnitTest]
    public class TestCaseValidatorFactoryTests
    {
        private readonly TestCaseValidatorFactory _subject = new();

        [Test]
        public void GetValidators_ReturnsOneValidatorPerTestCase()
        {
            // Build a tiny vector set with two groups each containing two tests
            var tvs = TestDataMother.GetTestVectorSetWithTwoGroupsAndTwoTests();

            var validators = _subject.GetValidators(tvs);

            // Expect 4 validators = 2 groups * 2 tests
            Assert.That(validators, Has.Count.EqualTo(4));

            // Verify each validator targets the correct TestCaseId
            var expectedIds = tvs.TestGroups.SelectMany(g => g.Tests).Select(t => t.TestCaseId).OrderBy(i => i).ToArray();
            var actualIds   = validators.Select(v => v.TestCaseId).OrderBy(i => i).ToArray();

            Assert.That(actualIds, Is.EqualTo(expectedIds));
        }
    }
}
