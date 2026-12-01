using System;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG.Helpers;

public class DrbgXofAttributes
{
    public XofFunction XofFunction { get; }

    public DrbgXofAttributes(XofFunction xof)
    {
        XofFunction = xof;
    }

    public int GetStateSize()
    {
        return XofFunction switch
        {
            XofFunction.SHAKE_128 => 256,
            XofFunction.SHAKE_256 => 512,
            XofFunction.cSHAKE_128 => 256,
            XofFunction.cSHAKE_256 => 512,
            XofFunction.Ascon_XOF_128 => 256,
            XofFunction.Ascon_cXOF_128 => 512,
            
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}
