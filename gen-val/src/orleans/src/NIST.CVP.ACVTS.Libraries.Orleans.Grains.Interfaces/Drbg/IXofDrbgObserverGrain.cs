using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.DRBG;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes;
using Orleans;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Drbg
{
    public interface IXofDrbgObserverGrain : IGrainWithGuidKey, IGrainObservable<DrbgGrainResult>
    {
        Task<bool> BeginWorkAsync(DrbgParameters parameters);
        Task InitialSubscribe(IGrainObserver<DrbgGrainResult> observer);
        Task HeartbeatSubscribe(IGrainObserver<DrbgGrainResult> observer);
        Task Unsubscribe(IGrainObserver<DrbgGrainResult> observer);
    }
}
