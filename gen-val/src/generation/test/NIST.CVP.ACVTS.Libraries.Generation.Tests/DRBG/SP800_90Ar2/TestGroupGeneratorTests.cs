using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;
using NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2;
using NIST.CVP.ACVTS.Libraries.Math.Domain;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.DRBG.SP800_90Ar2
{
    [TestFixture, UnitTest]
    public class TestGroupGeneratorTests
    {
        private TestGroupGenerator _subject;

        [SetUp]
        public void Setup()
        {
            _subject = new TestGroupGenerator();
        }

        [Test]
        public async Task ShouldCreateTwoGroupsWhenReseedImplementedIsTrueAndFalse()
        {
            var p = new Parameters
            {
                Reseed = [true, false],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                Mode = "SHAKE-256"
            };

            var groups = await _subject.BuildTestGroupsAsync(p);
            
            Assert.That(groups, Has.Count.EqualTo(2));
            Assert.That(groups[0].Reseed, Is.Not.EqualTo(groups[1].Reseed));
        }
        
        [Test]
        public async Task ShouldCreateTwoGroupsWhenReseedImplementedIsTrueOrFalse([Values(true, false)] bool reseed)
        {
            var p = new Parameters
            {
                Reseed = [reseed],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                Mode = "SHAKE-256"
            };

            var groups = await _subject.BuildTestGroupsAsync(p);
            
            Assert.That(groups, Has.Count.EqualTo(1));
            Assert.That(groups[0].Reseed, Is.EqualTo(reseed));
        }

        [Test]
        public async Task ShouldMapModeToXofCorrectly()
        {
            var p = new Parameters
            {
                Reseed = [true, false],
                Mode = "SHAKE-256",
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };

            var groups = await _subject.BuildTestGroupsAsync(p);
            Assert.That(groups[0].Xof, Is.EqualTo(XofFunction.SHAKE_256));
        }
    }
}
