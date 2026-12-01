using NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.DRBG.SP800_90Ar2
{
    [TestFixture, UnitTest]
    public class TestCaseGeneratorFactoryTests
    {
        [Test]
        public void ShouldReturnTestCaseGenerator()
        {
            var factory = new TestCaseGeneratorFactory(null);
            var group = new TestGroup { Reseed = true };
            var generator = factory.GetCaseGenerator(group);
            Assert.That(generator, Is.InstanceOf<TestCaseGenerator>());
        }
    }
}
