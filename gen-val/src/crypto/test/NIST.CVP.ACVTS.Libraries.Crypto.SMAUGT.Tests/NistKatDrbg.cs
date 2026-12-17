// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Security.Cryptography;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

/// <summary>
/// The AES-256 CTR DRBG of rng.c in the NIST PQC KAT tooling (no derivation function, no personalization
/// string, no reseeding). PQCgenKAT_kem.c seeds it with the 48-byte seed of each case, so replaying it gives
/// the inputs that produced the official .rsp files.
/// </summary>
internal sealed class NistKatDrbg
{
    private readonly byte[] _key = new byte[32];
    private readonly byte[] _v = new byte[16];

    /// <summary>
    /// randombytes_init(entropyInput, NULL, 256)
    /// </summary>
    public NistKatDrbg(byte[] entropyInput)
    {
        if (entropyInput.Length != 48)
        {
            throw new ArgumentException("The entropy input is 48 bytes", nameof(entropyInput));
        }

        Update(entropyInput);
    }

    /// <summary>
    /// randombytes(x, length)
    /// </summary>
    public byte[] RandomBytes(int length)
    {
        var output = new byte[length];
        var block = new byte[16];

        for (var offset = 0; offset < length; offset += 16)
        {
            IncrementV();
            Encrypt(_v, block);
            Array.Copy(block, 0, output, offset, System.Math.Min(16, length - offset));
        }

        Update(null);
        return output;
    }

    /// <summary>
    /// AES256_CTR_DRBG_Update: three blocks of output become the new key and V, after XOR with the provided data
    /// </summary>
    private void Update(byte[] providedData)
    {
        var temp = new byte[48];
        var block = new byte[16];

        for (var i = 0; i < 3; i++)
        {
            IncrementV();
            Encrypt(_v, block);
            Array.Copy(block, 0, temp, 16 * i, 16);
        }

        if (providedData != null)
        {
            for (var i = 0; i < temp.Length; i++)
            {
                temp[i] ^= providedData[i];
            }
        }

        Array.Copy(temp, 0, _key, 0, 32);
        Array.Copy(temp, 32, _v, 0, 16);
    }

    /// <summary>
    /// V is a 128-bit big-endian counter
    /// </summary>
    private void IncrementV()
    {
        for (var i = 15; i >= 0; i--)
        {
            if (_v[i] == 0xFF)
            {
                _v[i] = 0x00;
            }
            else
            {
                _v[i]++;
                break;
            }
        }
    }

    /// <summary>
    /// One AES-256 block encryption under the current key, as AES256_ECB in rng.c of the NIST KAT tool
    /// </summary>
    private void Encrypt(byte[] input, byte[] output)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.EncryptEcb(input, output, PaddingMode.None);
    }
}
