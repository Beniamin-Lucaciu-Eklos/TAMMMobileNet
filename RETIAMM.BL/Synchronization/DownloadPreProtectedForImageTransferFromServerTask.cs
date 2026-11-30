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
using CommResources = RETIAMM.Resources.Comm.Resources;
using BLResources = RETIAMM.Resources.BL.Resources;

namespace RETIAMM.BL.Synchronization
{
    public class DownloadPreProtectedForImageTransferFromServerTask : TaskBase<List<PreProtectedInfo>>
    {
        private IAMMServiceProxy _svcAMM;
        private IDeviceIdentity _identity;
        private string _fileName;

        public DownloadPreProtectedForImageTransferFromServerTask(IAMMServiceProxy svcAMM, IDeviceIdentity identity, string fileName)
        {
            _svcAMM = svcAMM;
            _identity = identity;
            _fileName = fileName;
        }

        protected override void OnStartTask(IAsyncResult<List<PreProtectedInfo>> asyncResult)
        {
            try
            {
                if (!CanPerform(CommResources.StartCommunication, 10))
                    throw new TaskCanceledException();

                SynchronizationHelper.UploadOfflineManagementFrameCounter(_svcAMM, _identity);
                var outcome = SynchronizationHelper.DownloadPreProtectedForEnableImageTransfer(_svcAMM, _identity, _fileName);
                if (outcome.Outcome != DataOutcomes.Success)
                {
                    throw new InvalidOperationException(BLResources.DeviceFirmwareNotReceived);
                }

                asyncResult.SetAsCompleted(outcome.Result, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override List<PreProtectedInfo> DefaultResult { get { return null; } }
    }
}