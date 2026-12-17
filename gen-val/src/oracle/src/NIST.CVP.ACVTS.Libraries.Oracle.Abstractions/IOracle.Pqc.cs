using System.Threading.Tasks;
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

namespace NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;

public partial interface IOracle
{
    // ML-DSA
    public Task<MLDSAKeyPairResult> GetMLDSAKeyCaseAsync(MLDSAKeyGenParameters param);
    public Task<MLDSASignatureResult> GetMLDSASigGenCaseAsync(MLDSASignatureParameters param);
    public Task<MLDSASignatureResult> GetMLDSASigGenCornerCaseAsync(MLDSASignatureParameters param);
    public Task<MLDSASignatureResult> CompleteMLDSASigGenCornerCaseAsync(MLDSASignatureParameters param, MLDSASignatureResult poolResult);
    public Task<VerifyResult<MLDSASignatureResult>> GetMLDSAVerifyResultAsync(MLDSASignatureParameters param);

    // SLH-DSA
    public Task<SLHDSAKeyPairResult> GetSLHDSAKeyCaseAsync(SLHDSAKeyGenParameters param);
    public Task<SLHDSASignatureResult> GetSLHDSASigGenCaseAsync(SLHDSASignatureParameters param);
    public Task<VerifyResult<SLHDSASignatureResult>> GetSLHDSASigVerCaseAsync(SLHDSASignatureParameters param);
    
    // ML-KEM
    public Task<MLKEMKeyPairResult> GetMLKEMKeyCaseAsync(MLKEMKeyGenParameters param);
    public Task<MLKEMEncapsulationResult> GetMLKEMEncapCaseAsync(MLKEMEncapsulationParameters param);
    public Task<MLKEMEncapsulationResult> GetMLKEMDecapCaseAsync(MLKEMDecapsulationParameters param);   // This function performs encapsulation
    public Task<MLKEMKeyPairResult> GetMLKEMEncapKeyCheckCaseAsync(MLKEMKeyGenParameters param);
    public Task<MLKEMKeyPairResult> GetMLKEMDecapKeyCheckCaseAsync(MLKEMKeyGenParameters param);

    // SMAUG-T
    /// <summary>
    /// A SMAUG-T key pair for a keyGen case
    /// </summary>
    public Task<SMAUGTKeyPairResult> GetSMAUGTKeyCaseAsync(SMAUGTKeyGenParameters param);
    /// <summary>
    /// An encapsulation under a given ek for an encapsulation case
    /// </summary>
    public Task<SMAUGTEncapsulationResult> GetSMAUGTEncapCaseAsync(SMAUGTEncapsulationParameters param);
    /// <summary>
    /// A decapsulation case of the requested disposition with its expected shared key
    /// </summary>
    public Task<SMAUGTEncapsulationResult> GetSMAUGTDecapCaseAsync(SMAUGTDecapsulationParameters param);   // This function performs encapsulation
    /// <summary>
    /// A key pair for an encapsulation key check case
    /// </summary>
    public Task<SMAUGTKeyPairResult> GetSMAUGTEncapKeyCheckCaseAsync(SMAUGTKeyGenParameters param);
    /// <summary>
    /// A key pair for a decapsulation key check case
    /// </summary>
    public Task<SMAUGTKeyPairResult> GetSMAUGTDecapKeyCheckCaseAsync(SMAUGTKeyGenParameters param);
    
    // X-WING
    public Task<XWINGKeyPairResult> GetXWINGKeyCaseAsync(XWINGKeyGenParameters param);
    public Task<XWINGEncapsulationResult> GetXWINGEncapCaseAsync(XWINGEncapsulationParameters param);
    public Task<XWINGDecapsulationResult> GetXWINGDecapCaseAsync(XWINGDecapsulationParameters param);   // This function performs encapsulation
}
