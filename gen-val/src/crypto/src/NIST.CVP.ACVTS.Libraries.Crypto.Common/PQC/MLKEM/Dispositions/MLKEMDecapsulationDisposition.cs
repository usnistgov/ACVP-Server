using System.Runtime.Serialization;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM.Dispositions;

public enum MLKEMDecapsulationDisposition
{
    [EnumMember(Value = "valid decapsulation")]
    None,
    
    [EnumMember(Value = "modified ciphertext")]
    ModifyCiphertext,
    
    [EnumMember(Value = "m' mismatch - off by one term")]
    DecryptMPrimeMismatchOffByOneTerm,
    
    [EnumMember(Value = "m' mismatch - off by one value in one term")]
    DecryptMPrimeMismatchOffByOneTermOffByOneValue,
    
    [EnumMember(Value = "m' mismatch - off by many terms")]
    DecryptMPrimeMismatchOffByManyTerms,
    
    [EnumMember(Value = "decrypt pass decapsulation fail")]
    DecryptPassDecapsulationFail,
}
