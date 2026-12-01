using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Generation.ML_KEM.FIPS203.tr1.EncapDecap;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.ML_KEM.FIPS203.tr1.EncapDecap
{
    public class ParameterBuilder
    {
        private Parameters _param = new()
        {
            // Default values that satisfy the validator
            Algorithm = "ML-KEM",
            Mode = "EncapDecap",
            Revision = "FIPS203-tr1",
            ParameterSets = [MLKEMParameterSet.ML_KEM_512],
            Functions = [MLKEMFunction.Encapsulation],
            // No KeyFormats for Encapsulation (validator expects none)
            KeyFormats = null
        };

        public ParameterBuilder WithParameterSets(MLKEMParameterSet[] parameterSets)
        {
            _param.ParameterSets = parameterSets;
            return this;
        }

        public ParameterBuilder WithFunctions(MLKEMFunction[] functions)
        {
            _param.Functions = functions;
            return this;
        }

        public ParameterBuilder WithKeyFormats(PrivateKeyFormat[] keyFormats)
        {
            _param.KeyFormats = keyFormats;
            return this;
        }

        public Parameters Build()
        {
            return _param;
        }
    }
}
