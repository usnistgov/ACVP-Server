// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Enums;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestCaseValidatorKeyCheck : ITestCaseValidatorAsync<TestGroup, TestCase>
{
    private readonly TestCase _expectedResult;
    public int TestCaseId => _expectedResult.TestCaseId;

    /// <summary>
    /// Creates the validator for one key check case
    /// </summary>
    /// <param name="expectedResult">The expected case, with testPassed and the reason</param>
    public TestCaseValidatorKeyCheck(TestCase expectedResult)
    {
        _expectedResult = expectedResult;
    }

    /// <summary>
    /// Compares the supplied testPassed with the expected one. The reason and the expected value are reported only
    /// when showExpected is set, because both give the answer away
    /// </summary>
    /// <param name="suppliedResult">The IUT's response for the case</param>
    /// <param name="showExpected">Whether the expected values may be included when the case fails</param>
    public Task<TestCaseValidation> ValidateAsync(TestCase suppliedResult, bool showExpected = false)
    {
        if (suppliedResult.TestPassed == null)
        {
            return Task.FromResult(new TestCaseValidation
            {
                TestCaseId = suppliedResult.TestCaseId,
                Result = Disposition.Failed,
                Reason = $"{nameof(suppliedResult.TestPassed)} was not present in the {nameof(TestCase)}"
            });
        }

        if (_expectedResult.TestPassed != suppliedResult.TestPassed)
        {
            var expected = new Dictionary<string, string>
            {
                { nameof(_expectedResult.TestPassed), _expectedResult.TestPassed.ToString() }
            };

            var provided = new Dictionary<string, string>
            {
                { nameof(suppliedResult.TestPassed), suppliedResult.TestPassed.ToString() }
            };

            // The disposition ("... key of wrong length") and the expected value both give the answer away, so they are
            // reported only when the expected results may be shown
            return Task.FromResult(new TestCaseValidation
            {
                TestCaseId = suppliedResult.TestCaseId,
                Result = Disposition.Failed,
                Reason = showExpected ? _expectedResult.Reason : $"{nameof(suppliedResult.TestPassed)} does not match the expected result",
                Expected = showExpected ? expected : null,
                Provided = showExpected ? provided : null
            });
        }

        return Task.FromResult(new TestCaseValidation
        {
            TestCaseId = suppliedResult.TestCaseId,
            Result = Disposition.Passed
        });
    }
}
