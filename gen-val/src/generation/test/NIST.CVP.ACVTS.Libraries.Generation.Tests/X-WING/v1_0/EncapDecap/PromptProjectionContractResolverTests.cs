using System.Text.RegularExpressions;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.Core.DeSerialization;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Enums;
using NIST.CVP.ACVTS.Libraries.Generation.Core.JsonConverters;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap.ContractResolvers;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.X_WING.v1_0.EncapDecap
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
            var tvs = TestDataMother.GetTestVectorSet(true, true);

            var json   = _serializer.Serialize(tvs, _projection);
            var newTvs = _deserializer.Deserialize(json);

            for (var i = 0; i < tvs.TestGroups.Count; i++)
            {
                var tg = tvs.TestGroups[i];
                var newTg = newTvs.TestGroups[i];

                Assert.Multiple(() =>
                {
                    Assert.That(newTg.TestGroupId, Is.EqualTo(tg.TestGroupId), nameof(newTg.TestGroupId));
                    Assert.That(newTg.Function, Is.EqualTo(tg.Function), nameof(newTg.Function));
                    Assert.That(newTg.Tests, Has.Count.EqualTo(tg.Tests.Count), nameof(newTg.Tests));
                });    
            }
        }

        [Test]
        public void ShouldSerializeEncapsulationCaseProperties()
        {
            // Build a vector set that contains an Encapsulation group
            var tvs = TestDataMother.GetTestVectorSet(includeEncap: true);
            var tg  = tvs.TestGroups.Find(g => g.Function == XWINGFunction.Encapsulation);
            var tc  = tg.Tests[0];

            var json   = _serializer.Serialize(tvs, _projection);
            var newTvs = _deserializer.Deserialize(json);
            var newTg  = newTvs.TestGroups.Find(g => g.Function == XWINGFunction.Encapsulation);
            var newTc  = newTg.Tests[0];

            Assert.Multiple(() =>
            {
                // Prompt‑only properties
                Assert.That(newTc.TestCaseId, Is.EqualTo(tc.TestCaseId), nameof(newTc.TestCaseId));
                Assert.That(newTc.EncapsulationKey, Is.EqualTo(tc.EncapsulationKey), nameof(newTc.EncapsulationKey));
                Assert.That(newTc.Eseed, Is.EqualTo(tc.Eseed), nameof(newTc.Eseed));

                // Response properties must be omitted
                Assert.That(newTc.Ciphertext, Is.Null, nameof(newTc.Ciphertext));
                Assert.That(newTc.SharedSecret, Is.Null, nameof(newTc.SharedSecret));
            });

            // Ensure “testPassed” is not written out
            var regex = new Regex("testPassed", RegexOptions.IgnoreCase);
            Assert.That(regex.Matches(json), Is.Empty);
        }

        [Test]
        public void ShouldSerializeDecapsulationCaseProperties()
        {
            var tvs = TestDataMother.GetTestVectorSet(includeDecap: true);
            var tg  = tvs.TestGroups.Find(g => g.Function == XWINGFunction.Decapsulation);
            var tc  = tg.Tests[0];

            var json = _serializer.Serialize(tvs, _projection);
            var newTvs = _deserializer.Deserialize(json);
            var newTg = newTvs.TestGroups.Find(g => g.Function == XWINGFunction.Decapsulation);
            var newTc = newTg.Tests[0];

            Assert.Multiple(() =>
            {
                // Prompt‑only properties
                Assert.That(newTc.TestCaseId, Is.EqualTo(tc.TestCaseId), nameof(newTc.TestCaseId));
                Assert.That(newTc.DecapsulationKey, Is.EqualTo(tc.DecapsulationKey), nameof(newTc.DecapsulationKey));
                Assert.That(newTc.Ciphertext, Is.EqualTo(tc.Ciphertext), nameof(newTc.Ciphertext));
                
                // Response properties must be omitted
                Assert.That(newTc.SharedSecret, Is.Null, nameof(newTc.SharedSecret));
            });

            var regex = new Regex("testPassed", RegexOptions.IgnoreCase);
            Assert.That(regex.Matches(json), Is.Empty);
        }
    }
}
