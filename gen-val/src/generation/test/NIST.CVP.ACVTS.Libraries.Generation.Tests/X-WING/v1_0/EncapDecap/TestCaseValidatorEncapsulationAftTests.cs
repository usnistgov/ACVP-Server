using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Enums;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.EncapDecap
{
    [TestFixture, UnitTest]
    public class TestCaseValidatorEncapsulationAftTests
    {
        private static TestCase CreateCase(bool withCiphertext = true, bool withSharedSecret = true)
        {
            return new TestCase
            {
                TestCaseId    = 1,
                Ciphertext    = withCiphertext    ? new BitString([0xAA]) : null,
                SharedSecret  = withSharedSecret  ? new BitString([0xBB]) : null
            };
        }

        [Test]
        public async Task ValidateAsync_AllValuesPresent_Match_ReturnsPassed()
        {
            var expected = CreateCase();
            var validator = new TestCaseValidatorEncapsulationAft(expected);
            var supplied  = CreateCase(); // identical

            var result = await validator.ValidateAsync(supplied);
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Disposition.Passed));
                Assert.That(result.TestCaseId, Is.EqualTo(expected.TestCaseId));
            });
        }

        [Test]
        public async Task ValidateAsync_MissingCiphertext_Fails()
        {
            var expected = CreateCase();
            var validator = new TestCaseValidatorEncapsulationAft(expected);
            var supplied  = CreateCase(withCiphertext: false);

            var result = await validator.ValidateAsync(supplied);
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
                Assert.That(result.Reason, Does.Contain(nameof(supplied.Ciphertext)));
            });
        }

        [Test]
        public async Task ValidateAsync_WrongSharedSecret_FailsAndShowsExpected()
        {
            var expected = CreateCase();
            var validator = new TestCaseValidatorEncapsulationAft(expected);
            var supplied  = CreateCase();
            supplied.SharedSecret = new BitString([0xFF]); // different

            var result = await validator.ValidateAsync(supplied, showExpected: true);
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
                Assert.That(result.Reason, Does.Contain(nameof(supplied.SharedSecret)));
                Assert.That(result.Expected, Is.Not.Null);
                Assert.That(result.Provided, Is.Not.Null);
            });
            
            Assert.Multiple(() =>
            {
                Assert.That(result.Expected[nameof(expected.SharedSecret)], Is.EqualTo(expected.SharedSecret.ToHex()));
                Assert.That(result.Provided[nameof(supplied.SharedSecret)], Is.EqualTo(supplied.SharedSecret.ToHex()));
            });
        }
    }
}
