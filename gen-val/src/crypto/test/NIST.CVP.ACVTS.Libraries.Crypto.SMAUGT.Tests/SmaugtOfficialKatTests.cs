// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Collections.Generic;
using System.IO;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.SHA.NativeFastSha;
using NIST.CVP.ACVTS.Tests.Core;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

/// <summary>
/// The official KAT of the SMAUG-T reference implementation (KATFiles/PQCkemKAT_smaugt_*.rsp, 100 cases per
/// parameter set, unchanged since version 1.2.0). Each case gives only the 48-byte DRBG seed; the inputs are
/// recovered by replaying the NIST KAT DRBG in the order PQCgenKAT_kem.c calls it: d, seed, then mu.
/// </summary>
[TestFixture]
[FastCryptoTest]
public class SmaugtOfficialKatTests
{
    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchOfficialKat(SMAUGTParameterSet parameterSet)
    {
        var smaugt = new SMAUGT(new SMAUGTParameters(parameterSet), new NativeShaFactory());
        var cases = ReadRsp(parameterSet);

        Assert.That(cases, Has.Count.EqualTo(100));

        Assert.Multiple(() =>
        {
            foreach (var c in cases)
            {
                var count = c["count"];
                var drbg = new NistKatDrbg(Convert.FromHexString(c["seed"]));
                var d = drbg.RandomBytes(SMAUGT.SeedLength);
                var seed = drbg.RandomBytes(SMAUGT.SeedLength);

                var key = smaugt.GenerateKey(d, seed);
                Assert.That(key.ek, Is.EqualTo(Convert.FromHexString(c["pk"])), $"pk, count {count}");
                Assert.That(key.dk, Is.EqualTo(Convert.FromHexString(c["sk"])), $"sk, count {count}");

                var mu = drbg.RandomBytes(smaugt.Param.MessageLength);
                var encapsulation = smaugt.Encapsulate(key.ek, mu);
                Assert.That(encapsulation.c, Is.EqualTo(Convert.FromHexString(c["ct"])), $"ct, count {count}");
                Assert.That(encapsulation.K, Is.EqualTo(Convert.FromHexString(c["ss"])), $"ss, count {count}");

                var decapsulation = smaugt.Decapsulate(key.dk, encapsulation.c);
                Assert.That(decapsulation.sharedKey, Is.EqualTo(Convert.FromHexString(c["ss"])), $"decapsulated ss, count {count}");
                Assert.That(decapsulation.implicitRejection, Is.False, $"implicit rejection, count {count}");
            }
        });
    }

    [Test]
    public void DrbgShouldGiveTheFirstSeedOfTheRequestFile()
    {
        // PQCgenKAT_kem.c seeds the DRBG with 0, 1, ..., 47 and draws the 48-byte seed of each case from it
        var entropy = new byte[48];
        for (var i = 0; i < entropy.Length; i++)
        {
            entropy[i] = (byte)i;
        }

        var drbg = new NistKatDrbg(entropy);
        var cases = ReadRsp(SMAUGTParameterSet.SMAUG_T_MODE_1);

        Assert.That(drbg.RandomBytes(48), Is.EqualTo(Convert.FromHexString(cases[0]["seed"])));
        Assert.That(drbg.RandomBytes(48), Is.EqualTo(Convert.FromHexString(cases[1]["seed"])));
    }

    /// <summary>
    /// The cases of a .rsp file: "name = hex" lines, one block per count
    /// </summary>
    private static List<Dictionary<string, string>> ReadRsp(SMAUGTParameterSet parameterSet)
    {
        var fileName = $"PQCkemKAT_{KatFile.ModeName(parameterSet)}.rsp";
        var path = Utilities.GetConsistentTestingStartPath(typeof(SmaugtOfficialKatTests), $@".\KATFiles\{fileName}");
        var cases = new List<Dictionary<string, string>>();

        foreach (var line in File.ReadLines(path))
        {
            var separator = line.IndexOf(" = ", StringComparison.Ordinal);
            if (line.StartsWith('#') || separator < 0)
            {
                continue;
            }

            var name = line[..separator];
            var value = line[(separator + 3)..].Trim();
            if (name == "count")
            {
                cases.Add(new Dictionary<string, string>());
            }

            cases[^1][name] = value;
        }

        return cases;
    }
}
