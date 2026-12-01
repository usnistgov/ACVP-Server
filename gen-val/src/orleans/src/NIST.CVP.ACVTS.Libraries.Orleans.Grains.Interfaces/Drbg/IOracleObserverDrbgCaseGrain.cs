using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes;
using Orleans;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Drbg
{
    public interface IOracleObserverDrbgCaseGrain : IGrainWithGuidKey, IGrainObservable<DrbgGrainResult>
    {
        Task<bool> BeginWorkAsync(DrbgParameters param);
    }
}
