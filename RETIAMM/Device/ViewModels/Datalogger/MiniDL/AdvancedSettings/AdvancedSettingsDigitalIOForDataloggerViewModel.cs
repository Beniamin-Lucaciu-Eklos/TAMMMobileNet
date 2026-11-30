using RETIAMM.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Device.Controls.DigitalOutputs;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.ModernUI.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Observable;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Datalogger.AdvancedSettings
{
    public class AdvancedSettingsDigitalIOForDataloggerViewModel : AdvancedSettingsSectionBaseForDataloggerViewModel
    {
        public AdvancedSettingsDigitalIOForDataloggerViewModel(WorkOrderPerformViewModel parent, DeviceActivityCauses? activityCause)
            : base(parent, activityCause)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            SectionHeader = ResourcesHelper.FindResourceString("DigitalIO");

            DigitalInputsAlarmDurationValidator = new UShortValidator();
            DigitalInputsAlarmDuration = new RETIAMMValueInfo<ushort?>(this, "DigitalInputsAlarmDuration");

            DigitalInputAlarmTypes = ObservableCollectionsHelper.UIMiniDLDigitalInputAlarmTypes();

            SelectedDigitalInput1Alarm = new RETIAMMValueInfo<KVPair<MiniDLDigitalInputAlarmTypes, string>>(this, "SelectedDigitalInput1Alarm");
            SelectedDigitalInput2Alarm = new RETIAMMValueInfo<KVPair<MiniDLDigitalInputAlarmTypes, string>>(this, "SelectedDigitalInput2Alarm");

            DigitalOutput1Settings = new MiniDLDigitalOutputSettingsViewModel(this, "DigitalOutput1Settings");
            DigitalOutput2Settings = new MiniDLDigitalOutputSettingsViewModel(this, "DigitalOutput2Settings");
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForFatal(() => DigitalInputsAlarmDuration)
                .When(() => DigitalInputsAlarmDuration.Value.IsNullOrWhiteSpace());

            this.AddValidationForMismatch(() => DigitalInputsAlarmDuration)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.MiniDL.DigitalInputsAlarmsAndEventsSettings.IsValid)
                        isMismatch = DigitalInputsAlarmDuration.Value != WorkOrder.Device.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value.Duration;
                    return isMismatch;
                });

            this.AddValidationForFatal(() => SelectedDigitalInput1Alarm)
                .When(() => SelectedDigitalInput1Alarm.Value == null);

            this.AddValidationForMismatch(() => SelectedDigitalInput1Alarm)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.MiniDL.DigitalInputsAlarmsAndEventsSettings.IsValid)
                        isMismatch = SelectedDigitalInput1Alarm.Value.With(x => x.Key) != WorkOrder.Device.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value.DigitalInput1AlarmTypes;
                    return isMismatch;
                });

            this.AddValidationForFatal(() => SelectedDigitalInput2Alarm)
                .When(() => SelectedDigitalInput2Alarm.Value == null);

            this.AddValidationForMismatch(() => SelectedDigitalInput2Alarm)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.MiniDL.DigitalInputsAlarmsAndEventsSettings.IsValid)
                        isMismatch = SelectedDigitalInput2Alarm.Value.With(x => x.Key) != WorkOrder.Device.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value.DigitalInput2AlarmTypes;
                    return isMismatch;
                });

            DigitalOutput1Settings.SetupValidations(this);
            DigitalOutput2Settings.SetupValidations(this);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            IDevice device = WorkOrder.Device;
            IDeviceModel model = device.Model;

            var digitalInputsSettings = device.MiniDL.DigitalInputsAlarmsAndEventsSettings;

            DigitalInputsAlarmDuration.SetValue(digitalInputsSettings.Value.With(x => x.Duration, (ushort?)null), digitalInputsSettings.ValueException);

            KVPair<MiniDLDigitalInputAlarmTypes, string> digitalInput1AlarmType = DigitalInputAlarmTypes.FirstOrDefault(
                x => x.Key == digitalInputsSettings.Value.With(y => y.DigitalInput1AlarmTypes, (MiniDLDigitalInputAlarmTypes?)null));
            SelectedDigitalInput1Alarm.SetValue(digitalInput1AlarmType, digitalInputsSettings.ValueException);

            KVPair<MiniDLDigitalInputAlarmTypes, string> digitalInput2AlarmType = DigitalInputAlarmTypes.FirstOrDefault(
                x => x.Key == digitalInputsSettings.Value.With(y => y.DigitalInput2AlarmTypes, (MiniDLDigitalInputAlarmTypes?)null));
            SelectedDigitalInput2Alarm.SetValue(digitalInput2AlarmType, digitalInputsSettings.ValueException);

            DigitalOutput1Settings.Bind(device.MiniDL.DigitalOutput1Settings);
            DigitalOutput2Settings.Bind(device.MiniDL.DigitalOutput2Settings);

            Validate();
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_ID_MINIDL_ADVANCED_SETTINGS_DIGITAL_IO);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            MiniDLDigitalInputsAlarmsAndEventsSettings digitalInputsSettings = new MiniDLDigitalInputsAlarmsAndEventsSettings();
            digitalInputsSettings.DigitalInput1AlarmTypes = SelectedDigitalInput1Alarm.Value.Key;
            digitalInputsSettings.DigitalInput2AlarmTypes = SelectedDigitalInput2Alarm.Value.Key;
            digitalInputsSettings.Duration = DigitalInputsAlarmDuration.Value.Value;
            values.MiniDL.DigitalInputsAlarmsAndEventsSettings.SetValue(digitalInputsSettings);

            values.MiniDL.DigitalOutput1Settings.Mode.SetValue(DigitalOutput1Settings.SelectedDigitalOutputModes.Value.Key);
            values.MiniDL.DigitalOutput1Settings.Prescaler.SetValue(DigitalOutput1Settings.SelectedDigitalOutputPrescaler.Value.Key);
            values.MiniDL.DigitalOutput1Settings.VolumeIdentifier.SetValue(DigitalOutput1Settings.SelectedDigitalOutputVolumeIdentifier.Value.Key);
            values.MiniDL.DigitalOutput1Settings.CommandState.SetValue(DigitalOutput1Settings.SelectedDigitalOutputCommandState.Value.Key);
            values.MiniDL.DigitalOutput1Settings.CommandLength.SetValue(DigitalOutput1Settings.DigitalOutputCommandLength.Value ?? 0);
            values.MiniDL.DigitalOutput1Settings.CommandPeriod.SetValue(DigitalOutput1Settings.DigitalOutputCommandPeriod.Value ?? 0);
            values.MiniDL.DigitalOutput1Settings.DiagnosticsFlags.SetValue(DigitalOutput1Settings.GetCurrentDiagnosticsFlag());

            values.MiniDL.DigitalOutput2Settings.Mode.SetValue(DigitalOutput2Settings.SelectedDigitalOutputModes.Value.Key);
            values.MiniDL.DigitalOutput2Settings.Prescaler.SetValue(DigitalOutput2Settings.SelectedDigitalOutputPrescaler.Value.Key);
            values.MiniDL.DigitalOutput2Settings.VolumeIdentifier.SetValue(DigitalOutput2Settings.SelectedDigitalOutputVolumeIdentifier.Value.Key);
            values.MiniDL.DigitalOutput2Settings.CommandState.SetValue(DigitalOutput2Settings.SelectedDigitalOutputCommandState.Value.Key);
            values.MiniDL.DigitalOutput2Settings.CommandLength.SetValue(DigitalOutput2Settings.DigitalOutputCommandLength.Value ?? 0);
            values.MiniDL.DigitalOutput2Settings.CommandPeriod.SetValue(DigitalOutput2Settings.DigitalOutputCommandPeriod.Value ?? 0);
            values.MiniDL.DigitalOutput2Settings.DiagnosticsFlags.SetValue(DigitalOutput2Settings.GetCurrentDiagnosticsFlag());
        }

        public UShortValidator DigitalInputsAlarmDurationValidator { get; protected set; }

        public RETIAMMValueInfo<ushort?> DigitalInputsAlarmDuration { get; protected set; }

        public ObservableCollectionEx<KVPair<MiniDLDigitalInputAlarmTypes, string>> DigitalInputAlarmTypes { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLDigitalInputAlarmTypes, string>> SelectedDigitalInput1Alarm { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLDigitalInputAlarmTypes, string>> SelectedDigitalInput2Alarm { get; protected set; }

        public MiniDLDigitalOutputSettingsViewModel DigitalOutput1Settings { get; protected set; }

        public MiniDLDigitalOutputSettingsViewModel DigitalOutput2Settings { get; protected set; }
    }
}