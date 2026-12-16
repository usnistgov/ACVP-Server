// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using NIST.CVP.ACVTS.Libraries.Generation.Core.ContractResolvers;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Enums;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap.ContractResolvers;

public class ContractResolverFactory : IContractResolverFactory<TestGroup, TestCase>
{
    /// <summary>
    /// The contract resolver that writes the given projection (prompt, expected results or internal projection)
    /// </summary>
    /// <param name="projection">The JSON file being written</param>
    public ProjectionContractResolverBase<TestGroup, TestCase> GetContractResolver(Projection projection)
    {
        switch (projection)
        {
            case Projection.Server:
                return new ServerProjectionContractResolver<TestGroup, TestCase>();
            case Projection.Prompt:
                return new PromptProjectionContractResolver();
            case Projection.Result:
                return new ResultProjectionContractResolver();
            default:
                throw new ArgumentException($"Invalid {nameof(projection)} ({projection})");
        }
    }
}
