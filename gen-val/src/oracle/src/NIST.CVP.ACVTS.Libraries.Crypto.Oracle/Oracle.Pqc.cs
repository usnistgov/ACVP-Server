using System;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Oracle.Helpers;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.ML_DSA;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.ML_KEM;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SLH_DSA;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.ML_DSA;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.ML_KEM;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.X_WING;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SLH_DSA;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;

namespace NIST.CVP.ACVTS.Libraries.Crypto.Oracle;

public partial class Oracle
{
    // ML-DSA KeyGen
    public async Task<MLDSAKeyPairResult> GetMLDSAKeyCaseAsync(MLDSAKeyGenParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverMLDSAKeyCaseGrain, MLDSAKeyPairResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    // ML-DSA SigGen
    public async Task<MLDSASignatureResult> GetMLDSASigGenCaseAsync(MLDSASignatureParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverMLDSASignatureCaseGrain, MLDSASignatureResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }
    
    public virtual Task<MLDSASignatureResult> GetMLDSASigGenCornerCaseAsync(MLDSASignatureParameters param)
    {
        throw new NotImplementedException("Only available with pools");
    }

    public async Task<MLDSASignatureResult> CompleteMLDSASigGenCornerCaseAsync(MLDSASignatureParameters param, MLDSASignatureResult poolResult)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverMLDSACompleteSignatureCornerCaseGrain, MLDSASignatureResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, poolResult, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }
    
    // ML-DSA SigVer
    public async Task<VerifyResult<MLDSASignatureResult>> GetMLDSAVerifyResultAsync(MLDSASignatureParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverMLDSAVerifyCaseGrain, VerifyResult<MLDSASignatureResult>>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }
    
    // ML-KEM KeyGen
    public async Task<MLKEMKeyPairResult> GetMLKEMKeyCaseAsync(MLKEMKeyGenParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverMLKEMKeyCaseGrain, MLKEMKeyPairResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    // ML-KEM EncapDecap
    public async Task<MLKEMEncapsulationResult> GetMLKEMEncapCaseAsync(MLKEMEncapsulationParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverMLKEMEncapCaseGrain, MLKEMEncapsulationResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    public async Task<MLKEMEncapsulationResult> GetMLKEMDecapCaseAsync(MLKEMDecapsulationParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverMLKEMDecapCaseGrain, MLKEMEncapsulationResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    public async Task<MLKEMKeyPairResult> GetMLKEMEncapKeyCheckCaseAsync(MLKEMKeyGenParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverMLKEMEncapKeyCheckCaseGrain, MLKEMKeyPairResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    public async Task<MLKEMKeyPairResult> GetMLKEMDecapKeyCheckCaseAsync(MLKEMKeyGenParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverMLKEMDecapKeyCheckCaseGrain, MLKEMKeyPairResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    // SMAUG-T KeyGen
    /// <summary>
    /// A SMAUG-T key pair with its seeds and HWT rejection counts, from OracleObserverSMAUGTKeyCaseGrain
    /// </summary>
    /// <param name="param">Parameter set, and the HWT path the key generation must go through if any</param>
    public async Task<SMAUGTKeyPairResult> GetSMAUGTKeyCaseAsync(SMAUGTKeyGenParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverSMAUGTKeyCaseGrain, SMAUGTKeyPairResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    // SMAUG-T EncapDecap
    /// <summary>
    /// An encapsulation of a random message under the given ek, from OracleObserverSMAUGTEncapCaseGrain
    /// </summary>
    /// <param name="param">Parameter set and encapsulation key</param>
    public async Task<SMAUGTEncapsulationResult> GetSMAUGTEncapCaseAsync(SMAUGTEncapsulationParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverSMAUGTEncapCaseGrain, SMAUGTEncapsulationResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    /// <summary>
    /// A decapsulation case of the requested disposition with its expected shared key, from
    /// OracleObserverSMAUGTDecapCaseGrain
    /// </summary>
    /// <param name="param">Parameter set, key pair and disposition</param>
    public async Task<SMAUGTEncapsulationResult> GetSMAUGTDecapCaseAsync(SMAUGTDecapsulationParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverSMAUGTDecapCaseGrain, SMAUGTEncapsulationResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    /// <summary>
    /// A key pair whose ek passes or fails the encapsulation key check as requested, from
    /// OracleObserverSMAUGTEncapKeyCheckCaseGrain
    /// </summary>
    /// <param name="param">Parameter set, disposition and, for a wrong length, the direction</param>
    public async Task<SMAUGTKeyPairResult> GetSMAUGTEncapKeyCheckCaseAsync(SMAUGTKeyGenParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverSMAUGTEncapKeyCheckCaseGrain, SMAUGTKeyPairResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    /// <summary>
    /// A key pair whose dk passes or fails the decapsulation key check as requested, from
    /// OracleObserverSMAUGTDecapKeyCheckCaseGrain
    /// </summary>
    /// <param name="param">Parameter set, disposition and, for a wrong length, the direction</param>
    public async Task<SMAUGTKeyPairResult> GetSMAUGTDecapKeyCheckCaseAsync(SMAUGTKeyGenParameters param)
    {
        var observableGrain =
            await GetObserverGrain<IOracleObserverSMAUGTDecapKeyCheckCaseGrain, SMAUGTKeyPairResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    // SLH-DSA KeyGen
    public virtual async Task<SLHDSAKeyPairResult> GetSLHDSAKeyCaseAsync(SLHDSAKeyGenParameters param)
    {
        var observableGrain = await GetObserverGrain<IOracleObserverSLHDSAKeyCaseGrain, SLHDSAKeyPairResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }

    // SLH-DSA SigGen
    public virtual async Task<SLHDSASignatureResult> GetSLHDSASigGenCaseAsync(SLHDSASignatureParameters param)
    {
        var observableGrain = await GetObserverGrain<IOracleObserverSLHDSASignatureCaseGrain, SLHDSASignatureResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);

        return await observableGrain.ObserveUntilResult();
    }
    
    // SLH-DSA SigVer
    public async Task<VerifyResult<SLHDSASignatureResult>> GetSLHDSASigVerCaseAsync(SLHDSASignatureParameters param)
    {
        var observableGrain = await GetObserverGrain<IOracleObserverSLHDSASignatureVerifyCaseGrain, VerifyResult<SLHDSASignatureResult>>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);
        return await observableGrain.ObserveUntilResult();
    }
    
    // X-WING KeyGen
    
    public async Task<XWINGKeyPairResult> GetXWINGKeyCaseAsync(XWINGKeyGenParameters param)
    {
        var observableGrain = await GetObserverGrain<IOracleObserverXWINGKeyCaseGrain, XWINGKeyPairResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);
        return await observableGrain.ObserveUntilResult();
    }
   
    // X-WING Encapsulation
    public async Task<XWINGEncapsulationResult> GetXWINGEncapCaseAsync(XWINGEncapsulationParameters param)
    { 
        var observableGrain = await GetObserverGrain<IOracleObserverXWINGEncapCaseGrain, XWINGEncapsulationResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);
        return await observableGrain.ObserveUntilResult();
    }

    public async Task<XWINGDecapsulationResult> GetXWINGDecapCaseAsync(XWINGDecapsulationParameters param)
    {
       var observableGrain = await GetObserverGrain<IOracleObserverXWINGDecapCaseGrain, XWINGDecapsulationResult>();
        await GrainInvokeRetryWrapper.WrapGrainCall(observableGrain.Grain.BeginWorkAsync, param, LoadSheddingRetries);
        return await observableGrain.ObserveUntilResult();
     }
}
