// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;

/// <summary>
/// SMAUG-T key encapsulation mechanism (KS X 3320, SMAUG-T).
/// All randomness is supplied by the caller, so every function is deterministic.
/// </summary>
public interface ISMAUGT
{
    /// <summary>
    /// KEM.KeyGenInternal (Algorithm 38).
    /// </summary>
    /// <param name="d">32-byte implicit-rejection seed, stored in the decapsulation key</param>
    /// <param name="seed">32-byte seed given to PKE.KeyGen</param>
    public (byte[] ek, byte[] dk) GenerateKey(byte[] d, byte[] seed);

    /// <summary>
    /// KEM.EncapInternal (Algorithm 39).
    /// </summary>
    /// <param name="ek">Encapsulation key</param>
    /// <param name="mu">Message, 32 bytes (16 bytes for TiMER)</param>
    public (byte[] K, byte[] c) Encapsulate(byte[] ek, byte[] mu);

    /// <summary>
    /// KEM.DecapInternal (Algorithm 40).
    /// </summary>
    /// <returns>The shared key and whether the re-encryption check failed (implicit rejection)</returns>
    public (byte[] sharedKey, bool implicitRejection) Decapsulate(byte[] dk, byte[] c);

    /// <summary>
    /// Encapsulation key check (Annex A.2).
    /// </summary>
    public bool EncapsulationKeyCheck(byte[] ek);

    /// <summary>
    /// Decapsulation key check (Annex A.3).
    /// </summary>
    public bool DecapsulationKeyCheck(byte[] dk);
}
