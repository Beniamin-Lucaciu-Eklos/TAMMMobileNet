using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using RETIAMM.MVVM.ModernUI.Behaviors;
using RETIAMM.WorkOrder;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class BatteryChangeForMeterViewModel : BatteryChangeForMeterViewModelBase
    {
        private BatteryChangeSettings _batteryChangeSettings;

        public BatteryChangeForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _batteryChangeSettings = WorkOrder.Device.BatteryChangeSettings.Value ?? new BatteryChangeSettings();

            BatteryInfoM1 = new RETIAMMValueInfo<bool>(this, "BatteryInfoM1");
            BatteryInfoM1.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            BatteryInfoM2 = new RETIAMMValueInfo<bool>(this, "BatteryInfoM2");
            BatteryInfoM2.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            BatteryInfoM3 = new RETIAMMValueInfo<bool>(this, "BatteryInfoM3");
            BatteryInfoM3.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            BatteryInfoM4 = new RETIAMMValueInfo<bool>(this, "BatteryInfoM4");
            BatteryInfoM4.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            Battery0 = new RETIAMMValueInfo<bool>(this, "Battery0");
            Battery0.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            Battery1 = new RETIAMMValueInfo<bool>(this, "Battery1");
            Battery1.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            Capacity0 = new RETIAMMValueInfo<int?>(this, "Capacity0");
            Capacity1 = new RETIAMMValueInfo<int?>(this, "Capacity1");

            TotOperationDurationMinutes = new RETIAMMValueInfo<ushort?>(this, "TotOperationDurationMinutes");
            TotOperationDurationMinutesValidator = new IntRangeValidator { MinValue = 1, MaxValue = int.MaxValue };

            CapacityValidator = new IntRangeValidator { MinValue = 1, MaxValue = int.MaxValue };
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForBattery(BatteryInfoM1, () => WorkOrder, _batteryChangeSettings.ContainsKey(Batteries.M1) ? _batteryChangeSettings[Batteries.M1].Authorization : false, UIDeviceRules.IsBatteryM1CTRSupported(WorkOrder.Device.Model));

            this.AddValidationForBattery(BatteryInfoM2, () => WorkOrder, _batteryChangeSettings.ContainsKey(Batteries.M2) ? _batteryChangeSettings[Batteries.M2].Authorization : false, UIDeviceRules.IsBatteryM2CTRSupported(WorkOrder.Device.Model));
            this.AddValidationForBattery(BatteryInfoM3, () => WorkOrder, _batteryChangeSettings.ContainsKey(Batteries.M3) ? _batteryChangeSettings[Batteries.M3].Authorization : false, UIDeviceRules.IsBatteryM3CTRSupported(WorkOrder.Device.Model));

            this.AddValidationForBattery(BatteryInfoM4, () => WorkOrder, _batteryChangeSettings.ContainsKey(Batteries.M4) ? _batteryChangeSettings[Batteries.M4].Authorization : false, UIDeviceRules.IsBatteryM4CTRSupported(WorkOrder.Device.Model));

            this.AddValidationForBattery(Battery0, () => WorkOrder, _batteryChangeSettings.ContainsKey(Batteries.First) ? _batteryChangeSettings[Batteries.First].Authorization : false, UIDeviceRules.IsBattery0Supported(WorkOrder.Device.Model));

            this.AddValidationForBattery(Battery1, () => WorkOrder, _batteryChangeSettings.ContainsKey(Batteries.Second) ? _batteryChangeSettings[Batteries.Second].Authorization : false, UIDeviceRules.IsBattery1Supported(WorkOrder.Device.Model));

            this.AddValidationForCapacity(Capacity0, () => WorkOrder);

            this.AddValidationForCapacity(Capacity1, () => WorkOrder);

            this.AddValidationForNotInRangeTotOperationDurationMinutes(WorkOrder.Device.Model, TotOperationDurationMinutes);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);

            ProceedVisibility = CanShowProceed() ? Visibility.Visible : Visibility.Collapsed;

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        private bool CanShowProceed()
        {
            return !(WorkOrder.Device.Model.Name == DeviceModelNames.FIORENTINI_EXPLORER_MINI
                || WorkOrder.Device.Model.Name == DeviceModelNames.FIORENTINI_EXPLORER_ZERO
                || WorkOrder.Device.Model.Name == DeviceModelNames.FIORENTINI_EXPLORER_PLUS
                || WorkOrder.Device.Model.Name == DeviceModelNames.FIORENTINI_HM);
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = this.WorkOrder.Device;

            BatteryInfoM1.SetValue(false);
            BatteryInfoM2.SetValue(false);
            BatteryInfoM3.SetValue(false);
            BatteryInfoM4.SetValue(false);
            Battery0.SetValue(false);
            Battery1.SetValue(false);

            TotOperationDurationMinutes.SetValue(_batteryChangeSettings.With(x => x.OperationDurationTotalMinutes));

            if (_batteryChangeSettings.ContainsKey(Batteries.First))
                Capacity0.SetValue(_batteryChangeSettings[Batteries.First].InitialCapacity);
            if (_batteryChangeSettings.ContainsKey(Batteries.Second))
                Capacity1.SetValue(_batteryChangeSettings[Batteries.Second].InitialCapacity);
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

            BatteryChangeSettings settings = new BatteryChangeSettings();

            if (BatteryInfoM1.Value)
                settings.Add(Batteries.M1, new BatteryInfo(BatteryInfoM1.Value));
            if (BatteryInfoM2.Value)
                settings.Add(Batteries.M2, new BatteryInfo(BatteryInfoM2.Value));
            if (BatteryInfoM3.Value)
                settings.Add(Batteries.M3, new BatteryInfo(BatteryInfoM3.Value));
            if (BatteryInfoM4.Value)
                settings.Add(Batteries.M4, new BatteryInfo(BatteryInfoM4.Value));

            if (Battery0.Value && Capacity0.Value != null && Capacity0.Value.HasValue)
                settings.Add(Batteries.First, new BatteryInfo(null, Capacity0.Value, Battery0.Value, BatteryTypes.Single));

            if (Battery1.Value && Capacity1.Value != null && Capacity1.Value.HasValue)
                settings.Add(Batteries.Second, new BatteryInfo(null, Capacity1.Value, Battery1.Value, BatteryTypes.Single));

            if (TotOperationDurationMinutes.Value != null && TotOperationDurationMinutes.Value.HasValue)
                settings.OperationDurationTotalMinutes = TotOperationDurationMinutes.Value.Value;

            values.BatteryChangeSettings.SetValue(settings);
        }

        protected override bool CanProceed()
        {
            return BatteryInfoM1.Value
                || BatteryInfoM2.Value
                || BatteryInfoM3.Value
                || BatteryInfoM4.Value
                || Battery0.Value
                || Battery1.Value;
        }

        public RETIAMMValueInfo<bool> BatteryInfoM1 { get; protected set; }
        public RETIAMMValueInfo<bool> BatteryInfoM2 { get; protected set; }
        public RETIAMMValueInfo<bool> BatteryInfoM3 { get; protected set; }
        public RETIAMMValueInfo<bool> BatteryInfoM4 { get; protected set; }

        public RETIAMMValueInfo<bool> Battery0 { get; protected set; }
        public RETIAMMValueInfo<bool> Battery1 { get; protected set; }

        public RETIAMMValueInfo<int?> Capacity0 { get; protected set; }
        public RETIAMMValueInfo<int?> Capacity1 { get; protected set; }

        public RETIAMMValueInfo<ushort?> TotOperationDurationMinutes { get; protected set; }

        public IntRangeValidator TotOperationDurationMinutesValidator { get; protected set; }

        public IntRangeValidator CapacityValidator { get; protected set; }
    }
}