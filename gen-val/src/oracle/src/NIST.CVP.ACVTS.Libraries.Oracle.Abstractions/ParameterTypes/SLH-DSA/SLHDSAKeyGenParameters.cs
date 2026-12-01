using System;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SLH_DSA.Enums;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SLH_DSA;

public class SLHDSAKeyGenParameters : IParameters
{
    public SlhdsaParameterSet SlhdsaParameterSet { get; init; }
    
    public override bool Equals(object other)
    {
        if (other is SLHDSAKeyGenParameters p)
        {
            return GetHashCode() == p.GetHashCode();
        }

        return false;
    }

    public override int GetHashCode() => HashCode.Combine(SlhdsaParameterSet);
}
