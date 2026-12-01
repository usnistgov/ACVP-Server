using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING
{

    public class XWINGDecapsulationParameters
    {
         public string ParameterSet { get; set; }
       // public XWINGParameterSet ParameterSet { get; set; }
        public BitString EncapsulationKey { get; set; }
        public XWINGDecapsulationDisposition Disposition { get; set; }

        // Private Key dk
        public BitString DecapsulationKey { get; set; }

        // Required: Ciphertext (ct)
        public BitString CipherText { get; set; }
    }
}



