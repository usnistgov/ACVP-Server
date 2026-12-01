using System;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM.Dispositions;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Helpers;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

namespace NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Manipulators;

/// <summary>
/// Designed for MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm
///              MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue
///              MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms
/// </summary>
public class LargeEta1KeyManipulator
{
    private MLKEM Mlkem { get; }
    public int EtaIncrease { get; set; } = 0;

    private const int ManyDifferences = 10;
    private const int FailSafe = 1_000;
    
    public LargeEta1KeyManipulator(MLKEM mlkem)
    {
        Mlkem = mlkem;
    }

    /// <summary>
    /// Generate a test case with varying differences in m' versus m.
    /// </summary>
    /// <param name="parameterSet"></param>
    /// <param name="disposition"></param>
    /// <returns>The properties for the test case, (ek, dk, c) though ek is not needed</returns>
    /// <exception cref="Exception">Unable to find a valid test case in 1 million attempts.</exception>
    public (byte[] ek, byte[] dk, byte[] c) GenerateTestCaseWithErrors(MLKEMParameterSet parameterSet, MLKEMDecapsulationDisposition disposition)
    {
        EtaIncrease = GetEtaIncreaseFromParameterSet(parameterSet, disposition);
        
        var rand = new Random800_90();
        var iteration = 0;
        
        while (iteration < FailSafe)
        {
            // Generate a bad key
            var d = rand.GetRandomBitString(256).ToBytes();
            var z = rand.GetRandomBitString(256).ToBytes();

            var key = ManipulatePkeKeyGenWithLargeEta1(z, d);
        
            // Generate an encapsulation, need a copy because m is passed by reference and destroyed by encapsulation
            var m = rand.GetRandomBitString(256).ToBytes();
            var encap = Mlkem.Encapsulate(key.ek, m);
        
            // See if the decapsulation meets the errorCount criteria
            var decap = DecapsulateWithIntermediateValues(key.dk, encap.c);
            if (decap.implicitRejection)
            {
                // Count differences in m and m'
                var diffCount = m.Where((t, k) => t != decap.mPrime[k]).Count();
                if (diffCount == 1)
                {
                    var offByOneValue = m.Where((t, k) => System.Math.Abs(t - decap.mPrime[k]) == 1).Count();
                    if (offByOneValue == 0 && disposition == MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm)
                    {
                        return (key.ek, key.dk, encap.c);
                    }
                    
                    if (offByOneValue == 1 && disposition == MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue)
                    {
                        return (key.ek, key.dk, encap.c);
                    }
                }
                
                if (diffCount >= ManyDifferences && disposition == MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms)
                {
                    return (key.ek, key.dk, encap.c);
                }
            }

            iteration++;
        }

        throw new Exception();
    }

    private int GetEtaIncreaseFromParameterSet(MLKEMParameterSet parameterSet, MLKEMDecapsulationDisposition disposition)
    {
        // These values were empirically determined by local testing with observation on the failure criteria
        // They are the values that are most likely to trigger the condition to minimize runtime to require:
        //      ~35% - Off by one term
        //      ~4%  - Off by one value in one term
        // The case for many failures is nearly 100% at 500.
        return (parameterSet, disposition) switch
        {
            (MLKEMParameterSet.ML_KEM_512, MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms) => 500,
            (MLKEMParameterSet.ML_KEM_512, _) => 202,
            
            (MLKEMParameterSet.ML_KEM_768, MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms) => 500,
            (MLKEMParameterSet.ML_KEM_768, MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm) => 203,
            (MLKEMParameterSet.ML_KEM_768, MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue) => 195,
            
            (MLKEMParameterSet.ML_KEM_1024, MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms) => 500,
            (MLKEMParameterSet.ML_KEM_1024, _) => 155
        };
    }
    
    private (byte[] ek, byte[] dk) ManipulatePkeKeyGenWithLargeEta1(byte[] z, byte[] d)
    {
        var (ek_pke, dk_pke) = LargeEta1K_Pke_KeyGen(d, EtaIncrease);
        var dk = dk_pke.Concatenate(ek_pke).Concatenate(Mlkem.H(ek_pke)).Concatenate(z);
        
        return (ek_pke, dk);
    }

    private (byte[] ek_pke, byte[] dk_pke) LargeEta1K_Pke_KeyGen(byte[] d, int etaIncrease)
    {
        var (rho, sigma) = Mlkem.G(d.Concatenate(Mlkem.IntegerToBytes(Mlkem.Param.K, 1)));   // This is safe even though IntegerToBytes wipes out the int value because KyberParameters is readonly
        byte n = 0;
        var aHat = new int[Mlkem.Param.K][][];

        for (var i = 0; i < Mlkem.Param.K; i++)
        {
            aHat[i] = new int[Mlkem.Param.K][];
            for (var j = 0; j < Mlkem.Param.K; j++)
            {
                aHat[i][j] = Mlkem.SampleNTT(rho, (byte) j, (byte) i);
            }
        }

        var s = new int[Mlkem.Param.K][];
        for (var i = 0; i < Mlkem.Param.K; i++)
        {
            s[i] = Mlkem.SamplePolyCBD(Mlkem.Param.Eta1, Mlkem.Prf(Mlkem.Param.Eta1, sigma, n));
            n++;
        }

        var e = new int[Mlkem.Param.K][];
        for (var i = 0; i < Mlkem.Param.K; i++)
        {
            e[i] = Mlkem.SamplePolyCBD(Mlkem.Param.Eta1 + etaIncrease, Mlkem.Prf(Mlkem.Param.Eta1 + etaIncrease, sigma, n));
            n++;
        }

        var sHat = s.Select(Mlkem.NTT).ToArray();
        var eHat = e.Select(Mlkem.NTT).ToArray();
        var tHat = Mlkem.MatrixAdd(Mlkem.MatrixMultiply(aHat, sHat), eHat);

        var ek = Array.Empty<byte>();
        for (var i = 0; i < Mlkem.Param.K; i++)
        {
            ek = ek.Concatenate(Mlkem.ByteEncode(12, tHat[i]));
        }
        ek = ek.Concatenate(rho);
        
        var dk = Array.Empty<byte>();
        for (var i = 0; i < Mlkem.Param.K; i++)
        {
            dk = dk.Concatenate(Mlkem.ByteEncode(12, sHat[i]));
        }

        return (ek, dk);
    }
    
    private (byte[] sharedKey, bool implicitRejection, byte[] mPrime) DecapsulateWithIntermediateValues(byte[] dk, byte[] c)
    {
        var k384 = 384 * Mlkem.Param.K;
        var dk_pke = dk[..k384];
        var ek_pke = dk[k384..(2 * k384 + 32)];
        var h = dk[(2 * k384 + 32)..(2 * k384 + 64)];
        var z = dk[(2 * k384 + 64)..];

        var mPrime = Mlkem.K_Pke_Decrypt(dk_pke, c);
        var (KPrime, rPrime) = Mlkem.G(mPrime.Concatenate(h));
        var KBar = Mlkem.J(z.Concatenate(c));

        var mPrimeCopy = new byte[mPrime.Length];
        Array.Copy(mPrime, mPrimeCopy, mPrime.Length);
        
        var cPrime = Mlkem.K_Pke_Encrypt(ek_pke, mPrime, rPrime);

        var implicitRejection = false;
        if (!c.SequenceEqual(cPrime))
        {
            KPrime = KBar;
            implicitRejection = true;
        }

        return (KPrime, implicitRejection, mPrimeCopy);
    }
}
