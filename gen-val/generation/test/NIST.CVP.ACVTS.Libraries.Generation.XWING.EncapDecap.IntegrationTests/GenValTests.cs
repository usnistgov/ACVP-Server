using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.FIPS203.EncapDecap;
using NIST.CVP.ACVTS.Libraries.Generation.Tests;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.XWING.EncapDecap.IntegrationTests
{
    [TestFixture, FastIntegrationTest]
    public class GenValTests : GenValTestsSingleRunnerBase
    {
        public override string Algorithm { get; } = "X-WING";

        public override string Mode { get; } = "EncapDecap";
        public override string Revision { get; set; } = "FIPS203";
    
        public override AlgoMode AlgoMode => AlgoMode.X_WING_EncapDecap_FIPS203;

        public override IRegisterInjections RegistrationsGenVal => new RegisterInjections();
        
        protected override void ModifyTestCaseToFail(dynamic testCase)
        {
            var rand = new Random800_90();

            if (testCase.k != null)
            {
                var bs = new BitString(testCase.k.ToString());
                bs = rand.GetDifferentBitStringOfSameSize(bs);
                testCase.k = bs.ToHex();
            }
        
            if (testCase.c != null)
            {
                var bs = new BitString(testCase.c.ToString());
                bs = rand.GetDifferentBitStringOfSameSize(bs);
                testCase.c = bs.ToHex();    
            }
        
            if (testCase.testPassed != null)
            {
                testCase.testPassed = testCase.testPassed != true;
            }
        }
        protected override string GetTestFileFewTestCase(string targetFolder)
        {
            var p = new Parameters
            {
                VectorSetId = 42,
                Algorithm = Algorithm,
                Mode = Mode,
                Revision = Revision,
                ParameterSets = [XWINGParameterSet.X_WING_768],
                Functions = [XWINGFunction.Encapsulation, XWINGFunction.Decapsulation, XWINGFunction.EncapsulationKeyCheck, XWINGFunction.DecapsulationKeyCheck],
                IsSample = true
            };

            return CreateRegistration(targetFolder, p);
        }
        protected override string GetTestFileLotsOfTestCases(string targetFolder)
        {
            var p = new Parameters
            {
                VectorSetId = 42,
                Algorithm = Algorithm,
                Mode = Mode,
                Revision = Revision,
                ParameterSets = ParameterValidator.VALID_PARAMETER_SETS,
                Functions = [XWINGFunction.Encapsulation, XWINGFunction.Decapsulation, XWINGFunction.EncapsulationKeyCheck, XWINGFunction.DecapsulationKeyCheck],
                IsSample = true
            };

            return CreateRegistration(targetFolder, p);
        }
    }
    
}
