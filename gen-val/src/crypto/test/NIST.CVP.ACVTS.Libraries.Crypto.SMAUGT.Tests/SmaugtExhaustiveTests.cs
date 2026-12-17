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
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

/// <summary>
/// Exhaustive and hand-worked checks of the samplers, rounding, message decoding and packing. Each one compares
/// the implementation with a rule stated in the standard (a distribution, a rounding definition, a bit order),
/// not with the implementation itself.
/// </summary>
[TestFixture]
[FastCryptoTest]
public class SmaugtExhaustiveTests
{
    /// <summary>
    /// A SMAUG-T instance for a parameter set
    /// </summary>
    private static SMAUGT Create(SMAUGTParameterSet parameterSet) => new(new SMAUGTParameters(parameterSet), new NativeShaFactory());

    #region Samplers

    [Test]
    public void DGaussianPolyShouldHaveTheStandardDeviationOfTheStandard()
    {
        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_1);
        var counts = new int[7];

        // A coefficient reads one bit from each of 10 bytes: 9 bits for the magnitude and 1 for the sign.
        // Four buffers of 256 coefficients put each of the 1,024 bit patterns in exactly one coefficient.
        for (var block = 0; block < 4; block++)
        {
            var buf = new byte[320];
            for (var slot = 0; slot < 256; slot++)
            {
                var pattern = block * 256 + slot;
                for (var bit = 0; bit < 10; bit++)
                {
                    if (((pattern >> bit) & 1) == 1)
                    {
                        buf[10 * (slot / 8) + bit] |= (byte)(1 << (slot % 8));
                    }
                }
            }

            foreach (var value in smaugt.DGaussianPoly(buf))
            {
                counts[value + 3]++;
            }
        }

