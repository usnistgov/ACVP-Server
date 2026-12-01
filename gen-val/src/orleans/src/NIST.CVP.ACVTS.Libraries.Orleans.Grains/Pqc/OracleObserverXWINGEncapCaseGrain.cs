using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.XWing;
using NIST.CVP.ACVTS.Libraries.Crypto.XECDH;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Helpers;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.X_WING;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;
using MLKEMImpl = NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.MLKEM;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Pqc
{
    public class OracleObserverXWINGEncapCaseGrain : ObservableOracleGrainBase<XWINGEncapsulationResult>, IOracleObserverXWINGEncapCaseGrain
    {
        private XWINGEncapsulationParameters _param;
        private readonly IShaFactory _shaFactory;

        public OracleObserverXWINGEncapCaseGrain(LimitedConcurrencyLevelTaskScheduler nonOrleansScheduler, IShaFactory shaFactory) : base(nonOrleansScheduler)
        {
            _shaFactory = shaFactory;
        }

        public async Task<bool> BeginWorkAsync(XWINGEncapsulationParameters param)
        {
            _param = param;
            await BeginGrainWorkAsync();
            return true;
        }

        // Generate an encapsulation output
        protected override async Task DoWorkAsync()
        {
            var mlKem = new MLKEMImpl(new MLKEMParameters(MLKEMParameterSet.ML_KEM_768), _shaFactory);
            var xwing = new XWingKEM(mlKem, new XecdhFactory(), _shaFactory);
            
            var random = new Random800_90();

            byte[] mlkemSeed = random.GetRandomBitString(256).ToBytes();
            byte[] ekX = random.GetRandomBitString(256).ToBytes();

            var (ss, ct) = xwing.Encapsulate(_param.EncapsulationKey.ToBytes(), ekX, mlkemSeed);
             
            var result = new XWINGEncapsulationResult
            {
                // eSeed = mlKemSeed || ekX
                Eseed = new BitString(mlkemSeed.Concatenate(ekX)),
                Ciphertext = new BitString(ct),
                SharedSecret = new BitString(ss)
            };
             
            await Notify(result);
        }
    }
}
