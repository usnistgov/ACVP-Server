using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SLH_DSA;

public class SLHDSASignatureResult : IResult
{
    public BitString PublicKey { get; set; }
    public BitString PrivateKey { get; set; }
    public BitString Message { get; set; }
    public BitString AdditionalRandomness { get; set; }
    public BitString Context { get; set; }
    public BitString Signature { get; set; }
}
