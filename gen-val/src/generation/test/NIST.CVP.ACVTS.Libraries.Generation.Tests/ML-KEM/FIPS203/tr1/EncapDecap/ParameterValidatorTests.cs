using System;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Generation.ML_KEM.FIPS203.tr1.EncapDecap;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.ML_KEM.FIPS203.tr1.EncapDecap
{
    [TestFixture, UnitTest]
    public class ParameterValidatorTests
    {
        private ParameterValidator _subject;

        [SetUp]
        public void SetUp()
        {
            _subject = new ParameterValidator();
        }

        #region Basic success cases

        [Test]
        public void WhenGivenDefaultBuilder_ShouldPass()
        {
            var p = new ParameterBuilder().Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.True, result.ErrorMessage);
        }

        [Test]
        public void WhenFunctionRequiresKeyFormat_AndKeyFormatProvided_ShouldPass()
        {
            var p = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.Decapsulation])
                .WithKeyFormats([PrivateKeyFormat.Seed, PrivateKeyFormat.Expanded])
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.True, result.ErrorMessage);
        }

        [Test]
        public void WhenAllValidFunctionsAndKeyFormatsProvided_ShouldPass()
        {
            var p = new ParameterBuilder()
                .WithFunctions(ParameterValidator.VALID_FUNCTIONS)
                .WithKeyFormats(ParameterValidator.VALID_KEY_FORMAT)
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.True, result.ErrorMessage);
        }

        [Test]
        public void WhenMultipleValidFunctionsIncludingDecap_AndValidKeyFormats_ShouldPass()
        {
            var p = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.Encapsulation, MLKEMFunction.Decapsulation])
                .WithKeyFormats([PrivateKeyFormat.Expanded])
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.True, result.ErrorMessage);
        }

        #endregion

        #region Failure cases – missing or unexpected key formats

        [Test]
        public void WhenFunctionRequiresExpandedKeyFormat_AndKeyFormatSeed_ShouldFail()
        {
            var p = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.DecapsulationKeyCheck])
                .WithKeyFormats([PrivateKeyFormat.Seed])
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.False);
        }
        
        [Test]
        public void WhenFunctionRequiresKeyFormat_AndKeyFormatMissing_ShouldFail()
        {
            var p = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.Decapsulation])
                // KeyFormats deliberately omitted (null)
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void WhenDecapFunctionAndKeyFormatsNull_ShouldFail()
        {
            var p = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.Decapsulation])
                .WithKeyFormats(null)
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void WhenDecapFunctionAndKeyFormatsEmpty_ShouldFail()
        {
            var p = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.Decapsulation])
                .WithKeyFormats([])
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void WhenEncapFunctionWithKeyFormats_ShouldFail()
        {
            var p = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.Encapsulation])
                .WithKeyFormats([PrivateKeyFormat.Seed])
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.False);
        }

        #endregion

        #region Failure cases – invalid enums or empty collections

        [Test]
        public void WhenInvalidParameterSetProvided_ShouldFail()
        {
            var p = new ParameterBuilder()
                .WithParameterSets([(MLKEMParameterSet)999]) // invalid enum value
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void WhenInvalidFunctionProvided_ShouldFail()
        {
            var p = new ParameterBuilder()
                .WithFunctions([(MLKEMFunction)999]) // invalid enum value
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void WhenParameterSetsEmpty_ShouldFail()
        {
            var p = new ParameterBuilder()
                .WithParameterSets([])
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.False);
        }

        [Test]
        public void WhenFunctionsEmpty_ShouldFail()
        {
            var p = new ParameterBuilder()
                .WithFunctions([])
                .Build();

            var result = _subject.Validate(p);

            Assert.That(result.Success, Is.False);
        }

        #endregion

        #region Failure cases – null or malformed algorithm/mode/revision

        [Test]
        public void WhenAlgorithmIsMissing_ShouldFail()
        {
            var p = new ParameterBuilder().Build();
            p.Algorithm = null;
            var result = _subject.Validate(p);
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("algorithm"));
            });
        }

        [Test]
        public void WhenModeIsMissing_ShouldFail()
        {
            var p = new ParameterBuilder().Build();
            p.Mode = null;
            var result = _subject.Validate(p);
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("Sequence contains no matching element"));    // Different error is thrown for empty mode because this is allowed for some algorithms
            });
        }

        [Test]
        public void WhenRevisionIsMissing_ShouldFail()
        {
            var p = new ParameterBuilder().Build();
            p.Revision = null;
            var result = _subject.Validate(p);
            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain("revision"));
            });
        }

        #endregion

        #region Parameterized tests for valid/invalid enums

        private static readonly object[] ValidParameterSets =
        [
            new object[] { MLKEMParameterSet.ML_KEM_512 },
            new object[] { MLKEMParameterSet.ML_KEM_768 },
            new object[] { MLKEMParameterSet.ML_KEM_1024 }
        ];

        [Test, TestCaseSource(nameof(ValidParameterSets))]
        public void WhenValidParameterSet_ShouldPass(MLKEMParameterSet set)
        {
            var p = new ParameterBuilder()
                .WithParameterSets([set])
                .Build();

            var result = _subject.Validate(p);
            Assert.That(result.Success, Is.True, result.ErrorMessage);
        }

        private static readonly object[] ValidKeyFormats =
        [
            new object[] { new[] { PrivateKeyFormat.Seed } },
            new object[] { new[] { PrivateKeyFormat.Expanded } },
            new object[] { new[] { PrivateKeyFormat.Seed, PrivateKeyFormat.Expanded } }
        ];

        [Test, TestCaseSource(nameof(ValidKeyFormats))]
        public void WhenValidKeyFormats_WithDecapFunction_ShouldPass(PrivateKeyFormat[] formats)
        {
            var p = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.Decapsulation])
                .WithKeyFormats(formats)
                .Build();

            var result = _subject.Validate(p);
            Assert.That(result.Success, Is.True, result.ErrorMessage);
        }

        #endregion

        #region Error message sanity checks

        [Test]
        public void WhenInvalidParameterSet_ErrorMessageMentionsParameterSets()
        {
            var p = new ParameterBuilder()
                .WithParameterSets([(MLKEMParameterSet)999])
                .Build();

            var result = _subject.Validate(p);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain(nameof(p.ParameterSets)));
            });
        }

        [Test]
        public void WhenInvalidFunction_ErrorMessageMentionsFunctions()
        {
            var p = new ParameterBuilder()
                .WithFunctions([(MLKEMFunction)999])
                .Build();

            var result = _subject.Validate(p);

            Assert.Multiple(() =>
            {
                Assert.That(result.Success, Is.False);
                Assert.That(result.ErrorMessage, Does.Contain(nameof(p.Functions)));
            });
        }

        #endregion
    }
}
