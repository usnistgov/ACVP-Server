// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Manipulators;

/// <summary>
/// Designed for the wrong-length encapsulation and decapsulation key check cases. Annex A.2 and A.3 check only the
/// length of ek and dk, so a key of the wrong length is the only key either check rejects.
/// </summary>
public class WrongLengthKeyManipulator
{
    private readonly IRandom800_90 _rand;

    /// <summary>
    /// Creates the manipulator
    /// </summary>
    /// <param name="rand">Source of the byte appended to a longer key</param>
    public WrongLengthKeyManipulator(IRandom800_90 rand)
    {
        _rand = rand;
    }

    /// <summary>
    /// Returns the key one byte longer (a random byte appended) or one byte shorter (last byte removed). The caller picks
    /// the direction so that a group of cases can hold both.
    /// </summary>
    public byte[] ManipulateKey(byte[] key, bool longer)
    {
        if (!longer)
        {
            return key[..^1];
        }

        var extended = new byte[key.Length + 1];
        key.CopyTo(extended, 0);
        extended[^1] = _rand.GetRandomBitString(8).ToBytes()[0];

        return extended;
    }
}
