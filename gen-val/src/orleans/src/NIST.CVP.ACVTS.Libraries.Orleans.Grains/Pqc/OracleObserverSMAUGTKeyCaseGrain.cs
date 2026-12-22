// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Linq;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Entropy;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Pqc;

public class OracleObserverSMAUGTKeyCaseGrain : ObservableOracleGrainBase<SMAUGTKeyPairResult>, IOracleObserverSMAUGTKeyCaseGrain
{
    private readonly IShaFactory _shaFactory;
    private readonly IEntropyProvider _entropyProvider;

    private SMAUGTKeyGenParameters _param;

    // A key with two rejections in one HWT call comes about once in 25 key generations at worst (MODE-1 and MODE-T,
    // 4.04% per key generation), so this bound is never reached unless MinHwtRejectionsInOneCall is unreachable.
    private const int MaxKeyGenAttempts = 10_000;

    /// <summary>
    /// Creates the grain with the services Orleans injects
    /// </summary>
    /// <param name="nonOrleansScheduler">Scheduler that runs the work off the Orleans threads</param>
    /// <param name="shaFactory">Factory for the hash and XOF instances SMAUG-T uses</param>
    /// <param name="entropyProviderFactory">Source of the random seeds and messages</param>
    public OracleObserverSMAUGTKeyCaseGrain(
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
    /// <param name="param">Parameter set and the minimum number of rejections in one HWT call</param>
    /// <returns>True once the work has been started</returns>
    public async Task<bool> BeginWorkAsync(SMAUGTKeyGenParameters param)
    {
        _param = param;

        await BeginGrainWorkAsync();
        return await Task.FromResult(true);
    }

    /// <summary>
    /// Computes a key pair from fresh random seeds, drawing new seeds until the key generation goes through the requested HWT path
    /// </summary>
    protected override async Task DoWorkAsync()
    {
        var smaugt = new SMAUGTFactory(_shaFactory).GetSmaugt(_param.ParameterSet) as SMAUGT;

        BitString seedD, seed;
        int[] hwtRejections;
        var attempts = 0;

        // Draw seeds until the key generation goes through the requested HWT path. The key is made on the spot from
        // fresh random seeds; no seed is stored for later use.
        do
        {
            if (++attempts > MaxKeyGenAttempts)
            {
                throw new Exception($"No key with {_param.MinHwtRejectionsInOneCall} rejections in one HWT call after {MaxKeyGenAttempts} attempts");
            }

            seedD = _entropyProvider.GetEntropy(256);   // 32 bytes, implicit-rejection seed
            seed = _entropyProvider.GetEntropy(256);    // 32 bytes, seed for PKE.KeyGen

            // Which resampling paths of HWT this key goes through, recorded for the internal projection
            hwtRejections = smaugt.HwtRejectionsInKeyGen(seed.ToBytes()).ToArray();
        } while (hwtRejections.Max() < _param.MinHwtRejectionsInOneCall);

        var key = smaugt.GenerateKey(seedD.ToBytes(), seed.ToBytes());

        await Notify(new SMAUGTKeyPairResult
        {
            SeedD = seedD,
            Seed = seed,
            EncapsulationKey = new BitString(key.ek),
            DecapsulationKey = new BitString(key.dk),
            HwtRejections = hwtRejections
        });
    }
}
