using System.Runtime.Serialization;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING
{
    public enum XWINGFunction
    {
        None,
        
        [EnumMember(Value = "encapsulation")]
        Encapsulation,
    
        [EnumMember(Value = "decapsulation")]
        Decapsulation
    }
}
