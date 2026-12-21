using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG.Helpers;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;
using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Crypto.DRBG;

public class DrbgXof
{
    private readonly IXof _xof;
    
    private readonly byte[] _v;
    private readonly int _stateSizeInBits;
    private bool _instantiated;
    
    public DrbgXof(IXof xof)
    {
        _xof = xof;
        
        var attributes = new DrbgXofAttributes(_xof.XofFunction);
        _stateSizeInBits = attributes.GetStateSize();
        _v = new byte[_stateSizeInBits / 8];
        _instantiated = false;
    }

    // TODO encoded length cannot be greater than 84. If byteLength > 84, set to 84
    // Currently trusting that personalizationString is always 84 bytes or less
    public DrbgStatus Instantiate(BitString seedMaterial, BitString personalizationString)
    {
        _xof.Init();
        
        // Encode(S, alpha, n) = entropyInput || personalizationString || (0 * 85 + personalizationString.BitLength / 8)
        _xof.Absorb(seedMaterial.ToBytes(), seedMaterial.BitLength);
        _xof.Absorb(personalizationString.ToBytes(), personalizationString.BitLength);
        _xof.Absorb([(byte)(0 * 85 + personalizationString.ByteLength)], 8);

        _xof.Squeeze(_v, _stateSizeInBits);
        
        _instantiated = true;
        return DrbgStatus.Success;
    }

    public DrbgStatus Reseed(BitString seedMaterial, BitString additionalInput)
    {
        if (!_instantiated)
        {
            return DrbgStatus.Error;
        }
        
        _xof.Init();
        
        // Encode(S, alpha, n) = v || entropyInput || additionalInput || (1 * 85 + additionalInput.BitLength / 8)
        _xof.Absorb(_v, _v.Length * 8);
        _xof.Absorb(seedMaterial.ToBytes(), seedMaterial.BitLength);
        _xof.Absorb(additionalInput.ToBytes(), additionalInput.BitLength);
        _xof.Absorb([(byte)(1 * 85 + additionalInput.ByteLength)], 8);

        _xof.Squeeze(_v, _stateSizeInBits);

        return DrbgStatus.Success;
    }

    public DrbgResult Generate(int outputLength, BitString additionalInput)
    {
        if (!_instantiated)
        {
            return new DrbgResult(DrbgStatus.Error);
        }
        
        _xof.Init();
        
        // Encode(S, alpha, n) = v || additionalInput || (2 * 85 + additionalInput.BitLength / 8)
        _xof.Absorb(_v, _v.Length * 8);
        _xof.Absorb(additionalInput.ToBytes(), additionalInput.BitLength);
        _xof.Absorb([(byte)(2 * 85 + additionalInput.ByteLength)], 8);
        
        _xof.Squeeze(_v, _stateSizeInBits);
        
        var T = new byte[(outputLength + 7) / 8];
        _xof.Squeeze(T, outputLength);

        return new DrbgResult(new BitString(T, outputLength));
    }
}
