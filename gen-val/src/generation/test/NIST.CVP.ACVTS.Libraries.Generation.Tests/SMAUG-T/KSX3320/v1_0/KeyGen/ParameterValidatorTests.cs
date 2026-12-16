// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.KeyGen;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.SMAUG_T.KSX3320.v1_0.KeyGen;

[TestFixture, UnitTest]
public class ParameterValidatorTests
{
    private static Parameters Build(SMAUGTParameterSet[] parameterSets) => new()
    {
        Algorithm = "SMAUG-T",
        Mode = "KeyGen",
        Revision = "KSX3320",
        ParameterSets = parameterSets
    };

    [Test]
    public void WhenAllParameterSets_ShouldPass()
    {
        var result = new ParameterValidator().Validate(Build(ParameterValidator.VALID_PARAMETER_SETS));

        Assert.Multiple(() =>
        {
            Assert.That(result.Success, Is.True, result.ErrorMessage);
            Assert.That(ParameterValidator.VALID_PARAMETER_SETS, Has.Length.EqualTo(4));
        });
    }

    [Test]
    public void WhenParameterSetsNull_ShouldFailWithoutThrowing()
    {
        Assert.That(new ParameterValidator().Validate(Build(null)).Success, Is.False);
    }

    [Test]
    public void WhenParameterSetsEmpty_ShouldFail()
    {
        Assert.That(new ParameterValidator().Validate(Build([])).Success, Is.False);
    }

    [Test]
    public void WhenParameterSetIsNone_ShouldFail()
    {
        Assert.That(new ParameterValidator().Validate(Build([SMAUGTParameterSet.None])).Success, Is.False);
    }
}
