using System.Collections.Generic;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.ML_KEM.FIPS203.tr1.EncapDecap;

public class TestGroupGeneratorFactory : ITestGroupGeneratorFactory<Parameters, TestGroup, TestCase>
{
    public IEnumerable<ITestGroupGeneratorAsync<Parameters, TestGroup, TestCase>> GetTestGroupGenerators(Parameters parameters)
    {
        var list = new HashSet<ITestGroupGeneratorAsync<Parameters, TestGroup, TestCase>>();

        if (parameters.Functions.Contains(MLKEMFunction.Decapsulation))
        {
            list.Add(new TestGroupGeneratorDecapsulationVal());
        }

        if (parameters.Functions.Contains(MLKEMFunction.Encapsulation))
        {
            list.Add(new TestGroupGeneratorEncapsulationAft());
        }

        if (parameters.Functions.Contains(MLKEMFunction.EncapsulationKeyCheck))
        {
            list.Add(new TestGroupGeneratorEncapsulationKeyCheckVal());
        }

        if (parameters.Functions.Contains(MLKEMFunction.DecapsulationKeyCheck) &&
            parameters.KeyFormats.Contains(PrivateKeyFormat.Expanded))
        {
            list.Add(new TestGroupGeneratorDecapsulationKeyCheckVal());
        }
        
        return list;
    }
}
