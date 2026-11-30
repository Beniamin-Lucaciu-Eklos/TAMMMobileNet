using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Threading;
using DBEnum;
using RETIAMM.BL;
using RETIAMM.BL.Devices;
using RETIAMM.BL.Import;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.Device.Communication;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using RETIAMM.MVVM.Views;
using TSM;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Controls.General;
using RETIAMM.Device.Controls.WakeUp;
using RETIAMM.MVVM.ModernUI.Behaviors;
using RETIAMM.Common.WorkOrder;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;
using RETIAMM.Device.Controls.Communication.Sim;
using RETIAMM.Device.ActivityPerformers;

namespace RETIAMM.Device.ViewModels.Gateway
{
    public class NewInstallationForGatewayViewModel : DeviceActivityWriteBaseViewModel
    {
        private DispatcherTimer _tmrDateNow;

        public NewInstallationForGatewayViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.Installation, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _tmrDateNow = new DispatcherTimer();
            _tmrDateNow.Interval = TimeSpan.FromSeconds(1);
            _tmrDateNow.Tick += new EventHandler(TmrDateNow_Tick);

            PlantCode = new DeviceValueInfo<string>(this, "PlantCode");
            InstallationDateTime = new RETIAMM.RETIAMMValueInfo<string>(this, "InstallationDateTime");
            Organizer organizer = new Organizer();
            MeteringPointID = new RETIAMMValueInfo<string>(this, "MeteringPointID");
            Disco = new RETIAMMValueInfo<string>(this, "Disco");
            TimeZone = new RETIAMMValueInfo<KVStringPair>(this, "TimeZone");
            TimeZone.ValueChanged += new EventHandler<EventArgs>(TimeZone_PropertyChanged).MakeWeak(eh => TimeZone.ValueChanged -= eh);
            DaylightSavingsEnabled = new RETIAMMValueInfo<bool>(this, "DaylightSavingsEnabled");
            DaylightSavingsEnabled.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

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

            LoadDemographicsData();

            HeaderTitle = ResourcesHelper.FindResourceString("NewInstallation");
            HeaderIcon = ResourcesHelper.ImageHeaderNewInstallation;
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

        public RelayCommand FormatDiscoCommand { get; protected set; }

        private void SetFormatDisco()
        {
            if (WorkOrder.Device.Model.Protocol == PROTValues.DLMS)
                Disco.SetValue(Disco.Value.FormatAsDlmsDisco());
        }

