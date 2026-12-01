using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.DRBG.SP800_90Ar2
{
    [TestFixture, UnitTest]
    public class TestCaseValidatorTests
    {
        [Test]
        public async Task ShouldValidateWhenReturnedBitsMatch()
        {
            var expected = new TestCase
            {
                TestCaseId = 1,
                ReturnedBits = new BitString("ABCDEF")
            };
            
            var validator = new TestCaseValidator(expected);
            var result = await validator.ValidateAsync(expected);
            
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Result, Is.EqualTo(Core.Enums.Disposition.Passed));
        }

        [Test]
        public async Task ShouldFailWhenReturnedBitsDiffer()
        {
            var expected = new TestCase
            {
                TestCaseId = 1,
                ReturnedBits = new BitString("ABCDEF")
            };
            
            var supplied = new TestCase
            {
                TestCaseId = 1,
                ReturnedBits = new BitString("123456")
            };
            
            var validator = new TestCaseValidator(expected);
            var result = await validator.ValidateAsync(supplied);
            
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Core.Enums.Disposition.Failed));
                Assert.That(result.Reason, Does.Contain("Returned Bits"));
            });
        }

        [Test]
        public async Task ShouldFailWhenReturnedBitsMissing()
        {
            var expected = new TestCase
            {
                TestCaseId = 1,
                ReturnedBits = new BitString("ABCDEF")
            };
            
            var supplied = new TestCase
            {
                TestCaseId = 1,
                ReturnedBits = null
            };
            
            var validator = new TestCaseValidator(expected);
            var result = await validator.ValidateAsync(supplied);
            
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Core.Enums.Disposition.Failed));
                Assert.That(result.Reason, Does.Contain($"{nameof(supplied.ReturnedBits)} was not present"));
            });
        }
    }
}
