// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Common.Helpers;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class ParameterValidator : ParameterValidatorBase, IParameterValidator<Parameters>
{
    public static readonly SMAUGTParameterSet[] VALID_PARAMETER_SETS = EnumHelpers.GetEnums<SMAUGTParameterSet>().Except([SMAUGTParameterSet.None]).ToArray();
    public static readonly SMAUGTFunction[] VALID_FUNCTIONS = [SMAUGTFunction.Encapsulation, SMAUGTFunction.Decapsulation, SMAUGTFunction.EncapsulationKeyCheck, SMAUGTFunction.DecapsulationKeyCheck];

    /// <summary>
    /// Checks the registration: the algorithm, mode and revision, the parameter sets and the functions
    /// </summary>
    /// <param name="parameters">The registration</param>
    /// <returns>The errors found, empty when the registration is valid</returns>
    public ParameterValidateResponse Validate(Parameters parameters)
    {
        var errors = new List<string>();

        ValidateAlgoMode(parameters, [AlgoMode.SMAUG_T_EncapDecap_KSX3320], errors);

        ValidateArray(parameters.ParameterSets, VALID_PARAMETER_SETS, nameof(parameters.ParameterSets), errors);
        ValidateArray(parameters.Functions, VALID_FUNCTIONS, nameof(parameters.Functions), errors);

        return new ParameterValidateResponse(errors);
    }
}
