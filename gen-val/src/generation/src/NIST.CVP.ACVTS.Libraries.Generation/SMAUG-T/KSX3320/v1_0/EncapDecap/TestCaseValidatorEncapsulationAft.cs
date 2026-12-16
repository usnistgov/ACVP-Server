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

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

/// <summary>
/// Checks both the ciphertext and the shared key. ML-KEM FIPS203-tr1 compares only the ciphertext.
/// </summary>
public class TestCaseValidatorEncapsulationAft : ITestCaseValidatorAsync<TestGroup, TestCase>
{
    private readonly TestCase _expectedResult;

    public int TestCaseId => _expectedResult.TestCaseId;

    /// <summary>
    /// Creates the validator for one case
    /// </summary>
    /// <param name="expectedResult">The expected case</param>
    public TestCaseValidatorEncapsulationAft(TestCase expectedResult)
    {
        _expectedResult = expectedResult;
    }

    /// <summary>
    /// Compares the supplied c and k with the expected ones
    /// </summary>
    /// <param name="suppliedResult">The IUT's response for the case</param>
    /// <param name="showExpected">Whether the expected values may be included when the case fails</param>
    public Task<TestCaseValidation> ValidateAsync(TestCase suppliedResult, bool showExpected = false)
    {
        var errors = new List<string>();
        var expected = new Dictionary<string, string>();
        var provided = new Dictionary<string, string>();

        ValidateResultPresent(suppliedResult, errors);
        if (errors.Count == 0)
        {
            CheckResults(suppliedResult, errors, expected, provided);
        }

        if (errors.Count > 0)
        {
            return Task.FromResult(new TestCaseValidation
            {
                TestCaseId = suppliedResult.TestCaseId,
                Result = Core.Enums.Disposition.Failed,
                Reason = string.Join("; ", errors),
                Expected = expected.Count != 0 && showExpected ? expected : null,
                Provided = provided.Count != 0 && showExpected ? provided : null
            });
        }

        return Task.FromResult(new TestCaseValidation
        {
            TestCaseId = TestCaseId,
            Result = Core.Enums.Disposition.Passed
        });
    }

    /// <summary>
    /// Records an error for each of c and k that the response does not contain
    /// </summary>
    private void ValidateResultPresent(TestCase suppliedResult, List<string> errors)
    {
        if (suppliedResult.Ciphertext == null)
        {
            errors.Add($"{nameof(suppliedResult.Ciphertext)} was not present in the {nameof(TestCase)}");
        }

        if (suppliedResult.SharedKey == null)
        {
            errors.Add($"{nameof(suppliedResult.SharedKey)} was not present in the {nameof(TestCase)}");
        }
    }

    /// <summary>
    /// Records an error, with the expected and provided values, for each of c and k that does not match
    /// </summary>
    private void CheckResults(TestCase suppliedResult, List<string> errors, Dictionary<string, string> expected, Dictionary<string, string> provided)
    {
        if (!_expectedResult.Ciphertext.Equals(suppliedResult.Ciphertext))
        {
            errors.Add($"{nameof(suppliedResult.Ciphertext)} does not match");
            expected.Add(nameof(_expectedResult.Ciphertext), _expectedResult.Ciphertext.ToHex());
            provided.Add(nameof(suppliedResult.Ciphertext), suppliedResult.Ciphertext.ToHex());
        }

        if (!_expectedResult.SharedKey.Equals(suppliedResult.SharedKey))
        {
            errors.Add($"{nameof(suppliedResult.SharedKey)} does not match");
            expected.Add(nameof(_expectedResult.SharedKey), _expectedResult.SharedKey.ToHex());
            provided.Add(nameof(suppliedResult.SharedKey), suppliedResult.SharedKey.ToHex());
        }
    }
}
