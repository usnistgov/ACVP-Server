// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.SMAUG_T;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.SMAUG_T;
using Orleans;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;

public interface IOracleObserverSMAUGTEncapCaseGrain : IGrainWithGuidKey, IGrainObservable<SMAUGTEncapsulationResult>
{
    Task<bool> BeginWorkAsync(SMAUGTEncapsulationParameters param);
}
