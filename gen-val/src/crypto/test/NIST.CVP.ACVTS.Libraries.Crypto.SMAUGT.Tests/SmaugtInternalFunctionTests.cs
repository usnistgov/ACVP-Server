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
using NIST.CVP.ACVTS.Libraries.Math.Helpers;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

/// <summary>
/// Per-function vectors from the C reference implementation (KATFiles/smaugt_internal_vectors.jsonl).
/// Where the KEM vectors only say that something differs, these say which algorithm of the standard differs.
/// </summary>
[TestFixture]
[FastCryptoTest]
public class SmaugtInternalFunctionTests
{
    /// <summary>
    /// A SMAUG-T instance for a parameter set
    /// </summary>
    private static SMAUGT Create(SMAUGTParameterSet parameterSet) => new(new SMAUGTParameters(parameterSet), new NativeShaFactory());

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchExtSeedAndExpandS(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, parameterSet))
            {
                var (seedSk, seedPk) = smaugt.ExtSeed(v.Bytes("seed"));
                Assert.That(seedSk, Is.EqualTo(v.Bytes("seedSk")), $"seed_sk, case {v.Count()}");
                Assert.That(seedPk, Is.EqualTo(v.Bytes("seedPk")), $"seed_pk, case {v.Count()}");
                Assert.That(smaugt.PackDecK(smaugt.ExpandS(v.Bytes("seedSk"))), Is.EqualTo(v.Bytes("s")), $"ExpandS, case {v.Count()}");
            }
        });
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchExpandA(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, parameterSet))
            {
                var a = smaugt.ExpandA(v.Bytes("seedPk"));
                var packed = a.SelectMany(row => row.SelectMany(smaugt.PackRingQ)).ToArray();
                Assert.That(packed, Is.EqualTo(v.Bytes("a")), $"ExpandA, case {v.Count()}");
            }
        });
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchDGaussianAndPublicVector(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, parameterSet))
            {
                var e = smaugt.DGaussian(v.Bytes("seedSk"));
                Assert.That(e.SelectMany(poly => poly).ToArray(), Is.EqualTo(v.SignedBytes("e")), $"dGaussian, case {v.Count()}");

                var b = smaugt.ComputePublicVector(smaugt.ExpandA(v.Bytes("seedPk")), smaugt.ExpandS(v.Bytes("seedSk")), e);
                Assert.That(smaugt.PackRingVec(b), Is.EqualTo(v.Bytes("b")), $"b = e - A * s, case {v.Count()}");
            }
        });
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchPkeKeyGen(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, parameterSet))
            {
                var (ekPke, dkPke) = smaugt.PkeKeyGen(v.Bytes("seed"));
                Assert.That(ekPke, Is.EqualTo(v.Bytes("ekPke")), $"ek_pke, case {v.Count()}");
                Assert.That(dkPke, Is.EqualTo(v.Bytes("dkPke")), $"dk_pke, case {v.Count()}");
            }
        });
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchHwt(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, parameterSet))
            {
                var r = smaugt.Hwt(v.Bytes("hwtSeed"));
                Assert.That(r != null, Is.EqualTo(v.Flag("hwtOk")), $"HWT success, case {v.Count()}");
                if (r != null)
                {
                    Assert.That(smaugt.PackSPoly(r), Is.EqualTo(v.Bytes("hwt")), $"HWT, case {v.Count()}");
                }
            }
        });
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchExpandRAndSpCbd(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, parameterSet))
            {
                Assert.That(smaugt.PackDecK(smaugt.ExpandR(v.Bytes("seedR"))), Is.EqualTo(v.Bytes("r")), $"ExpandR, case {v.Count()}");
                Assert.That(smaugt.PackSPoly(smaugt.SpCbd(v.Bytes("cbdBuf"))), Is.EqualTo(v.Bytes("cbd")), $"spCBD, case {v.Count()}");
            }
        });
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchDGaussianPoly(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, parameterSet))
            {
                var poly = smaugt.DGaussianPoly(smaugt.Prf(v.Bytes("dgSeed"), 320));
                Assert.That(poly, Is.EqualTo(v.SignedBytes("dg")), $"dGaussianPoly, case {v.Count()}");
            }
        });
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchPkeEncryptUnpackAndDecrypt(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, parameterSet))
            {
                var c = smaugt.PkeEncrypt(v.Bytes("ekPke"), v.Bytes("mu"), v.Bytes("seedR"));
                Assert.That(c, Is.EqualTo(v.Bytes("c")), $"PKE.Enc, case {v.Count()}");

                var (c1, c2) = smaugt.UnpackCT(v.Bytes("c"));
                Assert.That(c1.SelectMany(poly => poly).ToArray(), Is.EqualTo(v.UInt16("c1")), $"UnpackCT c1, case {v.Count()}");
                Assert.That(c2, Is.EqualTo(v.UInt16("c2")), $"UnpackCT c2, case {v.Count()}");

                Assert.That(smaugt.PkeDecrypt(v.Bytes("dkPke"), v.Bytes("c")), Is.EqualTo(v.Bytes("muDec")), $"PKE.Dec, case {v.Count()}");
            }
        });
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void ShouldMatchHashes(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, parameterSet))
            {
                var h = smaugt.HashH(v.Bytes("ekPke"));
                Assert.That(h, Is.EqualTo(v.Bytes("hashH")), $"HashH, case {v.Count()}");

                var (a, b) = smaugt.HashG(v.Bytes("mu").Concatenate(h));
                Assert.That(a.Concatenate(b), Is.EqualTo(v.Bytes("hashG")), $"HashG, case {v.Count()}");
            }
        });
    }

    [Test]
    public void ShouldMatchD2EncodingForTiMER()
    {
        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_T);

        Assert.Multiple(() =>
        {
            foreach (var v in KatFile.Read(KatFile.InternalVectors, SMAUGTParameterSet.SMAUG_T_MODE_T))
            {
                Assert.That(smaugt.EncodeMessage(v.Bytes("mu")), Is.EqualTo(v.UInt16("d2Ecd")), $"D2Ecd, case {v.Count()}");
                Assert.That(smaugt.DecodeMessage(v.UInt16("d2In")), Is.EqualTo(v.Bytes("d2Out")), $"D2Dcd, case {v.Count()}");
            }
        });
    }
}
