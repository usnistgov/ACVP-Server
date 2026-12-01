using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Manipulators;
using NIST.CVP.ACVTS.Libraries.Crypto.SHA.NativeFastSha;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Tests;

[TestFixture, FastCryptoTest]
public class DecryptPassDecapFailCiphertextManipulatorTests
{
    [Test]
    [TestCase(MLKEMParameterSet.ML_KEM_512)]
    [TestCase(MLKEMParameterSet.ML_KEM_768)]
    [TestCase(MLKEMParameterSet.ML_KEM_1024)]
    public void ShouldGenerateCiphertextThatPassesDecryptButFailsDecapsulation(MLKEMParameterSet parameterSet)
    {
        var kyber = new MLKEM(new MLKEMParameters(parameterSet), new NativeShaFactory());
        
        var keyPair = kyber.GenerateKey(new byte[32], new byte[32]);
        var encap = kyber.Encapsulate(keyPair.ek, new BitString("000102030405060708090A0B0C0D0E0F101112131415161718191A1B1C1D1E1F").ToBytes());
        var decap = kyber.Decapsulate(keyPair.dk, encap.c);
        
        // Start with a valid encapsulation and decapsulation
        Assert.Multiple(() =>
        {
            Assert.That(decap.implicitRejection, Is.False);
            Assert.That(encap.K, Is.EqualTo(decap.sharedKey));
        });

        // Manipulate the ciphertext
        var manipulatedC = new DecryptPassDecapFailCiphertextManipulator(kyber).ManipulateCiphertext(keyPair.dk, encap.c);

        // Manipulated ciphertext will "pass" K-PKE_Decrypt by decrypting to the original m
        var decrypt = kyber.K_Pke_Decrypt(keyPair.dk, manipulatedC);
        Assert.That(decrypt, Is.EqualTo(kyber.K_Pke_Decrypt(keyPair.dk, encap.c)));
        
        // But fail decapsulation overall because of the re-K-PKE_Encrypt check on the decrypted value
        var decap2 = kyber.Decapsulate(keyPair.dk, manipulatedC);
        Assert.That(decap2.implicitRejection, Is.True);
    }
}
