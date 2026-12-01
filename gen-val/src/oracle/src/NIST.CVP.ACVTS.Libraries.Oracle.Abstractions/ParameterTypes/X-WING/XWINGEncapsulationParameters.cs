using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING
{

    public class XWINGEncapsulationParameters
    {
         public string ParameterSet { get; set; }
       // public XWINGParameterSet ParameterSet { get; set; }
        public BitString 
            EncapsulationKey { get; set; }
        public BitString EncapsulationValue { get; set; }
       
    }
}
