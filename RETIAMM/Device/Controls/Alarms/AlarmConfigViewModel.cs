using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Extensions;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System.Linq.Expressions;
using RETIAMM.Common.IValue;

namespace RETIAMM.Device.Controls.Alarms
{
    public class AlarmConfigViewModel : RETIAMMViewModelBase
    {
        private bool _isReadOnly;

        public AlarmConfigViewModel()
            : this(null, null, false, null)
        {
        }

        public AlarmConfigViewModel(RETIAMMViewModelBase parent, string propertyName, bool isReadOnly, IDeviceValue<MiniDLAlarmThresholds> alarmThres)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            Bind(alarmThres, isReadOnly);
            AcceptChanges();
        }

        protected override void Initialize()
        {
            FaultThresholdHigh = new AlarmThresholdViewModel(this, FormatValidationPropertyWithParentPropertyName(FaultThresholdHighArgs.PropertyName), null, _isReadOnly);
            FaultThresholdLow = new AlarmThresholdViewModel(this, FormatValidationPropertyWithParentPropertyName(FaultThresholdLowArgs.PropertyName), null, _isReadOnly);
            AlarmThresholdHigh = new AlarmThresholdViewModel(this, FormatValidationPropertyWithParentPropertyName(AlarmThresholdHighArgs.PropertyName), null, _isReadOnly);
            AlarmThresholdHighHigh = new AlarmThresholdViewModel(this, FormatValidationPropertyWithParentPropertyName(AlarmThresholdHighHighArgs.PropertyName), null, _isReadOnly);
            AlarmThresholdLow = new AlarmThresholdViewModel(this, FormatValidationPropertyWithParentPropertyName(AlarmThresholdLowArgs.PropertyName), null, _isReadOnly);
            AlarmThresholdLowLow = new AlarmThresholdViewModel(this, FormatValidationPropertyWithParentPropertyName(AlarmThresholdLowLowArgs.PropertyName), null, _isReadOnly);
            SignalId = 0;
        }

        public void SetupValidations(RETIAMMViewModelBase context)
        {
            FaultThresholdHigh.SetupValidations(context);
            AlarmThresholdHighHigh.SetupValidations(context);
            AlarmThresholdHigh.SetupValidations(context);
            AlarmThresholdLow.SetupValidations(context);
            AlarmThresholdLowLow.SetupValidations(context);
            FaultThresholdLow.SetupValidations(context);
        }

        public void Bind(IDeviceValue<MiniDLAlarmThresholds> alarmThres, bool isReadOnly)
        {
            _isReadOnly = isReadOnly;

            base.Bind();

            bool hasAlarmThresholdsValue = alarmThres.With(x => x.Value) != null;

            FaultThresholdHigh.Bind(hasAlarmThresholdsValue ? alarmThres.Value.FaultHigh : null, alarmThres.With(x => x.IsValid), _isReadOnly);
            FaultThresholdLow.Bind(hasAlarmThresholdsValue ? alarmThres.Value.FaultLow : null, alarmThres.With(x => x.IsValid), _isReadOnly);
            AlarmThresholdHigh.Bind(hasAlarmThresholdsValue ? alarmThres.Value.AlarmHigh : null, alarmThres.With(x => x.IsValid), _isReadOnly);
            AlarmThresholdHighHigh.Bind(hasAlarmThresholdsValue ? alarmThres.Value.AlarmHighHigh : null, alarmThres.With(x => x.IsValid), _isReadOnly);
            AlarmThresholdLow.Bind(hasAlarmThresholdsValue ? alarmThres.Value.AlarmLow : null, alarmThres.With(x => x.IsValid), _isReadOnly);
            AlarmThresholdLowLow.Bind(hasAlarmThresholdsValue ? alarmThres.Value.AlarmLowLow : null, alarmThres.With(x => x.IsValid), _isReadOnly);

            SignalId = hasAlarmThresholdsValue ? alarmThres.Value.SignalId : 0;

            Validate();
        }

