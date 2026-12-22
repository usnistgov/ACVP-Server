// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.
//
// This file is translated from the SMAUG-T reference implementation
// (https://github.com/CryptoLabInc/SMAUG-T), which is distributed under
// the MIT License:
//
//   Copyright (c) 2026 Team SMAUG-T
//
//   Permission is hereby granted, free of charge, to any person
//   obtaining a copy of this software and associated documentation
//   files (the "Software"), to deal in the Software without
//   restriction, including without limitation the rights to use,
//   copy, modify, merge, publish, distribute, sublicense, and/or sell
//   copies of the Software, and to permit persons to whom the
//   Software is furnished to do so, subject to the following
//   conditions:
//
//   The above copyright notice and this permission notice shall be
//   included in all copies or substantial portions of the Software.
//
//   THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
//   EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES
//   OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
//   NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT
//   HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY,
//   WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
//   FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR
//   OTHER DEALINGS IN THE SOFTWARE.

using System;
using System.Collections.Generic;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Math.Helpers;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT;

/// <summary>
/// SMAUG-T key encapsulation mechanism, KS X 3320. Algorithm numbers in the comments refer to that standard.
///
/// Polynomials in R_q are held as ushort coefficients scaled to 16 bits: a value x mod q is stored as x * 2^(16 - log2 q).
/// Because q, p and p' are powers of two, ring arithmetic is then arithmetic modulo 2^16. Polynomials with small
/// coefficients (the secret s, the ephemeral r and the error e) are held as short coefficients.
/// </summary>
public class SMAUGT : ISMAUGT
{
    public readonly SMAUGTParameters Param;
    private readonly IShake _shake128;
    private readonly IShake _shake256;
    private readonly ISha _sha3_256;
    private readonly ISha _sha3_512;

    /// <summary>
    /// Length in bytes of every seed and of the shared key
    /// </summary>
    public const int SeedLength = 32;

    /// <summary>
    /// Bytes of PRF output given to RejSampleMod in HWT (308 two-byte values)
    /// </summary>
    private const int HwtRandomLength = 616;

    /// <summary>
    /// Bytes of PRF output read by dGaussianPoly
    /// </summary>
    private const int GaussianBufferLength = 320;

    /// <summary>
    /// q/2 in the 16-bit scale used by D2Ecd and D2Dcd (2^15 - 1)
    /// </summary>
    private const int ScaledQHalf = 32767;

    /// <summary>
    /// Creates a SMAUG-T instance for one parameter set with the SHAKE128, SHAKE256, SHA3-256 and SHA3-512 instances
    /// the standard uses
    /// </summary>
    /// <param name="param">The parameters of the parameter set (Table 1 of KS X 3320)</param>
    /// <param name="shaFactory">Factory for the hash and XOF instances</param>
    public SMAUGT(SMAUGTParameters param, IShaFactory shaFactory)
    {
        Param = param;
        _shake128 = shaFactory.GetShakeInstance(new HashFunction(ModeValues.SHAKE, DigestSizes.d128));
        _shake256 = shaFactory.GetShakeInstance(new HashFunction(ModeValues.SHAKE, DigestSizes.d256));
        _sha3_256 = shaFactory.GetShaInstance(new HashFunction(ModeValues.SHA3, DigestSizes.d256));
        _sha3_512 = shaFactory.GetShaInstance(new HashFunction(ModeValues.SHA3, DigestSizes.d512));
    }

    #region KEM

    /// <summary>
    /// Algorithm 38, KEM.KeyGenInternal
    /// </summary>
    /// <param name="d">Implicit-rejection seed, 32 bytes</param>
    /// <param name="seed">Seed for PKE.KeyGen, 32 bytes</param>
    /// <returns>(encapsulation key ek, decapsulation key dk = dk_pke || d || ek_pke)</returns>
    public (byte[] ek, byte[] dk) GenerateKey(byte[] d, byte[] seed)
    {
        var (ekPke, dkPke) = PkeKeyGen(seed);
        var dk = dkPke.Concatenate(d).Concatenate(ekPke);

        return (ekPke, dk);
    }

    /// <summary>
    /// Algorithm 39, KEM.EncapInternal
    /// </summary>
    /// <param name="ek">Encapsulation key</param>
    /// <param name="mu">Message, MessageLength bytes</param>
    /// <returns>(shared key K, ciphertext c)</returns>
    public (byte[] K, byte[] c) Encapsulate(byte[] ek, byte[] mu)
    {
        var (seedR, k) = HashG(mu.Concatenate(HashH(ek)));
        var c = PkeEncrypt(ek, mu, seedR);

        return (k, c);
    }

