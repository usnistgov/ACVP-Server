
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.XWing;
using NIST.CVP.ACVTS.Libraries.Crypto.MLKEM;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Crypto.XECDH;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.X_WING;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;


namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Pqc
{
    public class OracleObserverXWINGKeyCaseGrain : ObservableOracleGrainBase<XWINGKeyPairResult>, IOracleObserverXWINGKeyCaseGrain
    {
        private readonly IShaFactory _shaFactory;
        private XWINGKeyGenParameters _param;

        public OracleObserverXWINGKeyCaseGrain(LimitedConcurrencyLevelTaskScheduler nonOrleansScheduler, IShaFactory shaFactory) : base(nonOrleansScheduler)
        {
            _shaFactory = shaFactory;
        }

        public async Task<bool> BeginWorkAsync(XWINGKeyGenParameters param)
        {
            // Note _param is not used
           _param = param;
           await BeginGrainWorkAsync();
           return true;
        }
       
        protected override async Task DoWorkAsync()
        {
            var mlKem = new MLKEM(new MLKEMParameters(MLKEMParameterSet.ML_KEM_768), _shaFactory);
            var xwing = new XWingKEM(mlKem, new XecdhFactory(), _shaFactory);
            
            // Generate a deterministic 256-bit seed
            byte[] skSeed = new Random800_90().GetRandomBitString(256).ToBytes();

            // Generate the X-Wing key pair from the seed 
            var (pk, sk) = xwing.GenerateKeyPair(skSeed);

            await Notify(new XWINGKeyPairResult
            {
                SkSeed = new BitString(skSeed),
                EncapsulationKey = new BitString(pk),
                DecapsulationKey = new BitString(sk)
            });
        }
    }
}
