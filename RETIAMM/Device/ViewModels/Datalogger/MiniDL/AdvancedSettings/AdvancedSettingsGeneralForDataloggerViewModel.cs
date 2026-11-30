using RETIAMM.Common.Events;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Extensions;
using RETIAMM.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Threading;
using System.Globalization;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Datalogger.AdvancedSettings
{
    public class AdvancedSettingsGeneralForDataloggerViewModel : AdvancedSettingsSectionBaseForDataloggerViewModel
    {
        private DispatcherTimer _tmrClock;

        public AdvancedSettingsGeneralForDataloggerViewModel(WorkOrderPerformViewModel parent, DeviceActivityCauses? activityCause)
            : base(parent, activityCause)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _tmrClock = new DispatcherTimer();
            _tmrClock.Interval = TimeSpan.FromSeconds(1);
            _tmrClock.Tick += new EventHandler(TmrClock_Tick);

            IsImmediateClockAlignmentNeeded = new RETIAMMValueInfo<bool>(this, "IsImmediateClockAlignmentNeeded");
            IsImmediateClockAlignmentNeeded.ValueChanged += new EventHandler<EventArgs>(IsImmediateClockAlignmentNeeded_ValueChanged).MakeWeak(eh => IsImmediateClockAlignmentNeeded.ValueChanged -= eh);

            PlantCode = new RETIAMMValueInfo<string>(this, "PlantCode");

            PressureUnitMeasures = ObservableCollectionsHelper.UIMiniDLUnitMeasuresForPressure();
            SelectedPressureUnitMeasure = new RETIAMMValueInfo<KVPair<UnitMeasures, string>>(this, "SelectedPressureUnitMeasure");

            SectionHeader = ResourcesHelper.FindResourceString("General");
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForMismatch(() => PlantCode)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.MiniDL.PlantCode.IsValid)
                        isMismatch = PlantCode.Value.NullIfEmpty() != WorkOrder.Device.MiniDL.PlantCode.Value.ToStringNullIfZero();

                    return isMismatch;
                });

            this.AddValidationForFatal(() => SelectedPressureUnitMeasure)
                .When(() => SelectedPressureUnitMeasure.Value == null);

            this.AddValidationForMismatch(() => SelectedPressureUnitMeasure)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.MiniDL.PressureUnit.IsValid)
                        isMismatch = SelectedPressureUnitMeasure.Value.With(x => x.Key) != WorkOrder.Device.MiniDL.PressureUnit.Value;
                    return isMismatch;
                });
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            IDevice device = WorkOrder.Device;
            IDeviceModel model = device.Model;

            PlantCode.SetValue(device.MiniDL.PlantCode.IsValid ? device.MiniDL.PlantCode.Value.ToStringNullIfZero() : null);

            KVPair<UnitMeasures, string> selectedPressureUnitMeasure = PressureUnitMeasures.FirstOrDefault(x => x.Key == device.MiniDL.PressureUnit.Value);
            SelectedPressureUnitMeasure.SetValue(selectedPressureUnitMeasure);

            Validate();
        }

        private void IsImmediateClockAlignmentNeeded_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (IsImmediateClockAlignmentNeeded.Value)
                {
                    AssignImmediateClockDateTime();
                    _tmrClock.Start();
                }
                else
                    _tmrClock.Stop();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void TmrClock_Tick(object sender, EventArgs e)
        {
            try
            {
                AssignImmediateClockDateTime();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not notified user
            }
        }

        private void AssignImmediateClockDateTime()
        {
            string format = "G";
            ImmediateClockDateTime = DateTime.Now.ToString(format, CultureInfo.CurrentUICulture);
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_ID_MINIDL_ADVANCED_SETTINGS_GENERAL);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            values.MiniDL.IsImmediateClockAlignmentNeeded.SetValue(IsImmediateClockAlignmentNeeded.Value);

            int parsedPlantCode = 0;
            int.TryParse(this.PlantCode.Value, out parsedPlantCode);
            values.MiniDL.PlantCode.Value = parsedPlantCode;

            values.MiniDL.PressureUnit.SetValue(SelectedPressureUnitMeasure.Value.Key);
        }

        public RETIAMMValueInfo<bool> IsImmediateClockAlignmentNeeded { get; protected set; }

        private string _immediateClockDateTime;

        public string ImmediateClockDateTime
        {
            get
            {
                return _immediateClockDateTime;
            }
            set
            {
                _immediateClockDateTime = value;
                OnPropertyChanged(() => ImmediateClockDateTime);
            }
        }

        public RETIAMMValueInfo<string> PlantCode { get; protected set; }

        public ObservableCollectionEx<KVPair<UnitMeasures, string>> PressureUnitMeasures { get; protected set; }

        public RETIAMMValueInfo<KVPair<UnitMeasures, string>> SelectedPressureUnitMeasure { get; protected set; }

        public override void Dispose()
        {
            _tmrClock.Stop();
            base.Dispose();
        }
    }
}