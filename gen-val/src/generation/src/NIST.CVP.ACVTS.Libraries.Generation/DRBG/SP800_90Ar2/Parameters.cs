using Newtonsoft.Json;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Math.Domain;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2
{
    public class Parameters : IParameters
    {
        public int VectorSetId { get; set; }
        public string Algorithm { get; set; }
        public string Mode { get; set; }
        public string Revision { get; set; }
        public bool IsSample { get; set; }
        public string[] Conformances { get; set; } = [];
        
        public bool[] Reseed { get; set; }
        
        // Note JSON property names are consistent with previous DRBG revisions
        [JsonProperty(PropertyName = "entropyInputLen")]
        public MathDomain EntropyInputLength { get; set; }
        
        [JsonProperty(PropertyName = "persoStringLen")]
        public MathDomain PersonalizationStringLength { get; set; }
        
        [JsonProperty(PropertyName = "additionalInputLen")]
        public MathDomain AdditionalInputLength { get; set; }
        
        [JsonProperty(PropertyName = "returnedBitsLen")]
        public MathDomain ReturnedBitsLength { get; set; }
    }
}
