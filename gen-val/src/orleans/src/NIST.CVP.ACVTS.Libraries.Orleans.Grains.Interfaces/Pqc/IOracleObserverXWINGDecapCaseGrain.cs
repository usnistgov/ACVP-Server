using System.Threading.Tasks;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ParameterTypes.X_WING;
using NIST.CVP.ACVTS.Libraries.Oracle.Abstractions.ResultTypes.X_WING;
using Orleans;

namespace NIST.CVP.ACVTS.Libraries.Orleans.Grains.Interfaces.Pqc;

public interface IOracleObserverXWINGDecapCaseGrain : IGrainWithGuidKey, IGrainObservable<XWINGDecapsulationResult> 
{
    Task<bool> BeginWorkAsync(XWINGDecapsulationParameters param);
}
