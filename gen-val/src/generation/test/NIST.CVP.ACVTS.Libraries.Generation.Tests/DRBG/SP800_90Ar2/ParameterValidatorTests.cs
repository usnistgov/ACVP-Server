using NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2;
using NIST.CVP.ACVTS.Libraries.Math.Domain;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.DRBG.SP800_90Ar2
{
    [TestFixture, UnitTest]
    public class ParameterValidatorTests
    {
        private ParameterValidator _subject;

        [SetUp]
        public void Setup()
        {
            _subject = new ParameterValidator();
        }
        
        [Test]
        public void ShouldValidateValidParameters()
        {
            var p = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };

            var result = _subject.Validate(p);
            Assert.That(result.Success, Is.True, result.ErrorMessage);
        }
        
        #region EntropyInput
        [Test]
        public void ShouldRejectMissingEntropyInputLength()
        {
            var p = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = null,
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };

            var result = _subject.Validate(p);
            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void ShouldRejectEntropyInputLengthOutsideAllowedRange()
        {
            // Below minimum
            var low = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(ParameterValidator.MIN_SEED_LENGTH - 1)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var resultLow = _subject.Validate(low);
            Assert.That(resultLow.Success, Is.False);

            // Above maximum
            var high = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(ParameterValidator.MAX_SEED_LENGTH + 1)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var resultHigh = _subject.Validate(high);
            Assert.That(resultHigh.Success, Is.False);
            
            // Not a multiple of MOD_SEED_LENGTH (8)
            var notMultiple = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(129)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var resultNotMultiple = _subject.Validate(notMultiple);
            Assert.That(resultNotMultiple.Success, Is.False);
        }
        #endregion
        
        #region AdditionalInput
        [Test]
        public void ShouldRejectMissingAdditionalInputLength()
        {
            var p = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = null,
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var result = _subject.Validate(p);
            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void ShouldRejectAdditionalInputLengthOutsideRangeOrNotMultiple()
        {
            // Below minimum (negative)
            var neg = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(-1)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var resultNeg = _subject.Validate(neg);
            Assert.That(resultNeg.Success, Is.False);

            // Above maximum
            var over = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(ParameterValidator.MAX_ADD_LENGTH + 8)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var resultOver = _subject.Validate(over);
            Assert.That(resultOver.Success, Is.False);

            // Not a multiple of MOD_ADD_LENGTH (8)
            var notMultiple = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(5)), // 5 % 8 != 0
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var resultNotMultiple = _subject.Validate(notMultiple);
            Assert.That(resultNotMultiple.Success, Is.False);
        }
        #endregion

        #region PersonalizationString
        [Test]
        public void ShouldRejectMissingPersonalizationStringLength()
        {
            var p = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = null,
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var result = _subject.Validate(p);
            Assert.That(result.Success, Is.False);
        }
        
        [Test]
        public void ShouldRejectPersonalizationStringLengthOutsideRangeOrNotMultiple()
        {
            // Below minimum (negative)
            var low = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(-1)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var resultLow = _subject.Validate(low);
            Assert.That(resultLow.Success, Is.False);

            // Above maximum
            var high = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(ParameterValidator.MAX_PER_LENGTH + 8)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var resultHigh = _subject.Validate(high);
            Assert.That(resultHigh.Success, Is.False);

            // Not a multiple of MOD_PER_LENGTH (8)
            var notMultiple = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(7)), // 7 % 8 != 0
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256))
            };
            
            var resultNotMultiple = _subject.Validate(notMultiple);
            Assert.That(resultNotMultiple.Success, Is.False);
        }
        #endregion
        
        #region ReturnedBits
        [Test]
        public void ShouldRejectMissingReturnedBitsLength()
        {
            var p = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = null
            };
            
            var result = _subject.Validate(p);
            Assert.That(result.Success, Is.False);
        }
        
        [Test]
        public void ShouldRejectReturnedBitsLengthOutsideAllowedRange()
        {
            // Below minimum (negative)
            var low = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(-1))
            };
            
            var resultLow = _subject.Validate(low);
            Assert.That(resultLow.Success, Is.False);

            // Above maximum
            var high = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(ParameterValidator.MAX_OUT_LENGTH + 1))
            };
            
            var resultHigh = _subject.Validate(high);
            Assert.That(resultHigh.Success, Is.False);
            
            // Not a multiple of MOD_OUT_LENGTH (8)
            var notMultiple = new Parameters
            {
                Algorithm = "xofDRBG",
                Mode = "SHAKE-256",
                Revision = "SP800-90Ar2",
                Reseed = [true],
                EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
                ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(7))
            };
            
            var resultNotMultiple = _subject.Validate(notMultiple);
            Assert.That(resultNotMultiple.Success, Is.False);
        }
        #endregion
    }
}
