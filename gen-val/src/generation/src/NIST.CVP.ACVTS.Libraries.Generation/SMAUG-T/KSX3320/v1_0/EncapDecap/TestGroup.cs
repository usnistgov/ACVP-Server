// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using Newtonsoft.Json;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap.TestCaseExpectations;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestGroup : ITestGroup<TestGroup, TestCase>
{
    public int TestGroupId { get; set; }
    public string TestType { get; set; }

    public SMAUGTParameterSet ParameterSet { get; init; }
    public SMAUGTFunction Function { get; set; }

    public List<TestCase> Tests { get; set; } = [];

    [JsonIgnore]
    public DecapsulationExpectationProvider DecapsulationExpectationProvider { get; init; }

    [JsonIgnore]
    public EncapsulationKeyExpectationProvider EncapsulationKeyExpectationProvider { get; init; }

    [JsonIgnore]
    public DecapsulationKeyExpectationProvider DecapsulationKeyExpectationProvider { get; init; }
}
