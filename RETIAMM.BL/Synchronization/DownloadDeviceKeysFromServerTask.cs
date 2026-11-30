using RETIAMM.BL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.BL.Devices;
using RETIAMM.BL.Security;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Services;
using RETIAMM.Common.Security;
using CommResources = RETIAMM.Resources.Comm.Resources;
using BLResources = RETIAMM.Resources.BL.Resources;
using RETIAMM.Contracts.Security;

namespace RETIAMM.BL.Synchronization
{
    public class DownloadDeviceKeysFromServerTask : TaskBase<MDMSecurityKeys>
    {
        private IAMMServiceProxy _svcAMM;
        private IDeviceIdentity _identity;

        public DownloadDeviceKeysFromServerTask(IAMMServiceProxy svcAMM, IDeviceIdentity identity)
        {
            _svcAMM = svcAMM;
            _identity = identity;
        }

        protected override void OnStartTask(IAsyncResult<MDMSecurityKeys> asyncResult)
        {
            try
            {
                if (!CanPerform(CommResources.DownloadingDeviceKeys, 10))
                    throw new TaskCanceledException();

                var outcome = SynchronizationHelper.DownloadDeviceKeys(_svcAMM, _identity);
                if (outcome.Outcome == DataOutcomes.Success)
                {
                    if (outcome.Result.WSKeys == null)
                        throw new InvalidOperationException(BLResources.NoDeviceKeyObtained);
                }
                else
                {
                    if (outcome.Exception != null)
                        throw outcome.Exception;
                    else
                    throw new InvalidOperationException(BLResources.NoDeviceKeyObtained);
                }

                asyncResult.SetAsCompleted(outcome.Result, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override MDMSecurityKeys DefaultResult { get { return null; } }
    }
}