    /// <summary>
    /// Algorithm 40, KEM.DecapInternal. k and kPrime are K and K' of the standard (FIPS 203 writes them K' and K-bar)
    /// </summary>
    /// <param name="dk">Decapsulation key</param>
    /// <param name="c">Ciphertext</param>
    /// <returns>(shared key, true when the re-encryption check failed and the implicit-rejection key is returned)</returns>
    public (byte[] sharedKey, bool implicitRejection) Decapsulate(byte[] dk, byte[] c)
    {
        var (dkPke, d, ekPke) = SplitDecapsulationKey(dk);

        var muPrime = PkeDecrypt(dkPke, c);
        var (seedR, k) = HashG(muPrime.Concatenate(HashH(ekPke)));
        var cPrime = PkeEncrypt(ekPke, muPrime, seedR);
        var (_, kPrime) = HashG(d.Concatenate(HashH(c)));

        if (!c.SequenceEqual(cPrime))
        {
            return (kPrime, true);
        }

        return (k, false);
    }

    /// <summary>
    /// Annex A.2: the length of ek, and that the packed vector b survives unpacking and packing again.
    /// q is a power of two, so the second part only fails for a key of the wrong length.
    /// </summary>
    public bool EncapsulationKeyCheck(byte[] ek)
    {
        if (ek.Length != Param.EncapsulationKeyLength)
        {
            return false;
        }

        var packedB = ek[SeedLength..];
        return packedB.SequenceEqual(PackRingVec(UnpackRingVec(packedB)));
    }

    /// <summary>
    /// Annex A.3: the length of dk. The standard defines no other check on dk.
    /// </summary>
    public bool DecapsulationKeyCheck(byte[] dk)
    {
        return dk.Length == Param.DecapsulationKeyLength;
    }

    /// <summary>
    /// Annex A.3: the length of the ciphertext
    /// </summary>
    public bool CiphertextCheck(byte[] c)
    {
        return c.Length == Param.CiphertextLength;
    }

    /// <summary>
    /// Annex A.3: the checks on both inputs of decapsulation, the lengths of dk and c
    /// </summary>
    /// <returns>True when both lengths are correct</returns>
    public bool DecapsulationInputCheck(byte[] dk, byte[] c)
    {
        return DecapsulationKeyCheck(dk) && CiphertextCheck(c);
    }

    /// <summary>
    /// Splits dk = dk_pke || d || ek_pke
    /// </summary>
    public (byte[] dkPke, byte[] d, byte[] ekPke) SplitDecapsulationKey(byte[] dk)
    {
        var dkPkeLength = 64 * Param.K;
        var dkPke = dk[..dkPkeLength];
        var d = dk[dkPkeLength..(dkPkeLength + SeedLength)];
        var ekPke = dk[(dkPkeLength + SeedLength)..];

        return (dkPke, d, ekPke);
    }

    #endregion KEM

    #region PKE

    /// <summary>
    /// Algorithm 32, PKE.KeyGen
    /// </summary>
    /// <param name="seed">32 bytes</param>
    /// <returns>(encryption key ek_pke, decryption key dk_pke)</returns>
    public (byte[] ekPke, byte[] dkPke) PkeKeyGen(byte[] seed)
    {
        var (seedSk, seedPk) = ExtSeed(seed);
        var s = ExpandS(seedSk);
        var a = ExpandA(seedPk);
        var e = DGaussian(seedSk);
        var b = ComputePublicVector(a, s, e);

        return (PackEncK(seedPk, b), PackDecK(s));
    }

    /// <summary>
    /// b = e - A * s mod q, the public vector of PKE.KeyGen
    /// </summary>
    /// <param name="a">Public matrix A, scaled</param>
    /// <param name="s">Secret vector</param>
    /// <param name="e">Error vector with small coefficients</param>
    /// <returns>b, scaled</returns>
    public ushort[][] ComputePublicVector(ushort[][][] a, short[][] s, short[][] e)
    {
        var shift = 16 - Param.LogQ;
        var b = new ushort[Param.K][];

        for (var i = 0; i < Param.K; i++)
        {
            var aTimesS = InnerProduct(a[i], s, shift);
            b[i] = new ushort[Param.N];
            for (var n = 0; n < Param.N; n++)
            {
                b[i][n] = Mod16((e[i][n] << shift) - aTimesS[n]);
            }
        }

        return b;
    }

