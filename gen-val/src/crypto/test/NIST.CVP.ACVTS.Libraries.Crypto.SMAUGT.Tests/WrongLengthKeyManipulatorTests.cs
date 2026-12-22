// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.SHA.NativeFastSha;
using NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Manipulators;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

[TestFixture, FastCryptoTest]
public class WrongLengthKeyManipulatorTests
{
    [Test]
    [Combinatorial]
    [Repeat(5)]
    public void ShouldMakeTheKeyChecksFail(
        [Values(SMAUGTParameterSet.SMAUG_T_MODE_1,
                SMAUGTParameterSet.SMAUG_T_MODE_3,
                SMAUGTParameterSet.SMAUG_T_MODE_5,
                SMAUGTParameterSet.SMAUG_T_MODE_T)] SMAUGTParameterSet parameterSet,
        [Values(false, true)] bool longer)
    {
        var rand = new Random800_90();
        var smaugt = new SMAUGT(new SMAUGTParameters(parameterSet), new NativeShaFactory());
        var (ek, dk) = smaugt.GenerateKey(rand.GetRandomBitString(256).ToBytes(), rand.GetRandomBitString(256).ToBytes());

        // Start with keys that pass both checks
        Assert.Multiple(() =>
        {
            Assert.That(smaugt.EncapsulationKeyCheck(ek), Is.True);
            Assert.That(smaugt.DecapsulationKeyCheck(dk), Is.True);
        });

        var manipulator = new WrongLengthKeyManipulator(rand);
        var badEk = manipulator.ManipulateKey(ek, longer);
        var badDk = manipulator.ManipulateKey(dk, longer);
        var change = longer ? 1 : -1;

        Assert.Multiple(() =>
        {
            Assert.That(badEk.Length - ek.Length, Is.EqualTo(change));
            Assert.That(badDk.Length - dk.Length, Is.EqualTo(change));
            Assert.That(SharesPrefix(ek, badEk), Is.True, "The manipulated ek should keep the bytes of the original");
            Assert.That(SharesPrefix(dk, badDk), Is.True, "The manipulated dk should keep the bytes of the original");
            Assert.That(smaugt.EncapsulationKeyCheck(badEk), Is.False);
            Assert.That(smaugt.DecapsulationKeyCheck(badDk), Is.False);
        });
    }

    /// <summary>
    /// Whether the two keys agree on every byte they both have
    /// </summary>
    private static bool SharesPrefix(byte[] original, byte[] manipulated)
    {
        var common = System.Math.Min(original.Length, manipulated.Length);
        return original.Take(common).SequenceEqual(manipulated.Take(common));
    }
}
