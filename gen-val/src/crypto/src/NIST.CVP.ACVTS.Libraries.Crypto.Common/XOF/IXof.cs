namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;

public interface IXof
{
    XofFunction XofFunction { get; }

    void Init();
    void Absorb(byte[] input, int bitLength);
    void Squeeze(byte[] output, int outputBitLength);
}
