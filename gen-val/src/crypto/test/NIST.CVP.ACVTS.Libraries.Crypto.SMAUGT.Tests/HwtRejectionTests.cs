// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.SHA.NativeFastSha;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

/// <summary>
/// Rejection sampling in HWT (RejSampleMod), the only place where key generation resamples. Each HWT call reads
/// 308 16-bit values: one for each of the 256 indices and 52 spare ones. Four paths:
///   (1) no rejection, (2) at least one rejection, so spare values are used,
///   (3) two or more rejections in one call, (4) more than 52 rejections, so HWT fails and ExpandS retries.
/// </summary>
[TestFixture, FastCryptoTest]
public class HwtRejectionTests
{
    private const int SpareValues = 52;

    /// <summary>
    /// A SMAUG-T instance for a parameter set
    /// </summary>
    private static SMAUGT Create(SMAUGTParameterSet parameterSet) => new(new SMAUGTParameters(parameterSet), new NativeShaFactory());

    #region RejSampleMod paths with chosen input

    // 0xFFFF is never rejected: 65535 * s = 65536 * s - s, so the low half is 65536 - s >= 65536 mod s.
    // 0 is rejected for every s that does not divide 2^16: the low half is 0 < 65536 mod s.
    private static int[] AllAccepted() => Enumerable.Repeat(0xFFFF, 256 + SpareValues).ToArray();

    [Test]
    public void ShouldCountNoRejection()
    {
        var si = Create(SMAUGTParameterSet.SMAUG_T_MODE_1).RejSampleMod(AllAccepted(), out var rejections);

        Assert.Multiple(() =>
        {
            Assert.That(si, Is.Not.Null);
            Assert.That(rejections, Is.EqualTo(0));
        });
    }

    [Test]
    public void ShouldCountOneRejection()
    {
        // Index 1 (s = 255) rejects 0 and takes spare value 256
        var rand = AllAccepted();
        rand[1] = 0;

        var si = Create(SMAUGTParameterSet.SMAUG_T_MODE_1).RejSampleMod(rand, out var rejections);

        Assert.Multiple(() =>
        {
            Assert.That(rejections, Is.EqualTo(1));
            Assert.That(si, Is.EqualTo(Create(SMAUGTParameterSet.SMAUG_T_MODE_1).RejSampleMod(AllAccepted())));
        });
    }

    [Test]
    public void ShouldCountTwoRejectionsAtOneIndex()
    {
        // Index 1 rejects its own value and spare value 256, then takes spare value 257
        var rand = AllAccepted();
        rand[1] = 0;
        rand[256] = 0;

        var si = Create(SMAUGTParameterSet.SMAUG_T_MODE_1).RejSampleMod(rand, out var rejections);

        Assert.Multiple(() =>
        {
            Assert.That(rejections, Is.EqualTo(2));
            Assert.That(si, Is.EqualTo(Create(SMAUGTParameterSet.SMAUG_T_MODE_1).RejSampleMod(AllAccepted())));
        });
    }

    [Test]
    public void ShouldCountTwoRejectionsAtTwoIndices()
    {
        // Index 1 (s = 255, 65536 mod s = 1) takes spare value 256 and index 2 (s = 254, 65536 mod s = 4) takes 257
        var rand = AllAccepted();
        rand[1] = 0;
        rand[2] = 0;

        var si = Create(SMAUGTParameterSet.SMAUG_T_MODE_1).RejSampleMod(rand, out var rejections);

        Assert.Multiple(() =>
        {
            Assert.That(rejections, Is.EqualTo(2));
            Assert.That(si, Is.EqualTo(Create(SMAUGTParameterSet.SMAUG_T_MODE_1).RejSampleMod(AllAccepted())));
        });
    }

    [Test]
    public void ShouldFailOnTheRejectionAfterTheLastSpareValue()
    {
        // 52 rejections use every spare value; the 53rd finds none left
        var exactlyEnough = AllAccepted();
        for (var j = 0; j < SpareValues; j++)
        {
            exactlyEnough[256 + j] = 0;
        }
        exactlyEnough[1] = 0;
        exactlyEnough[^1] = 0xFFFF;     // index 1 rejects its own value and 51 spare ones, then takes the last

        var oneTooMany = AllAccepted();
        for (var j = 0; j < SpareValues; j++)
        {
            oneTooMany[256 + j] = 0;
        }
        oneTooMany[1] = 0;

        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_1);
        var passed = smaugt.RejSampleMod(exactlyEnough, out var rejectionsPassed);
        var failed = smaugt.RejSampleMod(oneTooMany, out var rejectionsFailed);

