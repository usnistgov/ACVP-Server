using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG
{
    public class DrbgParameters
    {
        public DrbgMechanism Mechanism { get; set; }
        public DrbgMode Mode { get; set; }
        public int SecurityStrength { get; set; }
        public bool DerFuncEnabled { get; set; }
        public bool PredResistanceEnabled { get; set; }
        public bool ReseedImplemented { get; set; }
        public int EntropyInputLen { get; set; }
        public int NonceLen { get; set; }
        public int PersoStringLen { get; set; }
        public int AdditionalInputLen { get; set; }
        public int ReturnedBitsLen { get; set; }
        
        // Only applicable for ctrDRBG; Only applies to non-1.0 ctrDRBG testing revisions 
        public int CounterFieldLength { get; set; }
        
        // Only applicable for XOF_DRBG
        public XofFunction Xof { get; set; }
    }
}
