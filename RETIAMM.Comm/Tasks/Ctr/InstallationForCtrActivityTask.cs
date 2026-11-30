using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System.Globalization;
using RETIAMM.Comm.Tasks.Ctr;
using RETIAMM.Comm.Ctr;
using RETIAMM.Comm.Ctr.Attributes;
using RETIAMM.Comm.Ctr.Methods;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Ctr.Layers;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class InstallationForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        public InstallationForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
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

                Adapter.ConnectTalker(Activity.Device.Model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries,
                                        Activity.Device.CommSessionData.CurrentBaudRate, Activity.Device.Model.StopBits);

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                        throw new TaskCanceledException();

                    PerformChangeDeviceStatus();
                }

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                ITask<Exception> sacCommunicationTest = DeviceActivityTaskFactory.CreateForCommunicationTestOrDefault(Activity, Adapter, false);
                if (sacCommunicationTest != null)
                {
                    IsProgressIndeterminate = true;
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                        throw new TaskCanceledException();

                    bool mustDelay = this.Activity.CurrentSequence.Any(x => x.IsExecuted);
                    ITaskResult<Exception> resSacCommunication = ExecuteNested(sacCommunicationTest);
                }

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

            PreparePendingOperation(DeviceOperationType.PDR_S, valuesForWriting.MeteringPointID.Value != device.MeteringPointID.Value);
            if (valuesForWriting.AssociatedMeterSerialNumber.IsValid)
                PreparePendingOperation(DeviceOperationType.SRC_S, valuesForWriting.AssociatedMeterSerialNumber.Value != device.AssociatedMeterSerialNumber.Value
                                        || valuesForWriting.AssociatedMeterSize.Value != device.AssociatedMeterSize.Value);

            PreparePendingOperation(DeviceOperationType.PIV_S, valuesForWriting.PulseWeightVM.Value != device.PulseWeightVM.Value);

            PreparePendingOperation(DeviceOperationType.DIS_S, valuesForWriting.Disco.Value != device.Disco.Value);
            PreparePendingOperation(DeviceOperationType.DST_S, true);

            PreparePendingOperation(DeviceOperationType.GAS_S, valuesForWriting.StartOfConventionalGasDay.Value.PackTimeHHmm() != device.StartOfConventionalGasDay.Value.PackTimeHHmm());

            valuesForWriting.SACCommunicationEnabled.SetValue(true);
            PreparePendingOperation(DeviceOperationType.CAL_S, true);

            bool IsICCIDNeeded = (valuesForWriting.ICCID.IsValid && valuesForWriting.ICCID.Value != device.ICCID.Value) || valuesForWriting.IsSimOnChip.IsValid;
            PreparePendingOperation(DeviceOperationType.ICC_S, IsICCIDNeeded);

            PreparePendingOperation(DeviceOperationType.TEL_S, valuesForWriting.SimTelephoneNumber.IsValid && valuesForWriting.SimTelephoneNumber.Value != device.SimTelephoneNumber.Value);

            PreparePendingOperation(DeviceOperationType.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            PreparePendingOperation(DeviceOperationType.APN_S, valuesForWriting.Apn.Value != device.Apn.Value
                                                                || valuesForWriting.Username.Value != device.Username.Value
                                                                || valuesForWriting.Password.Value != device.Password.Value);

            PreparePendingOperation(DeviceOperationType.RCR_S, valuesForWriting.Client1.Value != device.Client1.Value
                                                                || valuesForWriting.Client2.Value != device.Client2.Value);

            PreparePendingOperation(DeviceOperationType.RSD_A, true);
            PreparePendingOperation(DeviceOperationType.CLO_A, true);

            PreparePendingOperation(DeviceOperationType.DAN_S, valuesForWriting.CO2CTR.Value != device.CO2CTR.Value
                                                              || valuesForWriting.H2CTR.Value != device.H2CTR.Value
                                                              || valuesForWriting.PCSCTR.Value != device.PCSCTR.Value
                                                              || valuesForWriting.DGasCTR.Value != device.DGasCTR.Value);
        }

        private void PerformChangeDeviceStatus()
        {
            IDeviceValues valuesForReading = Activity.Device;

            IDeviceOperation opeReadStatus = CreateTemporarySequence().Add(DeviceOperationType.STA_G);
            PerformOperation(opeReadStatus);
                        
            if(opeReadStatus.Result!= DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadStatus.ResultDescription);

            DeviceOperationType changeStatusOpeType = DeviceOperationType.SCN_A;
            if (valuesForReading.Status.Value == DeviceStatus.Maintenance)
                changeStatusOpeType = DeviceOperationType.SMN_A;

            IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(changeStatusOpeType);
            OnProgressChanged(opeSetStatus.Description, 100);

            if (!valuesForReading.Status.IsValid || valuesForReading.Status.Value != DeviceStatus.Normal)
            {
                IDeviceValues valuesForWriting = Activity.ValuesForWriting;
                valuesForWriting.Status.SetValue(DeviceStatus.Normal);
                DeviceStatusMethod methDeviceStatus = new DeviceStatusMethod(Activity.Device);
                PerformOperation(opeSetStatus, methDeviceStatus);
            }
            else
            {
                opeSetStatus.SetResultAsNotNecessary();
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
