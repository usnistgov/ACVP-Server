using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Manipulators;
using NIST.CVP.ACVTS.Libraries.Crypto.SHA.NativeFastSha;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Tests;

[TestFixture]
[FastCryptoTest]
public class ModulusFailEncapsulationKeyManipulatorTests
{
    [Test]
    [TestCase(MLKEMParameterSet.ML_KEM_512)]
    [TestCase(MLKEMParameterSet.ML_KEM_768)]
    [TestCase(MLKEMParameterSet.ML_KEM_1024)]
    public void ShouldGenerateKeyThatFailsEncapsulationKeyCheck(MLKEMParameterSet kyberParameterSet)
    {
        // Random tests are not ideal, but this will work on all inputs
        var rand = new Random800_90();
        
        var z = rand.GetRandomBitString(256).ToBytes();
        var d = rand.GetRandomBitString(256).ToBytes();
    
        var kyberParameters = new MLKEMParameters(kyberParameterSet);
        var kyber = new MLKEM(kyberParameters, new NativeShaFactory());
        var keyManipulator = new ModulusFailEncapsulationKeyManipulator(kyber);

        var goodKey = kyber.GenerateKey(z, d);
        var badKey = keyManipulator.ManipulateEncapsulationKey(goodKey.ek);
        
        var badKeyShouldFailResult = kyber.EncapsulationKeyCheck(badKey);
        var goodKeyShouldPassResult = kyber.EncapsulationKeyCheck(goodKey.ek);
        
        Assert.Multiple(() =>
        {
            Assert.That(badKey, Has.Length.EqualTo(goodKey.ek.Length), "Should be the same length");
            Assert.That(badKeyShouldFailResult, Is.False, "Bad key should fail encapsulationKeyCheck");
            Assert.That(goodKeyShouldPassResult, Is.True, "Good key should pass encapsulationKeyCheck");
        });
    }
}
