using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Devices;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Device.Communication;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using RETIAMM.MVVM.Views;
using RETIAMM.Contracts;
using RETIAMM.WorkOrder;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class DiagnosticsResetForMeterViewModel : DeviceActivityWriteBaseViewModel
    {
        public DeviceValueInfo<DeviceStatus> DeviceStatus { get; set; }
        public DeviceValueInfo<bool> NoCurrentDiagnosticsIssues { get; set; }
        public DeviceValueInfo<bool> ClockSynchronizationFailed { get; set; }
        public DeviceValueInfo<bool> MetrologicalEventLogComplete { get; set; }
        public DeviceValueInfo<bool> MetrologicalEventLogEqualOrMoreThan90Percent { get; set; }
        public DeviceValueInfo<bool> MeasurementAlgorithmInError { get; set; }
        public DeviceValueInfo<bool> GenericFailureOrSevereSoftwareError { get; set; }
        public DeviceValueInfo<bool> OverOrReverseFlow { get; set; }
        public DeviceValueInfo<bool> MemoryError { get; set; }
        public DeviceValueInfo<bool> BatteryLevelLessThan10Percent { get; set; }
        public DeviceValueInfo<bool> BatteryLevelCritical { get; set; }
        public DeviceValueInfo<bool> TamperingDetected { get; set; }
        public DeviceValueInfo<bool> ValveError { get; set; }
        public RETIAMMValueInfo<bool> IsDiagnosticsToBeReset { get; set; }
        public RETIAMMValueInfo<bool> IsMetrologicalLogToBeReset { get; set; }
        public RETIAMMValueInfo<bool> IsEventLogToBeReset { get; set; }
        public RETIAMMValueInfo<bool> IsNotEnrolledListToBeReset { get; set; }
        public RETIAMMValueInfo<bool> IsEnrolledListToBeReset { get; set; }
        public RETIAMMValueInfo<bool> IsWhiteListToBeReset { get; set; }

        public DiagnosticsResetForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.ResetCurrentDiagnostics, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            DeviceStatus = new DeviceValueInfo<DeviceStatus>(this, "DeviceStatus", vi => new DeviceStatusBehavior(vi));

            ClockSynchronizationFailed = new DeviceValueInfo<bool>(this, "ClockSynchronizationFailed", vi => new CurrentDiagnosticsFlagBehavior(vi));

            MetrologicalEventLogComplete = new DeviceValueInfo<bool>(this, "MetrologicalEventLogComplete", vi => new CurrentDiagnosticsFlagBehavior(vi));

            MetrologicalEventLogEqualOrMoreThan90Percent = new DeviceValueInfo<bool>(this, "MetrologicalEventLogEqualOrMoreThan90Percent", vi => new CurrentDiagnosticsFlagBehavior(vi));

            MeasurementAlgorithmInError = new DeviceValueInfo<bool>(this, "MeasurementAlgorithmInError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            GenericFailureOrSevereSoftwareError = new DeviceValueInfo<bool>(this, "GenericFailureOrSevereSoftwareError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            OverOrReverseFlow = new DeviceValueInfo<bool>(this, "OverOrReverseFlow", vi => new CurrentDiagnosticsFlagBehavior(vi));

            MemoryError = new DeviceValueInfo<bool>(this, "MemoryError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            BatteryLevelCritical = new DeviceValueInfo<bool>(this, "BatteryLevelCritical", vi => new CurrentDiagnosticsFlagBehavior(vi));

            BatteryLevelLessThan10Percent = new DeviceValueInfo<bool>(this, "BatteryLevelLessThan10Percent", vi => new CurrentDiagnosticsFlagBehavior(vi));

            TamperingDetected = new DeviceValueInfo<bool>(this, "TamperingDetected", vi => new CurrentDiagnosticsFlagBehavior(vi));

            ValveError = new DeviceValueInfo<bool>(this, "ValveError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            IsDiagnosticsToBeReset = new RETIAMMValueInfo<bool>(this, "IsDiagnosticsToBeReset");
            IsDiagnosticsToBeReset.ValidationEnabled = false;

            IsMetrologicalLogToBeReset = new RETIAMMValueInfo<bool>(this, "IsMetrologicalLogToBeReset");
            IsMetrologicalLogToBeReset.ValidationEnabled = false;

            IsEventLogToBeReset = new RETIAMMValueInfo<bool>(this, "IsEventLogToBeReset");
            IsEventLogToBeReset.ValidationEnabled = false;

            IsNotEnrolledListToBeReset = new RETIAMMValueInfo<bool>(this, "IsNotEnrolledListToBeReset");
            IsNotEnrolledListToBeReset.ValidationEnabled = false;

            IsEnrolledListToBeReset = new RETIAMMValueInfo<bool>(this, "IsEnrolledListToBeReset");
            IsEnrolledListToBeReset.ValidationEnabled = false;

            IsWhiteListToBeReset = new RETIAMMValueInfo<bool>(this, "IsWhiteListToBeReset");
            IsWhiteListToBeReset.ValidationEnabled = false;

            NoCurrentDiagnosticsIssues = new DeviceValueInfo<bool>(this, "NoCurrentDiagnosticsIssues", vi => new CurrentDiagnosticsIssuePresenceBehavior(vi));

            HeaderTitle = ResourcesHelper.FindResourceString("ResetCurrentDiagnostics");
            HeaderIcon = ResourcesHelper.ImageHeaderResetDiagnostics;
        }

        protected override void Bind()
        {
            base.Bind();

            HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);

            DeviceStatus.GetValuesFrom(WorkOrder.Device.Status);

            ValueExceptionBase exDiagnostics = WorkOrder.Device.CurrentDiagnostics.ValueException;

            if (WorkOrder.Device.CurrentDiagnostics.Value != null)
            {

                ClockSynchronizationFailed.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed), exDiagnostics);
                ClockSynchronizationFailed.Behavior.Description = ResourcesHelper.FindResourceString("ClockSynchronizationFailed");

                MetrologicalEventLogComplete.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete), exDiagnostics);
                MetrologicalEventLogComplete.Behavior.Description = ResourcesHelper.FindResourceString("MetrologicalEventLogComplete");

                MetrologicalEventLogEqualOrMoreThan90Percent.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MetrologicalEventLogEqualOrMoreThan90Percent), exDiagnostics);
                MetrologicalEventLogEqualOrMoreThan90Percent.Behavior.Description = ResourcesHelper.FindResourceString("MetrologicalEventLogEqualOrMoreThan90Percent");

                MeasurementAlgorithmInError.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MeasurementAlgorithmInError), exDiagnostics);
                MeasurementAlgorithmInError.Behavior.Description = ResourcesHelper.FindResourceString("MeasurementAlgorithmInError");

                GenericFailureOrSevereSoftwareError.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.GenericFailureOrSevereSoftwareError), exDiagnostics);
                GenericFailureOrSevereSoftwareError.Behavior.Description = ResourcesHelper.FindResourceString("GenericFailureOrSevereSoftwareError");

                OverOrReverseFlow.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.OverOrReverseFlow), exDiagnostics);
                OverOrReverseFlow.Behavior.Description = ResourcesHelper.FindResourceString("OverOrReverseFlow");

                MemoryError.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MemoryError), exDiagnostics);
                MemoryError.Behavior.Description = ResourcesHelper.FindResourceString("MemoryError");

                BatteryLevelCritical.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelCritical), exDiagnostics);
                BatteryLevelCritical.Behavior.Description = ResourcesHelper.FindResourceString("BatteryLevelCritical");

                BatteryLevelLessThan10Percent.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent), exDiagnostics);
                BatteryLevelLessThan10Percent.Behavior.Description = ResourcesHelper.FindResourceString("BatteryLevelLessThan10Percent");

                TamperingDetected.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.TamperingDetected), exDiagnostics);
                TamperingDetected.Behavior.Description = ResourcesHelper.FindResourceString("TamperingDetected");

                ValveError.SetValue(WorkOrder.Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ValveError), exDiagnostics);
                ValveError.Behavior.Description = ResourcesHelper.FindResourceString("ValveError");
            }

            NoCurrentDiagnosticsIssues.SetValue(AreNoCurrentDiagnosticsIssues(), exDiagnostics);
            NoCurrentDiagnosticsIssues.Behavior.Description = WorkOrder.Device.CurrentDiagnostics.IsValid && NoCurrentDiagnosticsIssues.Value ? ResourcesHelper.FindResourceString("CurrentDiagnosticNoIssuesDetected") : null;
            OnPropertyChanged(() => NoCurrentDiagnosticsIssues);

            Validate();
        }

        public bool AreNoCurrentDiagnosticsIssues()
        {
            bool anyIssue = false;

            anyIssue |= ClockSynchronizationFailed.Value;
            anyIssue |= MetrologicalEventLogComplete.Value;
            anyIssue |= MetrologicalEventLogEqualOrMoreThan90Percent.Value;
            anyIssue |= MeasurementAlgorithmInError.Value;
            anyIssue |= GenericFailureOrSevereSoftwareError.Value;

            anyIssue |= OverOrReverseFlow.Value;
            anyIssue |= MemoryError.Value;
            //anyIssue |= CopyOfLeastSignificantBitOfTheRegisterUNIOrTSDeviceStatus.Value; //currently not considered as issue
            anyIssue |= BatteryLevelLessThan10Percent.Value;
            anyIssue |= BatteryLevelCritical.Value;
            //anyIssue |= DaylightSavingsActive.Value; //currently not considered as issue
            anyIssue |= TamperingDetected.Value;
            anyIssue |= ValveError.Value;

            return !anyIssue;
        }

        protected override void OnDeviceContentChanged()
        {
            try
            {
                Bind();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            IDevice device = WorkOrder.Device;

            values.IsDiagnosticsToBeReset.SetValue(IsDiagnosticsToBeReset.Value);
            values.IsMetrologicalLogToBeReset.SetValue(IsMetrologicalLogToBeReset.Value);
            values.IsEventLogToBeReset.SetValue(IsEventLogToBeReset.Value);
            values.IsNotEnrolledListToBeReset.SetValue(IsNotEnrolledListToBeReset.Value);
            values.IsEnrolledListToBeReset.SetValue(IsEnrolledListToBeReset.Value);
            values.IsWhiteListToBeReset.SetValue(IsWhiteListToBeReset.Value);
        }

        public override void OnAfterExecute()
        {
            RaiseCloseRequest(CloseViewResult.OK);
        }

        protected override bool CanProceed()
        {
            return IsDiagnosticsToBeReset.Value
                    || IsMetrologicalLogToBeReset.Value
                    || IsEventLogToBeReset.Value
                    || IsNotEnrolledListToBeReset.Value
                    || IsEnrolledListToBeReset.Value
                    || IsWhiteListToBeReset.Value;
        }
    }
}