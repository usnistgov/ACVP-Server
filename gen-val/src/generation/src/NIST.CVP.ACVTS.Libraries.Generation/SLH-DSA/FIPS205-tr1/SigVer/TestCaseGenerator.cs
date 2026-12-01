using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SLH_DSA.Helpers;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.DispositionTypes;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SLH_DSA;
using NLog;

namespace NIST.CVP.ACVTS.Libraries.Generation.SLH_DSA.FIPS205_tr1.SigVer;

public class TestCaseGenerator : ITestCaseGeneratorWithPrep<TestGroup, TestCase>
{
    private readonly IOracle _oracle;
    private ShuffleQueue<int> _messageLengths;
    private ShuffleQueue<int> _contextLengths;
    private ShuffleQueue<HashFunctions> _hashFunctions;
    
    // Set up to use each of the possible dispositions 2X, placeholder to be calculated later
    public int NumberOfTestCasesToGenerate { get; private set; } = 14;
    
    public TestCaseGenerator(IOracle oracle)
    {
        _oracle = oracle;
    }

    public GenerateResponse PrepareGenerator(TestGroup group, bool isSample)
    {
        NumberOfTestCasesToGenerate = group.TestCaseExpectationProvider.ExpectationCount;   // 14 total
        
        // Add min, max and fill rest with random values
        var messageLengthList = new List<int>
        {
            group.MessageLength.GetDomainMinMax().Minimum,
            group.MessageLength.GetDomainMinMax().Maximum
        };
        
        messageLengthList.AddRange(group.MessageLength.GetRandomValues(_ => true, NumberOfTestCasesToGenerate - 2));
        _messageLengths = new ShuffleQueue<int>(messageLengthList);

        // Add min, max and fill rest with random values
        if (group.SignatureInterface == SignatureInterface.External)
        {
            var contextLengthList = new List<int>
            {
                group.ContextLength.GetDomainMinMax().Minimum,
                group.ContextLength.GetDomainMinMax().Maximum
            };
        
            contextLengthList.AddRange(group.ContextLength.GetRandomValues(_ => true, NumberOfTestCasesToGenerate - 2));
            _contextLengths = new ShuffleQueue<int>(contextLengthList);

            if (group.PreHash == PreHash.PreHash)
            {
                _hashFunctions = new ShuffleQueue<HashFunctions>(group.HashFunctions.ToList());
                
                // It is not a requirement but a recommendation to filter by hash functions strong enough for the parameter set, we want to test all valid possibilities though not just the recommended ones
            }
        }

        return new GenerateResponse();
    }

    public async Task<TestCaseGenerateResponse<TestGroup, TestCase>> GenerateAsync(TestGroup group, bool isSample, int caseNo = -1)
    {
        try
        {
            var param = new SLHDSASignatureParameters
            {
                SlhdsaParameterSet = group.ParameterSet,
                MessageLength = _messageLengths.Pop(),
                Deterministic = false,
                PreHash = group.PreHash,
                SignatureInterface = group.SignatureInterface,
                HashFunction = group.PreHash == PreHash.PreHash ? _hashFunctions.Pop() : HashFunctions.None, // Only used on PreHash
                ContextLength = group.SignatureInterface == SignatureInterface.External ? _contextLengths.Pop() : 0 // Only used on External interface
            };
            
            var result = await _oracle.GetSLHDSASigGenCaseAsync(param);

            var disposition = group.TestCaseExpectationProvider.GetRandomReason();
            
            // Make any changes that may be required based on the test case disposition
            // SLH-DSA Signature format:
            // Randomness R - n bytes
            // SIGFORS - k(1 + a) * n bytes
            // SIGHT - (h + d * len) * n bytes
            switch (disposition)
            {
                case SLHDSASignatureDisposition.None:
                    // no changes required
                    break;
                
                case SLHDSASignatureDisposition.ModifyMessage:
                    // Flip the last bit in the message, Bits is Lsb
                    //result.Message.Bits.Set(0, !result.Message.Bits.Get(0));
                    result.Message.Bits.Set(0, !result.Message.Bits.Get(0));
                    break;
                
                case SLHDSASignatureDisposition.ModifySignatureR:
                    // Flip the first bit in the signature, Bits is Lsb
                    var leadingBit = result.Signature.Bits.Count - 1;
                    result.Signature.Bits.Set(leadingBit, !result.Signature.Bits.Get(leadingBit));
                    break;
                
                case SLHDSASignatureDisposition.ModifySignatureSigFors:
                    // Flip the first bit in the SIGFORS component of the signature, Bits is Lsb
                    var leadingSigForsBit = result.Signature.Bits.Count - 1 - (AttributesHelper.GetParameterSetAttribute(group.ParameterSet).N * 8);
                    result.Signature.Bits.Set(leadingSigForsBit, !result.Signature.Bits.Get(leadingSigForsBit));
                    break;
                
                case SLHDSASignatureDisposition.ModifySignatureSigHt:
                    // Flip the last bit in the SIGHT component of the signature, Bits is Lsb
                    result.Signature.Bits.Set(0, !result.Signature.Bits.Get(0));
                    break;
                
                case SLHDSASignatureDisposition.ModifySignatureTooLarge:
                    // Make the signature larger by 1 byte
                    var alteredSignature = result.Signature.ToHex() + "AA";
                    result.Signature = new BitString(alteredSignature);
                    break;
                
                case SLHDSASignatureDisposition.ModifySignatureTooSmall:
                    // Make the signature smaller by 1 byte
                    var signatureString = result.Signature.ToHex();
                    result.Signature = new BitString(signatureString.Substring(0, signatureString.Length - 2));
                    break;
            }
            
            return new TestCaseGenerateResponse<TestGroup, TestCase>(new TestCase
            {
                PrivateKey = result.PrivateKey,
                PublicKey = result.PublicKey,
                AdditionalRandomness = result.AdditionalRandomness,
                Message = result.Message,
                Context = result.Context,
                HashAlg = param.HashFunction,
                Signature = result.Signature,
                Reason = disposition,
                TestPassed = disposition == SLHDSASignatureDisposition.None
            });
        }
        catch (Exception ex)
        {
            ThisLogger.Error(ex);
            return new TestCaseGenerateResponse<TestGroup, TestCase>($"Error generating SLH-DSA FIPS205 SigVer test case: {ex.Message}");
        }
    }

    private static ILogger ThisLogger => LogManager.GetCurrentClassLogger();
}