        private void LoadDemographicsData()
        {
            TimeZones = ObservableCollectionsHelper.UITimezones();

            HostAddress = new HostAddressViewModel(this, HostAddressArgs.PropertyName, null, null, WorkOrder);
            SimPin = new SimPinViewModel(this, PinArgs.PropertyName, WorkOrder, null, false);
            NotificationViewModel = new NotificationViewModel(this, WorkOrder, null, false);
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForMeteringPointID(() => MeteringPointID, false, () => WorkOrder.Device, MeteringPointID);

            this.AddValidationForDisco(Disco, () => WorkOrder);

            this.AddValidationForTimezone(TimeZone, TimeZones, () => WorkOrder);

            this.AddValidationForDaylightSavingsEnabled(DaylightSavingsEnabled, () => WorkOrder);

            WakeUps.SetupValidations(this);

            this.AddValidationForWakeUpDurationMinutes(WakeUpDurationMinutes, () => WorkOrder, 1, 240, null);

            this.AddValidationForRandomisationStartInterval(RandomisationStartInterval, () => WorkOrder);

            SimPin.SetupValidations(this);

            this.AddValidationForAPN(APN, () => WorkOrder, true);

            this.AddValidationForPPPUsernameAndPassword(() => Username, () => Password, () => WorkOrder, false,
                                                        () => !UIDeviceRules.IsApnUserNameSupported(WorkOrder.Device.Model)
                                                        || !UIDeviceRules.IsApnPasswordSupported(WorkOrder.Device.Model));

            HostAddress.SetupValidations(this);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            MeteringPointID.SetValue(organizer.MeteringPointID.Value);
            Disco.SetValue(organizer.Disco.Value);

            _tmrDateNow.Start();

            TimeZone.SetValue(TimeZones.FirstOrDefault(x => x.Key == activityDB.TimeZone.Value.With(tz => DBEnum<KnownTimeZoneValues>.GetDBValue(tz.Value))));

            BindDaylightSavings(activityDB.TimeZone.Value, activityDB.AutoDst.Value);

            WakeUps.WorkOrder = WorkOrder;
            WakeUps.AwakeningTime1.SetValue(activityDB.AwakeningTime1.Value);
            WakeUps.AwakeningTime2.SetValue(activityDB.AwakeningTime2.Value);
            WakeUps.AwakeningTime3.SetValue(activityDB.AwakeningTime3.Value);
            WakeUps.AwakeningTime4.SetValue(activityDB.AwakeningTime4.Value);

            WakeUpDurationMinutes.SetValue(WorkOrder.Device.WakeUpDurationMinutes.Value ?? WorkOrder.Device.Model.WakeUpDurationMinutesOrDefault);
            RandomisationStartInterval.SetValue(activityDB.WakeUpRandomInterval.Value);

            WakeUpDurationMinutesValidator.MaxChars = 3;
            WakeUpDurationMinutesValidator.MinValue = 1;
            WakeUpDurationMinutesValidator.MaxValue = 240;

            SimPin.WorkOrder = WorkOrder;
            SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            APN.SetValue(activityDB.Apn.Value);
            Username.SetValue(activityDB.ApnUsn.Value);
            Password.SetValue(activityDB.ApnPwd.Value);

            HostAddress.WorkOrder = WorkOrder;
            HostAddress.IPAddress.SetValue(activityDB.SacIp.Value);
            HostAddress.Port.SetValue(activityDB.SacPort.Value);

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

            if (TimeZone.Value == null)
            {
                TimeZone.SetValue(TimeZones.FirstOrDefault(x => x.Key == device.TimeZone.Value.With(tz => DBEnum<KnownTimeZoneValues>.GetDBValue(tz.Value))));
                BindDaylightSavings(device.TimeZone.Value, device.DaylightSavingsEnabled.Value ? AutoDSTValues.Automatica : AutoDSTValues.Manuale);
            }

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
        }

        private void BindDaylightSavings(KnownTimeZoneValues? knownTimeZone, AutoDSTValues? dst)
        {
            SupportsDaylightSavingTime = knownTimeZone.SupportsDLS();

            DaylightSavingsEnabled.SetValue(SupportsDaylightSavingTime ? dst.With(x => x.Value == AutoDSTValues.Automatica) : false);
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (organizer.MeteringPointID.IsValid)
                MeteringPointID.SetValue(organizer.MeteringPointID.Value);

            if (organizer.Disco.IsValid)
                Disco.SetValue(organizer.Disco.Value);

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

            WakeUps.WorkOrder = WorkOrder;

            if (activityDB.AwakeningTime1.IsValid)
                WakeUps.AwakeningTime1.SetValue(activityDB.AwakeningTime1.Value);

            if (activityDB.AwakeningTime2.IsValid)
                WakeUps.AwakeningTime2.SetValue(activityDB.AwakeningTime2.Value);

            if (activityDB.AwakeningTime3.IsValid)
                WakeUps.AwakeningTime3.SetValue(activityDB.AwakeningTime3.Value);

            if (activityDB.AwakeningTime4.IsValid)
                WakeUps.AwakeningTime4.SetValue(activityDB.AwakeningTime4.Value);

            if (activityDB.WakeUpDuration.IsValid)
                WakeUpDurationMinutes.SetValue(activityDB.WakeUpDuration.Value);

            if (activityDB.WakeUpRandomInterval.IsValid)
                RandomisationStartInterval.SetValue(activityDB.WakeUpRandomInterval.Value);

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
        }

        public RETIAMMValueInfo<string> MeteringPointID { get; protected set; }

        public RETIAMMValueInfo<string> Disco { get; protected set; }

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
        public bool SupportsDaylightSavingTime
        {
            get { return _supportsDaylightSavingTime; }
            set { _supportsDaylightSavingTime = value; OnPropertyChanged(() => SupportsDaylightSavingTime); }
        }

