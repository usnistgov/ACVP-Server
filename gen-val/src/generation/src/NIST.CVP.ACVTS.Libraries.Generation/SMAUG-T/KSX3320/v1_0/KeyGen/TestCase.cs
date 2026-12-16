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

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.KeyGen;

public class TestCase : ITestCase<TestGroup, TestCase>
{
    public int TestCaseId { get; set; }
    public TestGroup ParentGroup { get; set; }
    public bool? TestPassed { get; }
    public bool Deferred { get; }

    /// <summary>
    /// Implicit-rejection seed d of KEM.KeyGenInternal (Algorithm 38)
    /// </summary>
    [JsonProperty(PropertyName = "d")]
    public BitString SeedD { get; set; }

    /// <summary>
    /// seed given to PKE.KeyGen by KEM.KeyGenInternal (Algorithm 38)
    /// </summary>
    [JsonProperty(PropertyName = "seed")]
    public BitString Seed { get; set; }

    [JsonProperty(PropertyName = "ek")]
    public BitString EncapsulationKey { get; set; }

    [JsonProperty(PropertyName = "dk")]
    public BitString DecapsulationKey { get; set; }

    /// <summary>
    /// Rejections RejSampleMod made in each HWT call of the key generation, one entry per polynomial of s.
    /// Only in the internal projection: it shows which resampling paths the vector set covers.
    /// </summary>
    [JsonProperty(PropertyName = "hwtRejections")]
    public int[] HwtRejections { get; set; }
}
