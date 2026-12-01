using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Common.ExtensionMethods;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;

namespace NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap.TestCaseExpectations
{
    public class DecapsulationExpectationProvider : TestCaseExpectationProviderBase<XWINGDecapsulationDisposition>
    {
        public DecapsulationExpectationProvider()
        {
            var expectationReasons = new List<XWINGDecapsulationDisposition>
            {
                { XWINGDecapsulationDisposition.None, 5 },
                { XWINGDecapsulationDisposition.ModifyctX, 5 },
                { XWINGDecapsulationDisposition.ModifyctM, 5 }
            };

            LoadExpectationReasons(expectationReasons);
        }
    }
}
