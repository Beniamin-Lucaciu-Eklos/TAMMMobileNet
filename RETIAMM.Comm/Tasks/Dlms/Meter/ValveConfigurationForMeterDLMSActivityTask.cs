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
    public class ValveConfigurationForMeterDLMSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public ValveConfigurationForMeterDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            PreparePendingOperation(DeviceOperationType.PGV_S, valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value != device.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value != device.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.Value != device.ValveMustBeClosedWhenCriticalBatteryLevel.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value != device.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenTooLongBatteryChange.Value != device.ValveMustBeClosedWhenTooLongBatteryChange.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.Value != device.ValveMustBeClosedWhenMeasuringSystemFault.Value
                                                                || valuesForWriting.ValveCannotBeClosedOnSpecialDays.Value != device.ValveCannotBeClosedOnSpecialDays.Value
                                                                || valuesForWriting.ValvePINNeededForOpening.Value != device.ValvePINNeededForOpening.Value
                                                                || valuesForWriting.ValveMandatoryTestOnLossInOpening.Value != device.ValveMandatoryTestOnLossInOpening.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenTamperingEvent.Value != device.ValveMustBeClosedWhenTamperingEvent.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenOverflowEvent.Value != device.ValveMustBeClosedWhenOverflowEvent.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenBackflowEvent.Value != device.ValveMustBeClosedWhenBackflowEvent.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.Value != device.ValveMustBeClosedWhenBatteryLowEvent.Value);

            PreparePendingOperation(DeviceOperationType.SGC_S, valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value
                                                                && valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value != device.ValveNumberOfDaysWithoutCommsThreshold.Value);

            PreparePendingOperation(DeviceOperationType.VEP_S, valuesForWriting.ValvePINNeededForOpening.Value);
            PreparePendingOperation(DeviceOperationType.LTP_S, valuesForWriting.LeakageTestDuration.Value != device.LeakageTestDuration.Value
                                                             || valuesForWriting.LeakageGasFlow.Value != device.LeakageGasFlow.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
