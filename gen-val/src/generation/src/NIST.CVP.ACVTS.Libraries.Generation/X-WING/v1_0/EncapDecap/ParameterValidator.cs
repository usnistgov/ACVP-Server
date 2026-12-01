using System.Collections.Generic;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Common.Helpers;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap;

public class ParameterValidator : ParameterValidatorBase, IParameterValidator<Parameters>
{
    public static XWINGFunction[] VALID_FUNCTIONS = [.. EnumHelpers.GetEnums<XWINGFunction>().Except([XWINGFunction.None])];
    
    public ParameterValidateResponse Validate(Parameters parameters)
    {
        var errors = new List<string>();

        ValidateAlgoMode(parameters, [AlgoMode.X_WING_EncapDecap_1_0], errors);
        var result = ValidateArray(parameters.Functions, VALID_FUNCTIONS, "functions");
        if (!string.IsNullOrEmpty(result))
        {
            errors.Add(result);
        }
        
        return new ParameterValidateResponse(errors);
    }
}
