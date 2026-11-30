using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Extensions;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Helpers;
using System.Linq.Expressions;
using RETIAMM.Common.IValue;
using System.Globalization;
using RETIAMM.Common.Observable;
using DBEnum;
using System.Windows;
using System.Net;
using RETIAMM.Common.Events;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.Controls.Alarms
{
    public class AlarmThresholdViewModel : RETIAMMViewModelBase
    {
        private MiniDLAlarmThreshold _initialAlarmTh;

        public AlarmThresholdViewModel()
            : this(null, null, null, false)
        {
        }

        public AlarmThresholdViewModel(RETIAMMViewModelBase parent, string propertyName, MiniDLAlarmThreshold alarmTh, bool isReadOnly)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            Bind(alarmTh, true, isReadOnly);
            AcceptChanges();
        }

        protected override void Initialize()
        {
            AlarmThreshold = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("AlarmThreshold"));

            SelectedAlarmEnable = new RETIAMMValueInfo<KVStringPair>(this, FormatValidationPropertyWithParentPropertyName(SelectedAlarmEnablePropertyChangeArgs.PropertyName));
            SelectedAlarmEnable.ValueChanged += new EventHandler<EventArgs>(SelectedAlarmEnable_ValueChanged).MakeWeak(eh => SelectedAlarmEnable.ValueChanged -= eh);

            AlarmEnable = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("AlarmEnable"));
            EventEnable = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("EventEnable"));

            ListAlarmEnable = ObservableCollectionsHelper.UIMiniDLAlarmTypes();

            SelectedAlarmEnable.SetValue(ListAlarmEnable.FirstOrDefault(x => x.Key == DBEnum<MiniDLAlarmTypes>.GetDBValue(MiniDLAlarmTypes.Disable)));
        }

        public void SetupValidations(RETIAMMViewModelBase context)
        {
            context.AddValidationForFatal(() => AlarmThreshold)
                   .When(() => SelectedAlarmTypeKeyIndex != 0 && AlarmThreshold.Value.IsNullOrWhiteSpace());

            context.AddValidationForMismatch(() => AlarmThreshold)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (SelectedAlarmTypeKeyIndex != 0 && IsDeviceAlarmThresholdsValid)
                       {
                           float initialAlarmThresholdDeviceValue = _initialAlarmTh != null ? _initialAlarmTh.ThresholdValue : 0;
                           isMismatch = AlarmThreshold.Value.TryParseAsFloat() != initialAlarmThresholdDeviceValue;
                       }

                       return isMismatch;
                   });

            AlarmThreshold.SetValidationContext(context);

            SelectedAlarmEnable.SetValidationContext(context);
            context.AddValidationForMismatch(() => SelectedAlarmEnable)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (IsDeviceAlarmThresholdsValid)
                       {
                           int selectedAlaramEnableKey = 0;
                           int.TryParse(SelectedAlarmEnable.Value.With(x => x.Key), out selectedAlaramEnableKey);
                           isMismatch = selectedAlaramEnableKey != _deviceAlarm;
                       }

                       return isMismatch;
                   });
        }

        public void Bind(MiniDLAlarmThreshold alarmTh, bool isDeviceAlarmThresholdsValid, bool isReadOnly)
        {
            _initialAlarmTh = alarmTh;
            _comboReadOnly = isReadOnly;
            _textBoxReadOnly = isReadOnly;
            IsDeviceAlarmThresholdsValid = isDeviceAlarmThresholdsValid;

            base.Bind();

            AlarmThreshold.SetValue(alarmTh.With(x => x.ThresholdValue).ToStringNullIfZero());
            _deviceValue = AlarmThreshold.Value;

            bool hasAlarmThValue = alarmTh != null;

            AlarmEnable.SetValue(hasAlarmThValue ? alarmTh.AlarmEnabled : false);
            EventEnable.SetValue(hasAlarmThValue ? alarmTh.EventEnabled : false);

            SelectedAlarmTypeKeyIndex = GetAlarmType(EventEnable.Value, AlarmEnable.Value);
            _deviceAlarm = SelectedAlarmTypeKeyIndex;

            SelectedAlarmEnable.SetValue(ListAlarmEnable.FirstOrDefault(x => x.Key == SelectedAlarmTypeKeyIndex.ToString()));

            Validate();
        }

        public RETIAMMValueInfo<string> AlarmThreshold { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> SelectedAlarmEnable { get; protected set; }

        public KvpStringObservableCollection ListAlarmEnable { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs SelectedAlarmEnablePropertyChangeArgs = ValueInfoPropertyChangedEventArgs.Create<AlarmThresholdViewModel>(x => x.SelectedAlarmEnable);

        public int SelectedAlarmTypeKeyIndex { get; protected set; }

        private int _deviceAlarm;
        private string _deviceValue = string.Empty;

        public RETIAMMValueInfo<bool> AlarmEnable { get; protected set; }

        public RETIAMMValueInfo<bool> EventEnable { get; protected set; }

        public bool IsDeviceAlarmThresholdsValid { get; protected set; }

        private bool _comboReadOnly;
        public bool ComboReadOnly
        {
            get { return _comboReadOnly; }
            set
            {
                _comboReadOnly = value;
                OnPropertyChanged(() => ComboReadOnly);
            }
        }

        private bool _textBoxReadOnly;
        public bool TextBoxReadOnly
        {
            get { return _textBoxReadOnly; }
            set
            {
                _textBoxReadOnly = value;
                OnPropertyChanged(() => TextBoxReadOnly);
            }
        }

        public void NotifyChanges()
        {
            OnPropertyChanged(() => AlarmThreshold);
            OnPropertyChanged(() => SelectedAlarmEnable);
        }

        private void SelectedAlarmEnable_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                KVStringPair selectedValue = SelectedAlarmEnable.Value;
                if (selectedValue != null)
                    SelectedAlarmTypeKeyIndex = int.Parse(selectedValue.Key);
                else
                {
                    SelectedAlarmTypeKeyIndex = 0;
                    SelectedAlarmEnable.SetValue(ListAlarmEnable.FirstOrDefault(x => x.Key == SelectedAlarmTypeKeyIndex.ToString()));
                }

                switch (SelectedAlarmTypeKeyIndex)
                {
                    case 0:
                        AlarmEnable.SetValue(false);
                        EventEnable.SetValue(false);
                        AlarmThreshold.SetValue(string.Empty);
                        break;

                    case 1:
                        AlarmEnable.SetValue(false);
                        EventEnable.SetValue(true);
                        break;

                    case 2:
                        AlarmEnable.SetValue(true);
                        EventEnable.SetValue(true);
                        break;
                }

                this.AlarmThreshold.ValidationContext.Validate(this.AlarmThreshold.PropertyName, this.AlarmThreshold);

                TextBoxReadOnly = (SelectedAlarmTypeKeyIndex == 0 ? true : false);
            }
        }

        private int GetAlarmType(bool eventEnable, bool alarmEnable)
        {
            int _event = eventEnable ? 1 : 0;
            int _alarm = alarmEnable ? 1 : 0;

            return _event + _alarm;
        }
    }
}