        public MiniDLAlarmThresholds GetValues()
        {
            MiniDLAlarmThresholds thresholds = new MiniDLAlarmThresholds();

            thresholds.SignalId = SignalId;
            thresholds.FaultHigh.ThresholdValue = FaultThresholdHigh.AlarmThreshold.Value.TryParseAsFloat() ?? 0;
            thresholds.AlarmHigh.ThresholdValue = AlarmThresholdHigh.AlarmThreshold.Value.TryParseAsFloat() ?? 0;
            thresholds.AlarmHighHigh.ThresholdValue = AlarmThresholdHighHigh.AlarmThreshold.Value.TryParseAsFloat() ?? 0;
            thresholds.FaultLow.ThresholdValue = FaultThresholdLow.AlarmThreshold.Value.TryParseAsFloat() ?? 0;
            thresholds.AlarmLow.ThresholdValue = AlarmThresholdLow.AlarmThreshold.Value.TryParseAsFloat() ?? 0;
            thresholds.AlarmLowLow.ThresholdValue = AlarmThresholdLowLow.AlarmThreshold.Value.TryParseAsFloat() ?? 0;

            thresholds.FaultHigh.AlarmEnabled = FaultThresholdHigh.AlarmEnable.Value;
            thresholds.FaultHigh.EventEnabled = FaultThresholdHigh.EventEnable.Value;
            thresholds.AlarmHigh.AlarmEnabled = AlarmThresholdHigh.AlarmEnable.Value;
            thresholds.AlarmHigh.EventEnabled = AlarmThresholdHigh.EventEnable.Value;
            thresholds.AlarmHighHigh.AlarmEnabled = AlarmThresholdHighHigh.AlarmEnable.Value;
            thresholds.AlarmHighHigh.EventEnabled = AlarmThresholdHighHigh.EventEnable.Value;
            thresholds.FaultLow.AlarmEnabled = FaultThresholdLow.AlarmEnable.Value;
            thresholds.FaultLow.EventEnabled = FaultThresholdLow.EventEnable.Value;
            thresholds.AlarmLow.AlarmEnabled = AlarmThresholdLow.AlarmEnable.Value;
            thresholds.AlarmLow.EventEnabled = AlarmThresholdLow.EventEnable.Value;
            thresholds.AlarmLowLow.AlarmEnabled = AlarmThresholdLowLow.AlarmEnable.Value;
            thresholds.AlarmLowLow.EventEnabled = AlarmThresholdLowLow.EventEnable.Value;

            return thresholds;
        }

        public AlarmThresholdViewModel FaultThresholdHigh { get; protected set; }
        private static readonly ValueInfoPropertyChangedEventArgs FaultThresholdHighArgs = ValueInfoPropertyChangedEventArgs.Create<AlarmConfigViewModel>(x => x.FaultThresholdHigh);

        public AlarmThresholdViewModel FaultThresholdLow { get; private set; }
        private static readonly ValueInfoPropertyChangedEventArgs FaultThresholdLowArgs = ValueInfoPropertyChangedEventArgs.Create<AlarmConfigViewModel>(x => x.FaultThresholdLow);

        public AlarmThresholdViewModel AlarmThresholdHigh { get; private set; }
        private static readonly ValueInfoPropertyChangedEventArgs AlarmThresholdHighArgs = ValueInfoPropertyChangedEventArgs.Create<AlarmConfigViewModel>(x => x.AlarmThresholdHigh);

        public AlarmThresholdViewModel AlarmThresholdHighHigh { get; private set; }
        private static readonly ValueInfoPropertyChangedEventArgs AlarmThresholdHighHighArgs = ValueInfoPropertyChangedEventArgs.Create<AlarmConfigViewModel>(x => x.AlarmThresholdHighHigh);

        public AlarmThresholdViewModel AlarmThresholdLow { get; private set; }
        private static readonly ValueInfoPropertyChangedEventArgs AlarmThresholdLowArgs = ValueInfoPropertyChangedEventArgs.Create<AlarmConfigViewModel>(x => x.AlarmThresholdLow);

        public AlarmThresholdViewModel AlarmThresholdLowLow { get; private set; }
        private static readonly ValueInfoPropertyChangedEventArgs AlarmThresholdLowLowArgs = ValueInfoPropertyChangedEventArgs.Create<AlarmConfigViewModel>(x => x.AlarmThresholdLowLow);

        public uint SignalId { get; private set; }
    }
}