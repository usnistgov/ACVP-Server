using System.Linq;
using NIST.CVP.ACVTS.Libraries.Math.Helpers;

namespace NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Manipulators;

/// <summary>
/// Designed for MLKEMDecapsulationDisposition.DecryptPassDecapsulationFail
/// </summary>
public class DecryptPassDecapFailCiphertextManipulator
{
    private MLKEM Kyber { get; }

    private int[] _validV16 = [0, 208, 416, 624, 832, 1040, 1248, 1456, 1665, 1873, 2081, 2289, 2497, 2705, 2913, 3121];
    private int[] _validV32 = [0, 104, 208, 312, 416, 520, 624, 728, 832, 936, 1040, 1144, 1248, 1352, 1456, 1560, 1665, 1769, 1873, 1977, 2081, 2185, 2289, 2393, 2497, 2601, 2705, 2809, 2913, 3017, 3121, 3225];
    
    public DecryptPassDecapFailCiphertextManipulator(MLKEM kyber)
    {
        Kyber = kyber;
    }

    /// <summary>
    /// Manipulates a ciphertext so that the same m' results from K-PKE.Decrypt but a different m results from K-PKE.Encrypt.
    /// Ciphertext c = (c1 || c2), where c2 is the result of a mini-compression algorithm. Thus, many c exist via modifications to c2 that can decrypt to the same m'.
    /// However, decapsulation thwarts this by requiring K-PKE.Encrypt(K-PKE.Decrypt(c)) == c, which is no longer true.   
    /// </summary>
    /// <param name="dk"></param>
    /// <param name="c"></param>
    /// <returns>Manipulated ciphertext</returns>
    public byte[] ManipulateCiphertext(byte[] dk, byte[] c)
    {
        // Compute w from good input
        var c1 = c[..(32 * Kyber.Param.Du * Kyber.Param.K)];
        var c2 = c[(32 * Kyber.Param.Du * Kyber.Param.K)..];
 
        var u = new int[Kyber.Param.K][];
        for (var i = 0; i < Kyber.Param.K; i++)
        {
            // u[i] = Decompress_du(ByteDecode( each set of 32 * du values in u )
            u[i] = Kyber.ByteDecode(Kyber.Param.Du, c1[(i * 32 * Kyber.Param.Du)..((i * 32 * Kyber.Param.Du) + (32 * Kyber.Param.Du))]).Select(b => Kyber.Decompress(Kyber.Param.Du, b)).ToArray();
        }

        var v = Kyber.ByteDecode(Kyber.Param.Dv, c2).Select(b => Kyber.Decompress(Kyber.Param.Dv, b)).ToArray();

        var sHat = new int[Kyber.Param.K][];
        for (var i = 0; i < Kyber.Param.K; i++)
        {
            sHat[i] = Kyber.ByteDecode(12, dk[(i * 384)..((i * 384) + 384)]);
        }

        var sTransposeU = Kyber.NTTInverse(Kyber.VectorTransposeMultiply(sHat, u.Select(Kyber.NTT).ToArray()));
        var w = Kyber.ArraySubtract(v, sTransposeU);
        
        // Manipulate elements of w to still be within the [2497-832] or [833-2496] boundary (mod Q)
        // Apply manipulation to v
        for (var i = 0; i < w.Length; i++)
        {
            v[i] = ManipulateWTerm(v[i], w[i], sTransposeU[i]);
        }
        
        // Recompute c from c2 from v'
        var newC2 = Kyber.ByteEncode(Kyber.Param.Dv,  v.Select(val => Kyber.Compress(Kyber.Param.Dv, val)).ToArray());
        
        // Resulting m should be the same
        return c1.Concatenate(newC2);
    }

    private int ManipulateWTerm(int vTerm, int wTerm, int stuTerm)
    {
        // If wTerm is in [833, 2496] force the v term to Q / 2 = 1664
        // w = v - stu
        // This means that 1664 = v[i] - stu[i]
        // v[i] = 1664 + stu[i]
        
        // Because v can only take on 16 or 32 possible values, this needs to be adjusted so that an appropriate v value is selected rather than any. 
        // v values get rounded to 16 partitions of Q. 
        
        // Look for another valid value of v such that w is in the same boundary for compression
        foreach (var v in Kyber.Param.Dv == 4 ? _validV16 : _validV32)
        {
            // Skip the original v value
            if (v == vTerm) continue;
            
            // w = v - stu
            var newWTerm = (v - stuTerm).PosMod(Kyber.Param.Q);
            if ((newWTerm is >= 833 and <= 2496) && 
                (wTerm is >= 833 and <= 2496))
            {
                return v;
            }

            if ((newWTerm is <= 832 or >= 2497) &&
                (wTerm is <= 832 or >= 2497))
            {
                return v;
            }
        }

        // If none found, just return original
        return vTerm;
    }
}
