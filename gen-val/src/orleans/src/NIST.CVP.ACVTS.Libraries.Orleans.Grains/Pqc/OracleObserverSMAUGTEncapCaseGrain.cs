// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Entropy;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Pqc;

public class OracleObserverSMAUGTEncapCaseGrain : ObservableOracleGrainBase<SMAUGTEncapsulationResult>, IOracleObserverSMAUGTEncapCaseGrain
{
    private SMAUGTEncapsulationParameters _param;

    private readonly IShaFactory _shaFactory;
    private readonly IEntropyProvider _entropyProvider;

    /// <summary>
    /// Creates the grain with the services Orleans injects
    /// </summary>
    /// <param name="nonOrleansScheduler">Scheduler that runs the work off the Orleans threads</param>
    /// <param name="shaFactory">Factory for the hash and XOF instances SMAUG-T uses</param>
    /// <param name="entropyProviderFactory">Source of the random seeds and messages</param>
    public OracleObserverSMAUGTEncapCaseGrain(
        LimitedConcurrencyLevelTaskScheduler nonOrleansScheduler,
        IShaFactory shaFactory,
        IEntropyProviderFactory entropyProviderFactory
    ) : base(nonOrleansScheduler)
    {
        _shaFactory = shaFactory;
        _entropyProvider = entropyProviderFactory.GetEntropyProvider(EntropyProviderTypes.Random);
    }

    /// <summary>
    /// Stores the request and starts the work; the result is sent to the observer
    /// </summary>
    /// <param name="param">Parameter set and encapsulation key</param>
    /// <returns>True once the work has been started</returns>
    public async Task<bool> BeginWorkAsync(SMAUGTEncapsulationParameters param)
    {
        _param = param;

        await BeginGrainWorkAsync();
        return await Task.FromResult(true);
    }

    /// <summary>
    /// Computes a random message and its encapsulation under the given ek
    /// </summary>
    protected override async Task DoWorkAsync()
    {
        var smaugt = new SMAUGTFactory(_shaFactory).GetSmaugt(_param.ParameterSet);
        var messageLength = new SMAUGTParameters(_param.ParameterSet).MessageLength;

        // mu is 32 bytes (16 bytes for TiMER); keep a copy in case encapsulation changes the array
        var mu = _entropyProvider.GetEntropy(8 * messageLength);
        var result = smaugt.Encapsulate(_param.EncapsulationKey.ToBytes(), mu.ToBytes());

        await Notify(new SMAUGTEncapsulationResult
        {
            Ciphertext = new BitString(result.c),
            Mu = mu,
            SharedKey = new BitString(result.K),
        });
    }
}
