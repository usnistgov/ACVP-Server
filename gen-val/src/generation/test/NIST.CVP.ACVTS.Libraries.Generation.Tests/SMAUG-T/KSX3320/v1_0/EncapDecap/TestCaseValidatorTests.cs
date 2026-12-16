// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using Newtonsoft.Json;
using NIST.CVP.ACVTS.Libraries.Common.Helpers;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT.Dispositions;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Enums;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Tests.SMAUG_T.KSX3320.v1_0.EncapDecap;

[TestFixture, UnitTest]
public class TestCaseValidatorTests
{
    private static readonly BitString C = new("00112233");
    private static readonly BitString K = new("44556677");
    private static readonly BitString Other = new("8899AABB");

    [Test]
    public void Encapsulation_WhenCiphertextAndSharedKeyMatch_ShouldPass()
    {
        var subject = new TestCaseValidatorEncapsulationAft(new TestCase { TestCaseId = 1, Ciphertext = C, SharedKey = K });

        var result = subject.ValidateAsync(new TestCase { TestCaseId = 1, Ciphertext = C, SharedKey = K }).Result;

        Assert.That(result.Result, Is.EqualTo(Disposition.Passed));
    }

    [Test]
    public void Encapsulation_WhenOnlySharedKeyDiffers_ShouldFail()
    {
        var subject = new TestCaseValidatorEncapsulationAft(new TestCase { TestCaseId = 1, Ciphertext = C, SharedKey = K });

        var result = subject.ValidateAsync(new TestCase { TestCaseId = 1, Ciphertext = C, SharedKey = Other }, true).Result;

        Assert.Multiple(() =>
        {
            Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
            Assert.That(result.Reason, Does.Contain(nameof(TestCase.SharedKey)));
            Assert.That(result.Expected.ContainsKey(nameof(TestCase.Ciphertext)), Is.False);
        });
    }

    [Test]
    public void Encapsulation_WhenOnlyCiphertextDiffers_ShouldFail()
    {
        var subject = new TestCaseValidatorEncapsulationAft(new TestCase { TestCaseId = 1, Ciphertext = C, SharedKey = K });

        var result = subject.ValidateAsync(new TestCase { TestCaseId = 1, Ciphertext = Other, SharedKey = K }, true).Result;

        Assert.Multiple(() =>
        {
            Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
            Assert.That(result.Reason, Does.Contain(nameof(TestCase.Ciphertext)));
        });
    }

    [Test]
    public void Encapsulation_WhenSharedKeyMissing_ShouldFail()
    {
        var subject = new TestCaseValidatorEncapsulationAft(new TestCase { TestCaseId = 1, Ciphertext = C, SharedKey = K });

        var result = subject.ValidateAsync(new TestCase { TestCaseId = 1, Ciphertext = C }).Result;

        Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
    }

    [Test]
    [TestCase(SMAUGTDecapsulationDisposition.None, "valid shared key")]
    [TestCase(SMAUGTDecapsulationDisposition.DecryptPassDecapsulationFail, "implicit rejection shared key")]
    public void Decapsulation_WhenSharedKeyDiffers_ShouldFailNamingTheExpectedKind(SMAUGTDecapsulationDisposition disposition, string expectedKind)
    {
        var reason = EnumHelpers.GetEnumDescriptionFromEnum(disposition);
        var subject = new TestCaseValidatorDecapsulationVal(new TestCase { TestCaseId = 1, SharedKey = K, Reason = reason });

        var passed = subject.ValidateAsync(new TestCase { TestCaseId = 1, SharedKey = K }).Result;
        var failed = subject.ValidateAsync(new TestCase { TestCaseId = 1, SharedKey = Other }).Result;

        Assert.Multiple(() =>
        {
            Assert.That(passed.Result, Is.EqualTo(Disposition.Passed));
            Assert.That(failed.Result, Is.EqualTo(Disposition.Failed));
            Assert.That(failed.Reason, Does.Contain(expectedKind));
        });
    }

    [Test]
    [TestCase(true, true, Disposition.Passed)]
    [TestCase(false, false, Disposition.Passed)]
    [TestCase(true, false, Disposition.Failed)]
    [TestCase(false, true, Disposition.Failed)]
    public void KeyCheck_ShouldCompareTestPassed(bool expected, bool supplied, Disposition disposition)
    {
        var subject = new TestCaseValidatorKeyCheck(new TestCase { TestCaseId = 1, TestPassed = expected, Reason = "reason" });

        var result = subject.ValidateAsync(new TestCase { TestCaseId = 1, TestPassed = supplied }).Result;

        Assert.That(result.Result, Is.EqualTo(disposition));
    }

    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public void KeyCheck_WhenTestPassedMissing_ShouldFailWithoutGivingTheAnswer(bool showExpected)
    {
        var subject = new TestCaseValidatorKeyCheck(new TestCase { TestCaseId = 1, TestPassed = false, Reason = WrongLength });

        var result = subject.ValidateAsync(new TestCase { TestCaseId = 1 }, showExpected).Result;
        var serialized = JsonConvert.SerializeObject(result);

        Assert.Multiple(() =>
        {
            Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
            Assert.That(result.Reason, Does.Contain(nameof(TestCase.TestPassed)));
            Assert.That(serialized, Does.Not.Contain(WrongLength));
            Assert.That(serialized, Does.Not.Contain("False"));
        });
    }

    [Test]
    public void KeyCheck_WhenWrongAndExpectedNotShown_ShouldNotSerializeTheAnswer()
    {
        var subject = new TestCaseValidatorKeyCheck(new TestCase { TestCaseId = 1, TestPassed = false, Reason = WrongLength });

        var result = subject.ValidateAsync(new TestCase { TestCaseId = 1, TestPassed = true }, false).Result;
        var serialized = JsonConvert.SerializeObject(result);

        Assert.Multiple(() =>
        {
            Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
            Assert.That(result.Expected, Is.Null);
            Assert.That(result.Provided, Is.Null);
            Assert.That(serialized, Does.Not.Contain(WrongLength));
            Assert.That(serialized, Does.Not.Contain("False"));
        });
    }

    [Test]
    public void KeyCheck_WhenWrongAndExpectedShown_ShouldGiveTheReasonAndBothValues()
    {
        var subject = new TestCaseValidatorKeyCheck(new TestCase { TestCaseId = 1, TestPassed = false, Reason = WrongLength });

        var result = subject.ValidateAsync(new TestCase { TestCaseId = 1, TestPassed = true }, true).Result;

        Assert.Multiple(() =>
        {
            Assert.That(result.Result, Is.EqualTo(Disposition.Failed));
            Assert.That(result.Reason, Is.EqualTo(WrongLength));
            Assert.That(result.Expected[nameof(TestCase.TestPassed)], Is.EqualTo("False"));
            Assert.That(result.Provided[nameof(TestCase.TestPassed)], Is.EqualTo("True"));
        });
    }

    private const string WrongLength = "encapsulation key of wrong length";
}
