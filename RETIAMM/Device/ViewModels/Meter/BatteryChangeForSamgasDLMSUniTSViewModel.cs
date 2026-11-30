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
using RETIAMM.Common.IValue;
using RETIAMM.CustomUI;
using RETIAMM.Common;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.Events;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Helpers;
using ContractsResources = RETIAMM.Resources.Contracts.Resources;
using System.Collections.Generic;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class BatteryChangeForSamgasDLMSUniTSViewModel : BatteryChangeForMeterViewModelBase, IPendingCapable
    {
        public BatteryChangeForSamgasDLMSUniTSViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            var managedBatteries = new Contracts.Devices.Batteries[] { Contracts.Devices.Batteries.Second };

            KVPair<Batteries, string> commBattery = new KVPair<Batteries, string>(Contracts.Devices.Batteries.Second, ContractsResources.Batteries_Communication);
            Batteries = new ObservableCollectionEx<KVPair<Batteries, string>>(new KVPair<Batteries, string>[] { commBattery });

            SelectedBattery = new ValueInfo<KVPair<Batteries, string>>(this, "SelectedBattery");
            SelectedBattery.ValueChanged += new EventHandler<EventArgs>(SelectedBattery_ValueChanged).MakeWeak(eh => SelectedBattery.ValueChanged -= eh);
            BatteryCapacity = new ValueInfo<int?>(this, "BatteryCapacity");
            TotOperationDurationMinutes = new ValueInfo<ushort?>(this, "TotOperationDurationMinutes");

            SetupValidations();
            Validate();
        }

        protected override void SetupValidations()
        {
            this.AddValidationForSelectedBattery(SelectedBattery);

            CapacityValidator = new IntRangeValidator { MinValue = 1, MaxValue = int.MaxValue };

            this.AddValidationForBatteryCapacity(BatteryCapacity);

            TotOperationDurationMinutesValidator = new IntRangeValidator() { MinValue = 1, MaxValue = ushort.MaxValue };

            this.AddValidationForTotOperationDurationMinutes(TotOperationDurationMinutes);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);

            Validate();
        }

        private void SelectedBattery_ValueChanged(object sender, EventArgs e)
        {
            int? batteryCapacity = null;
            if (SelectedBattery.Value != null && SelectedBattery.Value.Key == Contracts.Devices.Batteries.First)
                batteryCapacity = WorkOrder.Device.Battery0.Value.With(x => x.InitialCapacity);
            else if (SelectedBattery.Value != null && SelectedBattery.Value.Key == Contracts.Devices.Batteries.Second)
                batteryCapacity = WorkOrder.Device.Battery1.Value.With(x => x.InitialCapacity);
            BatteryCapacity.SetValue(batteryCapacity);
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_GRANT_AUTH);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            BatteryChangeSettings settings = new BatteryChangeSettings();

            settings.Add(SelectedBattery.Value.Key, new BatteryInfo(BatteryCapacity.Value, true));

            settings.OperationDurationTotalMinutes = TotOperationDurationMinutes.Value.Value;
            values.BatteryChangeSettings.SetValue(settings);
        }

        public override void OnExecutionResult(IDeviceActivityPerformEventArgs e)
        {
            try
            {
                if (UIDeviceRules.IsPendingActivityCountdownSupported(e.Activity.Device.Model))
                {
                    if (e.Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                    {
                        PendingActivityProgressParams progressParams = new PendingActivityProgressParams
                        (
                            ClientResources.GetResourceString("PendingActivityinProgressBatteryChange"),
                            TimeSpan.FromMinutes(TotOperationDurationMinutes.Value.Value),
                            isActivityEndingCommandAllowed: false,
                            vmActivity: this
                        );

                        Mediator.Instance.NotifyColleagues(App.MessagePendingActivityStartCountdown, progressParams);
                    }
                    else
                        Mediator.Instance.NotifyColleagues(App.MessagePendingActivityStopCountdown, false);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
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

        public ObservableCollectionEx<KVPair<Batteries, string>> Batteries { get; protected set; }

        public ValueInfo<KVPair<Batteries, string>> SelectedBattery { get; protected set; }

        public ValueInfo<int?> BatteryCapacity { get; protected set; }

        public IntRangeValidator CapacityValidator { get; protected set; }

        public ValueInfo<ushort?> TotOperationDurationMinutes { get; protected set; }

        public IntRangeValidator TotOperationDurationMinutesValidator { get; protected set; }

        public RelayCommand BatteryChangeStartCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            BatteryChangeStartCommand = new RelayCommand(() => Proceed(this));
        }
    }
}