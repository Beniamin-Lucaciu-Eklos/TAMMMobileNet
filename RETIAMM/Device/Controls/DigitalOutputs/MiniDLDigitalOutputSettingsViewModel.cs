using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Extensions;
using RETIAMM.MVVM.ModernUI.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.Controls.DigitalOutputs
{
    public class MiniDLDigitalOutputSettingsViewModel : RETIAMMViewModelBase
    {
        private IMiniDLDigitalOutputSettings _digitalOutputSettings;

        public MiniDLDigitalOutputSettingsViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            DigitalOutputModes = ObservableCollectionsHelper.UIMiniDLDigitalOutputModes();
            SelectedDigitalOutputModes = new RETIAMMValueInfo<KVPair<MiniDLDigitalOutputMode, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedDigitalOutputModes"));

            DigitalOutputPrescalers = ObservableCollectionsHelper.UIMiniDLDigitalOutputPrescalers();
            SelectedDigitalOutputPrescaler = new RETIAMMValueInfo<KVPair<MiniDLDigitalOutputPrescalers, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedDigitalOutputPrescaler"));

            DigitalOutputVolumeIdentifiers = ObservableCollectionsHelper.UIMiniDLDigitalOutputVolumeIdentifiers();
            SelectedDigitalOutputVolumeIdentifier = new RETIAMMValueInfo<KVPair<MiniDLDigitalOutputVolumeIdentifier, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedDigitalOutputVolumeIdentifier"));

            DigitalOutputCommandStates = ObservableCollectionsHelper.UIMiniDLDigitalOutputCommandStates();
            SelectedDigitalOutputCommandState = new RETIAMMValueInfo<KVPair<MiniDLDigitalOutputCommandState, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedDigitalOutputCommandState"));

            DigitalOutputCommandLengthValidator = new UShortValidator();
            DigitalOutputCommandLength = new RETIAMMValueInfo<ushort?>(this, FormatValidationPropertyWithParentPropertyName("DigitalOutputCommandLength"));

            DigitalOutputCommandPeriodValidator = new UShortValidator();
            DigitalOutputCommandPeriod = new RETIAMMValueInfo<ushort?>(this, FormatValidationPropertyWithParentPropertyName("DigitalOutputCommandPeriod"));

            DigitalInput1Status = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("DigitalInput1Status"));
            DigitalInput2Status = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("DigitalInput2Status"));
            BatteryLevelCritical = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("BatteryLevelCritical"));
            GeneralAlarm = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("GeneralAlarm"));
            AlarmSensor1 = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("AlarmSensor1"));
            AlarmSensor2 = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("AlarmSensor2"));
            RTCError = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("RTCError"));
            AlarmLogged = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("AlarmLogged"));
            CommunicationError = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("CommunicationError"));
            ConversionError = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("ConversionError"));
        }

        public void SetupValidations(RETIAMMViewModelBase context)
        {
            SelectedDigitalOutputModes.SetValidationContext(context);
            context.AddValidationForFatal(() => SelectedDigitalOutputModes)
                   .When(() => SelectedDigitalOutputModes.Value == null);

            context.AddValidationForMismatch(() => SelectedDigitalOutputModes)
                    .When(() =>
                    {
                        bool isMismatch = false;
                        if (_digitalOutputSettings.Mode.IsValid)
                            isMismatch = SelectedDigitalOutputModes.Value.With(x => x.Key) != _digitalOutputSettings.Mode.Value;
                        return isMismatch;
                    });

            SelectedDigitalOutputPrescaler.SetValidationContext(context);
            context.AddValidationForFatal(() => SelectedDigitalOutputPrescaler)
                   .When(() => SelectedDigitalOutputPrescaler.Value == null);
            context.AddValidationForMismatch(() => SelectedDigitalOutputPrescaler)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.Prescaler.IsValid)
                           isMismatch = SelectedDigitalOutputPrescaler.Value.With(x => x.Key) != _digitalOutputSettings.Prescaler.Value;
                       return isMismatch;
                   });

            SelectedDigitalOutputVolumeIdentifier.SetValidationContext(context);
            context.AddValidationForFatal(() => SelectedDigitalOutputVolumeIdentifier)
                   .When(() => SelectedDigitalOutputVolumeIdentifier.Value == null);
            context.AddValidationForMismatch(() => SelectedDigitalOutputVolumeIdentifier)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.VolumeIdentifier.IsValid)
                           isMismatch = SelectedDigitalOutputVolumeIdentifier.Value.With(x => x.Key) != _digitalOutputSettings.VolumeIdentifier.Value;
                       return isMismatch;
                   });

            SelectedDigitalOutputCommandState.SetValidationContext(context);
            context.AddValidationForFatal(() => SelectedDigitalOutputCommandState)
                   .When(() => SelectedDigitalOutputCommandState.Value == null);
            context.AddValidationForMismatch(() => SelectedDigitalOutputCommandState)
                    .When(() =>
                    {
                        bool isMismatch = false;
                        if (_digitalOutputSettings.CommandState.IsValid)
                            isMismatch = SelectedDigitalOutputCommandState.Value.With(x => x.Key) != _digitalOutputSettings.CommandState.Value;
                        return isMismatch;
                    });

            DigitalOutputCommandLength.SetValidationContext(context);

            context.AddValidationForFatal(() => DigitalOutputCommandLength)
                   .When(() => DigitalOutputCommandLength.Value == null);

            context.AddValidationForMismatch(() => DigitalOutputCommandLength)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.CommandLength.IsValid)
                           isMismatch = DigitalOutputCommandLength.Value != _digitalOutputSettings.CommandLength.Value;
                       return isMismatch;
                   });

            DigitalOutputCommandPeriod.SetValidationContext(context);

            context.AddValidationForFatal(() => DigitalOutputCommandPeriod)
                   .When(() => DigitalOutputCommandPeriod.Value == null);

            context.AddValidationForMismatch(() => DigitalOutputCommandPeriod)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.CommandPeriod.IsValid)
                           isMismatch = DigitalOutputCommandPeriod.Value != _digitalOutputSettings.CommandPeriod.Value;
                       return isMismatch;
                   });

            DigitalInput1Status.SetValidationContext(context);
            context.AddValidationForMismatch(() => DigitalInput1Status)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = DigitalInput1Status.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.DigitalInput1Status);
                       return isMismatch;
                   });

            DigitalInput2Status.SetValidationContext(context);
            context.AddValidationForMismatch(() => DigitalInput2Status)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = DigitalInput2Status.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.DigitalInput2Status);
                       return isMismatch;
                   });


            BatteryLevelCritical.SetValidationContext(context);
            context.AddValidationForMismatch(() => BatteryLevelCritical)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = BatteryLevelCritical.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelCritical);
                       return isMismatch;
                   });

            AlarmSensor1.SetValidationContext(context);
            context.AddValidationForMismatch(() => AlarmSensor1)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = AlarmSensor1.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.AlarmSensor1);
                       return isMismatch;
                   });

            AlarmSensor2.SetValidationContext(context);
            context.AddValidationForMismatch(() => AlarmSensor2)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = AlarmSensor2.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.AlarmSensor2);
                       return isMismatch;
                   });

            RTCError.SetValidationContext(context);
            context.AddValidationForMismatch(() => RTCError)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = RTCError.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.RTCError);
                       return isMismatch;
                   });

            GeneralAlarm.SetValidationContext(context);
            context.AddValidationForMismatch(() => GeneralAlarm)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = GeneralAlarm.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.GeneralAlarm);
                       return isMismatch;
                   });

            AlarmLogged.SetValidationContext(context);
            context.AddValidationForMismatch(() => AlarmLogged)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = AlarmLogged.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.AlarmLogged);
                       return isMismatch;
                   });

            CommunicationError.SetValidationContext(context);
            context.AddValidationForMismatch(() => CommunicationError)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = CommunicationError.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.CommunicationError);
                       return isMismatch;
                   });

            ConversionError.SetValidationContext(context);
            context.AddValidationForMismatch(() => ConversionError)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (_digitalOutputSettings.DiagnosticsFlags.IsValid)
                           isMismatch = ConversionError.Value != _digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.ConversionError);
                       return isMismatch;
                   });
        }

        public void Bind(IMiniDLDigitalOutputSettings digitalOutputSettings)
        {
            base.Bind();

            _digitalOutputSettings = digitalOutputSettings;

            if (_digitalOutputSettings.Mode.IsValid)
                SelectedDigitalOutputModes.SetValue(DigitalOutputModes.FirstOrDefault(x => x.Key == _digitalOutputSettings.Mode.Value), _digitalOutputSettings.Mode.ValueException);
            else
                SelectedDigitalOutputModes.SetValue(null, _digitalOutputSettings.Mode.ValueException);

            if (_digitalOutputSettings.Prescaler.IsValid)
                SelectedDigitalOutputPrescaler.SetValue(DigitalOutputPrescalers.FirstOrDefault(x => x.Key == _digitalOutputSettings.Prescaler.Value), _digitalOutputSettings.Prescaler.ValueException);
            else
                SelectedDigitalOutputPrescaler.SetValue(null, _digitalOutputSettings.Prescaler.ValueException);

            if (_digitalOutputSettings.VolumeIdentifier.IsValid)
                SelectedDigitalOutputVolumeIdentifier.SetValue(DigitalOutputVolumeIdentifiers.FirstOrDefault(x => x.Key == _digitalOutputSettings.VolumeIdentifier.Value), _digitalOutputSettings.VolumeIdentifier.ValueException);
            else
                SelectedDigitalOutputVolumeIdentifier.SetValue(null, _digitalOutputSettings.VolumeIdentifier.ValueException);

            if (_digitalOutputSettings.CommandState.IsValid)
                SelectedDigitalOutputCommandState.SetValue(DigitalOutputCommandStates.FirstOrDefault(x => x.Key == _digitalOutputSettings.CommandState.Value), _digitalOutputSettings.CommandState.ValueException);
            else
                SelectedDigitalOutputCommandState.SetValue(null, _digitalOutputSettings.CommandState.ValueException);

            if (_digitalOutputSettings.CommandLength.IsValid)
                DigitalOutputCommandLength.SetValue(_digitalOutputSettings.CommandLength.Value, _digitalOutputSettings.CommandLength.ValueException);
            else
                DigitalOutputCommandLength.SetValue(null, _digitalOutputSettings.CommandLength.ValueException);

            if (_digitalOutputSettings.CommandPeriod.IsValid)
                DigitalOutputCommandPeriod.SetValue(_digitalOutputSettings.CommandPeriod.Value, _digitalOutputSettings.CommandPeriod.ValueException);
            else
                DigitalOutputCommandPeriod.SetValue(null, _digitalOutputSettings.CommandPeriod.ValueException);

            DigitalInput1Status.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.DigitalInput1Status), _digitalOutputSettings.DiagnosticsFlags.ValueException);
            DigitalInput2Status.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.DigitalInput2Status), _digitalOutputSettings.DiagnosticsFlags.ValueException);
            BatteryLevelCritical.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelCritical), _digitalOutputSettings.DiagnosticsFlags.ValueException);
            GeneralAlarm.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.GeneralAlarm), _digitalOutputSettings.DiagnosticsFlags.ValueException);
            AlarmSensor1.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.AlarmSensor1), _digitalOutputSettings.DiagnosticsFlags.ValueException);
            AlarmSensor2.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.AlarmSensor2), _digitalOutputSettings.DiagnosticsFlags.ValueException);
            RTCError.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.RTCError), _digitalOutputSettings.DiagnosticsFlags.ValueException);
            AlarmLogged.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.AlarmLogged), _digitalOutputSettings.DiagnosticsFlags.ValueException);
            CommunicationError.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.CommunicationError), _digitalOutputSettings.DiagnosticsFlags.ValueException);
            ConversionError.SetValue(_digitalOutputSettings.DiagnosticsFlags.Value.GetFlag(CurrentDiagnosticsValues.ConversionError), _digitalOutputSettings.DiagnosticsFlags.ValueException);

            Validate();
            AcceptChanges();
        }

        public CurrentDiagnosticsFlags GetCurrentDiagnosticsFlag()
        {
            CurrentDiagnosticsFlags diag = new CurrentDiagnosticsFlags();
            diag.SetFlag(CurrentDiagnosticsValues.DigitalInput1Status, DigitalInput1Status.Value);
            diag.SetFlag(CurrentDiagnosticsValues.DigitalInput2Status, DigitalInput2Status.Value);
            diag.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, BatteryLevelCritical.Value);
            diag.SetFlag(CurrentDiagnosticsValues.GeneralAlarm, GeneralAlarm.Value);
            diag.SetFlag(CurrentDiagnosticsValues.AlarmSensor1, AlarmSensor1.Value);
            diag.SetFlag(CurrentDiagnosticsValues.AlarmSensor2, AlarmSensor2.Value);
            diag.SetFlag(CurrentDiagnosticsValues.RTCError, RTCError.Value);
            diag.SetFlag(CurrentDiagnosticsValues.AlarmLogged, AlarmLogged.Value);
            diag.SetFlag(CurrentDiagnosticsValues.CommunicationError, CommunicationError.Value);
            diag.SetFlag(CurrentDiagnosticsValues.ConversionError, ConversionError.Value);

            return diag;
        }

        public ObservableCollectionEx<KVPair<MiniDLDigitalOutputMode, string>> DigitalOutputModes { get; protected set; }
        public RETIAMMValueInfo<KVPair<MiniDLDigitalOutputMode, string>> SelectedDigitalOutputModes { get; protected set; }

        public ObservableCollectionEx<KVPair<MiniDLDigitalOutputPrescalers, string>> DigitalOutputPrescalers { get; protected set; }
        public RETIAMMValueInfo<KVPair<MiniDLDigitalOutputPrescalers, string>> SelectedDigitalOutputPrescaler { get; protected set; }

        public ObservableCollectionEx<KVPair<MiniDLDigitalOutputVolumeIdentifier, string>> DigitalOutputVolumeIdentifiers { get; protected set; }
        public RETIAMMValueInfo<KVPair<MiniDLDigitalOutputVolumeIdentifier, string>> SelectedDigitalOutputVolumeIdentifier { get; protected set; }

        public ObservableCollectionEx<KVPair<MiniDLDigitalOutputCommandState, string>> DigitalOutputCommandStates { get; protected set; }
        public RETIAMMValueInfo<KVPair<MiniDLDigitalOutputCommandState, string>> SelectedDigitalOutputCommandState { get; protected set; }

        public UShortValidator DigitalOutputCommandLengthValidator { get; protected set; }
        public RETIAMMValueInfo<ushort?> DigitalOutputCommandLength { get; protected set; }

        public UShortValidator DigitalOutputCommandPeriodValidator { get; protected set; }
        public RETIAMMValueInfo<ushort?> DigitalOutputCommandPeriod { get; protected set; }

        public RETIAMMValueInfo<bool> DigitalInput1Status { get; protected set; }

        public RETIAMMValueInfo<bool> DigitalInput2Status { get; protected set; }

        public RETIAMMValueInfo<bool> BatteryLevelCritical { get; protected set; }

        public RETIAMMValueInfo<bool> GeneralAlarm { get; protected set; }

        public RETIAMMValueInfo<bool> AlarmSensor1 { get; protected set; }

        public RETIAMMValueInfo<bool> AlarmSensor2 { get; protected set; }

        public RETIAMMValueInfo<bool> RTCError { get; protected set; }

        public RETIAMMValueInfo<bool> AlarmLogged { get; protected set; }

        public RETIAMMValueInfo<bool> CommunicationError { get; protected set; }

        public RETIAMMValueInfo<bool> ConversionError { get; protected set; }
    }
}
