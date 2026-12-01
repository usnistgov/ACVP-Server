using System;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.XWing;
using NIST.CVP.ACVTS.Libraries.Crypto.XECDH;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Crypto.MLKEM;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.X_WING;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Pqc
{
    public class OracleObserverXWINGDecapCaseGrain : ObservableOracleGrainBase<XWINGDecapsulationResult>, IOracleObserverXWINGDecapCaseGrain
    {
        private readonly IShaFactory _shaFactory;
        private XWINGDecapsulationParameters _param;

        public OracleObserverXWINGDecapCaseGrain(LimitedConcurrencyLevelTaskScheduler nonOrleansScheduler, IShaFactory shaFactory) : base(nonOrleansScheduler)
        {
            _shaFactory = shaFactory;
        }

        public async Task<bool> BeginWorkAsync(XWINGDecapsulationParameters param)
        {
            _param = param;

            await BeginGrainWorkAsync();
            return await Task.FromResult(true);
        }

        protected override async Task DoWorkAsync()
        {
            var mlkem = new MLKEM(new MLKEMParameters(MLKEMParameterSet.ML_KEM_768), _shaFactory);
            var xwing = new XWingKEM(mlkem, new XecdhFactory(), _shaFactory);

            var rand = new Random800_90();
            
            byte[] mlkemSeed = rand.GetRandomBitString(256).ToBytes();
            byte[] ekX = rand.GetRandomBitString(256).ToBytes();
          
            var (ss, ctBytes) = xwing.Encapsulate(_param.EncapsulationKey.ToBytes(), ekX, mlkemSeed); 
            
            // Apply Disposition
            switch (_param.Disposition)
            {
                case XWINGDecapsulationDisposition.None:
                    break;
                
                case XWINGDecapsulationDisposition.ModifyctM:
                    // ctM occupies bytes 0-1087
                    ctBytes[0] ^= 0x01;
                    break;
                
                case XWINGDecapsulationDisposition.ModifyctX:
                    // ctX occupies bytes 1088-1119.
                    ctBytes[1088] ^= 0x01;
                    break;
                  
                default:
                    throw new ArgumentOutOfRangeException(nameof(_param.Disposition), _param.Disposition, "Invalid disposition");
            }
            
            await Notify(new XWINGDecapsulationResult
            {
                Ciphertext = new BitString(ctBytes),
                SharedSecret =  new BitString(ss)
            });
        }
    }
}
