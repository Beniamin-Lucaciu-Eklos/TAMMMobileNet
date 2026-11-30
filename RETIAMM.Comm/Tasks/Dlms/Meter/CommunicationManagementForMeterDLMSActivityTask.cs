using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.WorkOrder;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Dlms;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Dlms.Layers;

namespace RETIAMM.Comm.Tasks.Dlms.Meter
{
    public class CommunicationManagementForMeterDLMSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public CommunicationManagementForMeterDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            bool enableSacCommunicationNeeded = valuesForWriting.SACCommunicationEnabled.IsValid && valuesForWriting.SACCommunicationEnabled.Value != device.SACCommunicationEnabled.Value;

            IDeviceOperation opeSacComm = PreparePendingOperation(DeviceOperationType.CAS_S, enableSacCommunicationNeeded);            

            bool wakeUpNeeded = valuesForWriting.AwakeningTime1.Value.PackTimeHHmm() != device.AwakeningTime1.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime2.Value.PackTimeHHmm() != device.AwakeningTime2.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime3.Value.PackTimeHHmm() != device.AwakeningTime3.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime4.Value.PackTimeHHmm() != device.AwakeningTime4.Value.PackTimeHHmm()
                || valuesForWriting.WakeUpDurationMinutes.Value != device.WakeUpDurationMinutes.Value;

            PreparePendingOperation(DeviceOperationType.CAL_S, wakeUpNeeded || (enableSacCommunicationNeeded && opeSacComm == null));


            PreparePendingOperation(DeviceOperationType.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            PreparePendingOperation(DeviceOperationType.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationType.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                                || valuesForWriting.Password.Value != device.Password.Value);            

            PreparePendingOperation(DeviceOperationType.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                                                || valuesForWriting.Port.Value != device.Port.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
