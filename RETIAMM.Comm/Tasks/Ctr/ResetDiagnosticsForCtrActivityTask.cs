using RETIAMM.Comm.Ctr;
using RETIAMM.Comm.Ctr.Layers;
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

namespace RETIAMM.Comm.Tasks.Ctr
{
    public class ResetDiagnosticsForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        private const uint ResetTimeoutMsecs = 30000;
        private const int ResetRetry = 3;

        public ResetDiagnosticsForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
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

                Adapter.ConnectTalker(Activity.Device.Model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries, Activity.Device.CommSessionData.CurrentBaudRate, Activity.Device.Model.StopBits);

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
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<CtrSettings>());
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

            if (valuesForWriting.IsNotEnrolledListToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.RNE_A, true);

            if (valuesForWriting.IsEnrolledListToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.RED_A, true);

            if (valuesForWriting.IsWhiteListToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.RWH_A, true);

            if (valuesForWriting.IsBlackListToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.RBL_A, true);

            //Rilettura
            if (valuesForWriting.IsMetrologicalLogToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.LBM_G, true);

            if (valuesForWriting.IsNotEnrolledListToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.NED_G, true);

            if (valuesForWriting.IsEnrolledListToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.EDL_G, true);

            if (valuesForWriting.IsWhiteListToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.WHL_G, true);

            if (valuesForWriting.IsBlackListToBeReset.Value)
                PreparePendingOperation(DeviceOperationType.BLL_G, true);

            PreparePendingOperation(DeviceOperationType.LBE_G, true);
            PreparePendingOperation(DeviceOperationType.DCO_G, true);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}