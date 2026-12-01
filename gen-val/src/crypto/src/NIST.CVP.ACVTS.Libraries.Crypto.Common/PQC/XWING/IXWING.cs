using System;
using NIST.CVP.ACVTS.Libraries.Common;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING
{
    public interface IXWING
    {
        (byte[] pk, byte[] sk) GenerateKeyPair(byte[] sk);
        (byte[] ss, byte[] ct) Encapsulate(byte[] pk, byte[] ekX, byte[] mlkemSeed);
        byte[] Decapsulate(byte[] ct, byte[] sk);
    }
}

