using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Math.Domain;

namespace NIST.CVP.ACVTS.Libraries.Generation.Core.Tests.Fakes
{
    /// <summary>
    /// Concrete subclass exposing the protected members of <see cref="ParameterValidatorBase"/> so they can be unit tested.
    /// </summary>
    public class TestableParameterValidator : ParameterValidatorBase
    {
        public AlgoMode CallGetAlgoModeRevisionFromParameters(IParameters parameters)
            => GetAlgoModeRevisionFromParameters(parameters);

        public bool CallValidateAlgoMode(IParameters parameters, IEnumerable<AlgoMode> allowedAlgoModes, List<string> errors)
            => ValidateAlgoMode(parameters, allowedAlgoModes, errors);

        public bool CallValidateAlgoMode(AlgoMode algoMode, IEnumerable<AlgoMode> allowedAlgoModes, List<string> errors)
            => ValidateAlgoMode(algoMode, allowedAlgoModes, errors);

        public void CallValidateArray<T>(T[] supplied, T[] valid, string friendlyName, List<string> errors)
            => ValidateArray(supplied, valid, friendlyName, errors);

        public string CallValidateArray(int[] supplied, int[] valid, string friendlyName)
            => ValidateArray(supplied, valid, friendlyName);

        public string CallValidateArray(string[] supplied, string[] valid, string friendlyName)
            => ValidateArray(supplied, valid, friendlyName);

        public string CallValidateArray<T>(IEnumerable<T> supplied, IEnumerable<T> valid, string friendlyName)
            => ValidateArray(supplied, valid, friendlyName);

        public string CallValidateBoolArray(bool[] supplied, string friendlyName)
            => ValidateBoolArray(supplied, friendlyName);

        public string CallValidateArrayAtLeastOneItem<T>(IEnumerable<T> supplied, string friendlyName)
            => ValidateArrayAtLeastOneItem(supplied, friendlyName);

        public string CallValidateArrayHasNoDuplicates<T>(T[] supplied, string friendlyName)
            => ValidateArrayHasNoDuplicates(supplied, friendlyName);

        public string CallValidateValue(string supplied, string[] validValues, string friendlyName)
            => ValidateValue(supplied, validValues, friendlyName);

        public string CallValidateValue(int supplied, int[] validValues, string friendlyName)
            => ValidateValue(supplied, validValues, friendlyName);

        public string CallValidateRange(int[] supplied, int minInclusive, int maxInclusive, string friendlyName)
            => ValidateRange(supplied, minInclusive, maxInclusive, friendlyName);

        public string CallValidateRange(long[] supplied, long minInclusive, long maxInclusive, string friendlyName)
            => ValidateRange(supplied, minInclusive, maxInclusive, friendlyName);

        public string CallValidateMultipleOf(int[] supplied, int multiple, string friendlyName)
            => ValidateMultipleOf(supplied, multiple, friendlyName);

        public string CallValidateSegmentCountGreaterThanZero(MathDomain supplied, string friendlyName)
            => ValidateSegmentCountGreaterThanZero(supplied, friendlyName);

        public bool CallValidateDomain(MathDomain domain, List<string> errors, string errorTag, int min, int max)
            => ValidateDomain(domain, errors, errorTag, min, max);

        public bool CallValidateMultipleOf(MathDomain supplied, List<string> errors, int multiple, string friendlyName)
            => ValidateMultipleOf(supplied, errors, multiple, friendlyName);

        public string CallValidateMultipleOf(MathDomain supplied, int multiple, string friendlyName)
            => ValidateMultipleOf(supplied, multiple, friendlyName);

        public string CallValidateMultipleOf(RangeMinMax supplied, int multiple, string friendlyName)
            => ValidateMultipleOf(supplied, multiple, friendlyName);

        public string CallValidateMultipleOf(long[] supplied, long multiple, string friendlyName)
            => ValidateMultipleOf(supplied, multiple, friendlyName);

        public string CallValidateBoolean(bool? supplied, string friendlyName)
            => ValidateBoolean(supplied, friendlyName);

        public string CallValidateCollectionCountNoMoreThan<T>(IEnumerable<T> supplied, int maximumCount, string friendlyName)
            => ValidateCollectionCountNoMoreThan(supplied, maximumCount, friendlyName);

        public string CallValidateCollectionCountExactly<T>(IEnumerable<T> supplied, int expectedCount, string friendlyName)
            => ValidateCollectionCountExactly(supplied, expectedCount, friendlyName);

        public string CallValidateHex(string supplied, string friendlyName)
            => ValidateHex(supplied, friendlyName);
    }
}
