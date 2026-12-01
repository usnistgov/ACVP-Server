using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.EncapDecap
{
    [TestFixture, UnitTest]
    public class ParameterValidatorTests
    {
        private readonly ParameterValidator _validator = new();
        private Parameters _param = new();

        [SetUp]
        public void SetUp()
        {
            _param = new Parameters
            {
                Algorithm = "X-WING",
                Mode = "encapDecap",
                Revision = "1.0"
            };
        }

        [Test]
        public void Validate_WithValidFunctions_ReturnsNoErrors()
        {
            _param.Functions = [XWINGFunction.Encapsulation, XWINGFunction.Decapsulation];
            var response = _validator.Validate(_param);
            Assert.That(response.Errors, Is.Empty);
        }

        [Test]
        public void Validate_WithInvalidFunction_ReturnsError()
        {
            _param.Functions = [XWINGFunction.None];
            var response = _validator.Validate(_param);
            Assert.That(response.Errors, Has.Count.EqualTo(1), response.ErrorMessage);
            Assert.That(response.Errors[0], Does.Contain("functions"), response.ErrorMessage);
        }

        [Test]
        public void Validate_WithNullFunctionsArray_ReturnsError()
        {
            _param.Functions = null;
            var response = _validator.Validate(_param);
            Assert.That(response.Errors, Has.Count.EqualTo(1), response.ErrorMessage);
            Assert.That(response.Errors[0], Does.Contain("functions"), response.ErrorMessage);
        }
    }
}
