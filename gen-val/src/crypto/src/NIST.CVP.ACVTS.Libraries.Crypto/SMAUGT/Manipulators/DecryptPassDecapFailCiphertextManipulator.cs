// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Linq;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Manipulators;

/// <summary>
/// Designed for SMAUGTDecapsulationDisposition.DecryptPassDecapsulationFail
/// </summary>
public class DecryptPassDecapFailCiphertextManipulator
{
    private SMAUGT Smaugt { get; }

    /// <summary>
    /// Creates the manipulator for one parameter set
    /// </summary>
    /// <param name="smaugt">The SMAUG-T instance whose parameters and PKE functions are used to build and check the ciphertext</param>
    public DecryptPassDecapFailCiphertextManipulator(SMAUGT smaugt)
    {
        Smaugt = smaugt;
    }

    /// <summary>
    /// Manipulates a ciphertext so that PKE.Dec still recovers the same message mu, but the ciphertext is no longer
    /// the encryption of mu. The ciphertext is c = (c1, c2), where c2 is the polynomial carrying the message, rounded
    /// to p'. A coefficient of c2 can move by one step of p' without changing the decoded message bit as long as it
    /// stays on the same side of the decision boundary. Every coefficient of c2 that can move is moved. KEM.DecapInternal
    /// re-encrypts mu and compares the result with c; the comparison fails and the implicit-rejection key is returned.
    /// </summary>
    /// <param name="dk">Decapsulation key</param>
    /// <param name="c">Valid ciphertext for dk</param>
    /// <returns>Manipulated ciphertext</returns>
    /// <exception cref="Exception">No coefficient of c2 can move without changing the message</exception>
    public byte[] ManipulateCiphertext(byte[] dk, byte[] c)
    {
        var param = Smaugt.Param;
        var (dkPke, _, _) = Smaugt.SplitDecapsulationKey(dk);

        // v = <c1, s> * 2^16/p + c2 * 2^16/p', the polynomial that PKE.Dec decodes
        var v = Smaugt.PkeDecryptPolynomial(dkPke, c);
        var mu = Smaugt.DecodeMessage(v);
        var (c1, c2) = Smaugt.UnpackCT(c);

        // One step of c2 in [0, p') is 2^16/p' in the scale of v
        var step = 1 << (16 - param.LogPPrime);
        var pPrimeMask = (1 << param.LogPPrime) - 1;
        var changed = 0;

        for (var i = 0; i < param.N; i++)
        {
            foreach (var direction in new[] { 1, -1 })
            {
                var original = v[i];
                v[i] = (ushort)((original + direction * step) & 0xFFFF);
                if (Smaugt.DecodeMessage(v).SequenceEqual(mu))
                {
                    c2[i] = (ushort)((c2[i] + direction) & pPrimeMask);
                    changed++;
                    break;
                }

                v[i] = original;
            }
        }

        if (changed == 0)
        {
            throw new Exception("No coefficient of c2 can be changed without changing the decrypted message");
        }

        return Smaugt.PackCT(c1, c2);
    }
}
