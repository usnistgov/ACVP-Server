using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.EncapDecap
{
    [TestFixture, UnitTest]
    public class TestGroupGeneratorEncapsulationAftTests
    {
        private readonly TestGroupGeneratorEncapsulationAft _subject = new();

        private Parameters CreateParams(bool includeEncapsulation)
        {
            return new Parameters
            {
                Functions = includeEncapsulation ? [XWINGFunction.Encapsulation] : []
            };
        }

        [Test]
        public async Task BuildTestGroupsAsync_WhenEncapsulationRequested_ReturnsOneGroup()
        {
            var parameters = CreateParams(includeEncapsulation: true);
            var groups = await _subject.BuildTestGroupsAsync(parameters);

            Assert.Multiple(() =>
            {
                Assert.That(groups, Has.Count.EqualTo(1), "Exactly one group should be created");
                Assert.That(groups[0].Function, Is.EqualTo(XWINGFunction.Encapsulation), nameof(TestGroup.Function));
                Assert.That(groups[0].TestType, Is.EqualTo("AFT"), nameof(TestGroup.TestType));
                Assert.That(groups[0].DecapsulationExpectationProvider, Is.Null, nameof(TestGroup.DecapsulationExpectationProvider));
            });
        }

        [Test]
        public async Task BuildTestGroupsAsync_WhenEncapsulationNotRequested_ReturnsEmpty()
        {
            var parameters = CreateParams(includeEncapsulation: false);
            var groups = await _subject.BuildTestGroupsAsync(parameters);
            Assert.That(groups, Is.Empty);
        }

        [Test]
        public async Task BuildTestGroupsAsync_WithAdditionalUnusedFunctions_IgnoresThem()
        {
            var parameters = new Parameters
            {
                Functions = [XWINGFunction.Encapsulation, XWINGFunction.Decapsulation]
            };

            var groups = await _subject.BuildTestGroupsAsync(parameters);

            Assert.That(groups, Has.Count.EqualTo(1));
            Assert.That(groups[0].Function, Is.EqualTo(XWINGFunction.Encapsulation));
        }
    }
}
