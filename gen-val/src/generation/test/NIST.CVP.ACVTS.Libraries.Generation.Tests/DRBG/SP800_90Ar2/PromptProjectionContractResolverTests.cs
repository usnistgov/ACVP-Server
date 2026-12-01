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
    public class PromptProjectionContractResolverTests
    {
        private readonly JsonConverterProvider _jsonConverterProvider = new();
        private readonly ContractResolverFactory _contractResolverFactory = new ();
        private const Projection Projection = Core.Enums.Projection.Prompt;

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
                Assert.That(newTg.TestGroupId, Is.EqualTo(tg.TestGroupId));
                Assert.That(newTg.TestType, Is.EqualTo(tg.TestType));
                Assert.That(newTg.Tests, Has.Count.EqualTo(tg.Tests.Count));
                
                // Not serialized properties, will be left a default in the new group
                Assert.That(newTg.Xof, Is.Default);
                Assert.That(newTg.Reseed, Is.Default);
                Assert.That(newTg.EntropyInputLength, Is.Default);
                Assert.That(newTg.PersonalizationStringLength, Is.Default);
                Assert.That(newTg.AdditionalInputLen, Is.Default);
                Assert.That(newTg.ReturnedBitsLen, Is.Default);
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

                // ReturnedBits must NOT be present in the prompt projection
                Assert.That(newTc.ReturnedBits, Is.Not.EqualTo(tc.ReturnedBits));

                Assert.That(newTc.OutputLength, Is.EqualTo(tc.OutputLength));
                Assert.That(newTc.EntropyInput, Is.EqualTo(tc.EntropyInput));
                Assert.That(newTc.PersonalizationString, Is.EqualTo(tc.PersonalizationString));
                Assert.That(newTc.OtherInput, Has.Count.EqualTo(tc.OtherInput.Count));
            });
            
            for (int i = 0; i < tc.OtherInput.Count; i++)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(newTc.OtherInput[i].AdditionalInput, Is.EqualTo(tc.OtherInput[i].AdditionalInput));
                    Assert.That(newTc.OtherInput[i].EntropyInput, Is.EqualTo(tc.OtherInput[i].EntropyInput));
                });
            }

            // Ensure TestPassed (which is ignored) does not appear in JSON
            var regex = new Regex(nameof(TestCase.TestPassed), RegexOptions.IgnoreCase);
            Assert.That(regex.Matches(json), Is.Empty);
        }
    }
}
