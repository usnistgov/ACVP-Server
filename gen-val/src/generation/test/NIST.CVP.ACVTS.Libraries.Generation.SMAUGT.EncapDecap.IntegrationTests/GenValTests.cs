// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Libraries.Generation.Tests;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUGT.EncapDecap.IntegrationTests;

[TestFixture, FastIntegrationTest]
public class GenValTests : GenValTestsSingleRunnerBase
{
    public override string Algorithm { get; } = "SMAUG-T";
    public override string Mode { get; } = "encapDecap";
    public override string Revision { get; set; } = "KSX3320";

    public override AlgoMode AlgoMode => AlgoMode.SMAUG_T_EncapDecap_KSX3320;

    public override IRegisterInjections RegistrationsGenVal => new RegisterInjections();

    /// <summary>
    /// Changes whichever of k, c and testPassed the case has so that it fails validation
    /// </summary>
    /// <param name="testCase">A case of the response file</param>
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

    /// <summary>
    /// Writes a sample registration for MODE-1 only and all functions
    /// </summary>
    /// <param name="targetFolder">Folder for the registration</param>
    /// <returns>The path of the registration file</returns>
    protected override string GetTestFileFewTestCases(string targetFolder)
    {
        var p = new Parameters
        {
            VectorSetId = 42,
            Algorithm = Algorithm,
            Mode = Mode,
            Revision = Revision,
            ParameterSets = [SMAUGTParameterSet.SMAUG_T_MODE_1],
            Functions = ParameterValidator.VALID_FUNCTIONS,
            IsSample = true
        };

        return CreateRegistration(targetFolder, p);
    }

    /// <summary>
    /// Writes a registration for every parameter set and all functions
    /// </summary>
    /// <param name="targetFolder">Folder for the registration</param>
    /// <returns>The path of the registration file</returns>
    protected override string GetTestFileLotsOfTestCases(string targetFolder)
    {
        var p = new Parameters
        {
            VectorSetId = 42,
            Algorithm = Algorithm,
            Mode = Mode,
            Revision = Revision,
            ParameterSets = ParameterValidator.VALID_PARAMETER_SETS,
            Functions = ParameterValidator.VALID_FUNCTIONS,
            IsSample = true
        };

        return CreateRegistration(targetFolder, p);
    }
}
