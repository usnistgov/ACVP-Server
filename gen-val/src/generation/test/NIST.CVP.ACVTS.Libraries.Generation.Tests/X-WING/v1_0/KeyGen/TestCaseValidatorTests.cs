//  Unit tests for NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen.TestCaseValidator
using System.Collections.Generic;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Enums;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.KeyGen
{
    [TestFixture, UnitTest]
    public class TestCaseValidatorTests
    {
        private static TestCase CreateCase(bool withEncap = true, bool withDecap = true)
        {
            return new TestCase
            {
                TestCaseId        = 5,
                EncapsulationKey = withEncap ? new BitString([0xAA]) : null,
                DecapsulationKey = withDecap ? new BitString([0xBB]) : null
            };
        }

        [Test]
        public async Task ValidateAsync_AllKeysPresent_Match_ReturnsPassed()
        {
            var expected = CreateCase();
            var validator = new TestCaseValidator(expected);
            var supplied  = CreateCase(); // identical

            var result = await validator.ValidateAsync(supplied);
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Disposition.Passed));
                Assert.That(result.TestCaseId, Is.EqualTo(expected.TestCaseId));
            });
        }

        [Test]
        public async Task ValidateAsync_MissingEncapsulationKey_Fails()
        {
            var expected = CreateCase();
            var validator = new TestCaseValidator(expected);
            var supplied  = CreateCase(withEncap: false); // missing encap key

            var result = await validator.ValidateAsync(supplied);
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
                Assert.That(result.Reason, Does.Contain(nameof(supplied.EncapsulationKey)));
            });
        }
        
        [Test]
        public async Task ValidateAsync_MissingDecapsulationKey_Fails()
        {
            var expected = CreateCase();
            var validator = new TestCaseValidator(expected);
            var supplied  = CreateCase(withDecap: false); // missing decap key

            var result = await validator.ValidateAsync(supplied);
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
                Assert.That(result.Reason, Does.Contain(nameof(supplied.DecapsulationKey)));
            });
        }

        [Test]
        public async Task ValidateAsync_WrongDecapsulationKey_FailsAndShowsExpected()
        {
            var expected = CreateCase();
            var validator = new TestCaseValidator(expected);
            var supplied  = CreateCase();
            supplied.DecapsulationKey = new BitString([0xFF]); // different

            var result = await validator.ValidateAsync(supplied, showExpected: true);
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
                Assert.That(result.Reason, Does.Contain(nameof(supplied.DecapsulationKey)));
                Assert.That(result.Expected, Is.Not.Null);
                Assert.That(result.Provided, Is.Not.Null);
            });

            Assert.Multiple(() =>
            {
                Assert.That(result.Expected[nameof(expected.DecapsulationKey)], Is.EqualTo(expected.DecapsulationKey.ToHex()));
                Assert.That(result.Provided[nameof(supplied.DecapsulationKey)], Is.EqualTo(supplied.DecapsulationKey.ToHex()));
            });
        }
    }
}