        private static readonly ValueInfoPropertyChangedEventArgs WakeUpsArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForGatewayViewModel>(x => x.WakeUps);
        public WakeUpsViewModel WakeUps { get; protected set; }

        public IntRangeValidator WakeUpDurationMinutesValidator { get; protected set; }

        public RETIAMMValueInfo<int?> WakeUpDurationMinutes { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> RandomisationStartInterval { get; protected set; }

        public NotificationViewModel NotificationViewModel { get; protected set; }

        public DeviceValueInfo<string> PlantCode { get; set; }

        private static readonly ValueInfoPropertyChangedEventArgs PinArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForGatewayViewModel>(x => x.SimPin);
        public SimPinViewModel SimPin { get; set; }

        public RETIAMMValueInfo<string> APN { get; protected set; }

        public RETIAMMValueInfo<string> Username { get; protected set; }

        public RETIAMMValueInfo<string> Password { get; protected set; }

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

        private static readonly ValueInfoPropertyChangedEventArgs HostAddressArgs = ValueInfoPropertyChangedEventArgs.Create<NewInstallationForGatewayViewModel>(x => x.HostAddress);
        public HostAddressViewModel HostAddress { get; protected set; }

        public KvpStringObservableCollection TimeZones { get; protected set; }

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
            values.LocalTime.Value = DateTime.Now;
            values.TimeZone.Value = KnownTimeZone;
            values.DaylightSavingsEnabled.Value = DaylightSavingsEnabled.Value;

            values.SACCommunicationEnabled.Value = true;
            WakeUps.OnSetupActivityForWriting(values);
            values.WakeUpDurationMinutes.Value = WakeUpDurationMinutes.Value;
            values.PM1RandomAwakeningTime.Value = RandomisationStartInterval.Value;

            values.IPAddress.Value = HostAddress.IPAddress.Value;
            values.Port.Value = HostAddress.Port.Value;
            values.Apn.Value = APN.Value;
            values.SimPin.Value = SimPin.SimPinValue.Value;
            values.Username.Value = Username.Value;
            values.Password.Value = Password.Value;
            values.PM1RandomAwakeningTime.Value = RandomisationStartInterval.Value;
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();

            Organizer organizer = WorkOrder.Organizer;
            IOrganizerRows activityDB = Activity.DB;

            //EX999999
            organizer.MeteringPointID.SetValue(MeteringPointID.Value);
            organizer.Disco.SetValue(Disco.Value);
            activityDB.TimeZone.SetValue(KnownTimeZone);
            activityDB.AutoDst.SetValue(DaylightSavingsEnabled.Value ? AutoDSTValues.Automatica : AutoDSTValues.Manuale);
            //activityDB.WUTT = WakeUps.AwakeningTime1.Value.PackTimeHHmm();
            //activityDB.WUTT2 = WakeUps.AwakeningTime2.Value.PackTimeHHmm();
            //activityDB.WUTT3 = WakeUps.AwakeningTime3.Value.PackTimeHHmm();
            //activityDB.WUTT4 = WakeUps.AwakeningTime4.Value.PackTimeHHmm();
            activityDB.WakeUpDuration.SetValue(WakeUpDurationMinutes.Value);
            //activityDB.WUTTRI = RandomisationStartInterval.Value.PackTimeHHmm();
            activityDB.SimPin.SetValue(SimPin.SimPinValue.Value);
            activityDB.Apn.SetValue(APN.Value);
            activityDB.ApnUsn.SetValue(Username.Value);
            activityDB.ApnPwd.SetValue(Password.Value);
            activityDB.SacIp.SetValue(HostAddress.IPAddress.Value);
            activityDB.SacPort.SetValue(HostAddress.Port.Value);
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

            FormatDiscoCommand = new RelayCommand(() => SetFormatDisco());
            CommunicationTestCommand = new RelayCommand(() => ExecuteCommunicationTest(), CanExecuteCommunicationTest);
        }
    }
}