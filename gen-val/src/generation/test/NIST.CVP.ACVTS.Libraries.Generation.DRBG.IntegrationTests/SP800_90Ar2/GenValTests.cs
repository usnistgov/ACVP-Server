using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2;
using NIST.CVP.ACVTS.Libraries.Generation.Tests;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Domain;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.IntegrationTests.SP800_90Ar2;

[TestFixture, FastIntegrationTest]
public class GenValTests : GenValTestsSingleRunnerBase
{
    public override AlgoMode AlgoMode => AlgoMode.XOFDRBG_SHAKE256_SP800_90Ar2;
    public override string Algorithm => "xofDRBG";
    public override string Mode => "SHAKE-256";
    public override string Revision => "SP800-90Ar2";

    public override IRegisterInjections RegistrationsGenVal => new RegisterInjections();
    
    protected override void ModifyTestCaseToFail(dynamic testCase)
    {
        var rand = new Random800_90();

        // If TC has a returnedBits, change it
        if (testCase.returnedBits != null)
        {
            var bs = new BitString(testCase.returnedBits.ToString());
            bs = rand.GetDifferentBitStringOfSameSize(bs);

            testCase.returnedBits = bs.ToHex();
        }
    }

    protected override string GetTestFileFewTestCases(string folderName)
    {
        var p = new Parameters
        {
            Algorithm = Algorithm,
            Mode = Mode,
            Revision = Revision,
            Reseed = [true, false],
            EntropyInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
            PersonalizationStringLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
            AdditionalInputLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
            ReturnedBitsLength = new MathDomain().AddSegment(new ValueDomainSegment(256)),
        };

        return CreateRegistration(folderName, p);
    }

    protected override string GetTestFileLotsOfTestCases(string folderName)
    {
        var p = new Parameters
        {
            Algorithm = Algorithm,
            Mode = Mode,
            Revision = Revision,
            Reseed = [true, false],
            EntropyInputLength = new MathDomain().AddSegment(new RangeDomainSegment(null, ParameterValidator.MIN_SEED_LENGTH, ParameterValidator.MAX_SEED_LENGTH, ParameterValidator.MOD_SEED_LENGTH)),
            PersonalizationStringLength = new MathDomain().AddSegment(new RangeDomainSegment(null, ParameterValidator.MIN_PER_LENGTH, ParameterValidator.MAX_PER_LENGTH, ParameterValidator.MOD_PER_LENGTH)),
            AdditionalInputLength = new MathDomain().AddSegment(new RangeDomainSegment(null, ParameterValidator.MIN_ADD_LENGTH, ParameterValidator.MAX_ADD_LENGTH, ParameterValidator.MOD_ADD_LENGTH)),
            ReturnedBitsLength = new MathDomain().AddSegment(new RangeDomainSegment(null, ParameterValidator.MIN_OUT_LENGTH, ParameterValidator.MAX_OUT_LENGTH, ParameterValidator.MOD_OUT_LENGTH)),
        };

        return CreateRegistration(folderName, p);
    }
}
