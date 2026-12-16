// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common.Helpers;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT.Dispositions;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class TestCaseValidatorDecapsulationVal : ITestCaseValidatorAsync<TestGroup, TestCase>
{
    private readonly TestCase _expectedResult;
    public int TestCaseId => _expectedResult.TestCaseId;

    /// <summary>
    /// Creates the validator for one case
    /// </summary>
    /// <param name="expectedResult">The expected case</param>
    public TestCaseValidatorDecapsulationVal(TestCase expectedResult)
    {
        _expectedResult = expectedResult;
    }

    /// <summary>
    /// Compares the supplied k with the expected shared key, which is the implicit rejection key for a modified ciphertext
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
    /// Records an error when the response does not contain k
    /// </summary>
    private void ValidateResultPresent(TestCase suppliedResult, List<string> errors)
    {
        if (suppliedResult.SharedKey == null)
        {
            errors.Add($"{nameof(suppliedResult.SharedKey)} was not present in the {nameof(TestCase)}");
        }
    }

    /// <summary>
    /// Records an error, with the expected and provided values, when k does not match, naming whether the valid or the implicit rejection key was expected
    /// </summary>
    private void CheckResults(TestCase suppliedResult, List<string> errors, Dictionary<string, string> expected, Dictionary<string, string> provided)
    {
        var errorForNoModification = "does not match expected valid shared key";
        var errorForModification = "does not match expected implicit rejection shared key";
        var error = EnumHelpers.GetEnumFromEnumDescription<SMAUGTDecapsulationDisposition>(_expectedResult.Reason) == SMAUGTDecapsulationDisposition.None ? errorForNoModification : errorForModification;

        // The expectedResult key is either the valid key or the implicit rejection key, both are pre-computed
        if (!_expectedResult.SharedKey.Equals(suppliedResult.SharedKey))
        {
            errors.Add($"{nameof(suppliedResult.SharedKey)} {error}");
            expected.Add(nameof(_expectedResult.SharedKey), _expectedResult.SharedKey.ToHex());
            provided.Add(nameof(suppliedResult.SharedKey), suppliedResult.SharedKey.ToHex());
        }
    }
}
