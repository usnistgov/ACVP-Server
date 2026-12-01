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
                    Assert.That(newTg.Tests, Has.Count.EqualTo(tg.Tests.Count), nameof(newTg.Tests));
                    
                    // Excluded, but enums can't be set to null, so check against default (None)
                    Assert.That(newTg.Function, Is.EqualTo(default(XWINGFunction)));
                });    
            }
        }

        [Test]
        public void ShouldSerializeEncapsulationResultProperties()
        {
            var tvs = TestDataMother.GetTestVectorSet(includeEncap: true);
            var tg  = tvs.TestGroups.Find(g => g.Function == XWINGFunction.Encapsulation);
            var tc  = tg.Tests[0];

            var json   = _serializer.Serialize(tvs, _projection);
            var newTvs = _deserializer.Deserialize(json);
            var newTg  = newTvs.TestGroups[0];
            var newTc  = newTg.Tests[0];

            Assert.Multiple(() =>
            {
                // Result‑only properties
                Assert.That(newTc.Ciphertext, Is.EqualTo(tc.Ciphertext), nameof(newTc.Ciphertext));
                Assert.That(newTc.SharedSecret, Is.EqualTo(tc.SharedSecret), nameof(newTc.SharedSecret));

                // Prompt‑only properties must be omitted
                Assert.That(newTc.EncapsulationKey, Is.Null, nameof(newTc.EncapsulationKey));
                Assert.That(newTc.Eseed, Is.Null, nameof(newTc.Eseed));
            });
            
            var regex = new Regex("testPassed", RegexOptions.IgnoreCase);
            Assert.That(regex.Matches(json), Is.Empty);
        }

        [Test]
        public void ShouldSerializeDecapsulationResultProperties()
        {
            var tvs = TestDataMother.GetTestVectorSet(includeDecap: true);
            var tg  = tvs.TestGroups.Find(g => g.Function == XWINGFunction.Decapsulation);
            var tc  = tg.Tests[0];

            var json   = _serializer.Serialize(tvs, _projection);
            var newTvs = _deserializer.Deserialize(json);
            var newTg  = newTvs.TestGroups[0];
            var newTc  = newTg.Tests[0];

            Assert.Multiple(() =>
            {
                // Result‑only properties
                Assert.That(newTc.SharedSecret, Is.EqualTo(tc.SharedSecret), nameof(newTc.SharedSecret));

                // Prompt‑only properties must be omitted
                Assert.That(newTc.DecapsulationKey, Is.Null, nameof(newTc.DecapsulationKey));
                Assert.That(newTc.Ciphertext, Is.Null, nameof(newTc.Ciphertext));
            });

            var regex = new Regex("testPassed", RegexOptions.IgnoreCase);
            Assert.That(regex.Matches(json), Is.Empty);
        }
    }
}
