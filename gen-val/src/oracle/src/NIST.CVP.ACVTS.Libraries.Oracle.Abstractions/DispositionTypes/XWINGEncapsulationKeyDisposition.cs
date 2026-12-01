using System.Runtime.Serialization;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes
{

    public enum XWINGEncapsulationKeyDisposition
    {
        [EnumMember(Value = "valid encapsulation")]
        None,
    
        [EnumMember(Value = "modified public key")]
        ModifyPublicKey 
    }
}
