using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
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
    public class ValveStateManagementForMeterEEDLMSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public ValveStateManagementForMeterEEDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                Adapter.ConnectTalkerWithIdentity(true, null);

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

            // //La gestione dello stato della fornitura è gestita dalla UI con un solo controllo ma in realtà le operazioni associate sono 2 e sono mutuamente esclusive
            // //cioè chiusura fornitura
            // //Abilitazione alla riapertura della fornitura
            if (valuesForWriting.ValveOutputState.IsValid && valuesForWriting.ValveOutputState.Value)
            {
                // E' stato impostato di aprire la fornitura
                PreparePendingOperation(DeviceOperationType.OSP_A, device.ValveOutputState.IsValid && !device.ValveOutputState.Value);
                PreparePendingOperation(DeviceOperationType.SPC_S, device.ValveOutputState.IsValid && !device.ValveOutputState.Value);
            }
            else if (valuesForWriting.ValveOutputState.IsValid && !valuesForWriting.ValveOutputState.Value)
            {
                // Chiusura valvola
                PreparePendingOperation(DeviceOperationType.CSP_A, true);
                PreparePendingOperation(DeviceOperationType.SPC_S, true);
                // Da normativa vanno letti nuovamente i totalizzatori, operazione eseguita in caso di modalità integrazione con WFA
                // PreparePendingOperation(DeviceOperationType.TVA_G, true);
                // PreparePendingOperation(DeviceOperationType.TVB_G, true);
                // PreparePendingOperation(DeviceOperationType.TVM_G, true);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
