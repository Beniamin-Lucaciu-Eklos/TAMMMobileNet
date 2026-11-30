using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.BL.WorkOrder;
using System.Windows;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.Observable;
using RETIAMM.Common.IValue;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Extensions;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class BatteryChangeForItronRF1sVGViewModel : BatteryChangeForMeterViewModel
    {
        public BatteryChangeForItronRF1sVGViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            var secondBattery = new Batteries[] { Contracts.Devices.Batteries.Second };
            Batteries = ObservableCollectionsHelper.UIBatteries(secondBattery);

            SelectedBattery = new ValueInfo<KVPair<Batteries, string>>(this, "SelectedBattery");
        }

        protected override void SetupValidations()
        {
           this.AddValidationForSelectedBattery(SelectedBattery);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);

            ProceedVisibility = CanShowProceed() ? Visibility.Visible : Visibility.Collapsed;

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = this.WorkOrder.Device;

            SelectedBattery.SetValue(null);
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
            settings.Add(SelectedBattery.Value.Key, new BatteryInfo(null, null, true, BatteryTypes.Single, true));
            values.BatteryChangeSettings.SetValue(settings);
        }

        private bool CanShowProceed()
        {
            return false;
        }

        public ObservableCollectionEx<KVPair<Batteries, string>> Batteries { get; protected set; }

        public ValueInfo<KVPair<Batteries, string>> SelectedBattery { get; protected set; }

        public RelayCommand BatteryChangeInitializeCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            BatteryChangeInitializeCommand = new RelayCommand(() => Proceed(this));
        }
    }
}
