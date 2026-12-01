using System;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SLH_DSA.Enums;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SLH_DSA;

public class SLHDSASignatureParameters : IParameters
{
    public SlhdsaParameterSet SlhdsaParameterSet { get; init; }
    public bool Deterministic { get; init; }
    public SignatureInterface SignatureInterface { get; init; }
    public int ContextLength { get; init; }
    public PreHash PreHash { get; init; }
    public HashFunctions HashFunction { get; init; }
    public int MessageLength { get; init; }
    
    public override bool Equals(object other)
    {
        if (other is SLHDSASignatureParameters p)
        {
            return GetHashCode() == p.GetHashCode();
        }

        return false;
    }

    public override int GetHashCode() => HashCode.Combine(SlhdsaParameterSet, Deterministic, SignatureInterface, ContextLength, PreHash, HashFunction, MessageLength);
}
