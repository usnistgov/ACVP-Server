using System.Text.RegularExpressions;
using NIST.CVP.ACVTS.Libraries.Generation.Core.DeSerialization;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Enums;
using NIST.CVP.ACVTS.Libraries.Generation.Core.JsonConverters;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.KeyGen.ContractResolvers;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.KeyGen
{
    [TestFixture, UnitTest]
    public class PromptProjectionContractResolverTests
    {
        private readonly JsonConverterProvider _jsonConverterProvider = new();
        private readonly ContractResolverFactory _contractResolverFactory = new();
        private readonly Projection _projection = Projection.Prompt;

        private VectorSetSerializer<TestVectorSet, TestGroup, TestCase> _serializer;
        private VectorSetDeserializer<TestVectorSet, TestGroup, TestCase> _deserializer;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            _serializer = new VectorSetSerializer<TestVectorSet, TestGroup, TestCase>(_jsonConverterProvider, _contractResolverFactory);
            _deserializer = new VectorSetDeserializer<TestVectorSet, TestGroup, TestCase>(_jsonConverterProvider);
        }

        [Test]
        public void ShouldSerializeGroupProperties()
        {
            var tvs = TestDataMother.GetTestVectorSet();
            var tg  = tvs.TestGroups[0];

            var json   = _serializer.Serialize(tvs, _projection);
            var newTvs = _deserializer.Deserialize(json);
            var newTg  = newTvs.TestGroups[0];

            Assert.Multiple(() =>
            {
                Assert.That(newTg.TestGroupId, Is.EqualTo(tg.TestGroupId), nameof(newTg.TestGroupId));
                Assert.That(newTg.TestType,    Is.EqualTo(tg.TestType),    nameof(newTg.TestType));
                Assert.That(newTg.Tests, Has.Count.EqualTo(tg.Tests.Count), nameof(newTg.Tests));
            });
        }

        [Test]
        public void ShouldSerializeCasePromptProperties()
        {
            var tvs = TestDataMother.GetTestVectorSet();
            var tg  = tvs.TestGroups[0];
            var tc  = tg.Tests[0];

            var json   = _serializer.Serialize(tvs, _projection);
            var newTvs = _deserializer.Deserialize(json);
            var newTg  = newTvs.TestGroups[0];
            var newTc  = newTg.Tests[0];

            Assert.Multiple(() =>
            {
                // Prompt‑only fields
                Assert.That(newTc.TestCaseId, Is.EqualTo(tc.TestCaseId), nameof(newTc.TestCaseId));
                Assert.That(newTc.SkSeed,    Is.EqualTo(tc.SkSeed),    nameof(newTc.SkSeed));

                // Result‑only fields must be omitted
                Assert.That(newTc.EncapsulationKey,   Is.Null, nameof(newTc.EncapsulationKey));
                Assert.That(newTc.DecapsulationKey,   Is.Null, nameof(newTc.DecapsulationKey));
            });

            // “testPassed” must not be present in the JSON
            var regex = new Regex("testPassed", RegexOptions.IgnoreCase);
            Assert.That(regex.Matches(json), Is.Empty);
        }
    }
}
