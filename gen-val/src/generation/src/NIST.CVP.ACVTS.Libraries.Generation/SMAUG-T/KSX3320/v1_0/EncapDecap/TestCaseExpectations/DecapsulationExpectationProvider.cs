// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Common.ExtensionMethods;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT.Dispositions;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap.TestCaseExpectations;

/// <summary>
/// The same mix of cases as ML-KEM decapsulation (FIPS203): valid and modified ciphertext.
/// The grain can also build DecryptPassDecapsulationFail and the three m' mismatch dispositions; they are left out of
/// the first release and can be added here with their counts.
/// </summary>
public class DecapsulationExpectationProvider : TestCaseExpectationProviderBase<SMAUGTDecapsulationDisposition>
{
    /// <summary>
    /// Loads the decapsulation case types of a group in random order: 5 valid and 5 modified ciphertexts
    /// </summary>
    public DecapsulationExpectationProvider()
    {
        var expectationReasons = new List<SMAUGTDecapsulationDisposition>
        {
            { SMAUGTDecapsulationDisposition.None, 5 },
            { SMAUGTDecapsulationDisposition.ModifyCiphertext, 5 }
        };

        LoadExpectationReasons(expectationReasons);
    }
}
