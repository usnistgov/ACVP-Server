// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.SHA.NativeFastSha;
using NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Manipulators;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

[TestFixture, FastCryptoTest]
public class DecryptPassDecapFailCiphertextManipulatorTests
{
    [Test]
    [Combinatorial]
    [Repeat(5)]
    public void ShouldGenerateCiphertextThatPassesDecryptButFailsDecapsulation(
        [Values(SMAUGTParameterSet.SMAUG_T_MODE_1,
                SMAUGTParameterSet.SMAUG_T_MODE_3,
                SMAUGTParameterSet.SMAUG_T_MODE_5,
                SMAUGTParameterSet.SMAUG_T_MODE_T)] SMAUGTParameterSet parameterSet)
    {
        // Random tests are not ideal, but this will work on all inputs
        var rand = new Random800_90();
        var smaugt = new SMAUGT(new SMAUGTParameters(parameterSet), new NativeShaFactory());

        var keyPair = smaugt.GenerateKey(rand.GetRandomBitString(256).ToBytes(), rand.GetRandomBitString(256).ToBytes());
        var encap = smaugt.Encapsulate(keyPair.ek, rand.GetRandomBitString(8 * smaugt.Param.MessageLength).ToBytes());
        var decap = smaugt.Decapsulate(keyPair.dk, encap.c);

        // Start with a valid encapsulation and decapsulation
        Assert.Multiple(() =>
        {
            Assert.That(decap.implicitRejection, Is.False);
            Assert.That(encap.K, Is.EqualTo(decap.sharedKey));
        });

        // Manipulate the ciphertext
        var manipulatedC = new DecryptPassDecapFailCiphertextManipulator(smaugt).ManipulateCiphertext(keyPair.dk, encap.c);
        Assert.That(manipulatedC, Is.Not.EqualTo(encap.c));
        Assert.That(smaugt.CiphertextCheck(manipulatedC), Is.True);

        // Manipulated ciphertext will "pass" PKE.Dec by decrypting to the original mu
        var dkPke = smaugt.SplitDecapsulationKey(keyPair.dk).dkPke;
        Assert.That(smaugt.PkeDecrypt(dkPke, manipulatedC), Is.EqualTo(smaugt.PkeDecrypt(dkPke, encap.c)));

        // But fail decapsulation overall because of the re-encryption check on the decrypted value
        var decap2 = smaugt.Decapsulate(keyPair.dk, manipulatedC);
        Assert.That(decap2.implicitRejection, Is.True);
        Assert.That(decap2.sharedKey, Is.Not.EqualTo(encap.K));
    }
}
