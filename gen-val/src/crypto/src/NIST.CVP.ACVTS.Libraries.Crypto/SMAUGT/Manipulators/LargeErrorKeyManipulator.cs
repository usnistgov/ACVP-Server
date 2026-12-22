// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT.Dispositions;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Helpers;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Manipulators;

/// <summary>
/// Designed for SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm
///              SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue
///              SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms
/// </summary>
public class LargeErrorKeyManipulator
{
    private SMAUGT Smaugt { get; }

    /// <summary>
    /// Extra error added to each coefficient of e in PKE.KeyGen, drawn uniformly from [-ErrorBound, ErrorBound]
    /// </summary>
    public int ErrorBound { get; set; } = 0;

    private const int ManyDifferences = 10;
    private const int FailSafe = 1_000;

    /// <summary>
    /// Creates the manipulator for one parameter set
    /// </summary>
    /// <param name="smaugt">The SMAUG-T instance whose sampling, packing and PKE functions are used to build the key and ciphertext</param>
    public LargeErrorKeyManipulator(SMAUGT smaugt)
    {
        Smaugt = smaugt;
    }

    /// <summary>
    /// Generate a test case where PKE.Dec recovers a message mu' that differs from the encapsulated mu as the
    /// disposition requires. The key is generated with a larger error e, so <e, r> pushes coefficients of the
    /// decrypted polynomial across the decision boundary.
    /// </summary>
    /// <param name="parameterSet"></param>
    /// <param name="disposition"></param>
    /// <returns>The properties for the test case: the key pair (ek, dk), the ciphertext c and the message mu that c encapsulates under ek</returns>
    /// <exception cref="Exception">Unable to find a valid test case in FailSafe attempts.</exception>
    public (byte[] ek, byte[] dk, byte[] c, byte[] mu) GenerateTestCaseWithErrors(SMAUGTParameterSet parameterSet, SMAUGTDecapsulationDisposition disposition)
    {
        ErrorBound = GetErrorBoundFromParameterSet(parameterSet, disposition);

        var rand = new Random800_90();
        for (var iteration = 0; iteration < FailSafe; iteration++)
        {
            var trial = GenerateTrial(rand);
            if (!trial.implicitRejection)
            {
                continue;
            }

            if (trial.differingTerms == 1)
            {
                if (!trial.offByOneValue && disposition == SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm)
                {
                    return (trial.ek, trial.dk, trial.c, trial.mu);
                }

                if (trial.offByOneValue && disposition == SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue)
                {
                    return (trial.ek, trial.dk, trial.c, trial.mu);
                }
            }

            if (trial.differingTerms >= ManyDifferences && disposition == SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms)
            {
                return (trial.ek, trial.dk, trial.c, trial.mu);
            }
        }

        throw new Exception($"Unable to generate a {disposition} test case in {FailSafe} attempts");
    }

    /// <summary>
    /// One attempt with the current ErrorBound: a key with a larger error, an encapsulation of a random message,
    /// and a comparison of that message with the one PKE.Dec recovers.
    /// </summary>
    /// <returns>The key, ciphertext and encapsulated message, the number of message bytes that differ, whether the single differing
    /// byte differs by exactly one, and whether decapsulation rejected the ciphertext</returns>
    public (byte[] ek, byte[] dk, byte[] c, byte[] mu, int differingTerms, bool offByOneValue, bool implicitRejection) GenerateTrial(Random800_90 rand)
    {
        var d = rand.GetRandomBitString(256).ToBytes();
        var seed = rand.GetRandomBitString(256).ToBytes();
        var (ek, dk) = GenerateKeyWithLargeError(d, seed, rand);

        var mu = rand.GetRandomBitString(8 * Smaugt.Param.MessageLength).ToBytes();
        var encap = Smaugt.Encapsulate(ek, mu);
        var decap = DecapsulateWithIntermediateValues(dk, encap.c);

        var differingTerms = mu.Where((t, k) => t != decap.muPrime[k]).Count();
        var offByOneValue = differingTerms == 1 && mu.Where((t, k) => System.Math.Abs(t - decap.muPrime[k]) == 1).Count() == 1;

        return (ek, dk, encap.c, mu, differingTerms, offByOneValue, decap.implicitRejection);
    }

