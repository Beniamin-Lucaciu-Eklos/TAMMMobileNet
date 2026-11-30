using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Methods.UniTS.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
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
    public class InstallationForMeterDLMSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public InstallationForMeterDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                        throw new TaskCanceledException();

                    PerformChangeDeviceStatusOperation();
                }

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

            PreparePendingOperation(DeviceOperationType.RSD_A, true);
            //skipped at this moment: PreparePendingOperation(DeviceOperationType.RLM_A, true);

            PreparePendingOperation(DeviceOperationType.PDR_S, valuesForWriting.MeteringPointID.Value != device.MeteringPointID.Value);
            PreparePendingOperation(DeviceOperationType.TZO_S, valuesForWriting.TimeZone.Value != device.TimeZone.Value);
            PreparePendingOperation(DeviceOperationType.DST_S, true);
            if (valuesForWriting.TimeZone.Value != null && valuesForWriting.TimeZone.Value.SupportsDLSBeginEndSettings())
            {
                IDeviceOperation opeDSS = PreparePendingOperation(DeviceOperationType.DSS_S, true);
                if (opeDSS != null)
                    opeDSS.IsCritical = false;
            }


            IDeviceOperation opeClock = PreparePendingOperation(DeviceOperationType.CLO_S, true);
            if(opeClock!=null)
                opeClock.IsCritical = device.Status.Value == DeviceStatus.NotConfigured;

            PreparePendingOperation(DeviceOperationType.GAS_S, valuesForWriting.StartOfConventionalGasDay.Value.PackTimeHHmm() != device.StartOfConventionalGasDay.Value.PackTimeHHmm());

            valuesForWriting.SACCommunicationEnabled.SetValue(true);
            IDeviceOperation opeSacComm = PreparePendingOperation(DeviceOperationType.CAS_S, true);

            bool wakeUpNeeded = valuesForWriting.AwakeningTime1.Value.PackTimeHHmm() != device.AwakeningTime1.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime2.Value.PackTimeHHmm() != device.AwakeningTime2.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime3.Value.PackTimeHHmm() != device.AwakeningTime3.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime4.Value.PackTimeHHmm() != device.AwakeningTime4.Value.PackTimeHHmm()
                || valuesForWriting.WakeUpDurationMinutes.Value != device.WakeUpDurationMinutes.Value;

            PreparePendingOperation(DeviceOperationType.CAL_S, wakeUpNeeded || opeSacComm == null);

            PreparePendingOperation(DeviceOperationType.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                                                || valuesForWriting.Port.Value != device.Port.Value);

            PreparePendingOperation(DeviceOperationType.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationType.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                               || valuesForWriting.Password.Value != device.Password.Value);

            PreparePendingOperation(DeviceOperationType.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            IDeviceOperation opeDiag = PreparePendingOperation(DeviceOperationType.DCO_G, true);
            opeDiag.IsCritical = false;
        }

        private void PerformChangeDeviceStatusOperation()
        {
            IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationType.SCN_A);

            OnProgressChanged(opeSetStatus.Description, 100);

            if (Activity.Device.Status.Value != DeviceStatus.Normal)
            {
                //Adapter.ConnectTalkerWithIdentity();

                try
                {
                    Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
                    DeviceStatusForUniTSMethod methDeviceStatus = new DeviceStatusForUniTSMethod(Activity.Device);
                    PerformOperation(opeSetStatus, methDeviceStatus);
                }
                finally
                {
                    //Adapter.DisconnectTalker();
                }
            }
            else
            {
                opeSetStatus.SetResultAsNotNecessary();
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}