using System;

namespace NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Manipulators;

/// <summary>
/// Designed for MLKEMDecapsulationKeyDisposition.ModifyH
/// </summary>
public class HashFailDecapsulationKeyManipulator
{
    private MLKEM Mlkem { get; }
    
    public HashFailDecapsulationKeyManipulator(MLKEM mlkem)
    {        
        Mlkem = mlkem;
    }
   
    /// <summary>
    /// Manipulates a decapsulation key so that dk = dk_pke || ek || H(ek) || z no longer provides H(ek) by modifying H(ek). 
    /// </summary>
    /// <param name="dk"></param>
    /// <returns>Manipulated decapsulation key</returns>
    public byte[] ManipulateDecapsulationKey(byte[] dk)
    {
        //      384 * k    384 * k + 32    32       32 bytes
        // dk = dk_pke  || ek           || H(ek) || z
        
        var newDk = new byte[dk.Length];
        Array.Copy(dk, newDk, dk.Length);
        
        // Flip a bit in H(ek), which is between (768 * k + 32) - (768 * k + 64)
        newDk[(768 * Mlkem.Param.K) + 48] ^= 1;

        return newDk;
    }
}
