using System.Collections.Generic;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.KeyGen
{
    [TestFixture, UnitTest]
    public class TestGroupGeneratorTests
    {
        private readonly TestGroupGenerator _subject = new();

        [Test]
        public async Task BuildTestGroupsAsync_Always_ReturnsSingleAftGroup()
        {
            var parameters = new Parameters(); // content irrelevant for this generator
            List<TestGroup> groups = await _subject.BuildTestGroupsAsync(parameters);

            Assert.Multiple(() =>
            {
                Assert.That(groups, Has.Count.EqualTo(1), "KeyGen always produces exactly one group");
                Assert.That(groups[0].TestType, Is.EqualTo("AFT"), nameof(TestGroup.TestType));
                Assert.That(groups[0].Tests, Is.Empty, nameof(TestGroup.Tests));
            });
        }
    }
}
