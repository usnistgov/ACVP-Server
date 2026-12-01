using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap.TestCaseExpectations;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.EncapDecap
{
    [TestFixture, UnitTest]
    public class TestGroupGeneratorDecapsulationValTests
    {
        private readonly TestGroupGeneratorDecapsulationVal _subject = new();

        private Parameters CreateParams(bool includeDecapsulation)
        {
            return new Parameters
            {
                Functions = includeDecapsulation ? [XWINGFunction.Decapsulation] : []
            };
        }

        [Test]
        public async Task BuildTestGroupsAsync_WhenDecapsulationRequested_ReturnsOneGroup()
        {
            var parameters = CreateParams(includeDecapsulation: true);
            var groups = await _subject.BuildTestGroupsAsync(parameters);

            Assert.Multiple(() =>
            {
                Assert.That(groups, Has.Count.EqualTo(1), "Exactly one group should be created");
                Assert.That(groups[0].Function, Is.EqualTo(XWINGFunction.Decapsulation), nameof(TestGroup.Function));
                Assert.That(groups[0].TestType, Is.EqualTo("VAL"), nameof(TestGroup.TestType));
                Assert.That(groups[0].DecapsulationExpectationProvider, Is.Not.Null, nameof(TestGroup.DecapsulationExpectationProvider));
                
                // The provider should be of the expected concrete type
                Assert.That(groups[0].DecapsulationExpectationProvider, Is.InstanceOf<DecapsulationExpectationProvider>());
            });
        }

        [Test]
        public async Task BuildTestGroupsAsync_WhenDecapsulationNotRequested_ReturnsEmpty()
        {
            var parameters = CreateParams(includeDecapsulation: false);
            var groups = await _subject.BuildTestGroupsAsync(parameters);
            Assert.That(groups, Is.Empty);
        }

        [Test]
        public async Task BuildTestGroupsAsync_WithBothFunctions_CreatesOnlyDecapsulationGroup()
        {
            var parameters = new Parameters
            {
                Functions = [XWINGFunction.Encapsulation, XWINGFunction.Decapsulation]
            };

            var groups = await _subject.BuildTestGroupsAsync(parameters);
            
            Assert.That(groups, Has.Count.EqualTo(1));
            Assert.That(groups[0].Function, Is.EqualTo(XWINGFunction.Decapsulation));
        }
    }
}
