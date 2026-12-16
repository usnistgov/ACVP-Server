// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using Newtonsoft.Json;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestCase : ITestCase<TestGroup, TestCase>
{
    public int TestCaseId { get; set; }
    public TestGroup ParentGroup { get; set; }
    public bool? TestPassed { get; set; }
    public bool Deferred { get; }

    [JsonProperty(PropertyName = "ek")]
    public BitString EncapsulationKey { get; set; }

    [JsonProperty(PropertyName = "dk")]
    public BitString DecapsulationKey { get; set; } // Expanded format, the only one KS X 3320 defines

    [JsonProperty(PropertyName = "c")]
    public BitString Ciphertext { get; set; }

    [JsonProperty(PropertyName = "k")]
    public BitString SharedKey { get; set; }

    /// <summary>
    /// The message mu of KEM.Encap (256 bits, 128 bits for MODE-T), used as is without hashing. Named m as in ML-KEM.
    /// </summary>
    [JsonProperty(PropertyName = "m")]
    public BitString Mu { get; set; }

    // A string because the reason comes from one of several disposition enums, as in ML-KEM
    public string Reason { get; set; }
}
