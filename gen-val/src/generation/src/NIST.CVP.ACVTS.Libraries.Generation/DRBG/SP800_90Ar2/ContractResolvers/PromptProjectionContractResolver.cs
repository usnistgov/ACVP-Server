using System;
using System.Linq;
using Newtonsoft.Json.Serialization;
using NIST.CVP.ACVTS.Libraries.Generation.Core.ContractResolvers;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2.ContractResolvers
{
    public class PromptProjectionContractResolver : ProjectionContractResolverBase<TestGroup, TestCase>
    {
        protected override Predicate<object> TestGroupSerialization(JsonProperty jsonProperty)
        {
            // Serialize all group properties
            return jsonProperty.ShouldSerialize = _ => true;
        }

        protected override Predicate<object> TestCaseSerialization(JsonProperty jsonProperty)
        {
            // Exclude fields that are not part of the prompt projection
            var excludeProperties = new[]
            {
                nameof(TestCase.ReturnedBits)
            };
            
            if (excludeProperties.Contains(jsonProperty.UnderlyingName, StringComparer.OrdinalIgnoreCase))
            {
                return jsonProperty.ShouldSerialize = _ => false;
            }
            
            return jsonProperty.ShouldSerialize = _ => true;
        }
    }
}
