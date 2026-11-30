using RETIAMM.Comm.Dlms;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.WorkOrder;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.Dlms.LLSCP.ItronRF1sVG
{
    public class BatteryChangeForItronRF1sVGDLMSLLSCPActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public BatteryChangeForItronRF1sVGDLMSLLSCPActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                PerformBatteryChangeInitialize();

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

        private void PerformBatteryChangeInitialize()
        {
            BatteryChangeSettings btcSett = Activity.ValuesForWriting.BatteryChangeSettings.Value;

            if (btcSett.ContainsKey(Batteries.First) && btcSett[Batteries.First].IsToBeInitialized)
                PreparePendingOperation(DeviceOperationType.BC0_A, true);

            if (btcSett.ContainsKey(Batteries.Second) && btcSett[Batteries.Second].IsToBeInitialized)
                PreparePendingOperation(DeviceOperationType.BC1_A, true);

            PerformPendingSequenceOperations();
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}