using System;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;

public class XofFactory
{
    private IShaFactory ShaFactory { get; }

    public XofFactory(IShaFactory shaFactory)
    {
        ShaFactory = shaFactory;
    }
    
    public IXof GetXof(XofFunction xof)
    {
        return xof switch
        {
            XofFunction.SHAKE_128 => (IXof)ShaFactory.GetShakeInstance(new HashFunction(ModeValues.SHAKE, DigestSizes.d128)),     // TODO remove the IShake interface because it implements exactly the same as IXof
            XofFunction.SHAKE_256 => (IXof)ShaFactory.GetShakeInstance(new HashFunction(ModeValues.SHAKE, DigestSizes.d256)),
            
            XofFunction.cSHAKE_128 or XofFunction.cSHAKE_256 or XofFunction.Ascon_XOF_128 or XofFunction.Ascon_cXOF_128
                => throw new ArgumentOutOfRangeException(nameof(xof), xof, null),
            _ => throw new ArgumentOutOfRangeException(nameof(xof), xof, null)
        };
    }
}
