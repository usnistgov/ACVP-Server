// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.KeyGen;

public class TestCaseGeneratorFactory : ITestCaseGeneratorFactoryAsync<TestGroup, TestCase>
{
    private readonly IOracle _oracle;

    /// <summary>
    /// Creates the factory
    /// </summary>
    /// <param name="oracle">The oracle that sends each case to an Orleans grain</param>
    public TestCaseGeneratorFactory(IOracle oracle)
    {
        _oracle = oracle;
    }

    /// <summary>
    /// The case generator for a keyGen group
    /// </summary>
    /// <param name="testGroup">The group</param>
    public ITestCaseGeneratorAsync<TestGroup, TestCase> GetCaseGenerator(TestGroup testGroup)
    {
        return new TestCaseGenerator(_oracle);
    }
}
