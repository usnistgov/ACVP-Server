using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.X_WING
{
    public class XWINGEncapsulationResult
    {
        public BitString SeedM { get; set; }
        public BitString SharedKey { get; set; }
        public BitString Ciphertext { get; set; }
        public BitString SharedSecret { get; set; }
        public BitString PublicKey { get; set; }
        public BitString PrivateKey { get; set; }
        public BitString Eseed { get; set; }
    }
}
