using System;
using NIST.CVP.ACVTS.Libraries.Math.Helpers;

namespace NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Manipulators;

/// <summary>
/// Designed for MLKEMEncapsulationKeyDisposition.ValuesTooLarge
/// </summary>
public class ModulusFailEncapsulationKeyManipulator
{
    private MLKEM Mlkem { get; }
    
    public ModulusFailEncapsulationKeyManipulator(MLKEM mlkem)
    {
        Mlkem = mlkem;
    }

    /// <summary>
    /// Values in tHat are encoded modulo q, which is assumed by ByteEncode. ByteDecode reads the values in ek to go
    /// into tHat and performs the modulo q. We want keys where the ByteDecode would lead to an improper tHat because
    /// the modulo is missing. This means we need to start with a valid key, decode tHat, increase some values to be
    /// above q, then reapply ByteEncode.
    /// </summary>
    /// <param name="ek"></param>
    /// <returns>Manipulated encapsulation key</returns>
    public byte[] ManipulateEncapsulationKey(byte[] ek)
    {
        var tHat = new int[Mlkem.Param.K][];
        for (var i = 0; i < Mlkem.Param.K; i++)
        {
            tHat[i] = Mlkem.ByteDecode(12, ek[(i * 384)..(i * 384 + 384)]);
        }

        // Modify a value in tHat to be larger than Q
        tHat[0][0] = Mlkem.Param.Q + 1;
        
        // Re-encode with the new tHat
        var newEk = Array.Empty<byte>();
        for (var i = 0; i < Mlkem.Param.K; i++)
        {
            newEk = newEk.Concatenate(Mlkem.ByteEncode(12, tHat[i]));
        }
        
        // Need to grab rho from the original key
        newEk = newEk.Concatenate(ek[(Mlkem.Param.K * 384)..]);
        
        return newEk;
    }
}
