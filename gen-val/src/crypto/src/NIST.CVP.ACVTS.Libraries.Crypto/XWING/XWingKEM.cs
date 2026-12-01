using System;
using System.Security.Cryptography;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Hash.ShaWrapper;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.MLKEM;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Asymmetric.XECDH;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.Asymmetric.XECDH.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.XWING;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Libraries.Math.Helpers;

namespace NIST.CVP.ACVTS.Libraries.Crypto.XWing;

public class XWingKEM : IXWING
{
    // =============================
    // XWing Draft-09 5.1
    // =============================
    private const int SkSeedBytes = 32; // decapsulation seed
    private const int SsBytes = 32; // shared secret

    // ML-KEM-768 fixed sizes 
    private const int MlKem768EkBytes = 1184;
    private const int MlKem768CtBytes = 1088;
    private const int MlKem768DkBytes = 2400;

    // ========================================
    // X25519 (fixed)
    // ========================================
    private const int X25519Bytes = 32;

    // ========================================
    // X-wing combined sizes
    // ========================================
    private const int XWingPkBytes = MlKem768EkBytes + X25519Bytes; // 1216
    private const int XWingCtBytes = MlKem768CtBytes + X25519Bytes; // 1120

    // X-Wing Combiner label
    private static readonly byte[] XWingLabel = new byte[] { 0x5c, 0x2e, 0x2f, 0x2f, 0x5e, 0x5c };

    // Dependencies
    // ==========================
    private readonly IMLKEM _mlkem;
    private readonly IXecdh _x25519; // IXecdh configured for Curve25519
    private readonly ISha _sha3_256;
    private readonly IShake _shake256;
    public XWingKEM(IMLKEM mlkem, IXecdhFactory xecdhFactory, IShaFactory shaFactory)
    {
        _mlkem = mlkem;

        _x25519 = xecdhFactory.GetXecdh(Curve.Curve25519);
        
        _sha3_256 = shaFactory.GetShaInstance(new HashFunction(ModeValues.SHA3, DigestSizes.d256));
           
        _shake256 = shaFactory.GetShakeInstance(new HashFunction(ModeValues.SHAKE, DigestSizes.d256));
    }
    
    /// ============================ 
    /// 5.2 expandDecapsulationKey(sk)
    /// ============================
    /// <summary>
    /// FIPS 203 / X-Wing draft order is KeyGen_internal(d, z)
    /// The local IMLKEM preservers the FIPS ordering at the call site
    /// </summary>
    private (byte[] pkM, byte[] skM) MlKemKeyGenInternal(byte[] d, byte[] z)
    {
        RequireLen(d, 32, nameof(d));
        RequireLen(z, 32, nameof(z));
        
        // IMLKEM.GenerateKey uses (z, d)
        return _mlkem.GenerateKey(z, d);
    }
    private (byte[] skM, byte[] skX, byte[] pkM, byte[] pkX) ExpandDecapsulation(byte[] sk)
    {
        RequireLen(sk, SkSeedBytes, nameof(sk));

        // expand = SHAKE256(sk, 96 bytes)
     //   byte[] expanded = Shake256(sk, 96);
         byte[] expanded = new byte[96];
         _shake256.Init();
         _shake256.Update(sk, sk.Length * 8);
         _shake256.Final(expanded, expanded.Length * 8);

        // d = expanded[0..32], z = expanded[32..64], skX = expanded[64..96]
        byte[] d = new byte[32];
        byte[] z = new byte[32];
        byte[] skX = new byte[32];

        Array.Copy(expanded, 0, d, 0, 32);
        Array.Copy(expanded, 32, z, 0, 32);
        Array.Copy(expanded, 64, skX, 0, 32);

        // Interface order is GenerateKey(z, d)
        var (pkM, skM) = _mlkem.GenerateKey(z, d);

        if (!_mlkem.EncapsulationKeyCheck(pkM))
            throw new CryptographicException("ML-KEM encapsulation key check failed.");
        if (!_mlkem.DecapsulationKeyCheck(skM))
            throw new CryptographicException("ML-KEM decapsulation key checked failed.");

        var kp = _x25519.DeriveKeyPair(new NIST.CVP.ACVTS.Libraries.Math.BitString(skX));
       
        byte[] pkX = kp.KeyPair.PublicKey.ToBytes();

        RequireLen(pkX, X25519Bytes, nameof(pkX));
        return (skM, skX, pkM, pkX);
    }

