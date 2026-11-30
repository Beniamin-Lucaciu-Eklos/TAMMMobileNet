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
using RETIAMM.Comm.Ctr;
using RETIAMM.Comm.Ctr.Methods;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Ctr.Layers;

namespace RETIAMM.Comm.Tasks.Ctr
{
    public class BatteryChangeForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        public BatteryChangeForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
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

                IDevice device = Activity.Device;
                IDeviceModel model = device.Model;
                Adapter.ConnectTalker(model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries, device.CommSessionData.CurrentBaudRate, model.StopBits);

                switch (Activity.CurrentSequence.ID)
                {
                    case SequenceModelParam.SEQUENCE_DEFAULT:
                    case SequenceModelParam.SEQUENCE_ID_FIORENTINI_EXPLORER_MINI_EVCD_BATTERY_CHANGE_INITIALIZE:
                    case SequenceModelParam.SEQUENCE_ID_FIORENTINI_EXPLORER_MINI_MODEM_BATTERY_CHANGE_INITIALIZE:
                        PreparePendingOperation(DeviceOperationType.BTC_A, true);
                        PerformPendingSequenceOperations();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_PRIMARY_BATTERY_CHANGE_START:
                        PerformFiorentiniHMPrimaryBatteryChangeStart();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_PRIMARY_BATTERY_CHANGE_INITIALIZE:
                        PerformFiorentiniHMPrimaryBatteryChangeInitialize();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_COMM_MODULE_BATTERY_CHANGE_START:
                        PerformFiorentiniHMCommModuleBatteryChangeStart();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_COMM_MODULE_BATTERY_CHANGE_INITIALIZE:
                        PerformFiorentiniHMCommModuleBatteryChangeInitialize();
                        break;

                    default:
                        throw new InvalidOperationException();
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

        private void PerformFiorentiniHMPrimaryBatteryChangeStart()
        {
            IDeviceOperation opeSetStatus = PerformChangeDeviceStatusToMaintenanceOperationIfNeeded(false);
            if (opeSetStatus == null || opeSetStatus.Result == DeviceOperationResult.Successful)
            {
                DisconnectTalker();
                WaitWithProgress(45, Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(DeviceOperationType.HMS_A));
                ConnectTalker();
                IDeviceOperation opeChangeBattery = PreparePendingOperation(DeviceOperationType.HMS_A, true);
                PerformPendingSequenceOperations();
            }
        }

        private void PerformFiorentiniHMPrimaryBatteryChangeInitialize()
        {
            PreparePendingOperation(DeviceOperationType.BTC_A, true);
            PerformPendingSequenceOperations();
        }

        private void PerformFiorentiniHMCommModuleBatteryChangeStart()
        {
            PerformChangeDeviceStatusToMaintenanceOperationIfNeeded(false);
        }

        private void PerformFiorentiniHMCommModuleBatteryChangeInitialize()
        {
            IDeviceOperation opeChangeBattery = PreparePendingOperation(DeviceOperationType.BTC_A, true);
            try
            {
                PerformPendingSequenceOperations();
                if (opeChangeBattery.Result == DeviceOperationResult.Successful)
                {
                    IDeviceOperation opeGetStatus = PerformReadDeviceStatusOperation(true);
                    if (opeGetStatus.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(opeGetStatus.ResultDescription);

                    IDeviceOperation opeSetStatus = PerformChangeDeviceStatusToNormalOperationIfNeeded(false);
                    if (opeSetStatus != null && opeSetStatus.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(opeSetStatus.ResultDescription);
                }
            }
            catch (Exception ex)
            {
                opeChangeBattery.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
            }
        }

        private IDeviceOperation PerformReadDeviceStatusOperation(bool useTemporarySequence)
        {
            IDeviceOperation opeGetStatus = null;

            if (useTemporarySequence)
            {
                opeGetStatus = CreateTemporarySequence().Add(DeviceOperationType.STA_G);
                OnProgressChanged(opeGetStatus.Description, 100);
                PerformOperation(opeGetStatus);
            }
            else
            {
                opeGetStatus = PreparePendingOperation(DeviceOperationType.STA_G, true);
                OnProgressChanged(opeGetStatus.Description, 100);
                PerformPendingSequenceOperations();
            }

            return opeGetStatus;
        }

        private IDeviceOperation PerformChangeDeviceStatusToMaintenanceOperationIfNeeded(bool useTemporarySequence)
        {
            IDeviceOperation opeSetStatus = null;
            IDeviceValues valuesForReading = Activity.Device;

            if (!valuesForReading.Status.IsValid || valuesForReading.Status.Value != DeviceStatus.Maintenance)
            {
                IDeviceSequence workingSequence = useTemporarySequence ? CreateTemporarySequence() : Activity.CurrentSequence;

                if (valuesForReading.Status.Value == DeviceStatus.Normal)
                    opeSetStatus = workingSequence.Add(DeviceOperationType.SNM_A);
                else if (valuesForReading.Status.Value == DeviceStatus.NotConfigured)
                    opeSetStatus = workingSequence.Add(DeviceOperationType.SCM_A);
                else
                    throw new InvalidOperationException("Unable to change actual device status");

                OnProgressChanged(opeSetStatus.Description, 100);

                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Maintenance);
                DeviceStatusMethod methDeviceStatus = new DeviceStatusMethod(Activity.Device);
                PerformOperation(opeSetStatus, methDeviceStatus);
            }

            return opeSetStatus;
        }

        private IDeviceOperation PerformChangeDeviceStatusToNormalOperationIfNeeded(bool useTemporarySequence)
        {
            IDeviceOperation opeSetStatus = null;
            IDeviceValues valuesForReading = Activity.Device;

            if (!valuesForReading.Status.IsValid || valuesForReading.Status.Value != DeviceStatus.Normal)
            {
                IDeviceSequence workingSequence = useTemporarySequence ? CreateTemporarySequence() : Activity.CurrentSequence;

                if (valuesForReading.Status.Value == DeviceStatus.NotConfigured)
                    opeSetStatus = workingSequence.Add(DeviceOperationType.SCN_A);
                else if (valuesForReading.Status.Value == DeviceStatus.Maintenance)
                    opeSetStatus = workingSequence.Add(DeviceOperationType.SMN_A);
                else
                    throw new InvalidOperationException("Unable to change actual device status");

                OnProgressChanged(opeSetStatus.Description, 100);

                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
                DeviceStatusMethod methDeviceStatus = new DeviceStatusMethod(Activity.Device);
                PerformOperation(opeSetStatus, methDeviceStatus);
            }

            return opeSetStatus;
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
