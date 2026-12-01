using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.X_WING
{
    public class XWINGKeyPairResult
    {
         public BitString SkSeed { get; set; }
         public BitString EncapsulationKey { get; set; }
         public BitString DecapsulationKey { get; set; }
    }
}
