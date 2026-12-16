// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Common.ExtensionMethods;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap.TestCaseExpectations;

public class EncapsulationKeyExpectationProvider : TestCaseExpectationProviderBase<SMAUGTEncapsulationKeyDisposition>
{
    private const int WrongLengthCount = 5;

    /// <summary>
    /// Which of the WrongLength cases get a longer key and which a shorter one, with both in every group
    /// </summary>
    public WrongLengthDirections WrongLengthDirections { get; } = new(WrongLengthCount);

    /// <summary>
    /// Loads the encapsulation key check case types of a group in random order: 5 valid keys and 5 of the wrong length
    /// </summary>
    public EncapsulationKeyExpectationProvider()
    {
        var expectationReasons = new List<SMAUGTEncapsulationKeyDisposition>
        {
            { SMAUGTEncapsulationKeyDisposition.None, 5 },
            { SMAUGTEncapsulationKeyDisposition.WrongLength, WrongLengthCount }
        };

        LoadExpectationReasons(expectationReasons);
    }
}
