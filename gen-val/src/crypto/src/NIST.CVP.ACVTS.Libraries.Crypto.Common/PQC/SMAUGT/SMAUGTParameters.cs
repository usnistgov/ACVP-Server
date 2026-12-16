// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;

/// <summary>
/// Parameters from Table 1 of KS X 3320. q, p and p' are powers of two and are kept as their base-2 logarithms.
/// </summary>
public class SMAUGTParameters
{
    public SMAUGTParameterSet ParameterSet { get; }

    /// <summary>
    /// Polynomial ring dimension. Only valid value is 256.
    /// </summary>
    public int N { get; }

    /// <summary>
    /// Module rank. Valid values are 2, 3, 4, 2.
    /// </summary>
    public int K { get; }

    /// <summary>
    /// log2 of the public key modulus q. Valid values are 10, 11, 11, 10.
    /// </summary>
    public int LogQ { get; }

    /// <summary>
    /// log2 of the ciphertext modulus p. Valid values are 8, 9, 9, 8.
    /// </summary>
    public int LogP { get; }

    /// <summary>
    /// log2 of the second ciphertext modulus p'. Valid values are 5, 4, 7, 3.
    /// </summary>
    public int LogPPrime { get; }

    /// <summary>
    /// Hamming weight of each secret polynomial. Valid values are 70, 88, 87, 70.
    /// </summary>
    public int Hs { get; }

    /// <summary>
    /// Bits per coefficient read by spCBD. Valid values are 3, 2, 4, 3.
    /// </summary>
    public int Lcbd { get; }

    /// <summary>
    /// Message length lmu in bytes. Valid values are 32, 32, 32, 16.
    /// </summary>
    public int MessageLength { get; }

    /// <summary>
    /// True for MODE = T, which uses D2Ecd and D2Dcd for the message
    /// </summary>
    public bool UsesD2Encoding { get; }

    /// <summary>
    /// Length in bytes of the encapsulation key, 32 + 32 * k * log2(q)
    /// </summary>
    public int EncapsulationKeyLength { get; }

    /// <summary>
    /// Length in bytes of the decapsulation key, 64 + 64 * k + 32 * k * log2(q)
    /// </summary>
    public int DecapsulationKeyLength { get; }

    /// <summary>
    /// Length in bytes of the ciphertext, 32 * k * log2(p) + 32 * log2(p')
    /// </summary>
    public int CiphertextLength { get; }

    /// <summary>
    /// Fills in the values of Table 1 of KS X 3320 for a parameter set and derives the key and ciphertext lengths from them
    /// </summary>
    /// <param name="param">The parameter set (MODE = 1, 3, 5 or T)</param>
    public SMAUGTParameters(SMAUGTParameterSet param)
    {
        ParameterSet = param;
        N = 256;

        switch (param)
        {
            case SMAUGTParameterSet.SMAUG_T_MODE_1:
                K = 2;
                LogQ = 10;
                LogP = 8;
                LogPPrime = 5;
                Hs = 70;
                Lcbd = 3;
                MessageLength = 32;
                break;

            case SMAUGTParameterSet.SMAUG_T_MODE_3:
                K = 3;
                LogQ = 11;
                LogP = 9;
                LogPPrime = 4;
                Hs = 88;
                Lcbd = 2;
                MessageLength = 32;
                break;

            case SMAUGTParameterSet.SMAUG_T_MODE_5:
                K = 4;
                LogQ = 11;
                LogP = 9;
                LogPPrime = 7;
                Hs = 87;
                Lcbd = 4;
                MessageLength = 32;
                break;

            case SMAUGTParameterSet.SMAUG_T_MODE_T:
                K = 2;
                LogQ = 10;
                LogP = 8;
                LogPPrime = 3;
                Hs = 70;
                Lcbd = 3;
                MessageLength = 16;
                UsesD2Encoding = true;
                break;

            default:
                throw new ArgumentException($"Invalid {nameof(SMAUGTParameterSet)} provided");
        }

        EncapsulationKeyLength = 32 + 32 * K * LogQ;
        DecapsulationKeyLength = 64 + 64 * K + 32 * K * LogQ;
        CiphertextLength = 32 * K * LogP + 32 * LogPPrime;
    }
}
