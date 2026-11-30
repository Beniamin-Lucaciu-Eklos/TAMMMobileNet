using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Tasks.Dlms;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.Meter
{
    public class ResetDiagnosticsForMeterDLMSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        private const uint ResetTimeoutMsecs = 30000;
        private const int ResetRetry = 3;

        public ResetDiagnosticsForMeterDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalkerWithIdentity(false, null);

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            //reset
            if (valuesForWriting.IsDiagnosticsToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.RSD_A, true);

            if (valuesForWriting.IsMetrologicalLogToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.RLM_A, true);

            if (valuesForWriting.IsEventLogToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.RLE_A, true);

            //Rilettura
            if (valuesForWriting.IsMetrologicalLogToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.LBM_G, true);

            PreparePendingOperation(DeviceOperationType.LBE_G, true);
            PreparePendingOperation(DeviceOperationType.DCO_G, true);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}