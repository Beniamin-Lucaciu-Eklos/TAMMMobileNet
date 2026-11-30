using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Meter
{
    public class BatteryChangeForMeterDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public BatteryChangeForMeterDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                switch (Activity.CurrentSequence.ID)
                {
                    case SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_GRANT_AUTH:
                        PerformBatteryChangeGrantAuthorization();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_INITIALIZE_AND_REVOKE_AUTH:
                        PerformBatteryChangeInitializeAndRevokeAuthorization();
                        break;

                    default:
                        throw new InvalidOperationException();
                }

                if (RETIAMMDebug.DEBUG_COMM_DEMO)
                    DLMSDemoValuesStore.Instance.AcknowledgeWriting(Activity.ValuesForWriting);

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

        private void PerformBatteryChangeGrantAuthorization()
        {
            BatteryChangeSettings settings = Activity.ValuesForWriting.BatteryChangeSettings.Value;

            PreparePendingOperation(DeviceOperationType.BTA_S, true);

            if (settings.ContainsKey(Batteries.First))
                PreparePendingOperation(DeviceOperationType.BI0_S, true);

            if (settings.ContainsKey(Batteries.Second))
                PreparePendingOperation(DeviceOperationType.BI1_S, true);

            PerformPendingSequenceOperations();
        }

        private void PerformBatteryChangeInitializeAndRevokeAuthorization()
        {
            PreparePendingOperation(DeviceOperationType.BCR_A, true);

            PerformPendingSequenceOperations();
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}