    /// <summary>
    /// Algorithm 33, PKE.Enc
    /// </summary>
    /// <param name="ekPke">Encryption key</param>
    /// <param name="mu">Message, MessageLength bytes</param>
    /// <param name="seedR">32-byte seed for the ephemeral vector r</param>
    /// <returns>Ciphertext</returns>
    public byte[] PkeEncrypt(byte[] ekPke, byte[] mu, byte[] seedR)
    {
        var (seedPk, b) = UnpackEncK(ekPke);
        var a = ExpandA(seedPk);
        var r = ExpandR(seedR);
        var shift = 16 - Param.LogQ;

        // c1 = Round1(A^T * r)
        var c1 = new ushort[Param.K][];
        for (var i = 0; i < Param.K; i++)
        {
            var column = new ushort[Param.K][];
            for (var j = 0; j < Param.K; j++)
            {
                column[j] = a[j][i];
            }

            c1[i] = Round(InnerProduct(column, r, shift), Param.LogP);
        }

        // c2 = Round2(<b, r> + delta)
        var delta = EncodeMessage(mu);
        var bTimesR = InnerProduct(b, r, shift);
        var v = new ushort[Param.N];
        for (var n = 0; n < Param.N; n++)
        {
            v[n] = Mod16(delta[n] + bTimesR[n]);
        }

        var c2 = Round(v, Param.LogPPrime);

        return PackCT(c1, c2);
    }

    /// <summary>
    /// Algorithm 34, PKE.Dec
    /// </summary>
    /// <param name="dkPke">Decryption key</param>
    /// <param name="c">Ciphertext</param>
    /// <returns>Message, MessageLength bytes</returns>
    public byte[] PkeDecrypt(byte[] dkPke, byte[] c)
    {
        return DecodeMessage(PkeDecryptPolynomial(dkPke, c));
    }

    /// <summary>
    /// The polynomial <c1, s> * 2^16/p + c2 * 2^16/p' that PKE.Dec decodes into the message
    /// </summary>
    public ushort[] PkeDecryptPolynomial(byte[] dkPke, byte[] c)
    {
        var s = UnpackDecK(dkPke);
        var (c1, c2) = UnpackCT(c);
        var shiftP = 16 - Param.LogP;
        var shiftPPrime = 16 - Param.LogPPrime;

        var c1Scaled = c1.Select(poly => poly.Select(x => Mod16(x << shiftP)).ToArray()).ToArray();
        var tmp = InnerProduct(c1Scaled, s, shiftP);
        for (var n = 0; n < Param.N; n++)
        {
            tmp[n] = Mod16(tmp[n] + (c2[n] << shiftPPrime));
        }

        return tmp;
    }

    /// <summary>
    /// The message encoding of PKE.Enc: each message bit times q/2, or D2Ecd (Algorithm 28) for MODE = T
    /// </summary>
    public ushort[] EncodeMessage(byte[] mu)
    {
        var delta = new ushort[Param.N];

        if (Param.UsesD2Encoding)
        {
            // Algorithm 28, D2Ecd: each bit sets two coefficients, i and i + n/2
            for (var i = 0; i < Param.MessageLength; i++)
            {
                for (var j = 0; j < 8; j++)
                {
                    var value = (ushort)(((mu[i] >> j) & 1) * ScaledQHalf);
                    delta[8 * i + j] = value;
                    delta[8 * i + j + Param.N / 2] = value;
                }
            }

            return delta;
        }

        for (var i = 0; i < Param.MessageLength; i++)
        {
            for (var j = 0; j < 8; j++)
            {
                delta[8 * i + j] = (ushort)(((mu[i] >> j) & 1) << 15);
            }
        }

        return delta;
    }

    /// <summary>
    /// The message decoding of PKE.Dec: the top bit of each coefficient after adding q/4, or D2Dcd (Algorithm 29) for MODE = T
    /// </summary>
    public byte[] DecodeMessage(ushort[] v)
    {
        var mu = new byte[Param.MessageLength];

        if (Param.UsesD2Encoding)
        {
            for (var i = 0; i < Param.N / 2; i++)
            {
                mu[i >> 3] |= (byte)(D2DecodeBit(v[i], v[i + Param.N / 2]) << (i & 7));
            }

            return mu;
        }

        for (var i = 0; i < Param.N; i++)
        {
            var bit = Mod16(v[i] + 0x4000) >> 15;
            mu[i >> 3] |= (byte)(bit << (i & 7));
        }

        return mu;
    }

