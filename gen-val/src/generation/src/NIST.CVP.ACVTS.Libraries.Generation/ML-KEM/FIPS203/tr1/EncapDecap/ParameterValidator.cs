using System.Collections.Generic;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Common.Helpers;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.ML_KEM.FIPS203.tr1.EncapDecap;

public class ParameterValidator : ParameterValidatorBase, IParameterValidator<Parameters>
{
    public static readonly MLKEMParameterSet[] VALID_PARAMETER_SETS = [MLKEMParameterSet.ML_KEM_512, MLKEMParameterSet.ML_KEM_768, MLKEMParameterSet.ML_KEM_1024];
    public static readonly MLKEMFunction[] VALID_FUNCTIONS = [MLKEMFunction.Encapsulation, MLKEMFunction.Decapsulation, MLKEMFunction.EncapsulationKeyCheck, MLKEMFunction.DecapsulationKeyCheck];
    public static readonly PrivateKeyFormat[] VALID_KEY_FORMAT = [PrivateKeyFormat.Seed, PrivateKeyFormat.Expanded];
    
    public ParameterValidateResponse Validate(Parameters parameters)
    {
        var errors = new List<string>();

        ValidateAlgoMode(parameters, [AlgoMode.ML_KEM_EncapDecap_FIPS203_tr1], errors);

        ValidateArray(parameters.ParameterSets, VALID_PARAMETER_SETS, nameof(parameters.ParameterSets), errors);
        ValidateArray(parameters.Functions, VALID_FUNCTIONS, nameof(parameters.Functions), errors);

        // Need an early check because the remainder assumes Functions is not null
        if (errors.Count != 0)
        {
            return new ParameterValidateResponse(errors);
        }

        // Decapsulation-based functions rely on the decapsulation key format (decapsulation key == private key)
        if (parameters.Functions.Contains(MLKEMFunction.Decapsulation) ||
            parameters.Functions.Contains(MLKEMFunction.DecapsulationKeyCheck))
        {
            ValidateArray(parameters.KeyFormats, VALID_KEY_FORMAT, nameof(parameters.KeyFormats), errors);

            if (parameters.Functions.Contains(MLKEMFunction.DecapsulationKeyCheck) &&
                !parameters.KeyFormats.Contains(PrivateKeyFormat.Expanded))
            {   
                errors.Add("DecapsulationKeyCheck requires the expanded keyFormat");
            }
        }
        else
        {
            if (parameters.KeyFormats != null)
            {
                errors.Add($"{nameof(parameters.KeyFormats)} was provided when it is unexpected.");
            }
        }
        
        return new ParameterValidateResponse(errors);
    }
}
