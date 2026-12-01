using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Tests.Fakes;
using NIST.CVP.ACVTS.Libraries.Math.Domain;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Generation.Core.Tests
{
    [TestFixture, UnitTest]
    public class ParameterValidatorBaseTests
    {
        private TestableParameterValidator _subject;

        [SetUp]
        public void Setup()
        {
            _subject = new TestableParameterValidator();
        }

        #region GetAlgoModeRevisionFromParameters
        [Test]
        public void GetAlgoModeRevisionFromParametersShouldReturnAlgoModeForValidParameters()
        {
            var parameters = new FakeParameters
            {
                Algorithm = "ACVP-AES-CBC",
                Mode = null,
                Revision = "1.0"
            };

            var result = _subject.CallGetAlgoModeRevisionFromParameters(parameters);

            Assert.That(result, Is.EqualTo(AlgoMode.AES_CBC_v1_0));
        }

        [Test]
        public void GetAlgoModeRevisionFromParametersShouldThrowForUnrecognizedParameters()
        {
            var parameters = new FakeParameters
            {
                Algorithm = "NOT-A-REAL-ALGORITHM",
                Mode = null,
                Revision = "1.0"
            };

            Assert.Throws<System.InvalidOperationException>(() =>
                _subject.CallGetAlgoModeRevisionFromParameters(parameters));
        }
        #endregion

        #region ValidateAlgoMode (IParameters overload)
        [Test]
        public void ValidateAlgoModeFromParametersShouldReturnTrueWhenAlgoModeIsAllowed()
        {
            var parameters = new FakeParameters
            {
                Algorithm = "ACVP-AES-CBC",
                Mode = null,
                Revision = "1.0"
            };
            var errors = new List<string>();

            var result = _subject.CallValidateAlgoMode(parameters, new[] { AlgoMode.AES_CBC_v1_0 }, errors);

            Assert.That(result, Is.True);
            Assert.That(errors, Is.Empty);
        }

        [Test]
        public void ValidateAlgoModeFromParametersShouldReturnFalseAndAddErrorWhenAlgoModeIsNotAllowed()
        {
            var parameters = new FakeParameters
            {
                Algorithm = "ACVP-AES-CBC",
                Mode = null,
                Revision = "1.0"
            };
            var errors = new List<string>();

            var result = _subject.CallValidateAlgoMode(parameters, new[] { AlgoMode.AES_CCM_v1_0 }, errors);

            Assert.That(result, Is.False);
            Assert.That(errors, Has.Count.EqualTo(1));
        }

        [Test]
        public void ValidateAlgoModeFromParametersShouldReturnFalseAndAddErrorWhenParametersCannotBeParsedIntoAlgoMode()
        {
            var parameters = new FakeParameters
            {
                Algorithm = "NOT-A-REAL-ALGORITHM",
                Mode = null,
                Revision = "1.0"
            };
            var errors = new List<string>();

            var result = _subject.CallValidateAlgoMode(parameters, new[] { AlgoMode.AES_CBC_v1_0 }, errors);

            Assert.That(result, Is.False);
            Assert.That(errors, Has.Count.EqualTo(1));
        }
        #endregion

        #region ValidateAlgoMode (AlgoMode overload)
        [Test]
        public void ValidateAlgoModeShouldReturnTrueWhenAlgoModeIsWithinAllowedList()
        {
            var errors = new List<string>();

            var result = _subject.CallValidateAlgoMode(AlgoMode.AES_CBC_v1_0, new[] { AlgoMode.AES_CBC_v1_0, AlgoMode.AES_CCM_v1_0 }, errors);

            Assert.That(result, Is.True);
            Assert.That(errors, Is.Empty);
        }

        [Test]
        public void ValidateAlgoModeShouldReturnFalseAndAddErrorWhenAlgoModeIsNotWithinAllowedList()
        {
            var errors = new List<string>();

            var result = _subject.CallValidateAlgoMode(AlgoMode.AES_CBC_v1_0, new[] { AlgoMode.AES_CCM_v1_0 }, errors);

            Assert.That(result, Is.False);
            Assert.That(errors, Has.Count.EqualTo(1));
            Assert.That(errors[0], Does.Contain("AES_CCM_v1_0"));
        }
        #endregion

        #region ValidateArray<T> (out errors list)
        [Test]
        public void ValidateArrayWithErrorsListShouldAddErrorWhenSuppliedIsNull()
        {
            var errors = new List<string>();

            _subject.CallValidateArray<int>(null, new[] { 1, 2, 3 }, "TestValue", errors);

            Assert.That(errors, Has.Count.EqualTo(1));
            Assert.That(errors[0], Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateArrayWithErrorsListShouldAddErrorWhenSuppliedIsEmpty()
        {
            var errors = new List<string>();

            _subject.CallValidateArray(new int[] { }, new[] { 1, 2, 3 }, "TestValue", errors);

            Assert.That(errors, Has.Count.EqualTo(1));
        }

        [Test]
        public void ValidateArrayWithErrorsListShouldNotAddErrorWhenSuppliedIsSubsetOfValid()
        {
            var errors = new List<string>();

            _subject.CallValidateArray(new[] { 1, 2 }, new[] { 1, 2, 3 }, "TestValue", errors);

            Assert.That(errors, Is.Empty);
        }

        [Test]
        public void ValidateArrayWithErrorsListShouldAddErrorWhenSuppliedContainsInvalidValues()
        {
            var errors = new List<string>();

            _subject.CallValidateArray(new[] { 1, 2, 99 }, new[] { 1, 2, 3 }, "TestValue", errors);

            Assert.That(errors, Has.Count.EqualTo(1));
            Assert.That(errors[0], Does.Contain("99"));
        }
        #endregion

        #region ValidateArray(int[], int[], friendlyName)
        [Test]
        public void ValidateArrayIntShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateArray((int[])null, new[] { 1, 2, 3 }, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateArrayIntShouldReturnMessageWhenSuppliedIsEmpty()
        {
            var result = _subject.CallValidateArray(new int[] { }, new[] { 1, 2, 3 }, "TestValue");

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void ValidateArrayIntShouldReturnNullWhenSuppliedIsSubsetOfValid()
        {
            var result = _subject.CallValidateArray(new[] { 1, 3 }, new[] { 1, 2, 3 }, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateArrayIntShouldReturnMessageWhenSuppliedContainsInvalidValues()
        {
            var result = _subject.CallValidateArray(new[] { 1, 99 }, new[] { 1, 2, 3 }, "TestValue");

            Assert.That(result, Does.Contain("99"));
        }
        #endregion

        #region ValidateArray(string[], string[], friendlyName)
        [Test]
        public void ValidateArrayStringShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateArray((string[])null, new[] { "a", "b" }, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateArrayStringShouldReturnMessageWhenSuppliedIsEmpty()
        {
            var result = _subject.CallValidateArray(new string[] { }, new[] { "a", "b" }, "TestValue");

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void ValidateArrayStringShouldReturnMessageWhenSuppliedContainsNull()
        {
            var result = _subject.CallValidateArray(new[] { "a", null }, new[] { "a", "b" }, "TestValue");

            Assert.That(result, Does.Contain("Contains null value."));
        }

        [Test]
        public void ValidateArrayStringShouldReturnNullWhenSuppliedIsSubsetOfValid()
        {
            var result = _subject.CallValidateArray(new[] { "a", "b" }, new[] { "a", "b", "c" }, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateArrayStringShouldReturnMessageWhenSuppliedContainsInvalidValues()
        {
            var result = _subject.CallValidateArray(new[] { "a", "z" }, new[] { "a", "b", "c" }, "TestValue");

            Assert.That(result, Does.Contain("z"));
        }
        #endregion

        #region ValidateBoolArray
        [Test]
        public void ValidateBoolArrayShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateBoolArray(null, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateBoolArrayShouldReturnMessageWhenDuplicatesArePresent()
        {
            // Duplicates collapse under Intersect, so the underlying ValidateArray check fails
            // before the dedicated duplicate check is ever reached.
            var result = _subject.CallValidateBoolArray(new[] { true, true }, "TestValue");

            Assert.That(result, Does.Contain("Invalid TestValue supplied"));
        }

        [Test]
        public void ValidateBoolArrayShouldReturnNullWhenTrueAndFalseSuppliedWithoutDuplicates()
        {
            var result = _subject.CallValidateBoolArray(new[] { true, false }, "TestValue");

            Assert.That(result, Is.Null);
        }
        #endregion

        #region ValidateArrayAtLeastOneItem
        [Test]
        public void ValidateArrayAtLeastOneItemShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateArrayAtLeastOneItem<int>(null, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateArrayAtLeastOneItemShouldReturnMessageWhenSuppliedIsEmpty()
        {
            var result = _subject.CallValidateArrayAtLeastOneItem(new List<int>(), "TestValue");

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void ValidateArrayAtLeastOneItemShouldReturnNullWhenSuppliedHasItems()
        {
            var result = _subject.CallValidateArrayAtLeastOneItem(new List<int> { 1 }, "TestValue");

            Assert.That(result, Is.Null);
        }
        #endregion

        #region ValidateArrayHasNoDuplicates
        [Test]
        public void ValidateArrayHasNoDuplicatesShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateArrayHasNoDuplicates<int>(null, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateArrayHasNoDuplicatesShouldReturnMessageWhenSuppliedIsEmpty()
        {
            var result = _subject.CallValidateArrayHasNoDuplicates(new int[] { }, "TestValue");

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void ValidateArrayHasNoDuplicatesShouldReturnMessageWhenDuplicatesArePresent()
        {
            var result = _subject.CallValidateArrayHasNoDuplicates(new[] { 1, 1, 2 }, "TestValue");

            Assert.That(result, Does.Contain("Duplicate TestValue supplied."));
        }

        [Test]
        public void ValidateArrayHasNoDuplicatesShouldReturnNullWhenNoDuplicatesArePresent()
        {
            var result = _subject.CallValidateArrayHasNoDuplicates(new[] { 1, 2, 3 }, "TestValue");

            Assert.That(result, Is.Null);
        }
        #endregion

        #region ValidateArray<T>(IEnumerable<T>, IEnumerable<T>, friendlyName)
        [Test]
        public void ValidateArrayEnumerableShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateArray<int>(null, new List<int> { 1, 2 }, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateArrayEnumerableShouldReturnMessageWhenSuppliedIsEmpty()
        {
            var result = _subject.CallValidateArray(new List<int>(), new List<int> { 1, 2 }, "TestValue");

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void ValidateArrayEnumerableShouldReturnNullWhenSuppliedIsSubsetOfValid()
        {
            var result = _subject.CallValidateArray(new List<int> { 1 }, new List<int> { 1, 2 }, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateArrayEnumerableShouldReturnMessageWhenSuppliedContainsInvalidValues()
        {
            var result = _subject.CallValidateArray(new List<int> { 1, 99 }, new List<int> { 1, 2 }, "TestValue");

            Assert.That(result, Does.Contain("99"));
        }
        #endregion

        #region ValidateValue(string, string[], friendlyName)
        [TestCase(null)]
        [TestCase("")]
        public void ValidateValueStringShouldReturnMessageWhenSuppliedIsNullOrEmpty(string supplied)
        {
            var result = _subject.CallValidateValue(supplied, new[] { "a", "b" }, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateValueStringShouldReturnMessageWhenSuppliedIsNotInValidValues()
        {
            var result = _subject.CallValidateValue("z", new[] { "a", "b" }, "TestValue");

            Assert.That(result, Does.Contain("Invalid TestValue supplied: z"));
        }

        [Test]
        public void ValidateValueStringShouldReturnNullWhenSuppliedIsInValidValues()
        {
            var result = _subject.CallValidateValue("a", new[] { "a", "b" }, "TestValue");

            Assert.That(result, Is.Null);
        }
        #endregion

        #region ValidateValue(int, int[], friendlyName)
        [Test]
        public void ValidateValueIntShouldReturnMessageWhenSuppliedIsNotInValidValues()
        {
            var result = _subject.CallValidateValue(99, new[] { 1, 2 }, "TestValue");

            Assert.That(result, Does.Contain("Invalid TestValue supplied: 99"));
        }

        [Test]
        public void ValidateValueIntShouldReturnNullWhenSuppliedIsInValidValues()
        {
            var result = _subject.CallValidateValue(1, new[] { 1, 2 }, "TestValue");

            Assert.That(result, Is.Null);
        }
        #endregion

        #region ValidateRange(int[], min, max, friendlyName)
        [Test]
        public void ValidateRangeIntShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateRange((int[])null, 0, 10, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateRangeIntShouldReturnMessageWhenSuppliedIsEmpty()
        {
            var result = _subject.CallValidateRange(new int[] { }, 0, 10, "TestValue");

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void ValidateRangeIntShouldReturnNullWhenAllSuppliedValuesAreWithinRange()
        {
            var result = _subject.CallValidateRange(new[] { 0, 5, 10 }, 0, 10, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateRangeIntShouldReturnMessageWhenAnySuppliedValueIsBelowMinimum()
        {
            var result = _subject.CallValidateRange(new[] { -1, 5 }, 0, 10, "TestValue");

            Assert.That(result, Does.Contain("-1"));
        }

        [Test]
        public void ValidateRangeIntShouldReturnMessageWhenAnySuppliedValueIsAboveMaximum()
        {
            var result = _subject.CallValidateRange(new[] { 5, 11 }, 0, 10, "TestValue");

            Assert.That(result, Does.Contain("11"));
        }
        #endregion

        #region ValidateRange(long[], min, max, friendlyName)
        [Test]
        public void ValidateRangeLongShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateRange((long[])null, 0L, 10L, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateRangeLongShouldReturnNullWhenAllSuppliedValuesAreWithinRange()
        {
            var result = _subject.CallValidateRange(new[] { 0L, 5L, 10L }, 0L, 10L, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateRangeLongShouldReturnMessageWhenAnySuppliedValueIsOutsideRange()
        {
            var result = _subject.CallValidateRange(new[] { 11L }, 0L, 10L, "TestValue");

            Assert.That(result, Does.Contain("11"));
        }
        #endregion

        #region ValidateMultipleOf(int[], multiple, friendlyName)
        [Test]
        public void ValidateMultipleOfIntArrayShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateMultipleOf((int[])null, 8, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateMultipleOfIntArrayShouldReturnNullWhenAllValuesAreMultiples()
        {
            var result = _subject.CallValidateMultipleOf(new[] { 8, 16, 24 }, 8, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateMultipleOfIntArrayShouldReturnMessageWhenAnyValueIsNotAMultiple()
        {
            var result = _subject.CallValidateMultipleOf(new[] { 8, 9 }, 8, "TestValue");

            Assert.That(result, Does.Contain("9"));
        }
        #endregion

        #region ValidateSegmentCountGreaterThanZero
        [Test]
        public void ValidateSegmentCountGreaterThanZeroShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateSegmentCountGreaterThanZero(null, "TestValue");

            Assert.That(result, Does.Contain("TestValue was not provided."));
        }

        [Test]
        public void ValidateSegmentCountGreaterThanZeroShouldReturnMessageWhenNoSegmentsPresent()
        {
            var domain = new MathDomain();

            var result = _subject.CallValidateSegmentCountGreaterThanZero(domain, "TestValue");

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void ValidateSegmentCountGreaterThanZeroShouldReturnNullWhenSegmentsPresent()
        {
            var domain = new MathDomain();
            domain.AddSegment(new ValueDomainSegment(4));

            var result = _subject.CallValidateSegmentCountGreaterThanZero(domain, "TestValue");

            Assert.That(result, Is.Null);
        }
        #endregion

        #region ValidateDomain
        [Test]
        public void ValidateDomainShouldReturnFalseAndAddErrorWhenDomainIsNull()
        {
            var errors = new List<string>();

            var result = _subject.CallValidateDomain(null, errors, "TestValue", 0, 100);

            Assert.That(result, Is.False);
            Assert.That(errors, Has.Count.EqualTo(1));
            Assert.That(errors[0], Does.Contain("Domain expected but is null"));
        }

        [Test]
        public void ValidateDomainShouldReturnFalseAndAddErrorWhenDomainHasNoSegments()
        {
            var errors = new List<string>();
            var domain = new MathDomain();

            var result = _subject.CallValidateDomain(domain, errors, "TestValue", 0, 100);

            Assert.That(result, Is.False);
            Assert.That(errors, Has.Count.EqualTo(1));
        }

        [Test]
        public void ValidateDomainShouldReturnFalseAndAddErrorWhenMinimumIsBelowAllowedMinimum()
        {
            var errors = new List<string>();
            var domain = new MathDomain();
            domain.AddSegment(new ValueDomainSegment(-5));

            var result = _subject.CallValidateDomain(domain, errors, "TestValue", 0, 100);

            Assert.That(result, Is.False);
            Assert.That(errors, Has.Count.EqualTo(1));
            Assert.That(errors[0], Does.Contain("Minimum TestValue must be greater than or equal to 0"));
        }

        [Test]
        public void ValidateDomainShouldReturnFalseAndAddErrorWhenMaximumIsAboveAllowedMaximum()
        {
            var errors = new List<string>();
            var domain = new MathDomain();
            domain.AddSegment(new ValueDomainSegment(150));

            var result = _subject.CallValidateDomain(domain, errors, "TestValue", 0, 100);

            Assert.That(result, Is.False);
            Assert.That(errors, Has.Count.EqualTo(1));
            Assert.That(errors[0], Does.Contain("Maximum TestValue must be less than or equal to 100"));
        }

        [Test]
        public void ValidateDomainShouldReturnTrueWhenDomainIsWithinBounds()
        {
            var errors = new List<string>();
            var domain = new MathDomain();
            domain.AddSegment(new ValueDomainSegment(50));

            var result = _subject.CallValidateDomain(domain, errors, "TestValue", 0, 100);

            Assert.That(result, Is.True);
            Assert.That(errors, Is.Empty);
        }
        #endregion

        #region ValidateMultipleOf(MathDomain, errors, multiple, friendlyName) - bool overload
        [Test]
        public void ValidateMultipleOfMathDomainWithErrorsShouldReturnTrueWhenValid()
        {
            var errors = new List<string>();
            var domain = new MathDomain();
            domain.AddSegment(new ValueDomainSegment(8));

            var result = _subject.CallValidateMultipleOf(domain, errors, 8, "TestValue");

            Assert.That(result, Is.True);
            Assert.That(errors, Is.Empty);
        }

        [Test]
        public void ValidateMultipleOfMathDomainWithErrorsShouldReturnFalseAndAddErrorWhenInvalid()
        {
            var errors = new List<string>();
            var domain = new MathDomain();
            domain.AddSegment(new ValueDomainSegment(9));

            var result = _subject.CallValidateMultipleOf(domain, errors, 8, "TestValue");

            Assert.That(result, Is.False);
            Assert.That(errors, Has.Count.EqualTo(1));
        }
        #endregion

        #region ValidateMultipleOf(MathDomain, multiple, friendlyName) - string overload
        [Test]
        public void ValidateMultipleOfMathDomainShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateMultipleOf((MathDomain)null, 8, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateMultipleOfMathDomainShouldReturnNullWhenAllSegmentsAreMultiples()
        {
            var domain = new MathDomain();
            domain.AddSegment(new ValueDomainSegment(8));
            domain.AddSegment(new ValueDomainSegment(16));

            var result = _subject.CallValidateMultipleOf(domain, 8, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateMultipleOfMathDomainShouldReturnMessageWhenAnySegmentIsNotAMultiple()
        {
            var domain = new MathDomain();
            domain.AddSegment(new ValueDomainSegment(8));
            domain.AddSegment(new ValueDomainSegment(9));

            var result = _subject.CallValidateMultipleOf(domain, 8, "TestValue");

            Assert.That(result, Does.Contain("TestValue"));
        }
        #endregion

        #region ValidateMultipleOf(RangeMinMax, multiple, friendlyName)
        [Test]
        public void ValidateMultipleOfRangeMinMaxShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateMultipleOf((RangeMinMax)null, 8, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateMultipleOfRangeMinMaxShouldReturnNullWhenMinimumEqualsMaximumAndIsAMultiple()
        {
            var range = new RangeMinMax { Minimum = 8, Maximum = 8, Increment = 0 };

            var result = _subject.CallValidateMultipleOf(range, 8, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateMultipleOfRangeMinMaxShouldReturnMessageWhenMinimumEqualsMaximumAndIsNotAMultiple()
        {
            var range = new RangeMinMax { Minimum = 9, Maximum = 9, Increment = 0 };

            var result = _subject.CallValidateMultipleOf(range, 8, "TestValue");

            Assert.That(result, Does.Contain("9"));
        }

        [Test]
        public void ValidateMultipleOfRangeMinMaxShouldReturnNullWhenMinimumMaximumAndIncrementAreAllMultiples()
        {
            var range = new RangeMinMax { Minimum = 8, Maximum = 24, Increment = 8 };

            var result = _subject.CallValidateMultipleOf(range, 8, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateMultipleOfRangeMinMaxShouldReturnMessageWhenIncrementIsNotAMultiple()
        {
            var range = new RangeMinMax { Minimum = 8, Maximum = 24, Increment = 3 };

            var result = _subject.CallValidateMultipleOf(range, 8, "TestValue");

            Assert.That(result, Does.Contain("3"));
        }
        #endregion

        #region ValidateMultipleOf(long[], multiple, friendlyName)
        [Test]
        public void ValidateMultipleOfLongArrayShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateMultipleOf((long[])null, 8L, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateMultipleOfLongArrayShouldReturnNullWhenAllValuesAreMultiples()
        {
            var result = _subject.CallValidateMultipleOf(new[] { 8L, 16L }, 8L, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateMultipleOfLongArrayShouldReturnMessageWhenAnyValueIsNotAMultiple()
        {
            var result = _subject.CallValidateMultipleOf(new[] { 8L, 9L }, 8L, "TestValue");

            Assert.That(result, Does.Contain("9"));
        }
        #endregion

        #region ValidateBoolean
        [Test]
        public void ValidateBooleanShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateBoolean(null, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ValidateBooleanShouldReturnNullWhenSuppliedHasValue(bool supplied)
        {
            var result = _subject.CallValidateBoolean(supplied, "TestValue");

            Assert.That(result, Is.Null);
        }
        #endregion

        #region ValidateCollectionCountNoMoreThan
        [Test]
        public void ValidateCollectionCountNoMoreThanShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateCollectionCountNoMoreThan<int>(null, 5, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateCollectionCountNoMoreThanShouldReturnNullWhenCountIsWithinMaximum()
        {
            var result = _subject.CallValidateCollectionCountNoMoreThan(new List<int> { 1, 2, 3 }, 5, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateCollectionCountNoMoreThanShouldReturnNullWhenCountEqualsMaximum()
        {
            var result = _subject.CallValidateCollectionCountNoMoreThan(new List<int> { 1, 2, 3 }, 3, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateCollectionCountNoMoreThanShouldReturnMessageWhenCountExceedsMaximum()
        {
            var result = _subject.CallValidateCollectionCountNoMoreThan(new List<int> { 1, 2, 3 }, 2, "TestValue");

            Assert.That(result, Does.Contain("no more than 2 elements"));
        }
        #endregion

        #region ValidateCollectionCountExactly
        [Test]
        public void ValidateCollectionCountExactlyShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateCollectionCountExactly<int>(null, 3, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateCollectionCountExactlyShouldReturnNullWhenCountMatchesExpected()
        {
            var result = _subject.CallValidateCollectionCountExactly(new List<int> { 1, 2, 3 }, 3, "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateCollectionCountExactlyShouldReturnMessageWhenCountDoesNotMatchExpected()
        {
            var result = _subject.CallValidateCollectionCountExactly(new List<int> { 1, 2 }, 3, "TestValue");

            Assert.That(result, Does.Contain("exactly 3 elements"));
        }
        #endregion

        #region ValidateHex
        [Test]
        public void ValidateHexShouldReturnMessageWhenSuppliedIsNull()
        {
            var result = _subject.CallValidateHex(null, "TestValue");

            Assert.That(result, Does.Contain("No TestValue supplied."));
        }

        [Test]
        public void ValidateHexShouldReturnMessageWhenSuppliedHasOddLength()
        {
            var result = _subject.CallValidateHex("abc", "TestValue");

            Assert.That(result, Does.Contain("Invalid length for hex"));
        }

        [Test]
        public void ValidateHexShouldReturnMessageWhenSuppliedContainsNonHexCharacters()
        {
            var result = _subject.CallValidateHex("zz", "TestValue");

            Assert.That(result, Does.Contain("Supplied string is not hex."));
        }

        [Test]
        public void ValidateHexShouldReturnNullWhenSuppliedIsValidHex()
        {
            var result = _subject.CallValidateHex("deadbeef", "TestValue");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void ValidateHexShouldReturnNullWhenSuppliedIsEmptyString()
        {
            var result = _subject.CallValidateHex("", "TestValue");

            Assert.That(result, Is.Null);
        }
        #endregion
    }
}
