using DBEnum;
using RETIAMM.BL.Settings;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Common.WorkOrder;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Device.ActivityPerformers;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Controls.Communication.Sim;
using RETIAMM.Device.Controls.WakeUp;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.ModernUI.Behaviors;
using RETIAMM.WorkOrder;
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class NewInstallationForMeterViewModel : DeviceActivityWriteBaseViewModel
    {
        private DispatcherTimer _tmrDateNow;
        private TimeSpan? _defaultStartOfConventionalGasDay;

        public NewInstallationForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.Installation, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _tmrDateNow = new DispatcherTimer();
            _tmrDateNow.Interval = TimeSpan.FromSeconds(1);
            _tmrDateNow.Tick += new EventHandler(TmrDateNow_Tick);

            PLMN = new RETIAMMValueInfo<string>(this, "PLMN");

            MeteringPointID = new RETIAMMValueInfo<string>(this, "MeteringPointID");
            Disco = new RETIAMMValueInfo<string>(this, "Disco");
            PlantCode = new DeviceValueInfo<string>(this, "PlantCode");
            Organizer organizer = new Organizer();
            AssociatedMeterSerialNumber = new RETIAMMValueInfo<string>(this, "AssociatedMeterSerialNumber");
            InstallationDateTime = new RETIAMM.RETIAMMValueInfo<string>(this, "InstallationDateTime");
            TimeZone = new RETIAMMValueInfo<KVStringPair>(this, "TimeZone");
            TimeZone.ValueChanged += new EventHandler<EventArgs>(TimeZone_PropertyChanged).MakeWeak(eh => TimeZone.ValueChanged -= eh);
            DaylightSavingsEnabled = new RETIAMMValueInfo<bool>(this, "DaylightSavingsEnabled");
            DaylightSavingsEnabled.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            StartOfConventionalGasDay = new RETIAMMValueInfo<KVPair<TimeSpan?, string>>(this, "StartOfConventionalGasDay");

            HostAddress = new HostAddressViewModel(this, HostAddressArgs.PropertyName, null, null, WorkOrder);

            IsSimOnChip = new RETIAMMValueInfo<bool>(this, "IsSimOnChip");

            SimICCID = new RETIAMMValueInfo<string>(this, "SimICCID");

            SimTelephoneNumber = new RETIAMMValueInfo<string>(this, "SimTelephoneNumber");

            SimPin = new SimPinViewModel(this, PinArgs.PropertyName, WorkOrder, null, false);

            NotificationViewModel = new NotificationViewModel(this, WorkOrder, null, false);

            WakeUps = new WakeUpsViewModel(this, WakeUpsArgs.PropertyName, WorkOrder);

            WakeUpDurationMinutes = new RETIAMMValueInfo<int?>(this, "WakeUpDurationMinutes");
            WakeUpDurationMinutes.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            WakeUpDurationMinutesValidator = new IntRangeValidator();

            RandomisationStartInterval = new RETIAMMValueInfo<TimeSpan?>(this, "RandomisationStartInterval");
            RandomisationStartInterval.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            APN = new RETIAMMValueInfo<string>(this, "APN");
            Username = new RETIAMMValueInfo<string>(this, "Username");
            Username.ValueChanged += new EventHandler<EventArgs>(Username_ValueChanged).MakeWeak(eh => Username.ValueChanged -= eh);
            Password = new RETIAMMValueInfo<string>(this, "Password");
            Password.ValueChanged += new EventHandler<EventArgs>(Password_ValueChanged).MakeWeak(eh => Password.ValueChanged -= eh);

            ClientItem1 = new ClientItemViewModel(this, "ClientItem1");
            ClientItem2 = new ClientItemViewModel(this, "ClientItem2");

            PushFrequency1 = new RETIAMMValueInfo<TimeSpan?>(this, "PushFrequency1");
            PushFrequency1.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            PushFrequency2 = new RETIAMMValueInfo<TimeSpan?>(this, "PushFrequency2");
            PushFrequency2.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            SelectedModality = new RETIAMMValueInfo<KVStringPair>(this, "SelectedModality");
            SelectedModality.ValueChanged += new EventHandler<EventArgs>(SelectedModality_ValueChanged).MakeWeak(eh => SelectedModality.ValueChanged -= eh);

            PulseWeightVM = new RETIAMMValueInfo<string>(this, "PulseWeightVM");
            SelectedAssociatedMeterSize = new RETIAMMValueInfo<KVPair<Calibro, string>>(this, "SelectedAssociatedMeterSize");

            CO2CTR = new RETIAMMValueInfo<string>(this, "CO2CTR");
            H2CTR = new RETIAMMValueInfo<string>(this, "H2CTR");
            PCSCTR = new RETIAMMValueInfo<string>(this, "PCSCTR");
            DGasCTR = new RETIAMMValueInfo<string>(this, "DGasCTR");

            SelectedTraceLoadProfilePeriod = new RETIAMMValueInfo<KVPair<TraceLoadProfilePeriod, uint>>(this, "SelectedTraceLoadProfilePeriod");

            InternalAddressAndPort = new JanzInternalIpPortReferenceViewModel(this, "InternalAddressAndPort", null, null, WorkOrder);

            SettingsOnClosedValveSchedulerStrategies = new UnitsPushSchedulerStrategiesViewModel(this, "SettingsOnClosedValveSchedulerStrategies", WorkOrder);
            SettingsOnOpenedValveSchedulerStrategies = new UnitsPushSchedulerStrategiesViewModel(this, "SettingsOnOpenedValveSchedulerStrategies", WorkOrder);
            SettingsOnOrphanStateSchedulerStrategies = new UnitsPushSchedulerStrategiesViewModel(this, "SettingsOnOrphanStateSchedulerStrategies", WorkOrder);

            LoadDemographicsData();

            HeaderTitle = ResourcesHelper.FindResourceString("NewInstallation");
            HeaderIcon = ResourcesHelper.ImageHeaderNewInstallation;
        }

        private void LoadDemographicsData()
        {
            TimeZones = ObservableCollectionsHelper.UITimezones();
            StartOfConventionalGasDays = new ObservableCollectionEx<KVPair<TimeSpan?, string>>();
            _defaultStartOfConventionalGasDay = CFGNEGDB.GetDefaultStartOfConventionalGasDay(WorkOrder.Organizer.IDN);
            LoadStartOfConventionalGasDays(null);
            Modalities = ObservableCollectionsHelper.UIAffiliationModalities();
            AssociatedMeterSizes = ObservableCollectionsHelper.UICalibrosSupportedByModel(WorkOrder.Device.Model);
            TraceLoadProfilePeriods = ObservableCollectionsHelper.UITraceLoadProfilePeriods();
        }

        private void LoadStartOfConventionalGasDays(TimeSpan? additionalEntry)
        {
            StartOfConventionalGasDays.ClearAndAddRange(ObservableCollectionsHelper.UIStartOfConventionalGasDays(additionalEntry));
        }

        protected void BaseSetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForMeteringPointID(() => MeteringPointID, false, () => WorkOrder.Device, MeteringPointID);

            this.AddValidationForDisco(Disco, () => WorkOrder);

            this.AddValidationForAssociatedMeterSerialNumber(AssociatedMeterSerialNumber, () => WorkOrder);

            this.AddValidationForTimezone(TimeZone, TimeZones, () => WorkOrder);

            this.AddValidationForDaylightSavingsEnabled(DaylightSavingsEnabled, () => WorkOrder);

            this.AddValidationForStartOfConventionalGasDay(StartOfConventionalGasDay, () => WorkOrder);

            WakeUps.SetupValidations(this);

            WakeUpDurationMinutesValidator.MaxChars = 3;
            WakeUpDurationMinutesValidator.MinValue = 1;
            WakeUpDurationMinutesValidator.MaxValue = 240;

            this.AddValidationForWakeUpDurationMinutes(WakeUpDurationMinutes, () => WorkOrder, WakeUpDurationMinutesValidator.MinValue, WakeUpDurationMinutesValidator.MaxValue, null);

            this.AddValidationForRandomisationStartInterval(RandomisationStartInterval, () => WorkOrder);

            this.AddValidationForSelectedModality(SelectedModality, () => !UIDeviceRules.IsPM1AffiliationSupported(WorkOrder.Device.Model));

            this.AddValidationForIsSimOnChip(IsSimOnChip, () => WorkOrder);

            this.AddValidationForSimICCID(SimICCID, () => WorkOrder, false);

            this.AddValidationForSimTelephoneNumber(SimTelephoneNumber, () => WorkOrder);

            this.SimPin.SetupValidations(this);

            this.AddValidationForPPPUsernameAndPassword(() => Username, () => Password, () => WorkOrder, false,
                                                       () => !UIDeviceRules.IsApnUserNameSupported(WorkOrder.Device.Model)
                                                               || !UIDeviceRules.IsApnPasswordSupported(WorkOrder.Device.Model));
            HostAddress.SetupValidations(this);

            ClientItem1.SetupValidations(this, UIDeviceRules.IsClient1Supported(WorkOrder.Device.Model));
            ClientItem2.SetupValidations(this, UIDeviceRules.IsClient2Supported(WorkOrder.Device.Model));

            this.AddValidationForPushFrequency1(PushFrequency1, () => WorkOrder);
            this.AddValidationForPushFrequency2(PushFrequency2, () => WorkOrder);

            this.AddValidationForPulseWeightVM(PulseWeightVM, () => WorkOrder);

            this.AddValidationForAssociatedMeterSize(SelectedAssociatedMeterSize, () => WorkOrder);

            this.AddValidationForCO2CTR(CO2CTR, () => WorkOrder);

            this.AddValidationForH2CTR(H2CTR, () => WorkOrder);

            this.AddValidationForPCSCTR(PCSCTR, () => WorkOrder);

            this.AddValidationForDGasCTR(DGasCTR, () => WorkOrder);

            this.AddValidationForJanzSelectedTraceLoadProfilePeriod(SelectedTraceLoadProfilePeriod, () => WorkOrder);

            InternalAddressAndPort.SetupValidations(this);

            SettingsOnOpenedValveSchedulerStrategies.SetupValidations(this,
               WorkOrder.Device.PushSchedulerSettings1OnOpenedValve,
               WorkOrder.Device.PushSchedulerSettings2OnOpenedValve,
               WorkOrder.Device.PushSchedulerSettings3OnOpenedValve,
               WorkOrder.Device.PushSchedulerSettings4OnOpenedValve,
               WorkOrder.Device.PushSetupRandomisationStartIntervalOnOpenedValve,
               () => UIDeviceRules.IsPushSettingsOnOpenedValveSupported(WorkOrder.Device.Model));

            SettingsOnClosedValveSchedulerStrategies.SetupValidations(this,
                WorkOrder.Device.PushSchedulerSettings1OnClosedValve,
                WorkOrder.Device.PushSchedulerSettings2OnClosedValve,
                WorkOrder.Device.PushSchedulerSettings3OnClosedValve,
                WorkOrder.Device.PushSchedulerSettings4OnClosedValve,
                WorkOrder.Device.PushSetupRandomisationStartIntervalOnClosedValve,
                () => UIDeviceRules.IsPushSettingsOnClosedValveSupported(WorkOrder.Device.Model));           

            SettingsOnOrphanStateSchedulerStrategies.SetupValidations(this,
                WorkOrder.Device.PushSchedulerSettings1OnOrphanState,
                WorkOrder.Device.PushSchedulerSettings2OnOrphanState,
                WorkOrder.Device.PushSchedulerSettings3OnOrphanState,
                WorkOrder.Device.PushSchedulerSettings4OnOrphanState,
                WorkOrder.Device.PushSetupRandomisationStartIntervalOnOrphanState,
                () => UIDeviceRules.IsPushSettingsOnOrphanStateSupported(WorkOrder.Device.Model));
        }

        protected override void SetupValidations()
        {
            BaseSetupValidations();

            this.AddValidationForAPN(APN, () => WorkOrder, true);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            _tmrDateNow.Start();

            MeteringPointID.SetValue(organizer.MeteringPointID.Value);
            Disco.SetValue(organizer.Disco.Value);

            AssociatedMeterSerialNumber.SetValue(organizer.SNCONT);

            TimeZone.SetValue(TimeZones.FirstOrDefault(x => x.Key == activityDB.TimeZone.Value.With(tz => DBEnum<KnownTimeZoneValues>.GetDBValue(tz.Value))));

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
            WakeUps.AwakeningTime2.SetValue(activityDB.AwakeningTime2.Value);
            WakeUps.AwakeningTime3.SetValue(activityDB.AwakeningTime3.Value);
            WakeUps.AwakeningTime4.SetValue(activityDB.AwakeningTime4.Value);

            WakeUpDurationMinutes.SetValue(WorkOrder.Device.WakeUpDurationMinutes.Value ?? WorkOrder.Device.Model.WakeUpDurationMinutesOrDefault);
            RandomisationStartInterval.SetValue(activityDB.WakeUpRandomInterval.Value);

            SimICCID.SetValue(activityDB.Iccid.Value);
            SimTelephoneNumber.SetValue(activityDB.SimTelephoneNumber.Value);

            SimPin.WorkOrder = WorkOrder;
            SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            APN.SetValue(activityDB.Apn.Value);
            Username.SetValue(activityDB.ApnUsn.Value);
            Password.SetValue(activityDB.ApnPwd.Value);

            HostAddress.WorkOrder = WorkOrder;
            HostAddress.IPAddress.SetValue(activityDB.SacIp.Value);
            HostAddress.Port.SetValue(activityDB.SacPort.Value);

            SelectedModality.SetValue(Modalities.FirstOrDefault(x => x.Key == activityDB.PMInstMode.Value));

            if (UIDeviceRules.IsWarningStatusNCMNDependentSequenceSupported(Device.Model)
                && Device.Status.Value != DeviceStatus.Maintenance
                && Device.Status.Value != DeviceStatus.NotConfigured)
            {
                Parent.ShowActivityWarning(ResourcesHelper.FindResourceString("ActivityWarningOnDeviceStatusNCMN"));
            }

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = WorkOrder.Device;

            if (MeteringPointID.Value.IsNullOrEmpty())
                MeteringPointID.SetValue(device.MeteringPointID.Value);

            if (Disco.Value.IsNullOrEmpty())
                Disco.SetValue(device.Disco.Value);

            if (AssociatedMeterSerialNumber.Value.IsNullOrEmpty())
                AssociatedMeterSerialNumber.SetValue(device.AssociatedMeterSerialNumber.Value);

            if (TimeZone.Value == null)
            {
                TimeZone.SetValue(TimeZones.FirstOrDefault(x => x.Key == device.TimeZone.Value.With(tz => DBEnum<KnownTimeZoneValues>.GetDBValue(tz.Value))));
                BindDaylightSavings(device.TimeZone.Value, device.DaylightSavingsEnabled.Value ? AutoDSTValues.Automatica : AutoDSTValues.Manuale);
            }

            if (StartOfConventionalGasDay.Value.With(x => x.Key) == null)
                StartOfConventionalGasDay.SetValue(StartOfConventionalGasDays.FirstOrDefault(x => x.With(y => y.Key) == device.StartOfConventionalGasDay.Value));

            if (WakeUps.AwakeningTime1.Value == null)
                device.AwakeningTime1.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime1.SetValue(ts));

            if (WakeUps.AwakeningTime2.Value == null)
                device.AwakeningTime2.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime2.SetValue(ts));

            if (WakeUps.AwakeningTime3.Value == null)
                device.AwakeningTime3.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime3.SetValue(ts));

            if (WakeUps.AwakeningTime4.Value == null)
                device.AwakeningTime4.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime4.SetValue(ts));

            if (WakeUpDurationMinutes.Value == null)
                WakeUpDurationMinutes.SetValue(device.WakeUpDurationMinutes.Value);

            if (RandomisationStartInterval.Value == null)
                device.PM1RandomAwakeningTime.Value.ToggleAssignTo(ts => RandomisationStartInterval.SetValue(ts));

            IsSimOnChip.SetValue(WorkOrder.Device.IsSimOnChip.Value);

            if (SimICCID.Value.IsNullOrEmpty())
                SimICCID.SetValue(device.ICCID.Value);

            if (PLMN.Value.IsNullOrEmpty())
                PLMN.SetValue(device.PLMN.Value);

            if (SimTelephoneNumber.Value.IsNullOrEmpty())
                SimTelephoneNumber.SetValue(device.SimTelephoneNumber.Value);

            if (SimPin.SimPinValue.Value.IsNullOrEmpty())
                SimPin.SimPinValue.SetValue(device.SimPin.Value.FormatAsUIPin());

            if (APN.Value.IsNullOrEmpty())
                APN.SetValue(device.Apn.Value);

            if (Username.Value.IsNullOrEmpty())
                Username.SetValue(device.Username.Value);

            if (Password.Value.IsNullOrEmpty())
                Password.SetValue(device.Password.Value);

            if (HostAddress.IPAddress.Value.IsNullOrEmpty())
                HostAddress.IPAddress.SetValue(device.IPAddress.Value);

            if (HostAddress.Port.Value.IsNullOrEmpty())
                HostAddress.Port.SetValue(device.Port.Value);

            ClientItem1.Bind(Device.Client1.Value, Device.Client1.Value);
            ClientItem2.Bind(Device.Client2.Value, Device.Client2.Value);

            PushFrequency1.SetValue(device.PushFrequency1.Value.With(x => TimeSpan.FromSeconds(x.Value)));
            PushFrequency2.SetValue(device.PushFrequency2.Value.With(x => TimeSpan.FromSeconds(x.Value)));

            PulseWeightVM.SetValue(Device.PulseWeightVM.IsValid ? Device.PulseWeightVM.Value.ToString() : null);
            SelectedAssociatedMeterSize.SetValue(AssociatedMeterSizes.FirstOrDefault(x => x.Key == Device.AssociatedMeterSize.Value));

            CO2CTR.SetValue(Device.CO2CTR.IsValid ? Device.CO2CTR.Value.ToString() : null);
            H2CTR.SetValue(Device.H2CTR.IsValid ? Device.H2CTR.Value.ToString() : null);
            PCSCTR.SetValue(Device.PCSCTR.IsValid ? Device.PCSCTR.Value.ToString() : null);
            DGasCTR.SetValue(Device.DGasCTR.IsValid ? Device.DGasCTR.Value.ToString() : null);

            SelectedTraceLoadProfilePeriod.SetValue(TraceLoadProfilePeriods.FirstOrDefault(x => ((uint)x.Key) == Device.TraceLoadProfilePeriod.Value));

            InternalAddressAndPort.WorkOrder = WorkOrder;
            InternalAddressAndPort.IPAddress.SetValue(device.InternalIPAddress.Value);
            InternalAddressAndPort.Port.SetValue(device.InternalPort.Value);

            if (UIDeviceRules.IsPushSettingsOnClosedValveSupported(device.Model))
                SettingsOnClosedValveSchedulerStrategies.Bind(device.PushSchedulerSettings1OnClosedValve,
                    device.PushSchedulerSettings2OnClosedValve,
                    device.PushSchedulerSettings3OnClosedValve,
                    device.PushSchedulerSettings4OnClosedValve,
                    device.PushSetupRandomisationStartIntervalOnClosedValve);

            if (UIDeviceRules.IsPushSettingsOnOpenedValveSupported(device.Model))
                SettingsOnOpenedValveSchedulerStrategies.Bind(device.PushSchedulerSettings1OnOpenedValve,
                    device.PushSchedulerSettings2OnOpenedValve,
                    device.PushSchedulerSettings3OnOpenedValve,
                    device.PushSchedulerSettings4OnOpenedValve,
                    device.PushSetupRandomisationStartIntervalOnOpenedValve);

            if (UIDeviceRules.IsPushSettingsOnOrphanStateSupported(device.Model))
                SettingsOnOrphanStateSchedulerStrategies.Bind(device.PushSchedulerSettings1OnOrphanState,
                    device.PushSchedulerSettings2OnOrphanState,
                    device.PushSchedulerSettings3OnOrphanState,
                    device.PushSchedulerSettings4OnOrphanState,
                    device.PushSetupRandomisationStartIntervalOnOrphanState);
        }

        private void BindDaylightSavings(KnownTimeZoneValues? knownTimeZone, AutoDSTValues? dst)
        {
            SupportsDaylightSavingTime = knownTimeZone.SupportsDLS();

            DaylightSavingsEnabled.SetValue(SupportsDaylightSavingTime ? dst.With(x => x.Value == AutoDSTValues.Automatica) : false);
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();

            Organizer organizer = WorkOrder.Organizer;
            IOrganizerRows activityDB = Activity.DB;

            organizer.MeteringPointID.Value = MeteringPointID.Value;
            organizer.Disco.SetValue(Disco.Value);
            organizer.SNCONT = AssociatedMeterSerialNumber.Value;
            activityDB.PLMN.SetValue(PLMN.Value);

            activityDB.TimeZone.SetValue(KnownTimeZone);
            activityDB.AutoDst.SetValue(DaylightSavingsEnabled.Value ? AutoDSTValues.Automatica : AutoDSTValues.Manuale);
            activityDB.StartOfConventionalGasDay.SetValue(StartOfConventionalGasDay.Value.With(x => x.Key));

            activityDB.AwakeningTime1.SetValue(WakeUps.AwakeningTime1.Value);
            activityDB.AwakeningTime2.SetValue(WakeUps.AwakeningTime2.Value);
            activityDB.AwakeningTime3.SetValue(WakeUps.AwakeningTime3.Value);
            activityDB.AwakeningTime4.SetValue(WakeUps.AwakeningTime4.Value);
            activityDB.WakeUpDuration.SetValue(WakeUpDurationMinutes.Value);
            activityDB.WakeUpRandomInterval.SetValue(RandomisationStartInterval.Value);
            activityDB.IsSimOnChip.SetValue(IsSimOnChip.Value);
            activityDB.Iccid.SetValue(SimICCID.Value);
            activityDB.SimTelephoneNumber.SetValue(SimTelephoneNumber.Value);
            activityDB.SimPin.SetValue(SimPin.SimPinValue.Value);
            activityDB.Apn.SetValue(APN.Value);
            activityDB.ApnUsn.SetValue(Username.Value);
            activityDB.ApnPwd.SetValue(Password.Value);
            activityDB.SacIp.SetValue(HostAddress.IPAddress.Value);
            activityDB.SacPort.SetValue(HostAddress.Port.Value);
            activityDB.PMInstMode.SetValue(SelectedModality.Value.With(x => x.Key));
            activityDB.PushFrequency1.SetValue(PushFrequency1.Value);
            activityDB.PushFrequency2.SetValue(PushFrequency2.Value);
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (organizer.MeteringPointID.IsValid)
                MeteringPointID.SetValue(organizer.MeteringPointID.Value);

            if (organizer.Disco.IsValid)
                Disco.SetValue(organizer.Disco.Value);

            if (organizer.SNCONT != null)
                AssociatedMeterSerialNumber.SetValue(organizer.SNCONT);

            if (activityDB.TimeZone.IsValid)
            {
                if (activityDB.TimeZone.Value != null)
                {
                    string dbValue = DBEnum<KnownTimeZoneValues>.GetDBValue(activityDB.TimeZone.Value.Value);
                    TimeZone.SetValue(TimeZones.FirstOrDefault(x => x.Key == dbValue));
                    SupportsDaylightSavingTime = activityDB.TimeZone.Value.SupportsDLS();
                }
                else
                {
                    TimeZone.SetValue(null);
                    SupportsDaylightSavingTime = false;
                }
            }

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

            if (activityDB.AwakeningTime2.IsValid)
                WakeUps.AwakeningTime2.SetValue(activityDB.AwakeningTime2.Value);

            if (activityDB.AwakeningTime3.IsValid)
                WakeUps.AwakeningTime3.SetValue(activityDB.AwakeningTime3.Value);

            if (activityDB.AwakeningTime4.IsValid)
                WakeUps.AwakeningTime4.SetValue(activityDB.AwakeningTime4.Value);

            if (activityDB.PLMN.IsValid)
                PLMN.SetValue(activityDB.PLMN.Value);

            if (activityDB.WakeUpDuration.IsValid)
                WakeUpDurationMinutes.SetValue(activityDB.WakeUpDuration.Value);

            if (activityDB.WakeUpRandomInterval.IsValid)
                RandomisationStartInterval.SetValue(activityDB.WakeUpRandomInterval.Value);

            if (activityDB.Iccid.IsValid)
                SimICCID.SetValue(activityDB.Iccid.Value);

            if (activityDB.SimTelephoneNumber.IsValid)
                SimTelephoneNumber.SetValue(activityDB.SimTelephoneNumber.Value);

            if (activityDB.IsSimOnChip.IsValid && activityDB.IsSimOnChip.Value.HasValue)
                IsSimOnChip.SetValue(activityDB.IsSimOnChip.Value.Value);

            SimPin.WorkOrder = WorkOrder;

            if (activityDB.SimPin.IsValid)
                SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            if (activityDB.Apn.IsValid)
                APN.SetValue(activityDB.Apn.Value);

            if (activityDB.ApnUsn.IsValid)
                Username.SetValue(activityDB.ApnUsn.Value);

            if (activityDB.ApnPwd.IsValid)
                Password.SetValue(activityDB.ApnPwd.Value);

            HostAddress.WorkOrder = WorkOrder;

            if (activityDB.SacIp.IsValid)
                HostAddress.IPAddress.SetValue(activityDB.SacIp.Value);

            if (activityDB.SacPort.IsValid)
                HostAddress.Port.SetValue(activityDB.SacPort.Value);

            if (activityDB.PMInstMode.IsValid)
                SelectedModality.SetValue(Modalities.FirstOrDefault(x => x.Key == activityDB.PMInstMode.Value));

            if (activityDB.RemoteClient1.IsValid)
                ClientItem1.Bind(activityDB.RemoteClient1.Value, Device.Client1.Value);

            if (activityDB.RemoteClient2.IsValid)
                ClientItem2.Bind(activityDB.RemoteClient2.Value, Device.Client2.Value);

            if (activityDB.PushFrequency1.IsValid)
                PushFrequency1.SetValue(activityDB.PushFrequency1.Value);

            if (activityDB.PushFrequency2.IsValid)
                PushFrequency2.SetValue(activityDB.PushFrequency2.Value);
        }

        private void Password_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                using (MaskChanges())
                {
                    Validate(Username.PropertyName, Username);
                }
            }
        }

        private void Username_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                using (MaskChanges())
                {
                    Validate(Password.PropertyName, Password);
                }
            }
        }

        private void SelectedModality_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                using (MaskChanges())
                    IsModC = SelectedModality.Value.With(x => x.Key) == DBEnum<PM1AffiliationModality>.GetDBValue(PM1AffiliationModality.ModoC);
            }
        }

        public RETIAMMValueInfo<string> MeteringPointID { get; private set; }

        public RETIAMMValueInfo<string> Disco { get; protected set; }

        public RETIAMMValueInfo<string> AssociatedMeterSerialNumber { get; protected set; }

        public RETIAMMValueInfo<string> Calibro { get; protected set; }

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

        public RETIAMMValueInfo<bool> DaylightSavingsEnabled { get; protected set; }

        private bool _supportsDaylightSavingTime;

        public RETIAMMValueInfo<string> PLMN { get; protected set; }

        public bool SupportsDaylightSavingTime
        {
            get { return _supportsDaylightSavingTime; }
            set { _supportsDaylightSavingTime = value; OnPropertyChanged(() => SupportsDaylightSavingTime); }
        }

        public IntRangeValidator WakeUpDurationMinutesValidator { get; protected set; }

        public RETIAMMValueInfo<int?> WakeUpDurationMinutes { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> RandomisationStartInterval { get; protected set; }

        public NotificationViewModel NotificationViewModel { get; protected set; }

        public DeviceValueInfo<string> PlantCode { get; set; }

        private static readonly ValueInfoPropertyChangedEventArgs PinArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForMeterViewModel>(x => x.SimPin);
        public SimPinViewModel SimPin { get; set; }

        public RETIAMMValueInfo<bool> IsSimOnChip { get; protected set; }

        public RETIAMMValueInfo<string> SimTelephoneNumber { get; protected set; }

        public RETIAMMValueInfo<string> SimICCID { get; protected set; }

        public RETIAMMValueInfo<string> APN { get; protected set; }

        public RETIAMMValueInfo<string> Username { get; protected set; }

        public RETIAMMValueInfo<string> Password { get; protected set; }

        public RETIAMMValueInfo<string> CO2CTR { get; protected set; }

        public RETIAMMValueInfo<string> H2CTR { get; protected set; }

        public RETIAMMValueInfo<string> PCSCTR { get; protected set; }

        public RETIAMMValueInfo<string> DGasCTR { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs WakeUpsArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForMeterViewModel>(x => x.WakeUps);
        public WakeUpsViewModel WakeUps { get; set; }

        private string _maxDurationMinutes;
        public string MaxDurationMinutes
        {
            get { return _maxDurationMinutes; }
            set { _maxDurationMinutes = value; OnPropertyChanged(() => MaxDurationMinutes); }
        }

        private string _interPacketDelay;
        public string InterPacketDelay
        {
            get { return _interPacketDelay; }
            set { _interPacketDelay = value; OnPropertyChanged(() => InterPacketDelay); }
        }

        private static readonly ValueInfoPropertyChangedEventArgs HostAddressArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForMeterViewModel>(x => x.HostAddress);
        public HostAddressViewModel HostAddress { get; protected set; }

        public KvpStringObservableCollection TimeZones { get; protected set; }

        public ObservableCollectionEx<KVPair<TimeSpan?, string>> StartOfConventionalGasDays { get; protected set; }

        public ClientItemViewModel ClientItem1 { get; protected set; }
        public ClientItemViewModel ClientItem2 { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> PushFrequency1 { get; protected set; }
        public RETIAMMValueInfo<TimeSpan?> PushFrequency2 { get; protected set; }

        public KvpStringObservableCollection Modalities { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> SelectedModality { get; protected set; }

        private bool _isModC;
        public bool IsModC
        {
            get { return _isModC; }
            set { _isModC = value; OnPropertyChanged(() => IsModC); }
        }

        private void TimeZone_PropertyChanged(object sender, EventArgs e)
        {
            try
            {
                KnownTimeZoneValues? tzone = TimeZone.Value != null ? DBEnum<KnownTimeZoneValues>.ParseDBValue(TimeZone.Value.Key) : (KnownTimeZoneValues?)null;
                BindDaylightSavings(tzone, DaylightSavingsEnabled.Value ? AutoDSTValues.Automatica : AutoDSTValues.Manuale);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RETIAMMValueInfo<KVPair<TimeSpan?, string>> StartOfConventionalGasDay { get; protected set; }

        public RETIAMMValueInfo<string> PulseWeightVM { get; protected set; }

        public ObservableCollectionEx<KVPair<Calibro, string>> AssociatedMeterSizes { get; protected set; }

        public RETIAMMValueInfo<KVPair<Calibro, string>> SelectedAssociatedMeterSize { get; protected set; }

        public ObservableCollectionEx<KVPair<TraceLoadProfilePeriod, uint>> TraceLoadProfilePeriods { get; protected set; }

        public RETIAMMValueInfo<KVPair<TraceLoadProfilePeriod, uint>> SelectedTraceLoadProfilePeriod { get; protected set; }

        public JanzInternalIpPortReferenceViewModel InternalAddressAndPort { get; protected set; }

        public UnitsPushSchedulerStrategiesViewModel SettingsOnClosedValveSchedulerStrategies { get; protected set; }
        public UnitsPushSchedulerStrategiesViewModel SettingsOnOpenedValveSchedulerStrategies { get; protected set; }
        public UnitsPushSchedulerStrategiesViewModel SettingsOnOrphanStateSchedulerStrategies { get; protected set; }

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

            values.MeteringPointID.Value = MeteringPointID.Value;
            values.Disco.Value = Disco.Value;
            if (UIDeviceRules.IsAssociatedMeterSerialNumberSupported(WorkOrder.Device.Model))
                values.AssociatedMeterSerialNumber.SetValue(AssociatedMeterSerialNumber.Value);
            values.LocalTime.Value = DateTime.Now;
            values.TimeZone.Value = KnownTimeZone;
            values.DaylightSavingsEnabled.Value = DaylightSavingsEnabled.Value;

            values.StartOfConventionalGasDay.Value = StartOfConventionalGasDay.Value.Key.Value;
            values.PLMN.Value = PLMN.Value;

            values.SACCommunicationEnabled.Value = true;
            WakeUps.OnSetupActivityForWriting(values);
            values.WakeUpDurationMinutes.Value = WakeUpDurationMinutes.Value;
            values.PM1RandomAwakeningTime.Value = RandomisationStartInterval.Value;

            values.IPAddress.Value = HostAddress.IPAddress.Value;
            values.Port.Value = HostAddress.Port.Value;
            values.Apn.Value = APN.Value;
            values.IsSimOnChip.Value = IsSimOnChip.Value;
            values.ICCID.Value = SimICCID.Value;
            values.SimTelephoneNumber.SetValue(SimTelephoneNumber.Value);
            values.SimPin.Value = SimPin.SimPinValue.Value;
            values.Username.Value = Username.Value;
            values.Password.Value = Password.Value;

            var client1 = ClientItem1.GetRemoteClient();
            values.Client1.SetValue(client1);

            var client2 = ClientItem2.GetRemoteClient();
            values.Client2.SetValue(client2);

            values.PushFrequency1.Value = Convert.ToUInt32(PushFrequency1.Value.With(x => x.Value.TotalSeconds), CultureInfo.InvariantCulture);
            values.PushFrequency2.Value = Convert.ToUInt32(PushFrequency2.Value.With(x => x.Value.TotalSeconds), CultureInfo.InvariantCulture);

            if (SelectedModality.Value != null)
                values.PM1AffiliationModality.Value = DBEnum<PM1AffiliationModality>.ParseDBValue(SelectedModality.Value.Key);

            if (UIDeviceRules.IsPulseWeightVmSupported(WorkOrder.Device.Model))
                values.PulseWeightVM.SetValue(PulseWeightVM.Value.TryParseAsFloat() ?? 0);

            if (UIDeviceRules.IsSizeContSupported(WorkOrder.Device.Model))
                values.AssociatedMeterSize.SetValue(SelectedAssociatedMeterSize.Value.Key);

            if (UIDeviceRules.IsCO2CTRSupported(WorkOrder.Device.Model))
                values.CO2CTR.SetValue(CO2CTR.Value.TryParseAsFloat() ?? 0);
            if (UIDeviceRules.IsH2CTRSupported(WorkOrder.Device.Model))
                values.H2CTR.SetValue(H2CTR.Value.TryParseAsFloat() ?? 0);
            if (UIDeviceRules.IsPCSCTRSupported(WorkOrder.Device.Model))
                values.PCSCTR.SetValue(PCSCTR.Value.TryParseAsFloat() ?? 0);
            if (UIDeviceRules.IsDGasCTRSupported(WorkOrder.Device.Model))
                values.DGasCTR.SetValue(DGasCTR.Value.TryParseAsFloat() ?? 0);

            if (UIDeviceRules.IsJanzTraceLoadProfilePeriodSupported(WorkOrder.Device.Model))
                values.TraceLoadProfilePeriod.SetValue(SelectedTraceLoadProfilePeriod.Value.Value);

            values.InternalIPAddress.Value = InternalAddressAndPort.IPAddress.Value;
            values.InternalPort.Value = InternalAddressAndPort.Port.Value;

            if (UIDeviceRules.IsPushSettingsOnOpenedValveSupported(WorkOrder.Device.Model))
            {
                values.PushSchedulerSettings1OnOpenedValve.SetValue(SettingsOnOpenedValveSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnOpenedValve.SetValue(SettingsOnOpenedValveSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnOpenedValve.SetValue(SettingsOnOpenedValveSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnOpenedValve.SetValue(SettingsOnOpenedValveSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnOpenedValve.Value = SettingsOnOpenedValveSchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsPushSettingsOnClosedValveSupported(WorkOrder.Device.Model))
            {
                values.PushSchedulerSettings1OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnClosedValve.Value = SettingsOnClosedValveSchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsPushSettingsOnOrphanStateSupported(WorkOrder.Device.Model))
            {
                values.PushSchedulerSettings1OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnOrphanState.Value = SettingsOnOrphanStateSchedulerStrategies.RandomisationStartInterval.Value;
            }
        }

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

        private bool CanExecuteAffiliation()
        {
            return WorkOrder.Device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.RFMode));
        }

        private void ExecuteStartAffiliation()
        {
            try
            {
                IDeviceActivity activity = WorkOrder.CreateActivityIfNeeded(DeviceActivityCauses.PM1Affiliation);
                SmartDeviceActivityPerformer performer = new SmartDeviceActivityPerformer(WorkOrder, activity);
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
            StartAffiliationCommand = new RelayCommand(() => ExecuteStartAffiliation(), CanExecuteAffiliation);
            FormatDiscoCommand = new RelayCommand(() => FormatDisco());
        }

        public RelayCommand CommunicationTestCommand { get; protected set; }

        public RelayCommand StartAffiliationCommand { get; protected set; }

        public RelayCommand FormatDiscoCommand { get; protected set; }

        private void FormatDisco()
        {
            if (WorkOrder.Device.Model.Protocol == PROTValues.DLMS)
                Disco.SetValue(Disco.Value.FormatAsDlmsDisco());
        }
    }
}