    /// <summary>
    /// One bit of Algorithm 29, D2Dcd: 1 when |v_i - q/2| + |v_(i+n/2) - q/2| is less than q/2 (all modulo 2^16)
    /// </summary>
    /// <remarks>
    /// Algorithm 29 outputs 0 only when the sum is greater than 2^15 - 1, so a sum equal to 2^15 - 1 gives 1 there. This
    /// function, like the reference implementation, uses a strict comparison and gives 0 for that sum, for example
    /// D2DecodeBit(0, 32767). The two rules still agree on every input PKE.Dec produces: its coefficients are multiples of
    /// 2^8, so each distance and their sum are multiples of 2^8 as well, and the sum can never equal 2^15 - 1.
    /// </remarks>
    public static int D2DecodeBit(ushort first, ushort second)
    {
        var t = Mod16(FlipAbs(first) + FlipAbs(second));
        t = Mod16(t - ScaledQHalf);

        return t >> 15;
    }

    /// <summary>
    /// |x - q/2| with x - q/2 taken as a signed 16-bit value
    /// </summary>
    private static int FlipAbs(ushort x)
    {
        int r = (short)Mod16(x - ScaledQHalf);
        var m = r >> 31;

        return Mod16((r + m) ^ m);
    }

    #endregion PKE

    #region Sampling

    /// <summary>
    /// Algorithm 1, ExpandA
    /// </summary>
    /// <param name="seed">32 bytes</param>
    /// <returns>k x k matrix A, scaled</returns>
    public ushort[][][] ExpandA(byte[] seed)
    {
        var a = new ushort[Param.K][][];
        var extseed = new byte[SeedLength + 2];
        Array.Copy(seed, extseed, SeedLength);

        for (var i = 0; i < Param.K; i++)
        {
            a[i] = new ushort[Param.K][];
            for (var j = 0; j < Param.K; j++)
            {
                extseed[SeedLength] = (byte)i;
                extseed[SeedLength + 1] = (byte)j;
                a[i][j] = UnpackRingQ(Xof(extseed, 32 * Param.LogQ));
            }
        }

        return a;
    }

    /// <summary>
    /// The rejections RejSampleMod makes in each HWT call of KEM.KeyGenInternal for this PKE.KeyGen seed: k entries,
    /// one per polynomial of s, plus one more for each retry after a call that ran out of input (2^-334 per call).
    /// </summary>
    /// <param name="seed">The 32-byte seed given to PKE.KeyGen</param>
    public List<int> HwtRejectionsInKeyGen(byte[] seed)
    {
        var (seedSk, _) = ExtSeed(seed);
        var rejections = new List<int>();
        ExpandS(seedSk, rejections);

        return rejections;
    }

    /// <summary>
    /// Algorithm 2, ExpandS
    /// </summary>
    /// <param name="seed">32 bytes</param>
    /// <returns>Secret vector s with coefficients in {-1, 0, 1}</returns>
    public short[][] ExpandS(byte[] seed)
    {
        return ExpandS(seed, null);
    }

    /// <summary>
    /// Algorithm 2, ExpandS, also reporting the rejections made in RejSampleMod
    /// </summary>
    /// <param name="seed">32 bytes</param>
    /// <param name="hwtRejections">When not null, receives the number of rejections of each HWT call in call order.
    /// A call that ran out of input counts 53 and is followed by its retry with the counter byte raised.</param>
    /// <returns>Secret vector s with coefficients in {-1, 0, 1}</returns>
    public short[][] ExpandS(byte[] seed, List<int> hwtRejections)
    {
        var s = new short[Param.K][];
        var extseed = new byte[SeedLength + 2];
        Array.Copy(seed, extseed, SeedLength);

        for (var i = 0; i < Param.K; i++)
        {
            extseed[SeedLength] = (byte)(i * Param.K);
            var j = 0;
            do
            {
                extseed[SeedLength + 1] = (byte)j;
                j++;
                s[i] = Hwt(extseed, out var rejections);
                hwtRejections?.Add(rejections);
            } while (s[i] == null);
        }

        return s;
    }

