using System.Runtime.Serialization;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes
{

    public enum XWINGDecapsulationDisposition
    {
        [EnumMember(Value = "valid decapsulation")]
        None,
        
       //   [EnumMember(Value = "modified ciphertext")]
        //   ModifyCiphertext,
        
        [EnumMember(Value = "modified ctX")]
        ModifyctX,
        
        [EnumMember(Value = "modified ctM")]
        ModifyctM,
    }
}
