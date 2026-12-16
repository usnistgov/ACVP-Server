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

public class PromptProjectionContractResolver : ProjectionContractResolverBase<TestGroup, TestCase>
{
    /// <summary>
    /// Group fields written to the prompt: ID, test type, parameter set, function and the tests
    /// </summary>
    protected override Predicate<object> TestGroupSerialization(JsonProperty jsonProperty)
    {
        // Always include
        var includeProperties = new[]
        {
            nameof(TestGroup.TestGroupId),
            nameof(TestGroup.TestType),
            nameof(TestGroup.ParameterSet),
            nameof(TestGroup.Function),
            nameof(TestGroup.Tests)
        };

        if (includeProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = _ => true;
        }

        return jsonProperty.ShouldSerialize = _ => false;
    }

    /// <summary>
    /// Case fields written to the prompt: ek (encapsulation and ek check), m (encapsulation), dk (decapsulation and dk check) and c (decapsulation)
    /// </summary>
    protected override Predicate<object> TestCaseSerialization(JsonProperty jsonProperty)
    {
        // Applies to all test cases
        var alwaysIncludeProperties = new[]
        {
            nameof(TestCase.TestCaseId)
        };

        if (alwaysIncludeProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = _ => true;
        }

        // Applies to function = Encapsulation and EncapsulationKeyCheck
        var includeEncapKeyProperties = new[]
        {
            nameof(TestCase.EncapsulationKey)
        };

        if (includeEncapKeyProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = instance =>
            {
                GetTestCaseFromTestCaseObject(instance, out var group, out _);
                return group.Function is SMAUGTFunction.Encapsulation or SMAUGTFunction.EncapsulationKeyCheck;
            };
        }

        // Applies to function = Encapsulation
        var includeEncapProperties = new[]
        {
            nameof(TestCase.Mu)
        };

        if (includeEncapProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = instance =>
            {
                GetTestCaseFromTestCaseObject(instance, out var group, out _);
                return group.Function == SMAUGTFunction.Encapsulation;
            };
        }

        // Applies to function = Decapsulation and DecapsulationKeyCheck
        var includeDecapExpandedKeyProperties = new[]
        {
            nameof(TestCase.DecapsulationKey)
        };

        if (includeDecapExpandedKeyProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = instance =>
            {
                GetTestCaseFromTestCaseObject(instance, out var group, out _);
                return group.Function is SMAUGTFunction.Decapsulation or SMAUGTFunction.DecapsulationKeyCheck;
            };
        }

        // Applies to function = Decapsulation
        var includeDecapProperties = new[]
        {
            nameof(TestCase.Ciphertext)
        };

        if (includeDecapProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
        {
            return jsonProperty.ShouldSerialize = instance =>
            {
                GetTestCaseFromTestCaseObject(instance, out var group, out _);
                return group.Function == SMAUGTFunction.Decapsulation;
            };
        }

        // Otherwise property should not be serialized
        return jsonProperty.ShouldSerialize = _ => false;
    }
}
