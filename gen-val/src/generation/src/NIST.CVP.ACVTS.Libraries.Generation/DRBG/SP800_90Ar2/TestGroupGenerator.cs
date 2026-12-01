using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2
{
    public class TestGroupGenerator : ITestGroupGeneratorAsync<Parameters, TestGroup, TestCase>
    {
        public Task<List<TestGroup>> BuildTestGroupsAsync(Parameters parameters)
        {
            var groups = new List<TestGroup>();

            foreach (var reseed in parameters.Reseed)
            {
                var group = new TestGroup
                {
                    TestType = "AFT",
                    
                    EntropyInputLength = parameters.EntropyInputLength,
                    PersonalizationStringLength = parameters.PersonalizationStringLength,
                    AdditionalInputLen = parameters.AdditionalInputLength,
                    ReturnedBitsLen = parameters.ReturnedBitsLength,
                
                    Reseed = reseed,
                    Xof = GetXofFromMode(parameters.Mode)
                };

                groups.Add(group);  
            }
            
            return Task.FromResult(groups);
        }

        private XofFunction GetXofFromMode(string mode)
        {
            return mode.ToLower() switch
            {
                "shake-128" => XofFunction.SHAKE_128,
                "shake-256" => XofFunction.SHAKE_256,
                "cshake-128" => XofFunction.cSHAKE_128,
                "cshake-256" => XofFunction.cSHAKE_256,
                "ascon-xof128" => XofFunction.Ascon_XOF_128,
                "ascon-cxof128" => XofFunction.Ascon_cXOF_128,
                _ => throw new ArgumentException()
            };
        }
    }
}