        // Out of 1,024 patterns: 0 for 382, each of +-1 for 247, +-2 for 67 and +-3 for 7. The variance is
        // 1156 / 1024 = 1.0625^2, the standard deviation the standard gives for dGaussianPoly.
        Assert.That(counts, Is.EqualTo(new[] { 7, 67, 247, 382, 247, 67, 7 }));
        var sumOfSquares = Enumerable.Range(0, 7).Sum(i => counts[i] * (i - 3) * (i - 3));
        Assert.That(sumOfSquares, Is.EqualTo(1156));
    }

    [Test]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_1, 32, 192)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_3, 64, 128)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_5, 48, 160)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_T, 32, 192)]
    public void SpCbdShouldHaveTheDistributionOfTheStandard(SMAUGTParameterSet parameterSet, int expectedEachSign, int expectedZero)
    {
        // Every Lcbd-bit pattern appears equally often over the 256 coefficients. The standard gives the
        // probability of each of +1 and -1 as 1/8 (spCBD1), 1/4 (CBD) and 3/16 (spCBD2).
        var smaugt = Create(parameterSet);
        var patterns = Enumerable.Range(0, smaugt.Param.N).Select(i => i % (1 << smaugt.Param.Lcbd)).ToArray();

        var r = smaugt.SpCbd(SMAUGT.BitPack(patterns, smaugt.Param.Lcbd));

        Assert.That(r.Count(x => x == 1), Is.EqualTo(expectedEachSign), "+1");
        Assert.That(r.Count(x => x == -1), Is.EqualTo(expectedEachSign), "-1");
        Assert.That(r.Count(x => x == 0), Is.EqualTo(expectedZero), "0");
    }

    [Test]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_1, 0x03, 0, 1)]   // a = b = 1, c = 0
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_1, 0x07, 0, -1)]  // a = b = c = 1
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_1, 0x05, 0, 0)]   // a = 1, b = 0
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_1, 0x18, 1, 1)]   // bits 3 and 4: a = b = 1 for the second coefficient
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_3, 0x01, 0, 1)]   // a - b = 1
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_3, 0x02, 0, -1)]  // a - b = -1
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_3, 0x04, 1, 1)]   // bit 2 is a of the second coefficient
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_5, 0x05, 0, 1)]   // a = 1, c = 1, d = 0
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_5, 0x0D, 0, -1)]  // a = 1, c = 1, d = 1
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_5, 0x03, 0, 0)]   // a = b = 1 but c = 0
    public void SpCbdShouldReadBitsFromTheLeastSignificantBit(SMAUGTParameterSet parameterSet, int firstByte, int index, int expected)
    {
        var smaugt = Create(parameterSet);
        var buf = new byte[32 * smaugt.Param.Lcbd];
        buf[0] = (byte)firstByte;

        var r = smaugt.SpCbd(buf);

        Assert.That(r[index], Is.EqualTo(expected));
        Assert.That(r.Where((_, i) => i != index), Is.All.EqualTo(0));
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void HwtShouldGiveExactlyHsCoefficientsOfPlusOrMinusOne(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);
        var rand = new Random800_90();

        Assert.Multiple(() =>
        {
            for (var i = 0; i < 200; i++)
            {
                var r = smaugt.Hwt(rand.GetRandomBitString(8 * 34).ToBytes());
                Assert.That(r, Is.Not.Null);
                Assert.That(r.Count(x => x != 0), Is.EqualTo(smaugt.Param.Hs), "Hamming weight");
                Assert.That(r.All(x => x is -1 or 0 or 1), Is.True, "coefficients in {-1, 0, 1}");
            }

            foreach (var poly in smaugt.ExpandS(rand.GetRandomBitString(256).ToBytes()))
            {
                Assert.That(poly.Count(x => x != 0), Is.EqualTo(smaugt.Param.Hs), "Hamming weight of each polynomial of s");
            }
        });
    }

    [Test]
    public void RejSampleModShouldReturnNullWhenTheInputRunsOut()
    {
        // With every input 0, every draw for a modulus s that does not divide 2^16 is rejected,
        // so the 52 spare values run out
        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_1);

        Assert.That(smaugt.RejSampleMod(new int[308]), Is.Null);
    }

    [Test]
    public void RejSampleModShouldMapTheLargestInputToTheLargestValue()
    {
        // 65535 * s = 65536 * s - s, so the high half is s - 1 and the low half 65536 - s is never below 65536 mod s
        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_1);
        var rand = Enumerable.Repeat(0xFFFF, 308).ToArray();

        var si = smaugt.RejSampleMod(rand);

        Assert.That(si, Is.EqualTo(Enumerable.Range(0, 256).Select(i => 255 - i).ToArray()));
    }

    [Test]
    public void RejSampleModShouldTakeTheNextSpareValueAfterARejection()
    {
        // s = 256 divides 2^16, so input 0 is accepted for the first value. For s = 255, 65536 mod 255 = 1 and
        // the low half of 0 * 255 is 0 < 1, so the second input is rejected and the first spare one (index 256) is used.
        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_1);
        var rand = Enumerable.Repeat(0xFFFF, 308).ToArray();
        rand[0] = 0;
        rand[1] = 0;

        var si = smaugt.RejSampleMod(rand);

        Assert.That(si[0], Is.EqualTo(0));
        Assert.That(si[1], Is.EqualTo(254));
        Assert.That(si[2..], Is.EqualTo(Enumerable.Range(2, 254).Select(i => 255 - i).ToArray()));
    }

    #endregion Samplers

    #region Rounding and message decoding

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void RoundShouldMatchTheDefinitionForEveryValueModuloQ(SMAUGTParameterSet parameterSet)
    {
        // Round1 and Round2 compute round(m/q * a) mod m with round(x) = floor(x + 1/2), so a tie rounds up.
        // For integers that is floor((2 * a * m + q) / (2 * q)) mod m.
        var smaugt = Create(parameterSet);
        var q = 1 << smaugt.Param.LogQ;
        var scaled = Enumerable.Range(0, q).Select(a => (ushort)(a << (16 - smaugt.Param.LogQ))).ToArray();

        foreach (var logM in new[] { smaugt.Param.LogP, smaugt.Param.LogPPrime })
        {
            var m = 1 << logM;
            var expected = Enumerable.Range(0, q).Select(a => (ushort)((2 * a * m + q) / (2 * q) % m)).ToArray();

            Assert.That(smaugt.Round(scaled, logM), Is.EqualTo(expected), $"rounding to 2^{logM}");
        }
    }

    [Test]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_1)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_3)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_5)]
    public void DecodeMessageShouldGiveOneForTheMiddleHalfOfEveryValue(SMAUGTParameterSet parameterSet)
    {
        // For MODE 1, 3 and 5 a coefficient decodes to 1 when it lies in [q/4, 3q/4), that is [16384, 49152)
        // in the 16-bit scale. 256 polynomials of 256 coefficients cover all 65,536 values.
        var smaugt = Create(parameterSet);

        for (var block = 0; block < 256; block++)
        {
            var v = Enumerable.Range(0, 256).Select(i => (ushort)(block * 256 + i)).ToArray();
            var mu = smaugt.DecodeMessage(v);

            for (var i = 0; i < 256; i++)
            {
                var expected = v[i] >= 16384 && v[i] < 49152 ? 1 : 0;
                Assert.That((mu[i / 8] >> (i % 8)) & 1, Is.EqualTo(expected), $"value {v[i]}");
            }
        }
    }

    [Test]
    public void D2DecodeBitShouldFollowTheDistanceRuleForEveryReachableValue()
    {
        // In PKE.Dec for MODE T a coefficient is c2 * 2^13 + <c1, s> * 2^8, a multiple of 256. D2Dcd gives 1 when
        // the distances of the two coefficients from q/2 = 32767 add up to less than q/2. All 65,536 pairs of
        // multiples of 256 are checked.
        static int Distance(int x) => System.Math.Abs((int)(short)(ushort)(x - 32767));

        for (var x = 0; x < 65536; x += 256)
        {
            for (var y = 0; y < 65536; y += 256)
            {
                var expected = Distance(x) + Distance(y) < 32767 ? 1 : 0;
                if (SMAUGT.D2DecodeBit((ushort)x, (ushort)y) != expected)
                {
                    Assert.Fail($"D2Dcd of ({x}, {y}) should be {expected}");
                }
            }
        }
    }

    [Test]
    [TestCase(32767, 32767, 1)]
    [TestCase(0, 0, 0)]
    [TestCase(32767, 32766, 1)]   // distances 0 + 1 < q/2
    [TestCase(0, 32767, 0)]       // distances 32767 + 0 is not less than q/2. Algorithm 29 would give 1 (it outputs 0 only
                                  // above 2^15 - 1); PKE.Dec never reaches it because the sum is a multiple of 256
    [TestCase(65535, 65535, 1)]   // the two distances 32768 add up to 2^16, which wraps to 0 as in the reference
                                  // implementation; PKE.Dec never reaches it because its coefficients are multiples of 256
    public void D2DecodeBitShouldMatchTheReferenceImplementationAtTheEdges(int x, int y, int expected)
    {
        Assert.That(SMAUGT.D2DecodeBit((ushort)x, (ushort)y), Is.EqualTo(expected));
    }

    [Test]
    public void D2EncodingShouldPutHalfOfQOnBothCoefficientsOfABit()
    {
        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_T);
        var mu = new byte[16];
        mu[0] = 0x01;

        var v = smaugt.EncodeMessage(mu);

        Assert.That(v[0], Is.EqualTo(32767));
        Assert.That(v[128], Is.EqualTo(32767));
        Assert.That(v.Count(x => x != 0), Is.EqualTo(2));
        Assert.That(smaugt.DecodeMessage(v), Is.EqualTo(mu));
    }

    #endregion Rounding and message decoding

    #region Packing

    [Test]
    public void BitPackShouldStartFromTheLeastSignificantBit()
    {
        // Width 10: 1 fills bit 0, then 1023 fills bits 10 to 19
        Assert.That(SMAUGT.BitPack([1, 1023, 0, 0], 10), Is.EqualTo(new byte[] { 0x01, 0xFC, 0x0F, 0x00, 0x00 }));
        // Width 3: 0b101 in bits 0 to 2, 0b010 in bits 3 to 5
        Assert.That(SMAUGT.BitPack([5, 2, 0, 0, 0, 0, 0, 0], 3), Is.EqualTo(new byte[] { 0x15, 0x00, 0x00 }));
    }

    [Test]
    public void BitPackShouldRoundTripEveryWidthUsed([Values(2, 3, 4, 5, 7, 8, 9, 10, 11)] int width)
    {
        var mask = (1 << width) - 1;
        var values = Enumerable.Range(0, 256).Select(i => (i * 37 + 11) & mask).ToArray();
        var allOnes = Enumerable.Repeat(mask, 256).ToArray();

        var packed = SMAUGT.BitPack(values, width);

        Assert.That(packed, Has.Length.EqualTo(32 * width));
        Assert.That(SMAUGT.BitUnpack(packed, width, 256), Is.EqualTo(values));
        Assert.That(SMAUGT.BitUnpack(SMAUGT.BitPack(allOnes, width), width, 256), Is.EqualTo(allOnes));
        Assert.That(SMAUGT.BitPack(allOnes, width), Is.All.EqualTo(0xFF));
    }

    [Test]
    [TestCaseSource(typeof(KatFile), nameof(KatFile.ParameterSets))]
    public void RingAndCiphertextPackingShouldRoundTrip(SMAUGTParameterSet parameterSet)
    {
        var smaugt = Create(parameterSet);
        var rand = new Random800_90();

        var packedB = rand.GetRandomBitString(8 * 32 * smaugt.Param.K * smaugt.Param.LogQ).ToBytes();
        var b = smaugt.UnpackRingVec(packedB);
        Assert.That(smaugt.PackRingVec(b), Is.EqualTo(packedB), "R_q vector");
        Assert.That(b.SelectMany(poly => poly).All(x => x % (1 << (16 - smaugt.Param.LogQ)) == 0), Is.True, "unpacked values are scaled");

        var c = rand.GetRandomBitString(8 * smaugt.Param.CiphertextLength).ToBytes();
        var (c1, c2) = smaugt.UnpackCT(c);
        Assert.That(smaugt.PackCT(c1, c2), Is.EqualTo(c), "ciphertext");
        Assert.That(c1.SelectMany(poly => poly).All(x => x < 1 << smaugt.Param.LogP), Is.True, "c1 below p");
        Assert.That(c2.All(x => x < 1 << smaugt.Param.LogPPrime), Is.True, "c2 below p'");
    }

    [Test]
    public void SecretPolynomialPackingShouldRoundTrip()
    {
        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_1);
        var rand = new Random800_90();
        var s = Enumerable.Range(0, 256).Select(_ => (short)rand.GetRandomInt(-1, 2)).ToArray();

        Assert.That(smaugt.UnpackSPoly(smaugt.PackSPoly(s)), Is.EqualTo(s));
        Assert.That(smaugt.PackSPoly(Enumerable.Repeat((short)1, 256).ToArray()), Is.All.EqualTo(0x00), "+1 is code 0");
        Assert.That(smaugt.PackSPoly(Enumerable.Repeat((short)-1, 256).ToArray()), Is.All.EqualTo(0xAA), "-1 is code 2");
    }

    [Test]
    public void SecretPolynomialCodeThreeShouldUnpackAsInTheReferenceImplementation()
    {
        // Key generation never writes code 3 and the standard does not say how to read it. Like the reference
        // implementation, UnpackSPoly computes 1 - 3 = -2. This test records that behaviour.
        var smaugt = Create(SMAUGTParameterSet.SMAUG_T_MODE_1);

        Assert.That(smaugt.UnpackSPoly(Enumerable.Repeat((byte)0xFF, 64).ToArray()), Is.All.EqualTo(-2));
    }

    #endregion Packing
}
