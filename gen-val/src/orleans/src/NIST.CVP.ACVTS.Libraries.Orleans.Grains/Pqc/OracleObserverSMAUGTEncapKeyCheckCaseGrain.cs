// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Manipulators;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Entropy;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Pqc;

public class OracleObserverSMAUGTEncapKeyCheckCaseGrain : ObservableOracleGrainBase<SMAUGTKeyPairResult>, IOracleObserverSMAUGTEncapKeyCheckCaseGrain
{
    private readonly IShaFactory _shaFactory;
    private readonly IEntropyProvider _entropyProvider;
    private readonly IRandom800_90 _rand;

    private SMAUGTKeyGenParameters _param;

    /// <summary>
    /// Creates the grain with the services Orleans injects
    /// </summary>
    /// <param name="nonOrleansScheduler">Scheduler that runs the work off the Orleans threads</param>
    /// <param name="shaFactory">Factory for the hash and XOF instances SMAUG-T uses</param>
    /// <param name="entropyProviderFactory">Source of the random seeds and messages</param>
    /// <param name="rand">Source of the byte appended to a longer key</param>
    public OracleObserverSMAUGTEncapKeyCheckCaseGrain(
        LimitedConcurrencyLevelTaskScheduler nonOrleansScheduler,
        IShaFactory shaFactory,
        IEntropyProviderFactory entropyProviderFactory,
        IRandom800_90 rand
    ) : base(nonOrleansScheduler)
    {
        _shaFactory = shaFactory;
        _entropyProvider = entropyProviderFactory.GetEntropyProvider(EntropyProviderTypes.Random);
        _rand = rand;
    }

    /// <summary>
    /// Stores the request and starts the work; the result is sent to the observer
    /// </summary>
    /// <param name="param">Parameter set, disposition and the direction of a wrong length</param>
    /// <returns>True once the work has been started</returns>
    public async Task<bool> BeginWorkAsync(SMAUGTKeyGenParameters param)
    {
        _param = param;

        await BeginGrainWorkAsync();
        return await Task.FromResult(true);
    }

    /// <summary>
    /// Computes a key pair and, for a wrong-length case, changes the length of ek, then checks the encapsulation key check gives the intended result
    /// </summary>
    protected override async Task DoWorkAsync()
    {
        var smaugt = new SMAUGTFactory(_shaFactory).GetSmaugt(_param.ParameterSet);

        var seedD = _entropyProvider.GetEntropy(256);   // 32 bytes
        var seed = _entropyProvider.GetEntropy(256);    // 32 bytes

        (byte[] ek, byte[] dk) key = smaugt.GenerateKey(seedD.ToBytes(), seed.ToBytes());

        switch (_param.EncapDisposition)
        {
            case SMAUGTEncapsulationKeyDisposition.None:
                // No modification, leave ek as-is
                break;

            case SMAUGTEncapsulationKeyDisposition.WrongLength:
                // Annex A.2 checks only the length, so change the length of ek
                key.ek = new WrongLengthKeyManipulator(_rand).ManipulateKey(key.ek, _param.WrongLengthIsLonger);
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(_param.EncapDisposition), _param.EncapDisposition, null);
        }

        if (smaugt.EncapsulationKeyCheck(key.ek) != (_param.EncapDisposition == SMAUGTEncapsulationKeyDisposition.None))
        {
            throw new Exception($"Generated {_param.EncapDisposition} case does not give the expected encapsulation key check result");
        }

        await Notify(new SMAUGTKeyPairResult
        {
            SeedD = seedD,
            Seed = seed,
            EncapsulationKey = new BitString(key.ek),
            DecapsulationKey = new BitString(key.dk)
        });
    }
}
