using System;
using System.Linq;
using Newtonsoft.Json.Serialization;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.Core.ContractResolvers;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap.ContractResolvers
{
    public class PromptProjectionContractResolver : ProjectionContractResolverBase<TestGroup, TestCase>
    {
        protected override Predicate<object> TestGroupSerialization(JsonProperty jsonProperty)
        {
            var includeProperties = new[]
            {
                nameof(TestGroup.TestGroupId), 
                nameof(TestGroup.TestType), 
                nameof(TestGroup.Function), 
                nameof(TestGroup.Tests)
            };

            if (includeProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
            {
                return jsonProperty.ShouldSerialize = _ => true;
            }

            return jsonProperty.ShouldSerialize = _ => false;
        }

        protected override Predicate<object> TestCaseSerialization(JsonProperty jsonProperty)
        {
            var includeProperties = new[] 
            { 
               nameof(TestCase.TestCaseId) 
            };

            var includeAllEncapProperties = new[] 
            { 
                nameof(TestCase.EncapsulationKey),
                nameof(TestCase.Eseed)
            };

            var includeAllDecapProperties = new[] 
            { 
                 nameof(TestCase.DecapsulationKey),
                 nameof(TestCase.Ciphertext) 
            };
           

            if (includeProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
            {
                return jsonProperty.ShouldSerialize = _ => true;
            }

            if (includeAllEncapProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
            {
                return jsonProperty.ShouldSerialize = instance =>
                {
                    GetTestCaseFromTestCaseObject(instance, out var group, out _);
                    return group.Function == XWINGFunction.Encapsulation;
                };
            }

            if (includeAllDecapProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
            {
                return jsonProperty.ShouldSerialize = instance =>
                {
                    GetTestCaseFromTestCaseObject(instance, out var group, out _);
                    return group.Function == XWINGFunction.Decapsulation;
                };
            }           

            return jsonProperty.ShouldSerialize = _ => false;
        }
    }
}
