using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM.Dispositions;
using NIST.CVP.ACVTS.Libraries.Crypto.MLKEM;
using NIST.CVP.ACVTS.Libraries.Crypto.MLKEM.Manipulators;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Entropy;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.ML_KEM;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.ML_KEM;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Pqc;

public class OracleObserverMLKEMDecapCaseGrain : ObservableOracleGrainBase<MLKEMEncapsulationResult>, IOracleObserverMLKEMDecapCaseGrain
{
    private readonly IShaFactory _shaFactory;
    private readonly IEntropyProvider _entropyProvider;
    
    private MLKEMDecapsulationParameters _param;
    
    public OracleObserverMLKEMDecapCaseGrain(
        LimitedConcurrencyLevelTaskScheduler nonOrleansScheduler,
        IShaFactory shaFactory,
        IEntropyProviderFactory entropyProviderFactory
    ) : base(nonOrleansScheduler)
    {
        _shaFactory = shaFactory;
        _entropyProvider = entropyProviderFactory.GetEntropyProvider(EntropyProviderTypes.Random);
    }

    public async Task<bool> BeginWorkAsync(MLKEMDecapsulationParameters param)
    {
        _param = param;

        await BeginGrainWorkAsync();
        return await Task.FromResult(true);
    }
    
    protected override async Task DoWorkAsync()
    {
        // Generate a test case for an IUT to exercise decapsulation with potential errors introduced
        var mlkem = new MLKEMFactory(_shaFactory).GetMlkem(_param.ParameterSet);

        var seedM = _entropyProvider.GetEntropy(256).ToBytes(); // 32 bytes
        var result = mlkem.Encapsulate(_param.EncapsulationKey.ToBytes(), seedM);
        var ciphertext = new BitString(result.c);
        var dk = _param.DecapsulationKey;
        
        switch (_param.Disposition)
        {
            case MLKEMDecapsulationDisposition.None:
                // No change
                break;
            
            case MLKEMDecapsulationDisposition.ModifyCiphertext:
                // Flip the last bit in the ciphertext
                ciphertext.Bits.Set(0, !ciphertext.Bits.Get(0));
                break;
            
            case MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms:
            case MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue:
            case MLKEMDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm:
                var dmpmManipulator = new LargeEta1KeyManipulator(mlkem as MLKEM);
                var dmpmResult = dmpmManipulator.GenerateTestCaseWithErrors(_param.ParameterSet, _param.Disposition);
                
                dk = new BitString(dmpmResult.dk);
                ciphertext = new BitString(dmpmResult.c);
                break;
            
            case MLKEMDecapsulationDisposition.DecryptPassDecapsulationFail:
                var dpdfManipulator = new DecryptPassDecapFailCiphertextManipulator(mlkem as MLKEM);
                var dpdfResult = dpdfManipulator.ManipulateCiphertext(dk.ToBytes(), result.c);

                ciphertext = new BitString(dpdfResult);
                break;
        }
        
        // If the disposition leads to implicit rejection, we need to pre-compute the implicit rejection shared key
        var implicitRejectionResult = mlkem.Decapsulate(dk.ToBytes(), ciphertext.ToBytes());
        
        await Notify(new MLKEMEncapsulationResult
        {
            Ciphertext = ciphertext,
            SeedM = new BitString(seedM),
            SharedKey = new BitString(implicitRejectionResult.sharedKey),
            DecapsulationKey = dk.GetDeepCopy()
        });
    }
}
