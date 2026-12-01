using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Common.ExtensionMethods;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM.Dispositions;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

namespace NIST.CVP.ACVTS.Libraries.Generation.ML_KEM.FIPS203.tr1.EncapDecap.TestCaseExpectations;

public class DecapsulationExpectationProvider : TestCaseExpectationProviderBase<MLKEMDecapsulationDisposition>
{
    public DecapsulationExpectationProvider(PrivateKeyFormat privateKeyFormat)
    {
        var expectationReasons = new List<MLKEMDecapsulationDisposition>
        {
            { MLKEMDecapsulationDisposition.None, 5 },
            { MLKEMDecapsulationDisposition.ModifyCiphertext, 5 },
            { MLKEMDecapsulationDisposition.DecryptPassDecapsulationFail, 5}
        };

        if (privateKeyFormat == PrivateKeyFormat.Expanded)
        {
            expectationReasons.Add(MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm, 5);
            expectationReasons.Add(MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue, 2);
            expectationReasons.Add(MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms, 5);
        }

        LoadExpectationReasons(expectationReasons);
    }
}
