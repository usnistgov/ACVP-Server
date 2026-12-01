using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;

namespace NIST.CVP.ACVTS.Libraries.Generation.SLH_DSA.FIPS205_tr1.SigGen;

public class TestGroupGenerator : ITestGroupGeneratorAsync<Parameters, TestGroup, TestCase>
{
    private readonly IOracle _oracle;
    
    public TestGroupGenerator(IOracle oracle)
    {
        _oracle = oracle;
    }
    
    public async Task<List<TestGroup>> BuildTestGroupsAsync(Parameters parameters)
    {
        var testGroups = new List<TestGroup>();
        
        foreach (var deterministicOption in parameters.Deterministic.Distinct())
        {
            foreach (var capability in parameters.Capabilities)
            {
                foreach (var signatureInterface in parameters.SignatureInterfaces.Distinct())
                {
                    // each capability has an array of parameter sets
                    foreach (var parameterSet in capability.ParameterSets.Distinct())
                    {
                        switch (signatureInterface)
                        {
                            case SignatureInterface.Internal:
                                var testGroup = new TestGroup
                                {
                                    TestType = "AFT",
                                    ParameterSet = parameterSet,
                                    Deterministic = deterministicOption,
                                    SignatureInterface = signatureInterface,
                                    MessageLength = capability.MessageLength
                                };
                                
                                testGroups.Add(testGroup);
                                
                                break;
                            
                            case SignatureInterface.External:
                                foreach (var preHash in parameters.PreHash)
                                {
                                    var extTestGroup = new TestGroup
                                    {
                                        TestType = "AFT",
                                        ParameterSet = parameterSet,
                                        Deterministic = deterministicOption,
                                        SignatureInterface = signatureInterface,
                                        MessageLength = capability.MessageLength,
                                        PreHash = preHash,
                                        HashFunctions = capability.HashAlgs,
                                        ContextLength = capability.ContextLength
                                    };
                                    
                                    testGroups.Add(extTestGroup);
                                }

                                break;
                        
                            default:
                                throw new ArgumentOutOfRangeException();
                        }
                    }
                }
            }
        }

        return testGroups.ToList();
    }
}
