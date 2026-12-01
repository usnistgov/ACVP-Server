using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Generation.ML_KEM.FIPS203.tr1.EncapDecap;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.ML_KEM.FIPS203.tr1.EncapDecap
{
    [TestFixture]
    public class TestGroupGeneratorFactoryTests
    {
        private TestGroupGeneratorFactory _subject;

        [SetUp]
        public void SetUp()
        {
            _subject = new TestGroupGeneratorFactory();
        }
        
        [Test]
        public void WhenFunctionIsDecapsulation_ShouldReturnDecapsulationGenerator()
        {
            var parameters = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.Decapsulation])
                .Build();

            var result = _subject.GetTestGroupGenerators(parameters);

            Assert.That(result.Count(g => g.GetType() == typeof(TestGroupGeneratorDecapsulationVal)), Is.EqualTo(1));
        }

        [Test]
        public void WhenFunctionIsEncapsulation_ShouldReturnEncapsulationGenerator()
        {
            var parameters = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.Encapsulation])
                .Build();

            var result = _subject.GetTestGroupGenerators(parameters);

            Assert.That(result.Count(g => g.GetType() == typeof(TestGroupGeneratorEncapsulationAft)), Is.EqualTo(1));
        }

        [Test]
        public void WhenFunctionIsEncapsulationKeyCheck_ShouldReturnEncapsulationKeyCheckGenerator()
        {
            var parameters = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.EncapsulationKeyCheck])
                .Build();

            var result = _subject.GetTestGroupGenerators(parameters);

            Assert.That(result.Count(g => g.GetType() == typeof(TestGroupGeneratorEncapsulationKeyCheckVal)), Is.EqualTo(1));
        }

        [Test]
        public void WhenFunctionIsDecapsulationKeyCheck_WithExpandedKeyFormat_ShouldReturnDecapsulationKeyCheckGenerator()
        {
            var parameters = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.DecapsulationKeyCheck])
                .WithKeyFormats([PrivateKeyFormat.Expanded]) // required for this function
                .Build();

            var result = _subject.GetTestGroupGenerators(parameters);

            Assert.That(result.Count(g => g.GetType() == typeof(TestGroupGeneratorDecapsulationKeyCheckVal)), Is.EqualTo(1));
        }

        [Test]
        public void WhenFunctionIsDecapsulationKeyCheck_WithoutExpandedKeyFormat_ShouldNotReturnDecapsulationKeyCheckGenerator()
        {
            var parameters = new ParameterBuilder()
                .WithFunctions([MLKEMFunction.DecapsulationKeyCheck])
                .WithKeyFormats([PrivateKeyFormat.Seed]) // not expanded
                .Build();

            var result = _subject.GetTestGroupGenerators(parameters);

            Assert.That(result.Any(g => g.GetType() == typeof(TestGroupGeneratorDecapsulationKeyCheckVal)), Is.False);
        }

        [Test]
        public void WhenAllValidFunctionsAndExpandedKeyFormatProvided_ShouldReturnAllGenerators()
        {
            var parameters = new ParameterBuilder()
                .WithFunctions(ParameterValidator.VALID_FUNCTIONS)
                .WithKeyFormats(ParameterValidator.VALID_KEY_FORMAT) // includes Expanded
                .Build();

            var result = _subject.GetTestGroupGenerators(parameters);

            Assert.Multiple(() =>
            {
                // Expect exactly four generators – one of each concrete type
                var testGroupGenerators = result.ToList();
                Assert.That(testGroupGenerators, Has.Count.EqualTo(4));
                Assert.That(testGroupGenerators.Count(g => g.GetType() == typeof(TestGroupGeneratorDecapsulationVal)), Is.EqualTo(1));
                Assert.That(testGroupGenerators.Count(g => g.GetType() == typeof(TestGroupGeneratorEncapsulationAft)), Is.EqualTo(1));
                Assert.That(testGroupGenerators.Count(g => g.GetType() == typeof(TestGroupGeneratorEncapsulationKeyCheckVal)), Is.EqualTo(1));
                Assert.That(testGroupGenerators.Count(g => g.GetType() == typeof(TestGroupGeneratorDecapsulationKeyCheckVal)), Is.EqualTo(1));
            });
        }

        [Test]
        public void WhenNoFunctionsSpecified_ShouldReturnEmptyGeneratorList()
        {
            var parameters = new ParameterBuilder()
                .WithFunctions([])
                .Build();

            var result = _subject.GetTestGroupGenerators(parameters);

            Assert.That(result.Any(), Is.False);
        }
    }
}
