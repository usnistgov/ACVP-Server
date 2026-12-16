// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Linq;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.SMAUG_T.KSX3320.v1_0.EncapDecap;

[TestFixture, UnitTest]
public class TestGroupGeneratorFactoryTests
{
    private TestGroupGeneratorFactory _subject;

    [SetUp]
    public void SetUp()
    {
        _subject = new TestGroupGeneratorFactory();
    }

    [Test]
    public void WhenAllFunctions_ShouldReturnOneGeneratorOfEachType()
    {
        var parameters = new ParameterBuilder()
            .WithFunctions(ParameterValidator.VALID_FUNCTIONS)
            .Build();

        var result = _subject.GetTestGroupGenerators(parameters).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(4));
            Assert.That(result.Count(g => g is TestGroupGeneratorDecapsulationVal), Is.EqualTo(1));
            Assert.That(result.Count(g => g is TestGroupGeneratorEncapsulationAft), Is.EqualTo(1));
            Assert.That(result.Count(g => g is TestGroupGeneratorEncapsulationKeyCheckVal), Is.EqualTo(1));
            Assert.That(result.Count(g => g is TestGroupGeneratorDecapsulationKeyCheckVal), Is.EqualTo(1));
        });
    }

    [Test]
    public void WhenNoFunctionsSpecified_ShouldReturnEmptyGeneratorList()
    {
        var result = _subject.GetTestGroupGenerators(new ParameterBuilder().WithFunctions([]).Build());

        Assert.That(result.Any(), Is.False);
    }

    [Test]
    public void DecapsulationGroups_ShouldHaveOneGroupPerParameterSet()
    {
        var parameters = new ParameterBuilder()
            .WithParameterSets(ParameterValidator.VALID_PARAMETER_SETS)
            .WithFunctions([SMAUGTFunction.Decapsulation])
            .Build();

        var groups = new TestGroupGeneratorDecapsulationVal().BuildTestGroupsAsync(parameters).Result;

        Assert.Multiple(() =>
        {
            Assert.That(groups, Has.Count.EqualTo(4));
            Assert.That(groups.All(g => g.TestType == "VAL" && g.Function == SMAUGTFunction.Decapsulation), Is.True);
            // 5 valid and 5 modified-ciphertext cases, as in ML-KEM FIPS203
            Assert.That(groups.All(g => g.DecapsulationExpectationProvider.ExpectationCount == 10), Is.True);
        });
    }

    [Test]
    public void KeyCheckGroups_ShouldHaveTenCasesEach()
    {
        var parameters = new ParameterBuilder()
            .WithFunctions([SMAUGTFunction.EncapsulationKeyCheck, SMAUGTFunction.DecapsulationKeyCheck])
            .Build();

        var encapGroups = new TestGroupGeneratorEncapsulationKeyCheckVal().BuildTestGroupsAsync(parameters).Result;
        var decapGroups = new TestGroupGeneratorDecapsulationKeyCheckVal().BuildTestGroupsAsync(parameters).Result;

        Assert.Multiple(() =>
        {
            Assert.That(encapGroups.Single().EncapsulationKeyExpectationProvider.ExpectationCount, Is.EqualTo(10));
            Assert.That(decapGroups.Single().DecapsulationKeyExpectationProvider.ExpectationCount, Is.EqualTo(10));
        });
    }
}
