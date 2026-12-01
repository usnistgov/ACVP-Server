using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Helpers;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM.Dispositions;
using NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Manipulators;
using NIST.CVP.ACVTS.Libraries.Crypto.SHA.NativeFastSha;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Tests;

[TestFixture, FastCryptoTest]
public class LargeEta1KeyManipulatorTests
{
    [Test]
    [Combinatorial]
    [Repeat(10)]
    public void ShouldFindATestCaseInAReasonableAmountOfTime(
        [Values(MLKEMParameterSet.ML_KEM_512, 
                MLKEMParameterSet.ML_KEM_768, 
                MLKEMParameterSet.ML_KEM_1024)] MLKEMParameterSet paramSet, 
        [Values(MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm, 
                MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms, 
                MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue)] MLKEMDecapsulationDisposition disposition)
    {
        var kyber = new MLKEM(new MLKEMParameters(paramSet), new NativeShaFactory());
        var manipulator = new LargeEta1KeyManipulator(kyber);

        (byte[] ek, byte[] dk, byte[] c) result = ([], [], []);
        
        // This is not a good test because this has a small chance of failing in any case.
        // It is up to the developer to set failSafe at a high-enough value that failing is nearly impossible.
        Assert.DoesNotThrow(delegate { result = manipulator.GenerateTestCaseWithErrors(paramSet, disposition); });
  
        // The resulting c should fail decapsulation, though it would be more useful to test why it failed decapsulation
        var decap = kyber.Decapsulate(result.dk, result.c);
        Assert.That(decap.implicitRejection, Is.True);
    }

    /*
    [Test]
    [Ignore("testing")]
    [TestCase(MLKEMParameterSet.ML_KEM_512)]    // eta1' = 202 for both 1 diff and the diff being +-1
    [TestCase(MLKEMParameterSet.ML_KEM_768)]    // eta1' = 203 and 195 for 1 diff and the diff being +-1 respectively
    [TestCase(MLKEMParameterSet.ML_KEM_1024)]   // eta1' = 155 for both 1 diff and the diff being +-1
    public void ShouldFindEta1PrimeFor1DifferenceInM(MLKEMParameterSet parameterSet)
    {
        // Generates an array with the count of 1 differences between M/M' with each index being the eta increase
        // Highest value is the best and percentage of occurences is highestValue / ITERATIONS
        // eta1' = eta + indexOf(highestValue)

        int COUNT_OF_J = 500;
        int ITERATIONS = 10000;
        int[] countOf1Differences = new int[COUNT_OF_J];
        int[] countOf1DifferencesBy1 = new int[COUNT_OF_J];

        int minJ = 175, maxJ = 230; // ML_KEM_512
        // int minJ = 180, maxJ = 230; // ML_KEM_768
        // int minJ = 140, maxJ = 170; // ML_KEM_1024
        switch (parameterSet)
        {
            case MLKEMParameterSet.ML_KEM_512:
                minJ = 199;
                maxJ = 200;
                break;
            case MLKEMParameterSet.ML_KEM_768:
                minJ = 201;
                maxJ = 202;
                break;
            case MLKEMParameterSet.ML_KEM_1024:
                minJ = 155;
                maxJ = 156;
                break;
        }
        for (int j = minJ; j < maxJ; j++)
        {
            int currentJ = j;
            Parallel.For((long)0, ITERATIONS, i =>
            {
            // for (var i = 0; i < ITERATIONS; i++)
            // {
                var kyber = new MLKEM(new MLKEMParameters(parameterSet), new NativeShaFactory());
                var largeEta1KeyManipulator = new LargeEta1KeyManipulator(kyber);
                largeEta1KeyManipulator.EtaIncrease = currentJ;
                IShake shake128 = new NativeFastShake(128);
                
                var zBytes = new byte[32];
                var dBytes = new byte[32];
                var mBytes = new byte[32];
                var mBytesCopy = new byte[mBytes.Length];
                
                // Generate a new random key + encapsulation
                shake128.Init();
                shake128.Absorb([(byte)i, (byte)(i >> 8), (byte)(i >> 16), (byte)(i >> 24), 
                    (byte)currentJ, (byte)(currentJ >> 8), (byte)(currentJ >> 16), (byte)(currentJ >> 24)], 64);
                
                shake128.Squeeze(zBytes, 32 << 3);
                shake128.Squeeze(dBytes, 32 << 3);
                shake128.Squeeze(mBytes, 32 << 3);
                Array.Copy(mBytes, mBytesCopy, mBytesCopy.Length);
                
                var key = largeEta1KeyManipulator.ManipulatePkeKeyGenWithLargeEta1(zBytes, dBytes);
                var encapResult = kyber.Encapsulate(key.ek, mBytes);
                var decapResult = largeEta1KeyManipulator.DecapsulateWithIntermediateValues(key.dk, encapResult.c);
                
                // Check if the decapsulation succeeds
                if (decapResult.implicitRejection)
                {
                    // Count differences in m and m'
                    var diffCount = mBytesCopy.Where((t, k) => t != decapResult.mPrime[k]).Count();
                    if (diffCount == 1)
                    {
                        // countOf1Differences[j]++;
                        Interlocked.Increment(ref countOf1Differences[currentJ]);

                        for (int k = 0; k < mBytesCopy.Length; k++)
                        {
                            if (System.Math.Abs(mBytesCopy[k] - decapResult.mPrime[k]) == 1)
                            {
                                Interlocked.Increment(ref countOf1DifferencesBy1[currentJ]);
                                break;
                            }
                        }
                    }
                }
            // };
            });
        }

        Console.WriteLine($"Count of 1 differences array ({ITERATIONS} iterations):");
        Console.WriteLine(IntermediateValueHelper.PrintArray(countOf1Differences));
        
        Console.WriteLine($"Count of 1 differences by 1 array ({ITERATIONS} iterations):");
        Console.WriteLine(IntermediateValueHelper.PrintArray(countOf1DifferencesBy1));
        
        Console.WriteLine($"Version with indices:");
        for (int j = minJ; j < maxJ; j++)
        {
            Console.Write($"<{j}: {countOf1Differences[j]}>\t");
        }
        Console.WriteLine();
        
        Console.WriteLine($"Version with indices (diff of 1):");
        for (int j = minJ; j < maxJ; j++)
        {
            Console.Write($"<{j}: {countOf1DifferencesBy1[j]}>\t");
        }
        Console.WriteLine();

        int bestIndex = 0;
        int maxValue = 0;
        for (int j = minJ; j < maxJ; j++)
        {
            if (countOf1Differences[j] > maxValue)
            {
                maxValue = countOf1Differences[j];
                bestIndex = j;
            }
        }
        
        Console.WriteLine($"Value of etaIncrease with the largest amount of test vectors where M and M' differed by 1 value is {bestIndex} with {maxValue} occurences, so {100.0 * maxValue / ITERATIONS}% of the time ({ITERATIONS} iterations)");
        
        bestIndex = 0;
        maxValue = 0;
        for (int j = minJ; j < maxJ; j++)
        {
            if (countOf1DifferencesBy1[j] > maxValue)
            {
                maxValue = countOf1DifferencesBy1[j];
                bestIndex = j;
            }
        }
        
        Console.WriteLine($"Value of etaIncrease with the largest amount of test vectors where M and M' differed by 1 value and by +-1 is {bestIndex} with {maxValue} occurences, so {100.0 * maxValue / ITERATIONS}% of the time ({ITERATIONS} iterations)");
    }
    */
}
