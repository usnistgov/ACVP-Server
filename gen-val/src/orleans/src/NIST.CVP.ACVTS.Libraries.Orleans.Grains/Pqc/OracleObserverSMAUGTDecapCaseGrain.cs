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
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT.Dispositions;
using NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT;
using NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Manipulators;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Entropy;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Pqc;

public class OracleObserverSMAUGTDecapCaseGrain : ObservableOracleGrainBase<SMAUGTEncapsulationResult>, IOracleObserverSMAUGTDecapCaseGrain
{
    private SMAUGTDecapsulationParameters _param;

    private readonly IShaFactory _shaFactory;
    private readonly IEntropyProvider _entropyProvider;

    /// <summary>
    /// Creates the grain with the services Orleans injects
    /// </summary>
    /// <param name="nonOrleansScheduler">Scheduler that runs the work off the Orleans threads</param>
    /// <param name="shaFactory">Factory for the hash and XOF instances SMAUG-T uses</param>
    /// <param name="entropyProviderFactory">Source of the random seeds and messages</param>
    public OracleObserverSMAUGTDecapCaseGrain(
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
    /// <param name="param">Parameter set, key pair and disposition</param>
    /// <returns>True once the work has been started</returns>
    public async Task<bool> BeginWorkAsync(SMAUGTDecapsulationParameters param)
    {
        _param = param;

        await BeginGrainWorkAsync();
        return await Task.FromResult(true);
    }

    /// <summary>
    /// Computes a ciphertext of the requested disposition and the shared key decapsulation must return, and checks that decapsulation accepts or rejects it as intended
    /// </summary>
    protected override async Task DoWorkAsync()
    {
        // Generate a test case for an IUT to exercise decapsulation with potential errors introduced
        var smaugt = new SMAUGTFactory(_shaFactory).GetSmaugt(_param.ParameterSet) as SMAUGT;
        var messageLength = new SMAUGTParameters(_param.ParameterSet).MessageLength;

        var mu = _entropyProvider.GetEntropy(8 * messageLength);
        var result = smaugt.Encapsulate(_param.EncapsulationKey.ToBytes(), mu.ToBytes());
        var ciphertext = new BitString(result.c);
        var ek = _param.EncapsulationKey;
        var dk = _param.DecapsulationKey;

        switch (_param.Disposition)
        {
            case SMAUGTDecapsulationDisposition.None:
                // No change
                break;

            case SMAUGTDecapsulationDisposition.ModifyCiphertext:
                // Flip the last bit in the ciphertext
                ciphertext.Bits.Set(0, !ciphertext.Bits.Get(0));
                break;

            case SMAUGTDecapsulationDisposition.DecryptPassDecapsulationFail:
                // Move coefficients of c2 so that PKE.Dec still recovers mu but the re-encryption no longer matches c
                ciphertext = new BitString(new DecryptPassDecapFailCiphertextManipulator(smaugt).ManipulateCiphertext(dk.ToBytes(), result.c));
                break;

            case SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByManyTerms:
            case SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTermOffByOneValue:
            case SMAUGTDecapsulationDisposition.DecryptMPrimeMismatchOffByOneTerm:
                // A key with a larger error e, so that PKE.Dec recovers a different message. The key pair, ciphertext and
                // message all come from the selected trial and replace the ones above.
                var manipulatorResult = new LargeErrorKeyManipulator(smaugt).GenerateTestCaseWithErrors(_param.ParameterSet, _param.Disposition);

                ek = new BitString(manipulatorResult.ek);
                dk = new BitString(manipulatorResult.dk);
                ciphertext = new BitString(manipulatorResult.c);
                mu = new BitString(manipulatorResult.mu);
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(_param.Disposition), _param.Disposition, null);
        }

        // The expected shared key is what decapsulation returns: the real key for a valid case, the implicit-rejection key otherwise
        var decapsulation = smaugt.Decapsulate(dk.ToBytes(), ciphertext.ToBytes());

        var rejectionExpected = _param.Disposition != SMAUGTDecapsulationDisposition.None;
        if (decapsulation.implicitRejection != rejectionExpected)
        {
            throw new Exception($"Generated {_param.Disposition} case was {(decapsulation.implicitRejection ? "rejected" : "accepted")} by decapsulation");
        }

        await Notify(new SMAUGTEncapsulationResult
        {
            Ciphertext = ciphertext,
            Mu = mu,
            SharedKey = new BitString(decapsulation.sharedKey),
            EncapsulationKey = ek.GetDeepCopy(),
            DecapsulationKey = dk.GetDeepCopy()
        });
    }
}