    /// <summary>
    /// Algorithm 3, HWT
    /// </summary>
    /// <param name="seed">34 bytes</param>
    /// <returns>A polynomial with exactly Hs coefficients in {-1, 1} and the rest 0, or null when RejSampleMod fails</returns>
    public short[] Hwt(byte[] seed)
    {
        return Hwt(seed, out _);
    }

    /// <summary>
    /// Algorithm 3, HWT, also reporting the rejections made in RejSampleMod
    /// </summary>
    /// <param name="seed">34 bytes</param>
    /// <param name="rejections">Number of RejSampleMod draws that were rejected</param>
    /// <returns>A polynomial with exactly Hs coefficients in {-1, 1} and the rest 0, or null when RejSampleMod fails</returns>
    public short[] Hwt(byte[] seed, out int rejections)
    {
        var buf = Prf(seed, HwtRandomLength + Param.N / 8);

        var rand = new int[HwtRandomLength / 2];
        for (var i = 0; i < rand.Length; i++)
        {
            rand[i] = buf[2 * i] | (buf[2 * i + 1] << 8);
        }

        var si = RejSampleMod(rand, out rejections);
        if (si == null)
        {
            return null;
        }

        var sign = buf[HwtRandomLength..];
        var r = new short[Param.N];
        var c0 = Param.N - Param.Hs;
        for (var i = 0; i < Param.N; i++)
        {
            // c0 counts the zero coefficients still to place
            var t0 = si[i] < c0 ? -1 : 0;
            c0 += t0;
            var r0 = t0 + 1;

            var bit = (sign[16 * (i / 128) + i % 16] >> ((i / 16) % 8)) & 1;
            r[i] = (short)(r0 * (2 * bit - 1));
        }

        return r;
    }

    /// <summary>
    /// Algorithm 4, RejSampleMod
    /// </summary>
    /// <param name="rand">308 values in [0, 2^16)</param>
    /// <returns>n values, value i in [0, n - i), or null when the input runs out</returns>
    public int[] RejSampleMod(int[] rand)
    {
        return RejSampleMod(rand, out _);
    }

    /// <summary>
    /// Algorithm 4, RejSampleMod, also reporting the rejections
    /// </summary>
    /// <param name="rand">308 values in [0, 2^16)</param>
    /// <param name="rejections">Number of draws that were rejected. The 53rd rejection finds no spare value left,
    /// so a call that fails reports 53.</param>
    /// <returns>n values, value i in [0, n - i), or null when the input runs out</returns>
    public int[] RejSampleMod(int[] rand, out int rejections)
    {
        var si = new int[Param.N];
        var j = Param.N;
        rejections = 0;

        for (var i = 0; i < Param.N; i++)
        {
            var s = (uint)(Param.N - i);
            var t = 65536u % s;
            var m = (uint)rand[i] * s;
            var l = m & 0xFFFF;
            while (l < t)
            {
                rejections++;
                if (j >= rand.Length)
                {
                    return null;
                }

                m = (uint)rand[j] * s;
                j++;
                l = m & 0xFFFF;
            }

            si[i] = (int)(m >> 16);
        }

        return si;
    }

    /// <summary>
    /// Algorithm 5, ExpandR
    /// </summary>
    /// <param name="seed">32 bytes</param>
    /// <returns>Ephemeral vector r with coefficients in {-1, 0, 1}</returns>
    public short[][] ExpandR(byte[] seed)
    {
        var r = new short[Param.K][];
        var extseed = new byte[SeedLength + 1];
        Array.Copy(seed, extseed, SeedLength);

        for (var i = 0; i < Param.K; i++)
        {
            extseed[SeedLength] = (byte)i;
            r[i] = SpCbd(Prf(extseed, 32 * Param.Lcbd));
        }

        return r;
    }

    /// <summary>
    /// Algorithm 6, spCBD, with its sub-samplers spCBD1 (Algorithm 7, MODE = 1 and T), CBD (Algorithm 9, MODE = 3)
    /// and spCBD2 (Algorithm 8, MODE = 5). Each coefficient reads Lcbd bits of buf, least significant bit first.
    /// </summary>
    /// <param name="buf">32 * Lcbd bytes</param>
    public short[] SpCbd(byte[] buf)
    {
        var r = new short[Param.N];

        for (var i = 0; i < Param.N; i++)
        {
            var pos = i * Param.Lcbd;
            int Bit(int offset) => (buf[(pos + offset) / 8] >> ((pos + offset) % 8)) & 1;

            r[i] = Param.Lcbd switch
            {
                // spCBD1: a AND b, sign (-1)^c
                3 => (short)((Bit(0) & Bit(1)) * (1 - 2 * Bit(2))),
                // CBD: a - b
                2 => (short)(Bit(0) - Bit(1)),
                // spCBD2: (a OR b) AND c, sign (-1)^d
                4 => (short)(((Bit(0) | Bit(1)) & Bit(2)) * (1 - 2 * Bit(3))),
                _ => throw new ArgumentException($"Invalid {nameof(Param.Lcbd)}")
            };
        }

        return r;
    }

