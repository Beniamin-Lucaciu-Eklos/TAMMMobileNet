using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using DBEnum;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.BL.Settings;
using RETIAMM.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.WorkOrder;
using System.Collections;
using RETIAMM.Device.Controls.Alarms;
using RETIAMM.Device.Controls.WakeUp;
using RETIAMM.MVVM.Views;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.WorkOrder;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;
using RETIAMM.Device.Controls.Communication.Sim;
using RETIAMM.Device.ActivityPerformers;
using RETIAMM.Device.ViewModels.Datalogger.AdvancedSettings;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class NewInstallationForDataloggerViewModel : DeviceActivityWriteBaseViewModel
    {
        private DispatcherTimer _tmrDateNow;
        private TimeSpan? _defaultStartOfConventionalGasDay;
        private const float MinPulseWeight = 0.001f;
        private const float MaxPulseWeight = 100f;

        public NewInstallationForDataloggerViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.Installation, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _tmrDateNow = new DispatcherTimer();
            _tmrDateNow.Interval = TimeSpan.FromSeconds(1);
            _tmrDateNow.Tick += new EventHandler(TmrDateNow_Tick);

            PlantCode = new RETIAMMValueInfo<string>(this, "PlantCode");
            InstallationDateTime = new RETIAMM.RETIAMMValueInfo<string>(this, "InstallationDateTime");
            TimeZone = new RETIAMMValueInfo<KVStringPair>(this, "TimeZone");
            TimeZone.ValueChanged += new EventHandler<EventArgs>(TimeZone_PropertyChanged).MakeWeak(eh => TimeZone.ValueChanged -= eh);
            DaylightSavingsEnabled = new RETIAMMValueInfo<bool>(this, "DaylightSavingsEnabled");
            DaylightSavingsEnabled.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            StartOfConventionalGasDay = new RETIAMMValueInfo<KVPair<TimeSpan?, string>>(this, "StartOfConventionalGasDay");

            SimICCID = new RETIAMMValueInfo<string>(this, "SimICCID");

            SimTelephoneNumber = new RETIAMMValueInfo<string>(this, "SimTelephoneNumber");

            SimPin = new SimPinViewModel(this, PinArgs.PropertyName, WorkOrder, null, false);

            WakeUps = new WakeUpsViewModel(this, WakeUpsArgs.PropertyName, WorkOrder);

            APN = new RETIAMMValueInfo<string>(this, "APN");
            Username = new RETIAMMValueInfo<string>(this, "Username");
            Username.ValueChanged += new EventHandler<EventArgs>(Username_ValueChanged).MakeWeak(eh => Username.ValueChanged -= eh);
            Password = new RETIAMMValueInfo<string>(this, "Password");
            Password.ValueChanged += new EventHandler<EventArgs>(Password_ValueChanged).MakeWeak(eh => Password.ValueChanged -= eh);

            LoadDemographicsData();

            AddressesSetting1 = new MiniDLAddressesSettingViewModel(this, AddressesSetting1Args.PropertyName, 0, string.Empty);
            AddressesSetting2 = new MiniDLAddressesSettingViewModel(this, AddressesSetting2Args.PropertyName, 0, string.Empty);
            AddressesSetting3 = new MiniDLAddressesSettingViewModel(this, AddressesSetting3Args.PropertyName, 0, string.Empty);
            AddressesSetting4 = new MiniDLAddressesSettingViewModel(this, AddressesSetting4Args.PropertyName, 0, string.Empty);

            PulseWeightVM = new RETIAMMValueInfo<string>(this, "PulseWeightVM");

            RetryStrategy = new RETIAMMValueInfo<ushort>(this, "RetryStrategy");
            SelectedRetryStrategy = new RETIAMMValueInfo<KVStringPair>(this, SelectedRetryStrategyPropertyChangeArgs.PropertyName);
            SelectedRetryStrategy.ValueChanged += (new EventHandler<EventArgs>(SelectedRetryStrategy_ValueChanged)).MakeWeak(eh => SelectedRetryStrategy.ValueChanged -= eh);

            ListRetryStrategy = ObservableCollectionsHelper.UIEMiniDLRetryStrategies();

            Sensor1AlarmThresholds = new AlarmConfigViewModel(this, Sensor1AlarmThresholdsArgs.PropertyName, false, null);
            Sensor2AlarmThresholds = new AlarmConfigViewModel(this, Sensor2AlarmThresholdsArgs.PropertyName, false, null);

            Sensor1UpThreshold = new RETIAMMValueInfo<string>(this, "Sensor1UpThreshold");
            Sensor2UpThreshold = new RETIAMMValueInfo<string>(this, "Sensor2UpThreshold");
            Sensor1LowThreshold = new RETIAMMValueInfo<string>(this, "Sensor1LowThreshold");
            Sensor2LowThreshold = new RETIAMMValueInfo<string>(this, "Sensor2LowThreshold");

            MiniDLLoggingSettingsSlave3 = new MiniDLSlaveLoggingSettingsViewModel(this, "MiniDLLoggingSettingsSlave3", Activity.Device.Model);
            MiniDLLoggingSettingsSlave4 = new MiniDLSlaveLoggingSettingsViewModel(this, "MiniDLLoggingSettingsSlave4", Activity.Device.Model);
            MiniDLLoggingSettingsSlave5 = new MiniDLSlaveLoggingSettingsViewModel(this, "MiniDLLoggingSettingsSlave5", Activity.Device.Model);

            PeriodicStrategyDelayBetweenCallsMinutes = new RETIAMMValueInfo<ushort?>(this, "PeriodicStrategyDelayBetweenCallsMinutes");
            PeriodicStrategyDelayBetweenCallRetriesSeconds = new RETIAMMValueInfo<ushort?>(this, "PeriodicStrategyDelayBetweenCallRetriesSeconds");
            PeriodicStrategyNumberOfCallRetries = new RETIAMMValueInfo<ushort?>(this, "PeriodicStrategyNumberOfCallRetries");

            AnalysisData = new MiniDLAnalysisDataViewModel(this, "AnalysisData");

            HeaderTitle = ResourcesHelper.FindResourceString("NewInstallation");
            HeaderIcon = ResourcesHelper.ImageHeaderNewInstallation;
        }

        private void LoadDemographicsData()
        {
            StartOfConventionalGasDays = new ObservableCollectionEx<KVPair<TimeSpan?, string>>();
            _defaultStartOfConventionalGasDay = CFGNEGDB.GetDefaultStartOfConventionalGasDay(WorkOrder.Organizer.IDN);
            LoadStartOfConventionalGasDays(null);
        }

        private void LoadStartOfConventionalGasDays(TimeSpan? additionalEntry)
        {
            StartOfConventionalGasDays.ClearAndAddRange(ObservableCollectionsHelper.UIStartOfConventionalGasDays(additionalEntry));
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForDaylightSavingsEnabled(DaylightSavingsEnabled, () => WorkOrder);

            this.AddValidationForStartOfConventionalGasDay(StartOfConventionalGasDay, () => WorkOrder);

            WakeUps.SetupValidations(this);

            SimPin.SetupValidations(this);

            this.AddValidationForSimICCID(SimICCID, () => WorkOrder, true);

            this.AddValidationForAPN(APN, () => WorkOrder, true);

            this.AddValidationForUsername(Username, () => WorkOrder);

            this.AddValidationForPassword(Password, () => WorkOrder);

            this.AddValidationForPlantCode(PlantCode, () => WorkOrder);

            this.AddValidationForSelectedRetryStrategy(SelectedRetryStrategy, () => WorkOrder);

            AddressesSetting1.SetupValidations(this);
            AddressesSetting2.SetupValidations(this);
            AddressesSetting3.SetupValidations(this);
            AddressesSetting4.SetupValidations(this);

            this.AddValidationForPulseWeightWithRangeFloatProperty(PulseWeightVM, () => WorkOrder, MinPulseWeight, MaxPulseWeight);

            Sensor1AlarmThresholds.SetupValidations(this);
            Sensor2AlarmThresholds.SetupValidations(this);

            this.AddValidationForSensor1UpThreshold(Sensor1UpThreshold, () => WorkOrder);

            this.AddValidationForSensor1LowThreshold(Sensor1LowThreshold, () => WorkOrder);

            this.AddValidationForSensor2UpThreshold(Sensor2UpThreshold, () => WorkOrder);

            this.AddValidationForSensor2LowThreshold(Sensor2LowThreshold, () => WorkOrder);

            MiniDLLoggingSettingsSlave3.SetupValidations(this, WorkOrder.Device.MiniDL.Slave3LoggingSettings);
            MiniDLLoggingSettingsSlave4.SetupValidations(this, WorkOrder.Device.MiniDL.Slave4LoggingSettings);
            MiniDLLoggingSettingsSlave5.SetupValidations(this, WorkOrder.Device.MiniDL.Slave5LoggingSettings);

            this.AddValidationForDataLoggerSimTelephoneNumber(SimTelephoneNumber, () => WorkOrder);

            this.AddValidationForPeriodicStrategyDelayBetweenCallsMinutes(PeriodicStrategyDelayBetweenCallsMinutes, () => WorkOrder);

            this.AddValidationForPeriodicStrategyDelayBetweenCallRetriesSeconds(PeriodicStrategyDelayBetweenCallRetriesSeconds, () => WorkOrder);

            this.AddValidationForPeriodicStrategyNumberOfCallRetries(PeriodicStrategyNumberOfCallRetries, () => WorkOrder);

            if (UIDeviceRules.IsMiniEVCDSupported(WorkOrder.Device.Model))
                AnalysisData.SetupValidations(this);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            _tmrDateNow.Start();

            PlantCode.SetValue(Device.MiniDL.PlantCode.Value.ToStringNullIfZero());

            IsSensor1ReadOnly = (WorkOrder.Device.MiniDL.Sensor1Type.Value == 0);
            IsSensor2ReadOnly = (WorkOrder.Device.MiniDL.Sensor2Type.Value == 0);

            BindDaylightSavings(activityDB.TimeZone.Value, activityDB.AutoDst.Value);

            TimeSpan? startOfConventionalGasDayToBeSelected = activityDB.StartOfConventionalGasDay.Value;

            if (startOfConventionalGasDayToBeSelected == null)
                startOfConventionalGasDayToBeSelected = WorkOrder.Device.StartOfConventionalGasDay.Value;

            if (startOfConventionalGasDayToBeSelected == null)
                startOfConventionalGasDayToBeSelected = _defaultStartOfConventionalGasDay;

            LoadStartOfConventionalGasDays(startOfConventionalGasDayToBeSelected);

            StartOfConventionalGasDay.SetValue(StartOfConventionalGasDays.FirstOrDefault(x => x.With(y => y.Key.PackTimeHHmm() == startOfConventionalGasDayToBeSelected.PackTimeHHmm())));

            WakeUps.WorkOrder = WorkOrder;
            WakeUps.AwakeningTime1.SetValue(activityDB.AwakeningTime1.Value);

            SimPin.WorkOrder = WorkOrder;
            SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            SimICCID.SetValue(WorkOrder.Device.ICCID.Value);
            SimTelephoneNumber.SetValue(activityDB.SimTelephoneNumber.Value);

            APN.SetValue(activityDB.Apn.Value);
            Username.SetValue(activityDB.ApnUsn.Value);
            Password.SetValue(activityDB.ApnPwd.Value);

            MiniDLLoggingSettingsSlave3.Bind(WorkOrder.Device.MiniDL.Slave3LoggingSettings);
            MiniDLLoggingSettingsSlave4.Bind(WorkOrder.Device.MiniDL.Slave4LoggingSettings);
            MiniDLLoggingSettingsSlave5.Bind(WorkOrder.Device.MiniDL.Slave5LoggingSettings);

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = WorkOrder.Device;

            if (WakeUps.AwakeningTime1.Value == null)
                device.AwakeningTime1.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime1.SetValue(ts));

            DaylightSavingsEnabled.SetValue(device.DaylightSavingsEnabled.Value);

            if (StartOfConventionalGasDay.Value.With(x => x.Key) == null)
                StartOfConventionalGasDay.SetValue(StartOfConventionalGasDays.FirstOrDefault(x => x.With(y => y.Key) == device.StartOfConventionalGasDay.Value));

            if (SimPin.SimPinValue.Value.IsNullOrEmpty())
                SimPin.SimPinValue.SetValue(device.SimPin.Value.FormatAsUIPin());

            if (SimICCID.Value.IsNullOrEmpty())
                SimICCID.SetValue(device.ICCID.Value);

            if (APN.Value.IsNullOrEmpty())
                APN.SetValue(device.Apn.Value);

            if (Username.Value.IsNullOrEmpty())
                Username.SetValue(device.Username.Value);

            if (Password.Value.IsNullOrEmpty())
                Password.SetValue(device.Password.Value);

            if (!device.MiniDL.RetryStrategy.IsNullOrWhiteSpace())
            {
                RetryStrategy.SetValue(device.MiniDL.RetryStrategy.Value);
                SelectedRetryStrategy.SetValue(ListRetryStrategy.FirstOrDefault(x => x.Key == RetryStrategy.Value.ToString()));

            }

            AddressesSetting1.Bind(device.MiniDL.AddressTypeSet1.Value, device.MiniDL.AddressSet1.Value);
            AddressesSetting2.Bind(device.MiniDL.AddressTypeSet2.Value, device.MiniDL.AddressSet2.Value);
            AddressesSetting3.Bind(device.MiniDL.AddressTypeSet3.Value, device.MiniDL.AddressSet3.Value);
            AddressesSetting4.Bind(device.MiniDL.AddressTypeSet4.Value, device.MiniDL.AddressSet4.Value);

            PulseWeightVM.SetValue(Device.PulseWeightVM.IsValid ? Device.PulseWeightVM.Value.ToString() : null);

            Sensor1UpThreshold.SetValue((device.MiniDL.Sensor1UpperThreshold.IsValid ? device.MiniDL.Sensor1UpperThreshold.Value.ToStringNullIfZero() : string.Empty), device.MiniDL.Sensor1UpperThreshold.ValueException);
            Sensor1LowThreshold.SetValue((device.MiniDL.Sensor1LowerThreshold.IsValid ? device.MiniDL.Sensor1LowerThreshold.Value.ToStringNullIfZero() : string.Empty), device.MiniDL.Sensor1LowerThreshold.ValueException);
            Sensor2UpThreshold.SetValue((device.MiniDL.Sensor2UpperThreshold.IsValid ? device.MiniDL.Sensor2UpperThreshold.Value.ToStringNullIfZero() : string.Empty), device.MiniDL.Sensor2UpperThreshold.ValueException);
            Sensor2LowThreshold.SetValue((device.MiniDL.Sensor2LowerThreshold.IsValid ? device.MiniDL.Sensor2LowerThreshold.Value.ToStringNullIfZero() : string.Empty), device.MiniDL.Sensor2LowerThreshold.ValueException);

            Sensor1AlarmThresholds.Bind(device.MiniDL.Sensor1AlarmThresholds, IsSensor1ReadOnly);
            Sensor2AlarmThresholds.Bind(device.MiniDL.Sensor2AlarmThresholds, IsSensor2ReadOnly);

            if (SimTelephoneNumber.Value.IsNullOrEmpty())
                SimTelephoneNumber.SetValue(device.SimTelephoneNumber.Value);

            PeriodicStrategyDelayBetweenCallsMinutes.SetValue(device.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.IsValid ? (ushort?)device.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.Value : null);
            PeriodicStrategyDelayBetweenCallRetriesSeconds.SetValue(device.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.IsValid ? (ushort?)device.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.Value : null);
            PeriodicStrategyNumberOfCallRetries.SetValue(device.MiniDL.PeriodicStrategyNumberOfCallRetries.IsValid ? (ushort?)device.MiniDL.PeriodicStrategyNumberOfCallRetries.Value : null);

            if (UIDeviceRules.IsMiniEVCDSupported(WorkOrder.Device.Model))
                AnalysisData.Bind(device.MiniDL.AnalysisData);
        }

        private void BindDaylightSavings(KnownTimeZoneValues? knownTimeZone, AutoDSTValues? dst)
        {
            //SupportsDaylightSavingTime = knownTimeZone.SupportsDLS(); //Il tzone è stato tolto quindi per definizione è supportato

            DaylightSavingsEnabled.SetValue(SupportsDaylightSavingTime ? dst.With(x => x.Value == AutoDSTValues.Automatica) : false);
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (activityDB.AutoDst.IsValid)
                DaylightSavingsEnabled.SetValue(SupportsDaylightSavingTime ? activityDB.AutoDst.Value == AutoDSTValues.Automatica : false);

            if (activityDB.StartOfConventionalGasDay.IsValid)
            {
                if (activityDB.StartOfConventionalGasDay.Value != null)
                {
                    LoadStartOfConventionalGasDays(activityDB.StartOfConventionalGasDay.Value);
                    StartOfConventionalGasDay.SetValue(
                        StartOfConventionalGasDays.FirstOrDefault(x =>
                            x.With(y => y.Key.PackTimeHHmm() == activityDB.StartOfConventionalGasDay.Value.PackTimeHHmm())));
                }
                else
                {
                    LoadStartOfConventionalGasDays(null);
                    StartOfConventionalGasDay.SetValue(null);
                }
            }

            WakeUps.WorkOrder = WorkOrder;

            if (activityDB.AwakeningTime1.IsValid)
                WakeUps.AwakeningTime1.SetValue(activityDB.AwakeningTime1.Value);

            SimPin.WorkOrder = WorkOrder;

            if (activityDB.SimPin.IsValid)
                SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            if (activityDB.Iccid.IsValid)
                SimICCID.SetValue(activityDB.Iccid.Value);

            if (activityDB.SimTelephoneNumber.IsValid)
                SimTelephoneNumber.SetValue(activityDB.SimTelephoneNumber.Value);

            if (activityDB.Apn.IsValid)
                APN.SetValue(activityDB.Apn.Value);

            if (activityDB.ApnUsn.IsValid)
                Username.SetValue(activityDB.ApnUsn.Value);

            if (activityDB.ApnPwd.IsValid)
                Password.SetValue(activityDB.ApnPwd.Value);
        }


        private void Username_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                OnPropertyChanged(() => Password);
            }
        }

        private void Password_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                OnPropertyChanged(() => Username);
            }
        }

        private void SelectedRetryStrategy_ValueChanged(object sender, EventArgs e)
        {
            RetryStrategy.SetValue((SelectedRetryStrategy.Value == null ? (ushort)0 : Convert.ToUInt16(SelectedRetryStrategy.Value.Key)));
        }

        public RETIAMMValueInfo<string> PlantCode { get; protected set; }

        public RETIAMMValueInfo<ushort> RetryStrategy { get; protected set; }

        public RETIAMMValueInfo<string> InstallationDateTime { get; protected set; }

        private void TmrDateNow_Tick(object sender, EventArgs e)
        {
            ShowDateTime();
        }

        private void ShowDateTime()
        {
            string format = "G";
            InstallationDateTime.SetValue(DateTime.Now.ToString(format));
        }

        private KnownTimeZoneValues? KnownTimeZone
        {
            get
            {
                KnownTimeZoneValues? knownTimeZone = TimeZone.Value != null && TimeZone.Value.Value != null ? DBEnum<KnownTimeZoneValues>.ParseDBValue(TimeZone.Value.Key) : (KnownTimeZoneValues?)null;
                return knownTimeZone;
            }
        }

        public RETIAMMValueInfo<KVStringPair> TimeZone { get; protected set; }

        public ObservableCollectionEx<KVPair<TimeSpan?, string>> StartOfConventionalGasDays { get; protected set; }

        public RETIAMMValueInfo<bool> DaylightSavingsEnabled { get; protected set; }

        public RETIAMMValueInfo<KVPair<TimeSpan?, string>> StartOfConventionalGasDay { get; protected set; }

        public bool SupportsDaylightSavingTime
        {
            get { return true; }
            //set { _supportsDaylightSavingTime = value; OnPropertyChanged(() => SupportsDaylightSavingTime); }
        }

        private static readonly ValueInfoPropertyChangedEventArgs WakeUpsArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForDataloggerViewModel>(x => x.WakeUps);
        public WakeUpsViewModel WakeUps { get; set; }

        private bool _isSensor1ReadOnly;
        public bool IsSensor1ReadOnly { get { return _isSensor1ReadOnly; } set { _isSensor1ReadOnly = value; OnPropertyChanged(() => IsSensor1ReadOnly); } }

        private bool _isSensor2ReadOnly;
        public bool IsSensor2ReadOnly { get { return _isSensor2ReadOnly; } set { _isSensor2ReadOnly = value; OnPropertyChanged(() => IsSensor2ReadOnly); } }

        public RETIAMMValueInfo<string> SimICCID { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs PinArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForDataloggerViewModel>(x => x.SimPin);
        public SimPinViewModel SimPin { get; set; }

        public RETIAMMValueInfo<string> SimTelephoneNumber { get; protected set; }

        public RETIAMMValueInfo<string> APN { get; protected set; }

        public RETIAMMValueInfo<string> Username { get; protected set; }

        public RETIAMMValueInfo<string> Password { get; protected set; }

        private string _maxDurationMinutes;
        public string MaxDurationMinutes
        {
            get { return _maxDurationMinutes; }
            set { _maxDurationMinutes = value; OnPropertyChanged(() => MaxDurationMinutes); }
        }

        private static readonly ValueInfoPropertyChangedEventArgs AddressesSetting1Args = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForDataloggerViewModel>(x => x.AddressesSetting1);
        public MiniDLAddressesSettingViewModel AddressesSetting1 { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs AddressesSetting2Args = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForDataloggerViewModel>(x => x.AddressesSetting2);
        public MiniDLAddressesSettingViewModel AddressesSetting2 { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs AddressesSetting3Args = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForDataloggerViewModel>(x => x.AddressesSetting3);
        public MiniDLAddressesSettingViewModel AddressesSetting3 { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs AddressesSetting4Args = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForDataloggerViewModel>(x => x.AddressesSetting4);
        public MiniDLAddressesSettingViewModel AddressesSetting4 { get; protected set; }

        public RETIAMMValueInfo<string> PulseWeightVM { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> SelectedRetryStrategy { get; protected set; }

        public KvpStringObservableCollection ListRetryStrategy { get; protected set; }
        private static readonly ValueInfoPropertyChangedEventArgs SelectedRetryStrategyPropertyChangeArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForDataloggerViewModel>(x => x.SelectedRetryStrategy);

        private static readonly ValueInfoPropertyChangedEventArgs Sensor1AlarmThresholdsArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForDataloggerViewModel>(x => x.Sensor1AlarmThresholds);
        public AlarmConfigViewModel Sensor1AlarmThresholds { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs Sensor2AlarmThresholdsArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForDataloggerViewModel>(x => x.Sensor2AlarmThresholds);
        public AlarmConfigViewModel Sensor2AlarmThresholds { get; protected set; }

        public RETIAMMValueInfo<string> Sensor1UpThreshold { get; protected set; }

        public RETIAMMValueInfo<string> Sensor2UpThreshold { get; protected set; }

        public RETIAMMValueInfo<string> Sensor1LowThreshold { get; protected set; }

        public RETIAMMValueInfo<string> Sensor2LowThreshold { get; protected set; }

        public MiniDLSlaveLoggingSettingsViewModel MiniDLLoggingSettingsSlave3 { get; protected set; }
        public MiniDLSlaveLoggingSettingsViewModel MiniDLLoggingSettingsSlave4 { get; protected set; }
        public MiniDLSlaveLoggingSettingsViewModel MiniDLLoggingSettingsSlave5 { get; protected set; }

        public RETIAMMValueInfo<ushort?> PeriodicStrategyDelayBetweenCallsMinutes { get; protected set; }
        public RETIAMMValueInfo<ushort?> PeriodicStrategyDelayBetweenCallRetriesSeconds { get; protected set; }
        public RETIAMMValueInfo<ushort?> PeriodicStrategyNumberOfCallRetries { get; protected set; }

        public MiniDLAnalysisDataViewModel AnalysisData { get; protected set; }

        private void TimeZone_PropertyChanged(object sender, EventArgs e)
        {
            try
            {
                KnownTimeZoneValues? tzone = TimeZone.Value != null ? DBEnum<KnownTimeZoneValues>.ParseDBValue(TimeZone.Value.Key) : (KnownTimeZoneValues?)null;

                BindDaylightSavings(tzone, Activity.DB.AutoDst.Value);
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

        public override void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
            if (_defaultStartOfConventionalGasDay != null)
            {
                if (StartOfConventionalGasDay.Value.Key.PackTimeHHmm() != _defaultStartOfConventionalGasDay.PackTimeHHmm())
                {
                    e.Cancel = MessageBoxEx.ShowQuestion(ResourcesHelper.FindResourceString("StartOfConventionalGasDayDifferentFromDefault"), ResourcesHelper.FindResourceString("NewInstallation")) != MessageBoxResult.Yes;
                }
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

            int parsedPlantCode = 0;
            int.TryParse(PlantCode.Value, out parsedPlantCode);
            values.MiniDL.PlantCode.Value = parsedPlantCode;

            values.LocalTime.Value = DateTime.Now;
            values.TimeZone.Value = KnownTimeZone;
            values.DaylightSavingsEnabled.Value = DaylightSavingsEnabled.Value;
            values.StartOfConventionalGasDay.Value = StartOfConventionalGasDay.Value.Key.Value;
            values.AwakeningTime1.Value = WakeUps.AwakeningTime1.Value;
            values.MiniDL.Sensor1LowerThreshold.Value = Sensor1LowThreshold.Value.TryParseAsFloat() ?? 0;
            values.MiniDL.Sensor2LowerThreshold.Value = Sensor2LowThreshold.Value.TryParseAsFloat() ?? 0;
            values.MiniDL.Sensor1UpperThreshold.Value = Sensor1UpThreshold.Value.TryParseAsFloat() ?? 0;
            values.MiniDL.Sensor2UpperThreshold.Value = Sensor2UpThreshold.Value.TryParseAsFloat() ?? 0;
            values.MiniDL.RetryStrategy.Value = RetryStrategy.Value;
            values.SACCommunicationEnabled.Value = true;
            values.MiniDL.AddressTypeSet1.Value = AddressesSetting1.GetAddressTypeOrDefault();
            values.MiniDL.AddressSet1.Value = AddressesSetting1.GetAddressOrDefault();
            values.MiniDL.AddressTypeSet2.Value = AddressesSetting2.GetAddressTypeOrDefault();
            values.MiniDL.AddressSet2.Value = AddressesSetting2.GetAddressOrDefault();
            values.MiniDL.AddressTypeSet3.Value = AddressesSetting3.GetAddressTypeOrDefault();
            values.MiniDL.AddressSet3.Value = AddressesSetting3.GetAddressOrDefault();
            values.MiniDL.AddressTypeSet4.Value = AddressesSetting4.GetAddressTypeOrDefault();
            values.MiniDL.AddressSet4.Value = AddressesSetting4.GetAddressOrDefault();

            if (UIDeviceRules.IsPulseWeightVmSupported(WorkOrder.Device.Model))
                values.PulseWeightVM.SetValue(PulseWeightVM.Value.TryParseAsFloat() ?? 0);

            values.MiniDL.Sensor1AlarmThresholds.SetValue(Sensor1AlarmThresholds.GetValues());
            values.MiniDL.Sensor2AlarmThresholds.SetValue(Sensor2AlarmThresholds.GetValues());

            values.Apn.Value = APN.Value;
            values.SimPin.Value = SimPin.SimPinValue.Value;
            values.ICCID.Value = SimICCID.Value;
            values.SimTelephoneNumber.SetValue(SimTelephoneNumber.Value);

            values.Username.Value = Username.Value;
            values.Password.Value = Password.Value;

            values.MiniDL.Slave3LoggingSettings.SetValue(MiniDLLoggingSettingsSlave3.GetContent());
            values.MiniDL.Slave4LoggingSettings.SetValue(MiniDLLoggingSettingsSlave4.GetContent());
            values.MiniDL.Slave5LoggingSettings.SetValue(MiniDLLoggingSettingsSlave5.GetContent());

            values.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.SetValue(PeriodicStrategyDelayBetweenCallsMinutes.Value ?? 0);
            values.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.SetValue(PeriodicStrategyDelayBetweenCallRetriesSeconds.Value ?? 0);
            values.MiniDL.PeriodicStrategyNumberOfCallRetries.SetValue(PeriodicStrategyNumberOfCallRetries.Value ?? 0);

            if (UIDeviceRules.IsMiniEVCDSupported(WorkOrder.Device.Model))
                AnalysisData.OnSetupActivityForWriting(values);
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();

            IOrganizerRows activityDB = Activity.DB;

            //activityDB.TZONE = KnownTimeZone;
            //activityDB.AUTODST = DaylightSavingsEnabled.Value ? AutoDSTValues.Automatica : AutoDSTValues.Manuale;
            //activityDB.GHOD = StartOfConventionalGasDay.Value.With(x => x.Key).PackTimeHHmm();

            //activityDB.WUTT = WakeUps.AwakeningTime1.Value.PackTimeHHmm();
            //activityDB.WUTT2 = WakeUps.AwakeningTime2.Value.PackTimeHHmm();
            //activityDB.WUTT3 = WakeUps.AwakeningTime3.Value.PackTimeHHmm();
            //activityDB.WUTT4 = WakeUps.AwakeningTime4.Value.PackTimeHHmm();
            //activityDB.PIN = SimPin.SimPinValue.Value;
            activityDB.Apn.SetValue(APN.Value);
            activityDB.ApnUsn.SetValue(Username.Value);
            activityDB.ApnPwd.SetValue(Password.Value);
        }

        public override void OnViewCloseRequest(CloseViewRequestEventArgs e)
        {
            try
            {
                _tmrDateNow.IsEnabled = false;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RelayCommand CommunicationTestCommand { get; protected set; }

        private bool CanExecuteCommunicationTest()
        {
            return true;
        }

        private void ExecuteCommunicationTest()
        {
            try
            {
                var performer = new CommunicationTestActivityPerformer(WorkOrder);
                Proceed(performer);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CommunicationTestCommand = new RelayCommand(() => ExecuteCommunicationTest(), CanExecuteCommunicationTest);
        }
    }
}