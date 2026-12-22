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
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

/// <summary>
/// KEM vectors from the C reference implementation (KATFiles/smaugt_kem_vectors.jsonl): derived inputs,
/// plus the all-zero (count -1) and all-0xFF (count -2) inputs. Each case also has a ciphertext with one bit
/// flipped, which must decapsulate to the implicit-rejection key.
/// </summary>
[TestFixture]
[FastCryptoTest]
public class SmaugtKatFileTests
{
    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchKemVectors(SMAUGTParameterSet parameterSet)
    {
        var smaugt = new SMAUGT(new SMAUGTParameters(parameterSet), new NativeShaFactory());
        var vectors = KatFile.Read(KatFile.KemVectors, parameterSet);

        Assert.That(vectors.Select(v => v.Count()), Does.Contain(-1).And.Contain(-2).And.Contain(0));

        Assert.Multiple(() =>
        {
            foreach (var v in vectors)
            {
                var count = v.Count();

                var key = smaugt.GenerateKey(v.Bytes("d"), v.Bytes("seed"));
                Assert.That(key.ek, Is.EqualTo(v.Bytes("ek")), $"ek, case {count}");
                Assert.That(key.dk, Is.EqualTo(v.Bytes("dk")), $"dk, case {count}");

                var encap = smaugt.Encapsulate(v.Bytes("ek"), v.Bytes("mu"));
                Assert.That(encap.c, Is.EqualTo(v.Bytes("c")), $"c, case {count}");
                Assert.That(encap.K, Is.EqualTo(v.Bytes("k")), $"K, case {count}");

                var decap = smaugt.Decapsulate(v.Bytes("dk"), v.Bytes("c"));
                Assert.That(decap.sharedKey, Is.EqualTo(v.Bytes("k")), $"decapsulated K, case {count}");
                Assert.That(decap.implicitRejection, Is.False, $"rejection of the valid ciphertext, case {count}");

                var rejected = smaugt.Decapsulate(v.Bytes("dk"), v.Bytes("cBad"));
                Assert.That(rejected.sharedKey, Is.EqualTo(v.Bytes("kBad")), $"key for the modified ciphertext, case {count}");
                Assert.That(rejected.implicitRejection, Is.EqualTo(v.Flag("rejected")), $"rejection of the modified ciphertext, case {count}");

                Assert.That(smaugt.EncapsulationKeyCheck(key.ek), Is.True, $"encapsulation key check, case {count}");
                Assert.That(smaugt.DecapsulationInputCheck(key.dk, encap.c), Is.True, $"decapsulation input check, case {count}");
            }
        });
    }
}
