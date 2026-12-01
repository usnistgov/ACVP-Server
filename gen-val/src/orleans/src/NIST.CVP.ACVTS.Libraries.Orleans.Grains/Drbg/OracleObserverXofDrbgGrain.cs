using System.Collections.Generic;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;
using NIST.CVP.ACVTS.Libraries.Crypto.DRBG;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Drbg;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Drbg
{
    public class OracleObserverXofDrbgGrain : ObservableOracleGrainBase<DrbgGrainResult>, IXofDrbgObserverGrain
    {
        private readonly IShaFactory _shaFactory;
        private DrbgParameters _param;

        public OracleObserverXofDrbgGrain(LimitedConcurrencyLevelTaskScheduler nonOrleansScheduler, IShaFactory shaFactory) : base(nonOrleansScheduler)
        {
            _shaFactory = shaFactory;
        }

        public async Task<bool> BeginWorkAsync(DrbgParameters parameters)
        {
            _param = parameters;
            await BeginGrainWorkAsync();
            return await Task.FromResult(true);
        }

        protected override async Task DoWorkAsync()
        {
            var rand = new Random800_90();
            var xof = new XofFactory(_shaFactory).GetXof(_param.Xof);
            var drbg = new DrbgXof(xof);

            var entropyInput = rand.GetRandomBitString(_param.EntropyInputLen);
            var personalizationString = rand.GetRandomBitString(_param.PersoStringLen);

            drbg.Instantiate(entropyInput, personalizationString);

            /*
             * The general flow of testing is: [reseed] -> generate -> generate.
             * The reseed is optional depending on if it is implemented.
             * Only the output from the second 'generate' call is collected for validation.
             * This ensures the proper state advancement between 'generate' calls. 
             */
            
            var otherInputs = new List<OtherInput>();

            if (_param.ReseedImplemented)
            {
                var reseedInput = new OtherInput
                {
                    AdditionalInput = rand.GetRandomBitString(_param.AdditionalInputLen),
                    EntropyInput = rand.GetRandomBitString(_param.EntropyInputLen),
                    IntendedUse = "reseed"
                };

                drbg.Reseed(reseedInput.EntropyInput, reseedInput.AdditionalInput);
                otherInputs.Add(reseedInput);
            }

            var output = BitString.Zero();
            for (var i = 0; i < 2; i++)
            {
                var generateInput = new OtherInput
                {
                    AdditionalInput = rand.GetRandomBitString(_param.AdditionalInputLen),
                    IntendedUse = "generate"
                };

                output = drbg.Generate(_param.ReturnedBitsLen, generateInput.AdditionalInput).Bits;
                otherInputs.Add(generateInput);
            }

            var result = new DrbgGrainResult
            {
                EntropyInput = entropyInput,
                PersoString = personalizationString,
                OtherInput = otherInputs,
                ReturnedBits = output
            };
            
            await Notify(result);
        }
    }
}