    /// <summary>
    /// The ErrorBound that makes the disposition most likely for the parameter set, measured by the explicit
    /// ErrorBound tests in LargeErrorKeyManipulatorTests
    /// </summary>
    /// <returns>The bound for the uniform noise added to each coefficient of e</returns>
    private int GetErrorBoundFromParameterSet(SMAUGTParameterSet parameterSet, SMAUGTDecapsulationDisposition disposition)
    {
        // These values were empirically determined by local testing (400 attempts per value) as the ones most likely
        // to trigger the condition, to minimize runtime:
        //      ~30% - Off by one term
        //      ~4%  - Off by one value in one term
        // The case for many failures is 100% at 40 for every parameter set.
        return (parameterSet, disposition) switch
        {
            (_, SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms) => 40,

            (SMAUGTParameterSet.SMAUG_T_MODE_1, SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm) => 13,
            (SMAUGTParameterSet.SMAUG_T_MODE_1, SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue) => 14,

            (SMAUGTParameterSet.SMAUG_T_MODE_3, SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm) => 15,
            (SMAUGTParameterSet.SMAUG_T_MODE_3, SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue) => 15,

            (SMAUGTParameterSet.SMAUG_T_MODE_5, SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm) => 15,
            (SMAUGTParameterSet.SMAUG_T_MODE_5, SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue) => 14,

            (SMAUGTParameterSet.SMAUG_T_MODE_T, SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm) => 17,
            (SMAUGTParameterSet.SMAUG_T_MODE_T, SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue) => 17,

            _ => throw new ArgumentException($"{disposition} is not generated by {nameof(LargeErrorKeyManipulator)}")
        };
    }

    /// <summary>
    /// KEM.KeyGenInternal with PKE.KeyGen changed to add uniform noise in [-ErrorBound, ErrorBound] to each error coefficient
    /// </summary>
    private (byte[] ek, byte[] dk) GenerateKeyWithLargeError(byte[] d, byte[] seed, Random800_90 rand)
    {
        var (seedSk, seedPk) = Smaugt.ExtSeed(seed);
        var s = Smaugt.ExpandS(seedSk);
        var a = Smaugt.ExpandA(seedPk);
        var e = Smaugt.DGaussian(seedSk);

        for (var i = 0; i < Smaugt.Param.K; i++)
        {
            for (var n = 0; n < Smaugt.Param.N; n++)
            {
                e[i][n] = (short)(e[i][n] + rand.GetRandomInt(-ErrorBound, ErrorBound + 1));
            }
        }

        var b = Smaugt.ComputePublicVector(a, s, e);
        var ekPke = Smaugt.PackEncK(seedPk, b);
        var dk = Smaugt.PackDecK(s).Concatenate(d).Concatenate(ekPke);

        return (ekPke, dk);
    }

    /// <summary>
    /// KEM.DecapInternal (Algorithm 40) that also returns the message mu' recovered by PKE.Dec, so a trial can
    /// compare it with the encapsulated message
    /// </summary>
    /// <returns>The shared key, whether the ciphertext was rejected, and mu'</returns>
    private (byte[] sharedKey, bool implicitRejection, byte[] muPrime) DecapsulateWithIntermediateValues(byte[] dk, byte[] c)
    {
        var (dkPke, d, ekPke) = Smaugt.SplitDecapsulationKey(dk);

        var muPrime = Smaugt.PkeDecrypt(dkPke, c);
        var (seedR, k) = Smaugt.HashG(muPrime.Concatenate(Smaugt.HashH(ekPke)));
        var cPrime = Smaugt.PkeEncrypt(ekPke, muPrime, seedR);
        var (_, kPrime) = Smaugt.HashG(d.Concatenate(Smaugt.HashH(c)));

        if (!c.SequenceEqual(cPrime))
        {
            return (kPrime, true, muPrime);
        }

        return (k, false, muPrime);
    }
}
