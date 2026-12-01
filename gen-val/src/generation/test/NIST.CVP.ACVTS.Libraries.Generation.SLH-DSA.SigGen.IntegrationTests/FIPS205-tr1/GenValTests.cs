using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SLH_DSA.Enums;
using NIST.CVP.ACVTS.Libraries.Generation.Core.PqcHelpers;
using NIST.CVP.ACVTS.Libraries.Generation.SLH_DSA.FIPS205_tr1.SigGen;
using NIST.CVP.ACVTS.Libraries.Generation.Tests;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Domain;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.SLH_DSA.SigGen.IntegrationTests.FIPS205_tr1;

[TestFixture, FastIntegrationTest]
public class GenValTests : GenValTestsSingleRunnerBase
{
    public override string Algorithm { get; } = "SLH-DSA";
    public override string Mode { get; } = "sigGen";
    public override string Revision { get; set; } = "FIPS205-tr1";

    public override AlgoMode AlgoMode => AlgoMode.SLH_DSA_SigGen_FIPS205_tr1;

    public override IRegisterInjections RegistrationsGenVal => new RegisterInjections();

    protected override void ModifyTestCaseToFail(dynamic testCase)
    {
        var rand = new Random800_90();

        var oldValue = new BitString(testCase.signature.ToString());
        var newValue = rand.GetDifferentBitStringOfSameSize(oldValue);
        testCase.signature = newValue.ToHex();
    }
    
    protected override string GetTestFileFewTestCases(string targetFolder)
    {
        var p = new Parameters
        {
            VectorSetId = 53,
            Algorithm = Algorithm,
            Mode = Mode,
            Revision = Revision,
            Deterministic = new []{ false },
            SignatureInterfaces = new [] { SignatureInterface.Internal },
            Capabilities = new []
            {
                new Capability()
                {
                    ParameterSets = new[] { SlhdsaParameterSet.SLH_DSA_SHAKE_128s, SlhdsaParameterSet.SLH_DSA_SHA2_128f },
                    MessageLength = new MathDomain().AddSegment(new RangeDomainSegment(new Random800_90(), 8, 65536, 8))
                }
            },
            IsSample = true
        };

        return CreateRegistration(targetFolder, p);
    }
    
    protected override string GetTestFileLotsOfTestCases(string targetFolder)
    {
        // Test all the SLH-DSA parameter sets, except for the SP 800-230 ones. Keys for these take 30-50 minutes to generate.            
        var p = new Parameters
        {
            VectorSetId = 53,
            Algorithm = Algorithm,
            Mode = Mode,
            Revision = Revision,
            Deterministic = new []{ true, false },
            SignatureInterfaces = new [] { SignatureInterface.External, SignatureInterface.Internal },
            PreHash = new [] { PreHash.Pure, PreHash.PreHash },
            Capabilities = new []
            {
                new Capability()
                {
                    ParameterSets = ParameterValidator.FastSigningParameterSets,
                    MessageLength = new MathDomain().AddSegment(new RangeDomainSegment(null, PqcParameterValidator.MinMsgLen, PqcParameterValidator.MaxMsgLen, 8)),
                    HashAlgs = PqcParameterValidator.ValidHashAlgs,
                    ContextLength = new MathDomain().AddSegment(new RangeDomainSegment(null, PqcParameterValidator.MinContextLen, PqcParameterValidator.MaxContextLen, 8))
                },
                new Capability()
                {
                    ParameterSets = ParameterValidator.SmallSignatureParameterSets,
                    MessageLength = new MathDomain().AddSegment(new RangeDomainSegment(null, PqcParameterValidator.MinMsgLen, PqcParameterValidator.MaxMsgLen, 8)),
                    HashAlgs = PqcParameterValidator.ValidHashAlgs,
                    ContextLength = new MathDomain().AddSegment(new RangeDomainSegment(null, PqcParameterValidator.MinContextLen, PqcParameterValidator.MaxContextLen, 8))
                }
            },
            IsSample = true
        };

        return CreateRegistration(targetFolder, p);
    }
}
