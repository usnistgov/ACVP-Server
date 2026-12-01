using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING
{
    public class XWINGKeyGenParameters
    {
         public string ParameterSet { get; set; }
        //public XWINGParameterSet ParameterSet { get; set; }
        public XWINGEncapsulationKeyDisposition EncapDisposition { get; set; }
        public XWINGDecapsulationKeyDisposition DecapDisposition { get; set; }
    }
}