    // ======================================================
    // 5.2 GenerateKeyPair
    // Return: sk (32 bytes) and pk (1216 bytes = pkM || pkX)
    // =======================================================
  
   public (byte[] pk, byte[] sk) GenerateKeyPair(byte[] sk)
   { 
       RequireLen(sk, SkSeedBytes, nameof(sk)); 
       var (_, _, pkM, pkX) = ExpandDecapsulation(sk);
       var pk = pkM.Concatenate(pkX);
       return (pk, sk);
   }

    // ========================================================
    // 5.3 Combiner
    // ss = SHA3-256(ssm || ssx || ctX || pkX || XWingLabel)
    // =========================================================
   private byte[] Combiner(byte[] ssM, byte[] ssX, byte[] ctX, byte[] pkX)
    {
        RequireLen(ssM, SsBytes, nameof(ssM));
        RequireLen(ssX, SsBytes, nameof(ssX));
        RequireLen(ctX, SsBytes, nameof(ctX));
        RequireLen(pkX, SsBytes, nameof(pkX));

        byte[] output = new byte[SsBytes]; 
        _sha3_256.Init();
        _sha3_256.Update(ssM, ssM.Length * 8);
        _sha3_256.Update(ssX, ssX.Length * 8);
        _sha3_256.Update(ctX, ctX.Length * 8);
        _sha3_256.Update(pkX, pkX.Length * 8);
        _sha3_256.Update(XWingLabel, XWingLabel.Length * 8);
        _sha3_256.Final(output, output.Length * 8);

        return output;
  }
    private static (byte[] ctM, byte[] ctX) SplitCipherText(byte[] ct)
    {
        RequireLen(ct, XWingCtBytes, nameof(ct));

        byte[] ctM = new byte[MlKem768CtBytes];
        byte[] ctX = new byte[X25519Bytes];

        Array.Copy(ct, 0, ctM, 0, MlKem768CtBytes);
        Array.Copy(ct, MlKem768CtBytes, ctX, 0, X25519Bytes);
        return (ctM, ctX);

    }

    private static void RequireLen(byte[] v, int len, string name)
    {
        if (v == null) throw new ArgumentNullException(name);
        if (v.Length != len) throw new ArgumentException($"{name} must be {len} bytes.");
    }

    // =====================================================
    // 5.4 Encapsulate
    // =====================================================
 
   public (byte[] ss, byte[] ct) Encapsulate(byte[] pk, byte[] ekX, byte[] mlkemSeed)
    {

        byte[] pkM = new byte[MlKem768EkBytes];
        byte[] pkX = new byte[X25519Bytes];
        
        Array.Copy(pk, 0, pkM, 0, MlKem768EkBytes); 
        Array.Copy(pk, MlKem768EkBytes, pkX, 0, X25519Bytes);
        
        // Step 1: Compute ctX
        var xKeyPair = _x25519.DeriveKeyPair(new BitString(ekX));
        byte[] ctX = xKeyPair.KeyPair.PublicKey.ToBytes();
        
        // Step 2: Compute ssX
        byte[] ssX = _x25519.XECDH(new BitString(ekX), new BitString(pkX)).ToBytes();
        
        // Step 3: Perform ML-KEM encapsulation
        var (ssM, ctM) = _mlkem.Encapsulate(pkM, mlkemSeed);
        
        // Step 4: Build Ciphertext
         byte[] ct = ctM.Concatenate(ctX);    
         
         // Step 5: Combine
         byte[] ss = Combiner(ssM, ssX, ctX, pkX);  
         
           return (ss, ct); 
    }
   // ===========================================
    // Decapsulate 5.5
    // ============================================
    public byte[] Decapsulate(byte[] ct, byte[] sk)
    {
        RequireLen(sk, SkSeedBytes, nameof(sk));
        RequireLen(ct, XWingCtBytes, nameof(ct));
        
        var (ctM, ctX) = SplitCipherText(ct);
        
        RequireLen(ctM, MlKem768CtBytes, nameof(ctM));
        RequireLen(ctX, X25519Bytes, nameof(ctX));

        var (skM, skX,_, pkX) = ExpandDecapsulation(sk);
        
        var (ssM, implicitRejection) = _mlkem.Decapsulate(skM, ctM);
        
        byte[] ssX = _x25519
            .XECDH(new BitString(skX), new BitString(ctX))
            .ToBytes();
        
         RequireLen(pkX, X25519Bytes, nameof(pkX));
         
         return Combiner(ssM, ssX, ctX, pkX);


    }
}
