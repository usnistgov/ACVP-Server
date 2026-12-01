using System.Collections.Generic;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2
{
    public class TestCaseValidator : ITestCaseValidatorAsync<TestGroup, TestCase>
    {
        private readonly TestCase _expectedResult;
        public TestCaseValidator(TestCase expectedResult)
        {
            _expectedResult = expectedResult;
        }
        
        public int TestCaseId => _expectedResult.TestCaseId;
        
        public Task<TestCaseValidation> ValidateAsync(TestCase suppliedResult, bool showExpected = false)
        {
            var errors = new List<string>();
            var expected = new Dictionary<string, string>();
            var provided = new Dictionary<string, string>();

            if (suppliedResult.ReturnedBits == null)
            {
                errors.Add($"{nameof(suppliedResult.ReturnedBits)} was not present in the {nameof(TestCase)}");
            }
            else if (!_expectedResult.ReturnedBits.Equals(suppliedResult.ReturnedBits))
            {
                errors.Add("Returned Bits do not match");
                expected.Add(nameof(_expectedResult.ReturnedBits), _expectedResult.ReturnedBits.ToHex());
                provided.Add(nameof(suppliedResult.ReturnedBits), suppliedResult.ReturnedBits.ToHex());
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
                TestCaseId = suppliedResult.TestCaseId,
                Result = Core.Enums.Disposition.Passed
            });
        }
    }
}
