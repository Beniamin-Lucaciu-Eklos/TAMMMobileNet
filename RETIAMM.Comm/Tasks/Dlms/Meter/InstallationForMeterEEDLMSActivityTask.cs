using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Methods.UniTS.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.Meter
{
    public class InstallationForMeterEEDLMSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public InstallationForMeterEEDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            PreparePendingOperation(DeviceOperationType.MPI_S, valuesForWriting.MeteringPointID.Value != device.MeteringPointID.Value);
            IDeviceOperation opeClock = PreparePendingOperation(DeviceOperationType.CLO_S, true);
            PreparePendingOperation(DeviceOperationType.TZO_S, valuesForWriting.TimeZone.Value != device.TimeZone.Value);
            PreparePendingOperation(DeviceOperationType.DST_S, true);
            if (valuesForWriting.TimeZone.Value != null && valuesForWriting.TimeZone.Value.SupportsDLSBeginEndSettings())
            {
                IDeviceOperation opeDSS = PreparePendingOperation(DeviceOperationType.DSS_S, true);
                if (opeDSS != null)
                    opeDSS.IsCritical = false;
            }

            valuesForWriting.ModemStatus.SetValue(ModemStatus.On);
            PreparePendingOperation(DeviceOperationType.SMO_S, valuesForWriting.ModemStatus.IsValid && (valuesForWriting.ModemStatus.Value != device.ModemStatus.Value));

            PreparePendingOperation(DeviceOperationType.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);
            PreparePendingOperation(DeviceOperationType.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationType.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                               || valuesForWriting.Password.Value != device.Password.Value);


            bool sacOpeNeeded = (valuesForWriting.IPAddress.IsValid && valuesForWriting.IPAddress.Value != device.IPAddress.Value)
                               || (valuesForWriting.Port.IsValid && valuesForWriting.Port.Value != device.Port.Value);

            PreparePendingOperation(DeviceOperationType.SAC_S, sacOpeNeeded);

            bool isINROpeNeeded = (valuesForWriting.InternalIPAddress.IsValid && valuesForWriting.InternalIPAddress.Value != device.InternalIPAddress.Value)
                                    || (valuesForWriting.InternalPort.IsValid && valuesForWriting.InternalPort.Value != device.InternalPort.Value);
            PreparePendingOperation(DeviceOperationType.INR_S, isINROpeNeeded);

            bool wakeUpOpeNeeded = (valuesForWriting.PushFrequency1.IsValid && valuesForWriting.PushFrequency1.Value != device.PushFrequency1.Value)
                                    || (valuesForWriting.PushFrequency2.IsValid && valuesForWriting.PushFrequency2.Value != device.PushFrequency2.Value);
            PreparePendingOperation(DeviceOperationType.CAL_S, wakeUpOpeNeeded);

            PreparePendingOperation(DeviceOperationType.LPS_S, valuesForWriting.TraceLoadProfilePeriod.IsValid && valuesForWriting.TraceLoadProfilePeriod.Value != device.TraceLoadProfilePeriod.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}