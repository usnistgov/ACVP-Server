using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SLH_DSA.Enums;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SLH_DSA;

public static class Sp800_230ParameterSets
{
    public static SlhdsaParameterSet[] SP800_230_PARAMETER_SETS =
    [
        SlhdsaParameterSet.SLH_DSA_SHA2_128_24, SlhdsaParameterSet.SLH_DSA_SHAKE_128_24, 
        SlhdsaParameterSet.SLH_DSA_SHA2_192_24, SlhdsaParameterSet.SLH_DSA_SHAKE_192_24, 
        SlhdsaParameterSet.SLH_DSA_SHA2_256_24, SlhdsaParameterSet.SLH_DSA_SHAKE_256_24
    ];
}
