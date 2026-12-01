using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.FIPS203.KeyGen;
using NIST.CVP.ACVTS.Libraries.Generation.Tests;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.XWING.KeyGen.IntegrationTests
{
    [TestFixture, FastIntegrationTest]
    public class GenValTests : GenValTestsSingleRunnerBase
    {
        public override string Algorithm { get; } = "X-WING";
        public override string Mode { get; } = "KeyGen";
        public override string Revision { get; set; } = "FIPS203";

        public override AlgoMode AlgoMode => AlgoMode.X_WING_KeyGen_FIPS203;

        public override IRegisterInjections RegistrationsGenVal => new RegisterInjections();

        protected override void ModifyTestCaseToFail(dynamic testCase)
        {
            var rand = new Random800_90();

            var bs = new BitString(testCase.ek.ToString());
            bs = rand.GetDifferentBitStringOfSameSize(bs);
            testCase.ek = bs.ToHex();
        }

        protected override string GetTestFileFewTestCase(string targetFolder)
        {
            var p = new Parameters
            {
                VectorSetId = 42,
                Algorithm = Algorithm,
                Mode = Mode,
                Revision = Revision,
                ParameterSets = new [] { XWINGParameterSet.X_WING_768 },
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
                IsSample = false
            };

            return CreateRegistration(targetFolder, p);
        }
    }
}
