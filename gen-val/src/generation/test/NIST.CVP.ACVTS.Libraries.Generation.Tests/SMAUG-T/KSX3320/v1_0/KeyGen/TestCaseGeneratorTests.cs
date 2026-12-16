// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.KeyGen;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.SMAUG_T.KSX3320.v1_0.KeyGen;

[TestFixture, UnitTest]
public class TestCaseGeneratorTests
{
    [Test]
    public void ShouldGenerate112CasesPerGroup()
    {
        Assert.That(new TestCaseGenerator(new Mock<IOracle>().Object).NumberOfTestCasesToGenerate, Is.EqualTo(112));
    }

    [Test]
    public async Task ShouldAskForTwoHwtRejectionsInOneCallOnlyForTheFirstCase()
    {
        var requests = new List<SMAUGTKeyGenParameters>();
        var oracle = new Mock<IOracle>();
        oracle
            .Setup(o => o.GetSMAUGTKeyCaseAsync(It.IsAny<SMAUGTKeyGenParameters>()))
            .Callback<SMAUGTKeyGenParameters>(requests.Add)
            .ReturnsAsync(new SMAUGTKeyPairResult());

        var subject = new TestCaseGenerator(oracle.Object);
        var group = new TestGroup { ParameterSet = SMAUGTParameterSet.SMAUG_T_MODE_1 };

        for (var caseNo = 0; caseNo < 3; caseNo++)
        {
            Assert.That((await subject.GenerateAsync(group, false, caseNo)).Success, Is.True);
        }

        Assert.Multiple(() =>
        {
            Assert.That(requests.Select(r => r.MinHwtRejectionsInOneCall), Is.EqualTo(new[] { 2, 0, 0 }));
            Assert.That(requests.All(r => r.ParameterSet == SMAUGTParameterSet.SMAUG_T_MODE_1), Is.True);
        });
    }
}
