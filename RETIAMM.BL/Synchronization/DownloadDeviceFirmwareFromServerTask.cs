using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.BL.Devices;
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
    public class DownloadDeviceFirmwareFromServerTask : TaskBase<FirmwareVersion>
    {
        private IAMMServiceProxy _svcAMM;
        private DeviceModelNames _modelName;
        private string _fileName;

        public DownloadDeviceFirmwareFromServerTask(IAMMServiceProxy svcAMM, DeviceModelNames modelName, string fileName)
        {
            _svcAMM = svcAMM;
            _modelName = modelName;
            _fileName = fileName;
        }

        protected override void OnStartTask(IAsyncResult<FirmwareVersion> asyncResult)
        {
            try
            {
                if (!CanPerform(CommResources.StartCommunication, 10))
                    throw new TaskCanceledException();

                var outcome = SynchronizationHelper.DownloadAndSaveToStoreFirmwareVersionItem(_svcAMM, _modelName, _fileName);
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

        protected override FirmwareVersion DefaultResult { get { return null; } }
    }
}
