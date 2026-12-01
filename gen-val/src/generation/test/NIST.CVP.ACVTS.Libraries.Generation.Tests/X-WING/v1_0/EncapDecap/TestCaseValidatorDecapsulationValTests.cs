using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Enums;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.EncapDecap
{
    [TestFixture, UnitTest]
    public class TestCaseValidatorDecapsulationValTests
    {
        private static TestCase CreateCase(XWINGDecapsulationDisposition disposition, bool withSecret = true)
        {
            return new TestCase
            {
                TestCaseId   = 42,
                Reason       = disposition,
                SharedSecret = withSecret ? new BitString([0x11]) : null
            };
        }

        [Test]
        public async Task ValidateAsync_MissingSharedSecret_Fails()
        {
            var expected = CreateCase(XWINGDecapsulationDisposition.None);
            var validator = new TestCaseValidatorDecapsulationVal(expected);
            var supplied  = CreateCase(XWINGDecapsulationDisposition.None, withSecret: false);

            var result = await validator.ValidateAsync(supplied);
            Assert.Multiple(() =>
            {
                Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
                Assert.That(result.Reason, Does.Contain(nameof(supplied.SharedSecret)));
            });
        }

        [Test]
        public async Task ValidateAsync_WrongSecret_FailsAndShowsExpected()
        {
            var expected = CreateCase(XWINGDecapsulationDisposition.None);
            var validator = new TestCaseValidatorDecapsulationVal(expected);
            var supplied  = CreateCase(XWINGDecapsulationDisposition.None);
            supplied.SharedSecret = new BitString([0x22]); // different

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

        [Test]
        public async Task ValidateAsync_CorrectSecret_Passes()
        {
            var expected = CreateCase(XWINGDecapsulationDisposition.ModifyctX);
            var validator = new TestCaseValidatorDecapsulationVal(expected);
            var supplied  = CreateCase(XWINGDecapsulationDisposition.ModifyctX); // same secret

            var result = await validator.ValidateAsync(supplied);
            Assert.That(result.Result, Is.EqualTo(Disposition.Passed));
        }
    }
}