        Assert.Multiple(() =>
        {
            Assert.That(passed, Is.Not.Null);
            Assert.That(rejectionsPassed, Is.EqualTo(SpareValues));
            Assert.That(failed, Is.Null);
            Assert.That(rejectionsFailed, Is.EqualTo(SpareValues + 1));
        });
    }

    #endregion

    #region The rejection counts reported for key generation

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void KeyGenShouldReportOneHwtCallPerPolynomialAndKeepExpandSUnchanged(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);
        var rand = new Random800_90();

        for (var i = 0; i < 50; i++)
        {
            var seed = rand.GetRandomBitString(256).ToBytes();
            var (seedSk, _) = smaugt.ExtSeed(seed);

            var counted = new List<int>();
            var s = smaugt.ExpandS(seedSk, counted);

            Assert.Multiple(() =>
            {
                Assert.That(smaugt.HwtRejectionsInKeyGen(seed), Is.EqualTo(counted));
                Assert.That(counted, Has.Count.EqualTo(smaugt.Param.K));
                Assert.That(counted.All(r => r is >= 0 and <= SpareValues), Is.True);
                Assert.That(s, Is.EqualTo(smaugt.ExpandS(seedSk)));
            });
        }
    }

    [Test]
    public void SampledRejectionRateShouldMatchTheComputedProbability()
    {
        // 4000 HWT calls: the standard error of each rate is about 0.007, the tolerance 0.03
        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_1);
        var rand = new Random800_90();
        const int calls = 4000;

        var counts = Enumerable.Range(0, calls)
            .Select(_ =>
            {
                smaugt.Hwt(rand.GetRandomBitString(8 * 34).ToBytes(), out var rejections);
                return rejections;
            })
            .ToList();

        Assert.Multiple(() =>
        {
            Assert.That(counts.Count(r => r >= 1) / (double)calls, Is.EqualTo(1 - ProbabilityOfNoRejection()).Within(0.03));
            Assert.That(counts.Average(), Is.EqualTo(ExpectedRejections()).Within(0.03));
        });
    }

    #endregion

    #region Probabilities, with the values given in the analysis of HWT resampling

    // Probability that one draw at index i is rejected: (2^16 mod (256 - i)) / 2^16
    private static IEnumerable<double> RejectionProbabilities() =>
        Enumerable.Range(0, 256).Select(i => (65536 % (256 - i)) / 65536.0);

    /// <summary>
    /// Probability that an HWT call rejects no draw: every index accepts its first draw
    /// </summary>
    private static double ProbabilityOfNoRejection() => RejectionProbabilities().Aggregate(1.0, (acc, p) => acc * (1 - p));

    /// <summary>
    /// Expected number of rejections in one HWT call, the sum of the geometric means p / (1 - p) over the indexes
    /// </summary>
    private static double ExpectedRejections() => RejectionProbabilities().Sum(p => p / (1 - p));

    // Exactly one rejection: one index rejects once and every other index accepts its first draw
    private static double ProbabilityOfTwoOrMoreRejections()
    {
        var none = ProbabilityOfNoRejection();
        return 1 - none - none * RejectionProbabilities().Sum();
    }

    [Test]
    public void ShouldMatchThePerCallProbabilities()
    {
        Assert.Multiple(() =>
        {
            Assert.That(RejectionProbabilities().Max(), Is.EqualTo(225 / 65536.0), "largest per-draw probability, at s = 241");
            Assert.That(RejectionProbabilities().Count(p => p == 0), Is.EqualTo(9), "s a power of two");
            Assert.That(ProbabilityOfNoRejection(), Is.EqualTo(0.805615).Within(5e-7));
            Assert.That(RejectionProbabilities().Sum(), Is.EqualTo(0.2160).Within(5e-5));
            Assert.That(ExpectedRejections(), Is.EqualTo(0.2163).Within(5e-5));
            Assert.That(ProbabilityOfTwoOrMoreRejections(), Is.EqualTo(0.020393).Within(5e-7));
        });
    }

    [Test]
    public void ShouldMatchTheProbabilityThatHwtFails()
    {
        // Distribution of the total rejections R, a sum of 256 geometric variables, truncated at 300
        const int max = 300;
        var distribution = new double[max + 1];
        distribution[0] = 1;

        foreach (var p in RejectionProbabilities())
        {
            var next = new double[max + 1];
            for (var r = 0; r <= max; r++)
            {
                var pg = 1 - p;     // P(G = g) = p^g (1 - p)
                for (var g = 0; r + g <= max && pg > 0; g++, pg *= p)
                {
                    next[r + g] += distribution[r] * pg;
                }
            }
            distribution = next;
        }

        var failure = distribution.Skip(SpareValues + 1).Sum();

        Assert.That(System.Math.Log2(failure), Is.EqualTo(-334.6).Within(0.05));
    }

    // k is 2, 3, 4, 2 for MODE 1, 3, 5, T
    [Test]
    [TestCase(2, 0.3510, 0.0404, 2.0e-5, 0.36, 112)]
    [TestCase(3, 0.4771, 0.0599, 9.1e-8, 0.21, 75)]
    [TestCase(4, 0.5788, 0.0791, 4.1e-10, 0.13, 56)]
    public void ShouldMatchTheKeyGenProbabilities(int k, double anyRejection, double twoInOneCall, double missAnyIn25, double missTwoIn25, int casesFor99Percent)
    {
        // A key generation makes k HWT calls with different seeds
        var none = System.Math.Pow(ProbabilityOfNoRejection(), k);
        var notTwo = System.Math.Pow(1 - ProbabilityOfTwoOrMoreRejections(), k);

        Assert.Multiple(() =>
        {
            Assert.That(1 - none, Is.EqualTo(anyRejection).Within(5e-5));
            Assert.That(1 - notTwo, Is.EqualTo(twoInOneCall).Within(5e-5));
            Assert.That(System.Math.Pow(none, 25), Is.EqualTo(missAnyIn25).Within(missAnyIn25 * 0.03));
            Assert.That(System.Math.Pow(notTwo, 25), Is.EqualTo(missTwoIn25).Within(0.005));
            Assert.That((int)System.Math.Ceiling(System.Math.Log(0.01) / System.Math.Log(notTwo)), Is.EqualTo(casesFor99Percent));
        });
    }

    #endregion
}
