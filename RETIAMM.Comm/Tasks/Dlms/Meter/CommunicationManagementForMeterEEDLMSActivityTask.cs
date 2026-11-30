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
    public class CommunicationManagementForMeterEEDLMSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public CommunicationManagementForMeterEEDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            
            PreparePendingOperation(DeviceOperationType.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            PreparePendingOperation(DeviceOperationType.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationType.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                                || valuesForWriting.Password.Value != device.Password.Value);

            PreparePendingOperation(DeviceOperationType.SMO_S, valuesForWriting.ModemStatus.IsValid && (valuesForWriting.ModemStatus.Value != device.ModemStatus.Value));

            bool sacOpeNeeded = (valuesForWriting.IPAddress.IsValid && valuesForWriting.IPAddress.Value != device.IPAddress.Value)
                               || (valuesForWriting.Port.IsValid && valuesForWriting.Port.Value != device.Port.Value);

            PreparePendingOperation(DeviceOperationType.SAC_S, sacOpeNeeded);

            bool isINROpeNeeded = (valuesForWriting.InternalIPAddress.IsValid && valuesForWriting.InternalIPAddress.Value != device.InternalIPAddress.Value)
                                                || (valuesForWriting.InternalPort.IsValid && valuesForWriting.InternalPort.Value != device.InternalPort.Value);
            PreparePendingOperation(DeviceOperationType.INR_S, isINROpeNeeded);

            bool wakeUpOpeNeeded = (valuesForWriting.PushFrequency1.IsValid && valuesForWriting.PushFrequency1.Value != device.PushFrequency1.Value)
                                    || (valuesForWriting.PushFrequency2.IsValid && valuesForWriting.PushFrequency2.Value != device.PushFrequency2.Value);
            PreparePendingOperation(DeviceOperationType.CAL_S, wakeUpOpeNeeded);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
