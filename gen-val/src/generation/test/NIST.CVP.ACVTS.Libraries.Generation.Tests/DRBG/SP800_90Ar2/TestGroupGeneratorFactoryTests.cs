using System.Linq;
using NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.DRBG.SP800_90Ar2
{
    [TestFixture, UnitTest]
    public class TestGroupGeneratorFactoryTests
    {
        private TestGroupGeneratorFactory _subject;

        [SetUp]
        public void Setup()
        {
            _subject = new TestGroupGeneratorFactory();
        }

        [Test]
        public void ShouldReturnExactlyOneGenerator()
        {
            var result = _subject.GetTestGroupGenerators(new Parameters()).ToArray();
            Assert.Multiple(() =>
            {
                Assert.That(result, Has.Length.EqualTo(1));
                Assert.That(result.First(), Is.InstanceOf<TestGroupGenerator>());
            });
        }
    }
}
