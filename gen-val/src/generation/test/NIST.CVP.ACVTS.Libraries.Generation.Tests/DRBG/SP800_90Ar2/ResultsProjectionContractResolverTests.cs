using System.Text.RegularExpressions;
using NIST.CVP.ACVTS.Libraries.Generation.Core.DeSerialization;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Enums;
using NIST.CVP.ACVTS.Libraries.Generation.Core.JsonConverters;
using NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2;
using NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2.ContractResolvers;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.DRBG.SP800_90Ar2
{
    [TestFixture, UnitTest]
    public class ResultsProjectionContractResolverTests
    {
        private readonly JsonConverterProvider _jsonConverterProvider = new ();
        private readonly ContractResolverFactory _contractResolverFactory = new ();
        private const Projection Projection = Core.Enums.Projection.Result;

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
            var tvs = TestDataMother.GetTestGroups();
            var tg = tvs.TestGroups[0];

            var json = _serializer.Serialize(tvs, Projection);
            var newTvs = _deserializer.Deserialize(json);
            var newTg = newTvs.TestGroups[0];

            Assert.Multiple(() =>
            {
                // Only the Id and Tests collection should survive
                Assert.That(newTg.TestGroupId, Is.EqualTo(tg.TestGroupId));
                Assert.That(newTg.Tests, Has.Count.EqualTo(tg.Tests.Count));

                Assert.That(newTg.TestType, Is.Not.EqualTo(tg.TestType));
                Assert.That(newTg.Xof, Is.Not.EqualTo(tg.Xof));
                Assert.That(newTg.Reseed, Is.Not.EqualTo(tg.Reseed));
                Assert.That(newTg.EntropyInputLength, Is.Not.EqualTo(tg.EntropyInputLength));
                Assert.That(newTg.PersonalizationStringLength, Is.Not.EqualTo(tg.PersonalizationStringLength));
                Assert.That(newTg.AdditionalInputLen, Is.Not.EqualTo(tg.AdditionalInputLen));
                Assert.That(newTg.ReturnedBitsLen, Is.Not.EqualTo(tg.ReturnedBitsLen));
            });
        }

        [Test]
        public void ShouldSerializeCaseProperties()
        {
            var tvs = TestDataMother.GetTestGroups();
            var tg = tvs.TestGroups[0];
            var tc = tg.Tests[0];

            var json = _serializer.Serialize(tvs, Projection);
            var newTvs = _deserializer.Deserialize(json);
            var newTc = newTvs.TestGroups[0].Tests[0];

            Assert.Multiple(() =>
            {
                Assert.That(newTc.ParentGroup.TestGroupId, Is.EqualTo(tc.ParentGroup.TestGroupId));
                Assert.That(newTc.TestCaseId, Is.EqualTo(tc.TestCaseId));
                Assert.That(newTc.ReturnedBits, Is.EqualTo(tc.ReturnedBits));

                // All other fields must be omitted
                Assert.That(newTc.EntropyInput, Is.Not.EqualTo(tc.EntropyInput));
                Assert.That(newTc.PersonalizationString, Is.Not.EqualTo(tc.PersonalizationString));
                Assert.That(newTc.OtherInput, Is.Not.EqualTo(tc.OtherInput));
            });

            // Ensure TestPassed does not appear
            var regex = new Regex(nameof(TestCase.TestPassed), RegexOptions.IgnoreCase);
            Assert.That(regex.Matches(json), Is.Empty);
        }
    }
}