    /// <summary>
    /// Algorithm 10, dGaussian
    /// </summary>
    /// <param name="seed">32 bytes</param>
    /// <returns>Error vector e with coefficients in [-3, 3]</returns>
    public short[][] DGaussian(byte[] seed)
    {
        var e = new short[Param.K][];
        var extseed = new byte[SeedLength + 1];
        Array.Copy(seed, extseed, SeedLength);

        for (var i = 0; i < Param.K; i++)
        {
            extseed[SeedLength] = (byte)(Param.K * i);
            e[i] = DGaussianPoly(Prf(extseed, GaussianBufferLength));
        }

        return e;
    }

    /// <summary>
    /// Algorithm 11, dGaussianPoly. Each 10 bytes of buf give 8 coefficients: bit j of the 10 bytes gives coefficient j.
    /// </summary>
    /// <param name="buf">320 bytes</param>
    public short[] DGaussianPoly(byte[] buf)
    {
        var r = new short[Param.N];

        for (var i = 0; i < Param.N / 8; i++)
        {
            var x = new int[10];
            for (var b = 0; b < 10; b++)
            {
                x[b] = buf[10 * i + b];
            }

            int Not(int value) => ~value & 0xFF;

            var s0 = (x[0] & x[1] & x[2] & x[3] & x[4] & x[5] & x[7] & Not(x[8]))
                     | (x[0] & x[3] & x[4] & x[5] & x[6] & x[8])
                     | (x[1] & x[3] & x[4] & x[5] & x[6] & x[8])
                     | (x[2] & x[3] & x[4] & x[5] & x[6] & x[8])
                     | (Not(x[2]) & Not(x[3]) & Not(x[6]) & x[8])
                     | (Not(x[1]) & Not(x[3]) & Not(x[6]) & x[8])
                     | (x[6] & x[7] & Not(x[8]))
                     | (Not(x[5]) & Not(x[6]) & x[8])
                     | (Not(x[4]) & Not(x[6]) & x[8])
                     | (Not(x[7]) & x[8]);
            var s1 = (x[1] & x[2] & x[4] & x[5] & x[7] & x[8])
                     | (x[3] & x[4] & x[5] & x[7] & x[8])
                     | (x[6] & x[7] & x[8]);

            for (var j = 0; j < 8; j++)
            {
                var value = ((s0 >> j) & 1) | (((s1 >> j) & 1) << 1);
                var sign = (x[9] >> j) & 1;
                r[8 * i + j] = (short)(sign == 1 ? -value : value);
            }
        }

        return r;
    }

    #endregion Sampling

    #region Arithmetic

    /// <summary>
    /// Algorithms 12 and 13, Round1 and Round2: the scaled coefficients of a rounded to the modulus 2^logModulus
    /// </summary>
    /// <param name="a">Polynomial, scaled</param>
    /// <param name="logModulus">log2 p for Round1, log2 p' for Round2</param>
    /// <returns>Coefficients in [0, 2^logModulus)</returns>
    public ushort[] Round(ushort[] a, int logModulus)
    {
        var shift = 16 - logModulus;
        var half = 1 << (shift - 1);

        return a.Select(x => (ushort)(Mod16(x + half) >> shift)).ToArray();
    }

    /// <summary>
    /// Sum over j of a[j] * b[j] in R_q = Z_q[X]/(X^n + 1), for a with scaled coefficients and b with small ones.
    /// The coefficients of a are first shifted down to the modulus 2^(16 - shift); the sum is shifted back up.
    /// </summary>
    public ushort[] InnerProduct(ushort[][] a, short[][] b, int shift)
    {
        var acc = new int[Param.N];
        for (var j = 0; j < a.Length; j++)
        {
            MultiplyAccumulate(a[j], b[j], shift, acc);
        }

        var result = new ushort[Param.N];
        for (var n = 0; n < Param.N; n++)
        {
            result[n] = Mod16(acc[n] << shift);
        }

        return result;
    }

