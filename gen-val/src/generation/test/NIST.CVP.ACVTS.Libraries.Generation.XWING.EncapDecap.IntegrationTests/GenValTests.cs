using System;
using System.IO;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Generation.Tests;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using System.IO;
using System.Text.RegularExpressions;
using NIST.CVP.ACVTS.Libraries.Generation.X_WING.v1_0.EncapDecap;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.XWING.EncapDecap.IntegrationTests;

[TestFixture, FastIntegrationTest]
public class GenValTests : GenValTestsSingleRunnerBase
{
    public override string Algorithm { get; } = "X-WING";
    public override string Mode { get; } = "encapDecap";
    public override string Revision { get; set; } = "1.0";
    
    public override AlgoMode AlgoMode => AlgoMode.X_WING_EncapDecap_1_0;

    public override IRegisterInjections RegistrationsGenVal => new RegisterInjections();
        
    protected override void ModifyTestCaseToFail(dynamic testCase)
    {
         var rand = new Random800_90();

        if (testCase.ct != null)
        {
            var bs = new BitString(testCase.ct.ToString());
            bs = rand.GetDifferentBitStringOfSameSize(bs);
            testCase.ct = bs.ToHex();
        }
        
        if (testCase.ss != null)
        {
            var bs = new BitString(testCase.ss.ToString());
            bs = rand.GetDifferentBitStringOfSameSize(bs);
            testCase.ss = bs.ToHex();    
        }
        
        if (testCase.testPassed != null)
        {
            testCase.testPassed = testCase.testPassed != true;
        }
    }
    protected override string GetTestFileFewTestCases(string targetFolder)
    {
        var p = new Parameters
        {
            VectorSetId = 42,
            Algorithm = Algorithm,
            Mode = Mode,
            Revision = Revision,
            Functions = [XWINGFunction.Encapsulation, XWINGFunction.Decapsulation],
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
            Functions = [XWINGFunction.Encapsulation, XWINGFunction.Decapsulation],
            IsSample = false
        };

        return CreateRegistration(targetFolder, p);
   } 
 }
