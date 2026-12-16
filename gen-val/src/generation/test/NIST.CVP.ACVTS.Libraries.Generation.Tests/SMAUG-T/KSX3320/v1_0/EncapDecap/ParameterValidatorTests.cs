// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.SMAUG_T.KSX3320.v1_0.EncapDecap;

[TestFixture, UnitTest]
public class ParameterValidatorTests
{
    private ParameterValidator _subject;

    [SetUp]
    public void SetUp()
    {
        _subject = new ParameterValidator();
    }

    [Test]
    public void WhenGivenDefaultBuilder_ShouldPass()
    {
        var result = _subject.Validate(new ParameterBuilder().Build());

        Assert.That(result.Success, Is.True, result.ErrorMessage);
    }

    [Test]
    public void WhenAllValidParameterSetsAndFunctionsProvided_ShouldPass()
    {
        var p = new ParameterBuilder()
            .WithParameterSets(ParameterValidator.VALID_PARAMETER_SETS)
            .WithFunctions(ParameterValidator.VALID_FUNCTIONS)
            .Build();

        var result = _subject.Validate(p);

        Assert.That(result.Success, Is.True, result.ErrorMessage);
    }

    /// <summary>
    /// The parameter sets a registration may name, as test case source
    /// </summary>
    private static IEnumerable<SMAUGTParameterSet> ValidParameterSets() => ParameterValidator.VALID_PARAMETER_SETS;

    [Test, TestCaseSource(nameof(ValidParameterSets))]
    public void WhenValidParameterSet_ShouldPass(SMAUGTParameterSet parameterSet)
    {
        var result = _subject.Validate(new ParameterBuilder().WithParameterSets([parameterSet]).Build());

        Assert.That(result.Success, Is.True, result.ErrorMessage);
    }

    [Test]
    [TestCase(SMAUGTFunction.Decapsulation)]
    [TestCase(SMAUGTFunction.DecapsulationKeyCheck)]
    public void WhenDecapsulationFunctionWithoutKeyFormats_ShouldPass(SMAUGTFunction function)
    {
        // KS X 3320 defines only the expanded decapsulation key, so there is no keyFormats to give
        var result = _subject.Validate(new ParameterBuilder().WithFunctions([function]).Build());

        Assert.That(result.Success, Is.True, result.ErrorMessage);
    }

    [Test]
    public void WhenParameterSetIsNone_ShouldFail()
    {
        var result = _subject.Validate(new ParameterBuilder().WithParameterSets([SMAUGTParameterSet.None]).Build());

        Assert.Multiple(() =>
        {
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("ParameterSets"));
        });
    }

    [Test]
    public void WhenInvalidFunctionProvided_ShouldFail()
    {
        var result = _subject.Validate(new ParameterBuilder().WithFunctions([(SMAUGTFunction)999]).Build());

        Assert.Multiple(() =>
        {
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("Functions"));
        });
    }

    [Test]
    public void WhenParameterSetsEmpty_ShouldFail()
    {
        Assert.That(_subject.Validate(new ParameterBuilder().WithParameterSets([]).Build()).Success, Is.False);
    }

    [Test]
    public void WhenFunctionsEmpty_ShouldFail()
    {
        Assert.That(_subject.Validate(new ParameterBuilder().WithFunctions([]).Build()).Success, Is.False);
    }

    [Test]
    public void WhenRevisionDoesNotMatch_ShouldFail()
    {
        Assert.That(_subject.Validate(new ParameterBuilder().WithRevision("1.0").Build()).Success, Is.False);
    }
}