    /// <summary>
    /// acc += (a >> shift) * b in Z[X]/(X^n + 1), by schoolbook multiplication
    /// </summary>
    private void MultiplyAccumulate(ushort[] a, short[] b, int shift, int[] acc)
    {
        var n = Param.N;
        for (var j = 0; j < n; j++)
        {
            if (b[j] == 0)
            {
                continue;
            }

            for (var i = 0; i < n; i++)
            {
                var product = (a[i] >> shift) * b[j];
                var index = i + j;
                if (index < n)
                {
                    acc[index] += product;
                }
                else
                {
                    acc[index - n] -= product;
                }
            }
        }
    }

    /// <summary>
    /// Reduces a value modulo 2^16, the scale every R_q and R_p coefficient is kept in
    /// </summary>
    private static ushort Mod16(int x)
    {
        return (ushort)(x & 0xFFFF);
    }

    #endregion Arithmetic

    #region Packing

    /// <summary>
    /// Algorithm 14, PackEncK: seed || b
    /// </summary>
    public byte[] PackEncK(byte[] seedPk, ushort[][] b)
    {
        return seedPk.Concatenate(PackRingVec(b));
    }

    /// <summary>
    /// Algorithm 15, UnpackEncK, without the expansion of A (callers use ExpandA)
    /// </summary>
    public (byte[] seedPk, ushort[][] b) UnpackEncK(byte[] ek)
    {
        return (ek[..SeedLength], UnpackRingVec(ek[SeedLength..]));
    }

    /// <summary>
    /// Algorithm 16, PackDecK
    /// </summary>
    public byte[] PackDecK(short[][] s)
    {
        return s.SelectMany(PackSPoly).ToArray();
    }

    /// <summary>
    /// Algorithm 17, UnpackDecK
    /// </summary>
    public short[][] UnpackDecK(byte[] dkPke)
    {
        var s = new short[Param.K][];
        for (var i = 0; i < Param.K; i++)
        {
            s[i] = UnpackSPoly(dkPke[(i * Param.N / 4)..((i + 1) * Param.N / 4)]);
        }

        return s;
    }

    /// <summary>
    /// Algorithm 18, PackSPoly: each coefficient s as the 2-bit value 1 - s, four to a byte from the least significant bits
    /// </summary>
    public byte[] PackSPoly(short[] s)
    {
        return BitPack(s.Select(x => (1 - x) & 0x03).ToArray(), 2);
    }

    /// <summary>
    /// Algorithm 19, UnpackSPoly
    /// </summary>
    public short[] UnpackSPoly(byte[] bytes)
    {
        return BitUnpack(bytes, 2, Param.N).Select(t => (short)(1 - t)).ToArray();
    }

    /// <summary>
    /// Algorithm 20, PackCT: c1 with log2 p bits per coefficient, then c2 with log2 p' bits per coefficient
    /// </summary>
    public byte[] PackCT(ushort[][] c1, ushort[] c2)
    {
        var output = Array.Empty<byte>();
        foreach (var poly in c1)
        {
            output = output.Concatenate(BitPack(poly.Select(x => (int)x).ToArray(), Param.LogP));
        }

        return output.Concatenate(BitPack(c2.Select(x => (int)x).ToArray(), Param.LogPPrime));
    }

    /// <summary>
    /// Algorithm 21, UnpackCT
    /// </summary>
    /// <returns>(c1, c2) with coefficients in [0, p) and [0, p')</returns>
    public (ushort[][] c1, ushort[] c2) UnpackCT(byte[] c)
    {
        var polyLength = 32 * Param.LogP;
        var c1 = new ushort[Param.K][];
        for (var i = 0; i < Param.K; i++)
        {
            c1[i] = ToUShort(BitUnpack(c[(i * polyLength)..((i + 1) * polyLength)], Param.LogP, Param.N));
        }

        var c2 = ToUShort(BitUnpack(c[(Param.K * polyLength)..], Param.LogPPrime, Param.N));

        return (c1, c2);
    }

    /// <summary>
    /// Algorithm 30, packRQ, for a polynomial in R_q held scaled
    /// </summary>
    public byte[] PackRingQ(ushort[] a)
    {
        var shift = 16 - Param.LogQ;
        return BitPack(a.Select(x => x >> shift).ToArray(), Param.LogQ);
    }

