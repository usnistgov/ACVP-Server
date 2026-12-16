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
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap.TestCaseExpectations;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.SMAUG_T.KSX3320.v1_0.EncapDecap;

[TestFixture, UnitTest]
public class TestCaseGeneratorKeyCheckTests
{
    [Test]
    [Repeat(20)]
    public async Task EncapsulationKeyCheckGroup_ShouldAskForBothAShorterAndALongerKey()
    {
        var requests = new List<SMAUGTKeyGenParameters>();
        var oracle = new Mock<IOracle>();
        oracle
            .Setup(o => o.GetSMAUGTEncapKeyCheckCaseAsync(It.IsAny<SMAUGTKeyGenParameters>()))
            .Callback<SMAUGTKeyGenParameters>(requests.Add)
            .ReturnsAsync(new SMAUGTKeyPairResult());

        var subject = new TestCaseGeneratorEncapsulationKeyCheck(oracle.Object);
        var group = new TestGroup
        {
            ParameterSet = SMAUGTParameterSet.SMAUG_T_MODE_3,
            EncapsulationKeyExpectationProvider = new EncapsulationKeyExpectationProvider()
        };

        for (var caseNo = 0; caseNo < subject.NumberOfTestCasesToGenerate; caseNo++)
        {
            Assert.That((await subject.GenerateAsync(group, false, caseNo)).Success, Is.True);
        }

        var wrongLength = requests.Where(r => r.EncapDisposition == SMAUGTEncapsulationKeyDisposition.WrongLength).ToList();
        var valid = requests.Where(r => r.EncapDisposition == SMAUGTEncapsulationKeyDisposition.None).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(wrongLength, Has.Count.EqualTo(5));
            Assert.That(wrongLength.Select(r => r.WrongLengthIsLonger).Distinct(), Is.EquivalentTo(new[] { false, true }));
            Assert.That(valid.All(r => !r.WrongLengthIsLonger), Is.True);
        });
    }

    [Test]
    [Repeat(20)]
    public async Task DecapsulationKeyCheckGroup_ShouldAskForBothAShorterAndALongerKey()
    {
        var requests = new List<SMAUGTKeyGenParameters>();
        var oracle = new Mock<IOracle>();
        oracle
            .Setup(o => o.GetSMAUGTDecapKeyCheckCaseAsync(It.IsAny<SMAUGTKeyGenParameters>()))
            .Callback<SMAUGTKeyGenParameters>(requests.Add)
            .ReturnsAsync(new SMAUGTKeyPairResult());

        var subject = new TestCaseGeneratorDecapsulationKeyCheck(oracle.Object);
        var group = new TestGroup
        {
            ParameterSet = SMAUGTParameterSet.SMAUG_T_MODE_3,
            DecapsulationKeyExpectationProvider = new DecapsulationKeyExpectationProvider()
        };

        for (var caseNo = 0; caseNo < subject.NumberOfTestCasesToGenerate; caseNo++)
        {
            Assert.That((await subject.GenerateAsync(group, false, caseNo)).Success, Is.True);
        }

        var wrongLength = requests.Where(r => r.DecapDisposition == SMAUGTDecapsulationKeyDisposition.WrongLength).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(wrongLength, Has.Count.EqualTo(5));
            Assert.That(wrongLength.Select(r => r.WrongLengthIsLonger).Distinct(), Is.EquivalentTo(new[] { false, true }));
        });
    }

    [Test]
    public void WrongLengthDirections_ShouldRefuseFewerThanTwoKeys()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(() => _ = new WrongLengthDirections(1));
    }
}
