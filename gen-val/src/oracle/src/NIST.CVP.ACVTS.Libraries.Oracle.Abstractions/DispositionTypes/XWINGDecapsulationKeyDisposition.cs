using System.Runtime.Serialization;

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes
{
    public enum XWINGDecapsulationKeyDisposition
    {
        [EnumMember(Value = "valid decapsulation key")]
        None,
        [EnumMember(Value = "modified decapsulation key")]
        ModifyKey
    }
}