    /// <summary>
    /// Algorithm 31, unpackRQ, returning the polynomial scaled
    /// </summary>
    public ushort[] UnpackRingQ(byte[] bytes)
    {
        var shift = 16 - Param.LogQ;
        return BitUnpack(bytes, Param.LogQ, Param.N).Select(x => Mod16(x << shift)).ToArray();
    }

    /// <summary>
    /// Packs a vector of k polynomials in R_q with packRQ (Algorithm 30), one polynomial after another
    /// </summary>
    public byte[] PackRingVec(ushort[][] a)
    {
        return a.SelectMany(PackRingQ).ToArray();
    }

    /// <summary>
    /// Unpacks k polynomials in R_q with unpackRQ (Algorithm 31), the inverse of PackRingVec
    /// </summary>
    public ushort[][] UnpackRingVec(byte[] bytes)
    {
        var polyLength = 32 * Param.LogQ;
        var a = new ushort[Param.K][];
        for (var i = 0; i < Param.K; i++)
        {
            a[i] = UnpackRingQ(bytes[(i * polyLength)..((i + 1) * polyLength)]);
        }

        return a;
    }

    /// <summary>
    /// Packs values of the given bit width into a byte string, least significant bit first
    /// </summary>
    public static byte[] BitPack(int[] values, int bits)
    {
        var output = new byte[values.Length * bits / 8];
        var position = 0;
        foreach (var value in values)
        {
            for (var b = 0; b < bits; b++, position++)
            {
                output[position / 8] |= (byte)(((value >> b) & 1) << (position % 8));
            }
        }

        return output;
    }

    /// <summary>
    /// Reads count values of the given bit width from a byte string, least significant bit first
    /// </summary>
    public static int[] BitUnpack(byte[] bytes, int bits, int count)
    {
        var values = new int[count];
        var position = 0;
        for (var i = 0; i < count; i++)
        {
            for (var b = 0; b < bits; b++, position++)
            {
                values[i] |= ((bytes[position / 8] >> (position % 8)) & 1) << b;
            }
        }

        return values;
    }

    /// <summary>
    /// Converts values already known to be in [0, 2^16) to the coefficient type
    /// </summary>
    private static ushort[] ToUShort(int[] values)
    {
        return values.Select(x => (ushort)x).ToArray();
    }

    #endregion Packing

    #region Hash functions

    /// <summary>
    /// XOF(str, len) = SHAKE128(str, len), used in ExpandA
    /// </summary>
    public byte[] Xof(byte[] input, int length)
    {
        var result = new byte[length];

        _shake128.Init();
        _shake128.Update(input, input.Length * 8);
        _shake128.Final(result, result.Length * 8);

        return result;
    }

    /// <summary>
    /// PRF(str, len) = SHAKE256(str, len), used in HWT, ExpandR and dGaussian
    /// </summary>
    public byte[] Prf(byte[] input, int length)
    {
        var result = new byte[length];

        _shake256.Init();
        _shake256.Update(input, input.Length * 8);
        _shake256.Final(result, result.Length * 8);

        return result;
    }

    /// <summary>
    /// seed_sk || seed_pk = ExtSeed(seed) = SHA3-512(seed), used in PKE.KeyGen
    /// </summary>
    public (byte[] seedSk, byte[] seedPk) ExtSeed(byte[] seed)
    {
        var result = new byte[64];

        _sha3_512.Init();
        _sha3_512.Update(seed, seed.Length * 8);
        _sha3_512.Final(result, result.Length * 8);

        return (result[..SeedLength], result[SeedLength..]);
    }

    /// <summary>
    /// a || b = HashG(str) = SHAKE256(str, 64)
    /// </summary>
    /// <returns>(a, b), 32 bytes each</returns>
    public (byte[] a, byte[] b) HashG(byte[] input)
    {
        var result = Prf(input, 64);

        return (result[..SeedLength], result[SeedLength..]);
    }

    /// <summary>
    /// HashH(str) = SHA3-256(str)
    /// </summary>
    /// <returns>32 bytes</returns>
    public byte[] HashH(byte[] input)
    {
        var result = new byte[32];

        _sha3_256.Init();
        _sha3_256.Update(input, input.Length * 8);
        _sha3_256.Final(result, result.Length * 8);

        return result;
    }

    #endregion Hash functions
}
