// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT.Dispositions;
using NIST.CVP.ACVTS.Libraries.Crypto.SHA.NativeFastSha;
using NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Manipulators;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

[TestFixture, FastCryptoTest]
public class LargeErrorKeyManipulatorTests
{
    [Test]
    [Combinatorial]
    [Repeat(10)]
    public void ShouldFindATestCaseInAReasonableAmountOfTime(
        [Values(SMAUGTParameterSet.SMAUG_T_MODE_1,
                SMAUGTParameterSet.SMAUG_T_MODE_3,
                SMAUGTParameterSet.SMAUG_T_MODE_5,
                SMAUGTParameterSet.SMAUG_T_MODE_T)] SMAUGTParameterSet paramSet,
        [Values(SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm,
                SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms,
                SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue)] SMAUGTDecapsulationDisposition disposition)
    {
        var smaugt = new SMAUGT(new SMAUGTParameters(paramSet), new NativeShaFactory());
        var manipulator = new LargeErrorKeyManipulator(smaugt);

        (byte[] ek, byte[] dk, byte[] c, byte[] mu) result = ([], [], [], []);

        // This has a small chance of failing in any case.
        // FailSafe is set high enough that failing is nearly impossible.
        Assert.DoesNotThrow(delegate { result = manipulator.GenerateTestCaseWithErrors(paramSet, disposition); });

        // The resulting c should fail decapsulation
        var decap = smaugt.Decapsulate(result.dk, result.c);
        Assert.That(decap.implicitRejection, Is.True);
        Assert.That(smaugt.DecapsulationInputCheck(result.dk, result.c), Is.True);

        // ek, mu and c belong to the same trial: encapsulating mu under ek gives c
        Assert.That(smaugt.Encapsulate(result.ek, result.mu).c, Is.EqualTo(result.c));
    }

    [Test]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_1)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_3)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_5)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_T)]
    public void ShouldDecryptCorrectlyWithoutExtraError(SMAUGTParameterSet paramSet)
    {
        var smaugt = new SMAUGT(new SMAUGTParameters(paramSet), new NativeShaFactory());
        var manipulator = new LargeErrorKeyManipulator(smaugt) { ErrorBound = 0 };

        var trial = manipulator.GenerateTrial(new Random800_90());

        Assert.That(trial.differingTerms, Is.EqualTo(0));
        Assert.That(trial.implicitRejection, Is.False);
    }

    [Test]
    [Explicit("Measures the error bounds used by LargeErrorKeyManipulator")]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_1, 11, 19)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_3, 11, 19)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_5, 11, 19)]
    [TestCase(SMAUGTParameterSet.SMAUG_T_MODE_T, 11, 19)]
    public void ShouldFindErrorBoundsForOneDifferenceInMu(SMAUGTParameterSet paramSet, int minBound, int maxBound)
    {
        const int iterations = 400;
        var smaugt = new SMAUGT(new SMAUGTParameters(paramSet), new NativeShaFactory());
        var manipulator = new LargeErrorKeyManipulator(smaugt);
        var rand = new Random800_90();

        for (var bound = minBound; bound <= maxBound; bound++)
        {
            manipulator.ErrorBound = bound;
            int oneTerm = 0, oneValue = 0, many = 0;
            for (var i = 0; i < iterations; i++)
            {
                var trial = manipulator.GenerateTrial(rand);
                if (!trial.implicitRejection)
                {
                    continue;
                }

                if (trial.differingTerms == 1 && !trial.offByOneValue) oneTerm++;
                if (trial.differingTerms == 1 && trial.offByOneValue) oneValue++;
                if (trial.differingTerms >= 10) many++;
            }

            Console.WriteLine($"{paramSet} bound {bound}: off by one term {100.0 * oneTerm / iterations}%, " +
                              $"off by one value {100.0 * oneValue / iterations}%, many terms {100.0 * many / iterations}%");
        }
    }
}
