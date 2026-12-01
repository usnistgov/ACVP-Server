using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.KeyGen
{
    [TestFixture, UnitTest]
    public class TestGroupGeneratorFactoryTests
    {
        private readonly TestGroupGeneratorFactory _subject = new();

        [Test]
        public void GetTestGroupGenerators_ReturnsFactoryContainingTestGroupGenerator()
        {
            var parameters = new Parameters();
            var generators = _subject.GetTestGroupGenerators(parameters);

            // The factory should contain exactly one generator – the concrete TestGroupGenerator
            Assert.That(generators, Has.Exactly(1).InstanceOf<TestGroupGenerator>());
        }
    }
}
