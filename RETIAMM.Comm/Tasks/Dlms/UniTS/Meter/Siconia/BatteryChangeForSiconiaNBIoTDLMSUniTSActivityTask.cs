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

namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.Siconia
{
    public class BatteryChangeForSiconiaNBIoTDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public BatteryChangeForSiconiaNBIoTDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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
                    case SequenceModelParam.SEQUENCE_ID_SICONIA_NBIoT_COMM_MODULE_BATTERY_CHANGE_START:
                        PerformBatteryChangeGrantAuthorization();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_SICONIA_NBIoT_COMM_MODULE_BATTERY_CHANGE_INITIALIZE:
                        PerformBatteryChangeInitialize();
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
            IDeviceValues values = Activity.ValuesForWriting;

            values.BatteryChangeSettings.SetValue(new BatteryChangeSettings());
            values.BatteryChangeSettings.Value.Add(Batteries.First, new BatteryInfo(true));

            PreparePendingOperation(DeviceOperationType.BTA_S, true);

            PerformPendingSequenceOperations();
        }

        private void PerformBatteryChangeInitialize()
        {
            IDeviceValues values = Activity.ValuesForWriting;
            int? deviceBatteryCapacity = Activity.Device.Battery1 != null && Activity.Device.Battery1.Value != null ? Activity.Device.Battery1.Value.InitialCapacity : null;

            values.BatteryChangeSettings.SetValue(new BatteryChangeSettings());
            values.BatteryChangeSettings.Value.Add(Batteries.Second, new BatteryInfo(deviceBatteryCapacity.HasValue ? deviceBatteryCapacity : Activity.Device.Model.SecondaryBatteryInitialCapacity, true));

            PreparePendingOperation(DeviceOperationType.BI1_S, true);

            PerformPendingSequenceOperations();
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}