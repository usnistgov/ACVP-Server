using System.Collections.Generic;
using NIST.CVP.ACVTS.Libraries.Generation.Core;

namespace NIST.CVP.ACVTS.Libraries.Generation.DRBG.SP800_90Ar2
{
    public class ParameterValidator : ParameterValidatorBase, IParameterValidator<Parameters> 
    {
        // Arbitrary limits to keep files reasonable but cover multiple iterations of the underlying function
        public const int MIN_SEED_LENGTH = 128;
        public const int MAX_SEED_LENGTH = 4096;
        
        // The standard defines 0-byte minimum, 84-byte maximum, 8-bit modulus
        public const int MIN_ADD_LENGTH = 0;
        public const int MAX_ADD_LENGTH = 84 * 8;
        public const int MOD_ADD_LENGTH = 8;
        
        public const int MIN_PER_LENGTH = 0;
        public const int MAX_PER_LENGTH = 84 * 8;
        public const int MOD_PER_LENGTH = 8;
        
        // Defined by standard
        public const int MIN_OUT_LENGTH = 0;
        public const int MAX_OUT_LENGTH = 2048;
        
        // Limited by current SHAKE implementation
        // SHAKE XOF interface can only handle complete bytes because everything that used it prior didn't need bits. 
        public const int MOD_SEED_LENGTH = 8;
        public const int MOD_OUT_LENGTH = 8;
        
        public ParameterValidateResponse Validate(Parameters parameters)
        {
            var errors = new List<string>();

            // TODO validation on the mode once more are able to use this set of gen/vals

            var result = ValidateBoolArray(parameters.Reseed, "reseed");
            if (!string.IsNullOrEmpty(result))
            {
                errors.Add(result);
            }
            
            ValidateDomain(parameters.EntropyInputLength, errors, "entropyInputLen", MIN_SEED_LENGTH, MAX_SEED_LENGTH);
            ValidateMultipleOf(parameters.EntropyInputLength, errors, MOD_SEED_LENGTH, "entropyInputLen");
            
            ValidateDomain(parameters.AdditionalInputLength, errors, "additionalInputLen", MIN_ADD_LENGTH, MAX_ADD_LENGTH);
            ValidateMultipleOf(parameters.AdditionalInputLength, errors, MOD_ADD_LENGTH, "additionalInputLen");
            
            ValidateDomain(parameters.PersonalizationStringLength, errors, "personStringLen", MIN_PER_LENGTH, MAX_PER_LENGTH);
            ValidateMultipleOf(parameters.PersonalizationStringLength, errors, MOD_PER_LENGTH, "personStringLen");
            
            ValidateDomain(parameters.ReturnedBitsLength, errors, "returnedBitsLen", MIN_OUT_LENGTH, MAX_OUT_LENGTH);
            ValidateMultipleOf(parameters.ReturnedBitsLength, errors, MOD_OUT_LENGTH, "returnedBitsLen");
            
            return new ParameterValidateResponse(errors);
        }
    }
}
