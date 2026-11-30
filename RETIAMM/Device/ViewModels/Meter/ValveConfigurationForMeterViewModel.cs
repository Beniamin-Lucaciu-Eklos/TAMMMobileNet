using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Threading;
using DBEnum;
using RETIAMM.BL.Devices;
using RETIAMM.BL.Import;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Communication;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using RETIAMM.MVVM.Views;
using TSM;
using RETIAMM.Extensions;
using RETIAMM.Contracts.IValue;
using RETIAMM.MVVM.IValue;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common.Devices;
using System.Globalization;
using RETIAMM.Common.WorkOrder;
using RETIAMM.WorkOrder;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class ValveConfigurationForMeterViewModel : DeviceActivityWriteBaseViewModel
    {
        public ValveConfigurationForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.ValveConfiguration, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            IsNumberOfDaysWithoutCommsThresholdSupported = UIDeviceRules.IsValveNumberOfDaysWithoutCommsThresholdSupported(WorkOrder.Device.Model);

            MustBeClosedWhenCommAbsenceForAConfigurableTime = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenCommAbsenceForAConfigurableTime");
            MustBeClosedWhenCommAbsenceForAConfigurableTime.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            MustBeClosedWhenCommAbsenceForAConfigurableTime.ValueChanged += (new EventHandler<EventArgs>(MustBeClosedWhenCommAbsenceForAConfigurableTime_ValueChanged))
                .MakeWeak(eh => MustBeClosedWhenCommAbsenceForAConfigurableTime.ValueChanged -= eh);

            MustBeClosedWhenTamperingAttemptsAboveThreshold = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenTamperingAttemptsAboveThreshold");
            MustBeClosedWhenTamperingAttemptsAboveThreshold.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            NumberOfDaysWithoutCommsThreshold = new RETIAMMValueInfo<string>(this, "NumberOfDaysWithoutCommsThreshold");
            NumberOfDaysWithoutCommsThreshold.ValueChanged += new EventHandler<EventArgs>(NumberOfDaysWithoutCommsThreshold_ValueChanged).MakeWeak(eh => NumberOfDaysWithoutCommsThreshold.ValueChanged -= eh);
            TamperingAttemptsThreshold = new RETIAMMValueInfo<uint?>(this, "TamperingAttemptsThreshold");
            MustBeClosedWhenCriticalBatteryLevel = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenCriticalBatteryLevel");
            MustBeClosedWhenCriticalBatteryLevel.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            MustBeClosedWhenUnauthorizedBatteryChange = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenUnauthorizedBatteryChange");
            MustBeClosedWhenUnauthorizedBatteryChange.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            MustBeClosedWhenTooLongBatteryChange = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenTooLongBatteryChange");
            MustBeClosedWhenTooLongBatteryChange.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            MustBeClosedWhenMeasuringSystemFault = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenMeasuringSystemFault");
            MustBeClosedWhenMeasuringSystemFault.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            CannotBeClosedOnSpecialDays = new RETIAMMValueInfo<bool>(this, "CannotBeClosedOnSpecialDays");
            CannotBeClosedOnSpecialDays.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            PINNeededForOpening = new RETIAMMValueInfo<bool>(this, "PINNeededForOpening");
            PINNeededForOpening.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            PINNeededForOpening.ValueChanged += (new EventHandler<EventArgs>(PINNeededForOpening_ValueChanged))
                .MakeWeak(eh => PINNeededForOpening.ValueChanged -= eh);

            ValveEnablePin = new RETIAMMValueInfo<string>(this, "ValveEnablePin");

            MandatoryTestOnLossInOpening = new RETIAMMValueInfo<bool>(this, "MandatoryTestOnLossInOpening");
            MandatoryTestOnLossInOpening.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            MustBeClosedWhenTamperingEvent = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenTamperingEvent");
            MustBeClosedWhenTamperingEvent.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            MustBeClosedWhenOverflowEvent = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenOverflowEvent");
            MustBeClosedWhenOverflowEvent.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            MustBeClosedWhenBackflowEvent = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenBackflowEvent");
            MustBeClosedWhenBackflowEvent.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            MustBeClosedWhenBatteryLowEvent = new RETIAMMValueInfo<bool>(this, "MustBeClosedWhenBatteryLowEvent");
            MustBeClosedWhenBatteryLowEvent.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            ValveOutputState = new RETIAMMValueInfo<bool>(this, "ValveOutputState");

            LeakageTestDuration = new RETIAMMValueInfo<TimeSpan?>(this, "LeakageTestDuration");
            LeakageTestDuration.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            LeakageGasFlow = new RETIAMMValueInfo<ushort?>(this, "LeakageGasFlow");

            string title;
            switch (Device.Model.Service)
            {
                case DeviceService.Electric:
                    title = ResourcesHelper.FindResourceString("ConfigureSupply");
                    break;
                default:
                    title = ResourcesHelper.FindResourceString("ConfigureValve");
                    break;
            }
            HeaderTitle = title;
            HeaderIcon = ResourcesHelper.ImageHeaderValve;
        }

        private void NumberOfDaysWithoutCommsThreshold_ValueChanged(object sender, EventArgs e)
        {
            Validate(MustBeClosedWhenCommAbsenceForAConfigurableTime.PropertyName, MustBeClosedWhenCommAbsenceForAConfigurableTime);
        }

        private void MustBeClosedWhenCommAbsenceForAConfigurableTime_ValueChanged(object sender, EventArgs e)
        {
            Validate(NumberOfDaysWithoutCommsThreshold.PropertyName, NumberOfDaysWithoutCommsThreshold);
        }

        private void PINNeededForOpening_ValueChanged(object sender, EventArgs e)
        {
            Validate(ValveEnablePin.PropertyName, ValveEnablePin);
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForMustBeClosedWhenCommAbsenceForAConfigurableTime(MustBeClosedWhenCommAbsenceForAConfigurableTime, NumberOfDaysWithoutCommsThreshold, () => WorkOrder);

            this.AddValidationForMustBeClosedWhenTamperingAttemptsAboveThreshold(MustBeClosedWhenTamperingAttemptsAboveThreshold, () => WorkOrder);

            this.AddValidationForTamperingAttemptsThreshold(TamperingAttemptsThreshold, () => WorkOrder);

            this.AddValidationForMustBeClosedWhenCriticalBatteryLevel(MustBeClosedWhenCriticalBatteryLevel, () => WorkOrder);

            this.AddValidationForMustBeClosedWhenUnauthorizedBatteryChange(MustBeClosedWhenUnauthorizedBatteryChange, () => WorkOrder);

            this.AddValidationForMustBeClosedWhenTooLongBatteryChange(MustBeClosedWhenTooLongBatteryChange, () => WorkOrder);
            
            this.AddValidationForMustBeClosedWhenMeasuringSystemFault(MustBeClosedWhenMeasuringSystemFault, () => WorkOrder);

            this.AddValidationForCannotBeClosedOnSpecialDays(CannotBeClosedOnSpecialDays, () => WorkOrder);

            this.AddValidationForValveEnablePin(ValveEnablePin, PINNeededForOpening, () => WorkOrder);

            this.AddValidationForMandatoryTestOnLossInOpening(MandatoryTestOnLossInOpening, () => WorkOrder);

            this.AddValidationForMustBeClosedWhenTamperingEventg(MustBeClosedWhenTamperingEvent, () => WorkOrder);

            this.AddValidationForMustBeClosedWhenOverflowEvent(MustBeClosedWhenOverflowEvent, () => WorkOrder);

            this.AddValidationForMustBeClosedWhenBackflowEvent(MustBeClosedWhenBackflowEvent, () => WorkOrder);

            this.AddValidationForMustBeClosedWhenBatteryLowEvent(MustBeClosedWhenBatteryLowEvent, () => WorkOrder);

            this.AddValidationForLeakageTestDuration(LeakageTestDuration, () => WorkOrder);

            this.AddValidationForLeakageGasFlow(LeakageGasFlow, () => WorkOrder);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);

            MustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(activityDB.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value ?? false);
            NumberOfDaysWithoutCommsThreshold.SetValue(activityDB.ValveNumberOfDaysWithoutCommsThreshold.With(x => x.Value).With(x => x.ToString()));
            MustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(activityDB.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value ?? false);
            TamperingAttemptsThreshold.SetValue(WorkOrder.Device.ValveTamperingAttemptsThreshold.Value);
            MustBeClosedWhenCriticalBatteryLevel.SetValue(activityDB.ValveMustBeClosedWhenCriticalBatteryLevel.Value ?? false);
            MustBeClosedWhenUnauthorizedBatteryChange.SetValue(activityDB.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value ?? false);
            MustBeClosedWhenTooLongBatteryChange.SetValue(activityDB.ValveMustBeClosedWhenTooLongBatteryChange.Value ?? false);
            MustBeClosedWhenMeasuringSystemFault.SetValue(activityDB.ValveMustBeClosedWhenMeasuringSystemFault.Value ?? false);
            CannotBeClosedOnSpecialDays.SetValue(activityDB.ValveCannotBeClosedOnSpecialDays.Value ?? false);
            PINNeededForOpening.SetValue(activityDB.ValvePINNeededForOpening.Value ?? false);
            ValveEnablePin.SetValue(activityDB.ValveEnablePin.Value.FormatAsUIPin());
            MandatoryTestOnLossInOpening.SetValue(activityDB.ValveMandatoryTestOnLossInOpening.Value ?? false);
            ValveOutputState.SetValue(activityDB.ValveOutputState ?? false);

            MustBeClosedWhenTamperingEvent.SetValue(false);
            MustBeClosedWhenOverflowEvent.SetValue(false);
            MustBeClosedWhenBackflowEvent.SetValue(false);
            MustBeClosedWhenBatteryLowEvent.SetValue(false);

            LeakageTestDuration.SetValue(activityDB.LeakageTestDuration.Value != null ? TimeSpan.FromSeconds(activityDB.LeakageTestDuration.Value.Value) : (TimeSpan?)null);
            LeakageGasFlow.SetValue(activityDB.LeakageGasFlow.Value);

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = WorkOrder.Device;

            MustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(device.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value);
            NumberOfDaysWithoutCommsThreshold.SetValue(device.ValveNumberOfDaysWithoutCommsThreshold.Value != null ? device.ValveNumberOfDaysWithoutCommsThreshold.Value.Value.ToString() : null);
            MustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(device.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value);
            TamperingAttemptsThreshold.SetValue(device.ValveTamperingAttemptsThreshold.Value);
            MustBeClosedWhenCriticalBatteryLevel.SetValue(device.ValveMustBeClosedWhenCriticalBatteryLevel.Value);
            MustBeClosedWhenUnauthorizedBatteryChange.SetValue(device.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value);
            MustBeClosedWhenTooLongBatteryChange.SetValue(device.ValveMustBeClosedWhenTooLongBatteryChange.Value);
            MustBeClosedWhenMeasuringSystemFault.SetValue(device.ValveMustBeClosedWhenMeasuringSystemFault.Value);
            CannotBeClosedOnSpecialDays.SetValue(device.ValveCannotBeClosedOnSpecialDays.Value);
            PINNeededForOpening.SetValue(device.ValvePINNeededForOpening.Value);
            ValveEnablePin.SetValue(device.ValveEnablePin.Value.FormatAsUINotNullablePin());
            MandatoryTestOnLossInOpening.SetValue(device.ValveMandatoryTestOnLossInOpening.Value);
            ValveOutputState.SetValue(device.ValveOutputState.Value);

            MustBeClosedWhenTamperingEvent.SetValue(device.ValveMustBeClosedWhenTamperingEvent.Value);
            MustBeClosedWhenOverflowEvent.SetValue(device.ValveMustBeClosedWhenOverflowEvent.Value);
            MustBeClosedWhenBackflowEvent.SetValue(device.ValveMustBeClosedWhenBackflowEvent.Value);
            MustBeClosedWhenBatteryLowEvent.SetValue(device.ValveMustBeClosedWhenBatteryLowEvent.Value);

            if (LeakageTestDuration.Value == null)
                LeakageTestDuration.SetValue(device.LeakageTestDuration.Value.With(x => TimeSpan.FromSeconds(x.Value)));

            if (LeakageGasFlow.Value == null)
                LeakageGasFlow.SetValue(device.LeakageGasFlow.Value);
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();
            Organizer organizer = WorkOrder.Organizer;
            IOrganizerRows activityDB = Activity.DB;

            activityDB.LeakageGasFlow.SetValue(LeakageGasFlow.Value);
            activityDB.LeakageTestDuration.SetValue(LeakageTestDuration.Value != null ? (ushort?)Convert.ToUInt16(LeakageTestDuration.Value.Value.TotalSeconds) : null);
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (activityDB.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.IsValid)
                MustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(activityDB.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value ?? false);

            if (activityDB.ValveNumberOfDaysWithoutCommsThreshold.IsValid)
                NumberOfDaysWithoutCommsThreshold.SetValue(activityDB.ValveNumberOfDaysWithoutCommsThreshold.Value != null ? activityDB.ValveNumberOfDaysWithoutCommsThreshold.Value.Value.ToString(CultureInfo.InvariantCulture) : null);

            if (activityDB.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.IsValid)
                MustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(activityDB.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value ?? false);

            if (activityDB.ValveMustBeClosedWhenCriticalBatteryLevel.IsValid)
                MustBeClosedWhenCriticalBatteryLevel.SetValue(activityDB.ValveMustBeClosedWhenCriticalBatteryLevel.Value ?? false);

            if (activityDB.ValveMustBeClosedWhenUnauthorizedBatteryChange.IsValid)
                MustBeClosedWhenUnauthorizedBatteryChange.SetValue(activityDB.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value ?? false);

            if (activityDB.ValveMustBeClosedWhenTooLongBatteryChange.IsValid)
                MustBeClosedWhenTooLongBatteryChange.SetValue(activityDB.ValveMustBeClosedWhenTooLongBatteryChange.Value ?? false);

            if (activityDB.ValveMustBeClosedWhenMeasuringSystemFault.IsValid)
                MustBeClosedWhenMeasuringSystemFault.SetValue(activityDB.ValveMustBeClosedWhenMeasuringSystemFault.Value ?? false);

            if (activityDB.ValveCannotBeClosedOnSpecialDays.IsValid)
                CannotBeClosedOnSpecialDays.SetValue(activityDB.ValveCannotBeClosedOnSpecialDays.Value ?? false);

            if (activityDB.ValvePINNeededForOpening.IsValid)
                PINNeededForOpening.SetValue(activityDB.ValvePINNeededForOpening.Value ?? false);

            if (activityDB.ValveEnablePin.IsValid)
                ValveEnablePin.SetValue(activityDB.ValveEnablePin.Value.FormatAsUIPin());

            if (activityDB.ValveMandatoryTestOnLossInOpening.IsValid)
                MandatoryTestOnLossInOpening.SetValue(activityDB.ValveMandatoryTestOnLossInOpening.Value ?? false);

            if (activityDB.ValveOutputState != null)
                ValveOutputState.SetValue(activityDB.ValveOutputState.Value);

            if (activityDB.LeakageTestDuration.IsValid)
                LeakageTestDuration.SetValue(activityDB.LeakageTestDuration.Value != null ?
                    (TimeSpan?)TimeSpan.FromSeconds(activityDB.LeakageTestDuration.Value.Value) : null);

            if (activityDB.LeakageGasFlow.IsValid)
                LeakageGasFlow.SetValue(activityDB.LeakageGasFlow.Value);
        }

        public bool IsNumberOfDaysWithoutCommsThresholdSupported { get; set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenCommAbsenceForAConfigurableTime { get; protected set; }

        public RETIAMMValueInfo<string> NumberOfDaysWithoutCommsThreshold { get; protected set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenTamperingAttemptsAboveThreshold { get; protected set; }

        public RETIAMMValueInfo<uint?> TamperingAttemptsThreshold { get; protected set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenCriticalBatteryLevel { get; protected set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenUnauthorizedBatteryChange { get; protected set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenTooLongBatteryChange { get; protected set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenMeasuringSystemFault { get; protected set; }

        public RETIAMMValueInfo<bool> CannotBeClosedOnSpecialDays { get; protected set; }

        public RETIAMMValueInfo<bool> PINNeededForOpening { get; protected set; }

        public RETIAMMValueInfo<string> ValveEnablePin { get; protected set; }

        public RETIAMMValueInfo<bool> MandatoryTestOnLossInOpening { get; protected set; }

        public RETIAMMValueInfo<bool> ValveOutputState { get; protected set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenTamperingEvent { get; protected set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenOverflowEvent { get; protected set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenBackflowEvent { get; protected set; }

        public RETIAMMValueInfo<bool> MustBeClosedWhenBatteryLowEvent { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> LeakageTestDuration { get; protected set; }

        public RETIAMMValueInfo<ushort?> LeakageGasFlow { get; protected set; }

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

            values.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value = MustBeClosedWhenCommAbsenceForAConfigurableTime.Value;
            values.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value = MustBeClosedWhenTamperingAttemptsAboveThreshold.Value;
            values.ValveMustBeClosedWhenCriticalBatteryLevel.Value = MustBeClosedWhenCriticalBatteryLevel.Value;
            values.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value = MustBeClosedWhenUnauthorizedBatteryChange.Value;
            values.ValveMustBeClosedWhenTooLongBatteryChange.Value = MustBeClosedWhenTooLongBatteryChange.Value;
            values.ValveMustBeClosedWhenMeasuringSystemFault.Value = MustBeClosedWhenMeasuringSystemFault.Value;
            values.ValveCannotBeClosedOnSpecialDays.Value = CannotBeClosedOnSpecialDays.Value;
            values.ValvePINNeededForOpening.Value = PINNeededForOpening.Value;
            values.ValveMandatoryTestOnLossInOpening.Value = MandatoryTestOnLossInOpening.Value;

            values.ValveMustBeClosedWhenTamperingEvent.Value = MustBeClosedWhenTamperingEvent.Value;
            values.ValveMustBeClosedWhenOverflowEvent.Value = MustBeClosedWhenOverflowEvent.Value;
            values.ValveMustBeClosedWhenBackflowEvent.Value = MustBeClosedWhenBackflowEvent.Value;
            values.ValveMustBeClosedWhenBatteryLowEvent.Value = MustBeClosedWhenBatteryLowEvent.Value;

            ushort numberOfDaysWithoutCommsThreshold = !NumberOfDaysWithoutCommsThreshold.Value.IsNullOrWhiteSpace() ? ushort.Parse(NumberOfDaysWithoutCommsThreshold.Value) : (ushort)0;
            values.ValveNumberOfDaysWithoutCommsThreshold.Value = numberOfDaysWithoutCommsThreshold;

            ushort valveEnablePin = !ValveEnablePin.Value.IsNullOrWhiteSpace() ? ushort.Parse(ValveEnablePin.Value) : (ushort)0;
            values.ValveEnablePin.Value = valveEnablePin;

            values.LeakageTestDuration.Value = Convert.ToUInt16(LeakageTestDuration.Value.With(x => x.Value.TotalSeconds), CultureInfo.InvariantCulture);
            values.LeakageGasFlow.Value = LeakageGasFlow.Value;
        }

        public bool CanExecuteOpenValve()
        {
            return !WorkOrder.Device.ValveOutputState.Value;
        }

        private void ExecuteOpenValve()
        {
            ExecuteValveStateManagement(true);
        }

        public bool CanExecuteCloseValve()
        {
            return WorkOrder.Device.ValveOutputState.Value;
        }

        private void ExecuteCloseValve()
        {
            ExecuteValveStateManagement(false);
        }

        private void ExecuteValveStateManagement(bool outputState)
        {
            try
            {
                if (!outputState)
                {
                    string message = 
                        WorkOrder.Device.Model.Service == DeviceService.Electric
                        ? ResourcesHelper.FindResourceString("MessageAskContinueWithClosingSupply")
                        : ResourcesHelper.FindResourceString("MessageAskContinueWithClosingValve");
                    MessageBoxResult result = MessageBoxEx.ShowQuestion(message, HeaderTitle);
                    if (result == MessageBoxResult.No)
                        return;
                }

                IDeviceActivity activity = WorkOrder.CreateActivityIfNeeded(DeviceActivityCauses.ValveStateManagement);

                activity.ValuesForWriting.ValveOutputState.SetValue(outputState);

                SmartDeviceActivityPerformer performer = new SmartDeviceActivityPerformer(WorkOrder, activity);
                Proceed(performer);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RelayCommand OpenValveCommand { get; protected set; }

        public RelayCommand CloseValveCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            OpenValveCommand = new RelayCommand(() => ExecuteOpenValve(), CanExecuteOpenValve);
            CloseValveCommand = new RelayCommand(() => ExecuteCloseValve(), CanExecuteCloseValve);
        }
    }
}