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
    [TestFixture, UnitTest, FastIntegrationTest]
    public class ResultProjectionContractResolverTests
    {
        private readonly JsonConverterProvider _jsonConverterProvider = new();
        private readonly ContractResolverFactory _contractResolverFactory = new();
        private readonly Projection _projection = Projection.Result;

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
                Assert.That(newTg.Tests, Has.Count.EqualTo(tg.Tests.Count), nameof(newTg.Tests));
            });
        }

        [Test]
        public void ShouldSerializeResultProperties()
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
                // Result‑only fields
                Assert.That(newTc.EncapsulationKey, Is.EqualTo(tc.EncapsulationKey), nameof(newTc.EncapsulationKey));
                Assert.That(newTc.DecapsulationKey, Is.EqualTo(tc.DecapsulationKey), nameof(newTc.DecapsulationKey));

                // Prompt‑only fields must be omitted
                Assert.That(newTc.SkSeed, Is.Null, nameof(newTc.SkSeed));
            });

            var regex = new Regex("testPassed", RegexOptions.IgnoreCase);
            Assert.That(regex.Matches(json), Is.Empty);
        }
    }
}
