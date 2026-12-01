using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.KeyGen
{
    [TestFixture, UnitTest]
    public class ParameterValidatorTests
    {
        private readonly ParameterValidator _validator = new();

        [Test]
        public void Validate_WithValidParameters_ReturnsNoErrors()
        {
            var parameters = new Parameters
            {
                Algorithm = "X-WING",
                Mode      = "keyGen",
                Revision  = "1.0"
            };

            var result = _validator.Validate(parameters);
            Assert.That(result.Errors, Is.Empty);
        }

        // The validator only checks the algorithm mode; we can verify that an unexpected algo mode
        // is caught by feeding an empty Parameters instance (the helper method inside the base class will
        // add an error for the missing/already‑invalid mode).
        [Test]
        public void Validate_WithMissingAlgorithm_AddsError()
        {
            var parameters = new Parameters(); // all fields default / null
            var result = _validator.Validate(parameters);
            Assert.That(result.Errors, Is.Not.Empty);
        }
    }
}
