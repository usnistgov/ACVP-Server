using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG.Enums;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.XOF;
using NIST.CVP.ACVTS.Libraries.Crypto.SHA.NativeFastSha;
using NIST.CVP.ACVTS.Libraries.Math;
using NIST.CVP.ACVTS.Tests.Core.TestCategoryAttributes;
using NUnit.Framework;

namespace NIST.CVP.ACVTS.Libraries.Crypto.DRBG.Tests;

[UnitTest, FastCryptoTest]
public class DrbgXofTests
{
    [TestCase(XofFunction.SHAKE_128, "000102030405060708", "", "", "0C66458A8AAB6495C4F9A8DD33D0960B")]
    [TestCase(XofFunction.SHAKE_128, "000102030405060708090A0B0C0D0E0F", "000102030405060708090A0B0C0D0E0F", "000102030405060708090A0B0C0D0E0F", "FC41C0B725314719145CD77DC7DE307D")]
    [TestCase(XofFunction.SHAKE_256, "000102030405060708090A0B0C0D0E0F", "000102030405060708090A0B0C0D0E0F", "000102030405060708090A0B0C0D0E0F", "A691F7683B1E096064138EBB2BF49DA5")]
    [TestCase(XofFunction.SHAKE_256, "000102030405060708", "", "", "1ad2cb763c716df0792cc0697d566a65b836be7d09127c6547fc3058aa24395229eace43df162c4f1aedbd3ff58ee64d93073d7f3dd2503cae044a872c9030d48eef5d530fb2dbec16395ab59adc9d017ee2ac7ce43dfd93a66cc1222664a0435251f9b5a4915408f88f168554c09dcec9d5d7a951c0060c0495cf7d27007e486d2ebcf8a3713db02b752a481ad3edc9a3808803c02775ccf5da568d8336e6909cd582fa70e9bf61ec97ccdddc4ee1649f1eb3fa97a7020a280119d045e92174521aac5f587c024745061771c52b0fa9ed5cd1466357b56a5c95d1a4df6162394147b14e917c501fc04842b6ea164c502912d01c399f79")]
    public void ShouldGenerateCorrectly(XofFunction xofFunction, string seedHex, string persoHex, string addHex, string resultHex)
    {
        var entropyInput = new BitString(seedHex);
        var personalizationString = new BitString(persoHex);
        var additionalInput = new BitString(addHex);
        var expectedResult = new BitString(resultHex);

        var xof = new XofFactory(new NativeShaFactory()).GetXof(xofFunction);
        var xofDrbg = new DrbgXof(xof);

        var status = xofDrbg.Instantiate(entropyInput, personalizationString);
        Assert.That(status, Is.EqualTo(DrbgStatus.Success));

        var result = xofDrbg.Generate(expectedResult.BitLength, additionalInput);

        Assert.Multiple(() =>
        {
            Assert.That(result.Success, Is.True);
            Assert.That(result.DrbgStatus, Is.EqualTo(DrbgStatus.Success));
            Assert.That(result.Bits.ToHex(), Is.EqualTo(expectedResult.ToHex()));
        });
    }

    [TestCase]
    public void ShouldNotReseedWhenNotInstantiated()
    {
        var xof = new XofFactory(new NativeShaFactory()).GetXof(XofFunction.SHAKE_128);
        var xofDrbg = new DrbgXof(xof);
        var status = xofDrbg.Reseed(BitString.Zero(), BitString.Zero());
        
        Assert.That(status, Is.EqualTo(DrbgStatus.Error));
    }

    [TestCase]
    public void ShouldNotGenerateWhenNotInstantiated()
    {
        var xof = new XofFactory(new NativeShaFactory()).GetXof(XofFunction.SHAKE_128);
        var xofDrbg = new DrbgXof(xof);
        var status = xofDrbg.Generate(256, BitString.Zero());
        
        Assert.Multiple(() =>
        {
            Assert.That(status.Success, Is.False);
            Assert.That(status.DrbgStatus, Is.EqualTo(DrbgStatus.Error));
        });
    }
}
