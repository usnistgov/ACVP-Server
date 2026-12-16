// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Linq;
using Newtonsoft.Json.Serialization;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.Core.ContractResolvers;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap.ContractResolvers;

public class ResultProjectionContractResolver : ProjectionContractResolverBase<TestGroup, TestCase>
{
    /// <summary>
    /// Group fields written to the expected results: ID and the tests
    /// </summary>
    protected override Predicate<object> TestGroupSerialization(JsonProperty jsonProperty)
    {
        var includeProperties = new[]
        {
            nameof(TestGroup.TestGroupId),
            nameof(TestGroup.Tests)
        };

        if (includeProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = _ => true;
        }

        return jsonProperty.ShouldSerialize = _ => false;
    }

    /// <summary>
    /// Case fields written to the expected results: c (encapsulation), k (encapsulation and decapsulation) and testPassed (key checks)
    /// </summary>
    protected override Predicate<object> TestCaseSerialization(JsonProperty jsonProperty)
    {
        var includeProperties = new[]
        {
            nameof(TestCase.TestCaseId),
        };

        var includeEncapDecapProperties = new[]
        {
            nameof(TestCase.SharedKey)
        };

        var includeEncapProperties = new[]
        {
            nameof(TestCase.Ciphertext)
        };

        var includeKeyCheckProperties = new[]
        {
            nameof(TestCase.TestPassed)
        };

        if (includeProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = _ => true;
        }

        if (includeEncapProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = instance =>
            {
                GetTestCaseFromTestCaseObject(instance, out var group, out _);
                return group.Function == SMAUGTFunction.Encapsulation;
            };
        }

        if (includeEncapDecapProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = instance =>
            {
                GetTestCaseFromTestCaseObject(instance, out var group, out _);
                return group.Function is SMAUGTFunction.Encapsulation or SMAUGTFunction.Decapsulation;
            };
        }

        if (includeKeyCheckProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = instance =>
            {
                GetTestCaseFromTestCaseObject(instance, out var group, out _);
                return group.Function is SMAUGTFunction.EncapsulationKeyCheck or SMAUGTFunction.DecapsulationKeyCheck;
            };
        }

        return jsonProperty.ShouldSerialize = _ => false;
    }
}
