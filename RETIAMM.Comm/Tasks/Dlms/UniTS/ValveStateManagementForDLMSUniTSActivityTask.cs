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
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class ValveStateManagementForDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public ValveStateManagementForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            // //La gestione dello stato della valvola è gestita dalla UI con un solo controllo ma in realtà le operazioni associate sono 2 e sono mutuamente esclusive
            // //cioè chiusura valvola
            // //Abilitazione alla riapertura della valvola
            if (valuesForWriting.ValveOutputState.IsValid && valuesForWriting.ValveOutputState.Value)
            {
                // E' stato impostato di aprire la valvola
                // che in realtà attiva il comando di riapertura valvola
                PreparePendingOperation(DeviceOperationType.CVL_A, device.ValveOutputState.IsValid && !device.ValveOutputState.Value);
                PreparePendingOperation(DeviceOperationType.CSV_S, device.ValveOutputState.IsValid && !device.ValveOutputState.Value);
            }
            else if (valuesForWriting.ValveOutputState.IsValid && !valuesForWriting.ValveOutputState.Value)
            {
                // Chiusura valvola
                PreparePendingOperation(DeviceOperationType.SVL_A, true);
                PreparePendingOperation(DeviceOperationType.CSV_S, true);
                // Da normativa vanno letti nuovamente i totalizzatori, operazione eseguita in caso di modalità integrazione con WFA
                // PreparePendingOperation(DeviceOperationType.TVA_G, true);
                // PreparePendingOperation(DeviceOperationType.TVB_G, true);
                // PreparePendingOperation(DeviceOperationType.TVM_G, true);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
