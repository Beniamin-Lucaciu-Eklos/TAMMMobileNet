using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.Contracts.Devices;
using RETIAMM.Extensions;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using System.Windows.Threading;
using RETIAMM.Contracts;
using DBEnum;
using RETIAMM.Common.Helpers;
using RETIAMM.Device.Controls.Communication.Sim;
using RETIAMM.Device.Controls.WakeUp;

namespace RETIAMM.Device.ViewModels
{
    public abstract class InstallationBaseViewModel : DeviceActivityWriteBaseViewModel
    {
        private DispatcherTimer _tmrDateNow;

        public InstallationBaseViewModel(WorkOrderPerformViewModel parent)
                    : base(parent, DeviceActivityCauses.Installation, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _tmrDateNow = new DispatcherTimer();
            _tmrDateNow.Interval = TimeSpan.FromSeconds(1);
            _tmrDateNow.Tick += new EventHandler(TmrDateNow_Tick);

            LoadDemographicsData();

            InstallationDateTime = new RETIAMMValueInfo<string>(this, "InstallationDateTime");
            TimeZone = new RETIAMMValueInfo<KVStringPair>(this, "TimeZone");

            Disco = new RETIAMMValueInfo<string>(this, "Disco");

            OrganizerRows organizerRows = new OrganizerRows();
            APN = new RETIAMMValueInfo<string>(this, "APN");
            Username = new RETIAMMValueInfo<string>(this, "Username");
            Username.ValueChanged += new EventHandler<EventArgs>(Username_ValueChanged).MakeWeak(eh => Username.ValueChanged -= eh);
            Password = new RETIAMMValueInfo<string>(this, "Password");
            Password.ValueChanged += new EventHandler<EventArgs>(Password_ValueChanged).MakeWeak(eh => Password.ValueChanged -= eh);

            SimPin = new SimPinViewModel(this, PinArgs.PropertyName, WorkOrder, null, false);
            SimTelephoneNumber = new RETIAMMValueInfo<string>(this, "SimTelephoneNumber");
            PLMN = new RETIAMMValueInfo<string>(this, "PLMN");

            WakeUps = new WakeUpsViewModel(this, WakeUpsArgs.PropertyName, WorkOrder);

            HeaderTitle = ResourcesHelper.FindResourceString("NewInstallation");
            HeaderIcon = ResourcesHelper.ImageHeaderNewInstallation;
        }

        protected virtual void LoadDemographicsData()
        {
            TimeZones = ObservableCollectionsHelper.UITimezones();
        }

        protected override void SetupValidations()
        {
            OrganizerRows organizerRows = new OrganizerRows();

            this.AddValidationForMismatch(() => Disco)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Disco.IsValid)
                        isMismatch = Disco.Value != WorkOrder.Device.Disco.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsAtLeastDiscoSupported(WorkOrder.Device.Model));

            this.AddValidationForFatal(() => TimeZone)
                .ExceptWhenNot(() => UIDeviceRules.IsAtLeastTimeZoneFeaturesSupported(WorkOrder.Device.Model))
                .When(() => TimeZone.Value == null);

            this.AddValidationForMismatch(() => TimeZone)
                .ExceptWhenNot(() => UIDeviceRules.IsAtLeastTimeZoneFeaturesSupported(WorkOrder.Device.Model))
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.TimeZone.IsValid)
                    {
                        KVStringPair deviceTimeZone = TimeZones.FirstOrDefault(x => x.Key == DBEnum<KnownTimeZoneValues>.GetDBValue(WorkOrder.Device.TimeZone.Value.Value));
                        isMismatch = TimeZone.Value.With(x => x.Key) != deviceTimeZone.With(x => x.Key);
                    }

                    return isMismatch;
                })
                .ExceptWhen(() => WorkOrder.Device.TimeZone.Value == null);

            SimPin.SetupValidations(this);

            this.AddValidationForMismatch(() => SimTelephoneNumber)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.SimTelephoneNumber.IsValid)
                        isMismatch = SimTelephoneNumber.Value != WorkOrder.Device.SimTelephoneNumber.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsSimTelephoneSupported(WorkOrder.Device.Model));

            APN.MaxLength = organizerRows.GetMaxLength(x => x.Apn);

            this.AddValidationForFatal(() => APN)
                .When(() => APN.Value.IsNullOrWhiteSpace())
                .ExceptWhenNot(() => UIDeviceRules.IsApnSupported(WorkOrder.Device.Model));

            this.AddValidationForMismatch(() => APN)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Apn.IsValid)
                        isMismatch = APN.Value != WorkOrder.Device.Apn.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsApnSupported(WorkOrder.Device.Model));

            this.AddValidationForPPPUsernameAndPassword(() => Username, () => Password, () => WorkOrder, false,
                                                        () => !UIDeviceRules.IsApnUserNameSupported(WorkOrder.Device.Model)
                                                                || !UIDeviceRules.IsApnPasswordSupported(WorkOrder.Device.Model));

           WakeUps.SetupValidations(this);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            _tmrDateNow.Start();

            TimeZone.SetValue(TimeZones.FirstOrDefault(x => x.Key == activityDB.TimeZone.Value.With(tz => DBEnum<KnownTimeZoneValues>.GetDBValue(tz.Value))));

            Disco.SetValue(organizer.Disco.Value);

            SimPin.WorkOrder = WorkOrder;
            SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            SimTelephoneNumber.SetValue(activityDB.SimTelephoneNumber.Value);

            APN.SetValue(activityDB.Apn.Value);
            Username.SetValue(activityDB.ApnUsn.Value);
            Password.SetValue(activityDB.ApnPwd.Value);
            PLMN.SetValue(activityDB.PLMN.Value);

            WakeUps.WorkOrder = WorkOrder;
            WakeUps.AwakeningTime1.SetValue(activityDB.AwakeningTime1.Value);
            WakeUps.AwakeningTime2.SetValue(activityDB.AwakeningTime2.Value);
            WakeUps.AwakeningTime3.SetValue(activityDB.AwakeningTime3.Value);
            WakeUps.AwakeningTime4.SetValue(activityDB.AwakeningTime4.Value);

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = WorkOrder.Device;

            if (Disco.Value.IsNullOrEmpty())
                Disco.SetValue(device.Disco.Value);

            if (TimeZone.Value == null)
            {
                TimeZone.SetValue(TimeZones.FirstOrDefault(x => x.Key == device.TimeZone.Value.With(tz => DBEnum<KnownTimeZoneValues>.GetDBValue(tz.Value))));
            }

            if (SimPin.SimPinValue.Value.IsNullOrEmpty())
                SimPin.SimPinValue.SetValue(device.SimPin.Value.FormatAsUIPin());

            SimTelephoneNumber.SetValue(device.SimTelephoneNumber.Value);

            if (APN.Value.IsNullOrEmpty())
                APN.SetValue(device.Apn.Value);

            if (Username.Value.IsNullOrEmpty())
                Username.SetValue(device.Username.Value);

            if (PLMN.Value.IsNullOrEmpty())
                PLMN.SetValue(device.PLMN.Value);

            if (Password.Value.IsNullOrEmpty())
                Password.SetValue(device.Password.Value);

            if (WakeUps.AwakeningTime1.Value == null)
                device.AwakeningTime1.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime1.SetValue(ts));

            if (WakeUps.AwakeningTime2.Value == null)
                device.AwakeningTime2.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime2.SetValue(ts));

            if (WakeUps.AwakeningTime3.Value == null)
                device.AwakeningTime3.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime3.SetValue(ts));

            if (WakeUps.AwakeningTime4.Value == null)
                device.AwakeningTime4.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime4.SetValue(ts));

        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (organizer.Disco.IsValid)
                Disco.SetValue(organizer.Disco.Value);

            if (activityDB.TimeZone.IsValid)
            {
                if (activityDB.TimeZone.Value != null)
                {
                    string dbValue = DBEnum<KnownTimeZoneValues>.GetDBValue(activityDB.TimeZone.Value.Value);
                    TimeZone.SetValue(TimeZones.FirstOrDefault(x => x.Key == dbValue));
                }
                else
                    TimeZone.SetValue(null);
            }

            SimPin.WorkOrder = WorkOrder;
            if (activityDB.SimPin.IsValid)
                SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            if (activityDB.SimTelephoneNumber.IsValid)
                SimTelephoneNumber.SetValue(activityDB.SimTelephoneNumber.Value);

            if (activityDB.Apn.IsValid)
                APN.SetValue(activityDB.Apn.Value);

            if (activityDB.ApnUsn.IsValid)
                Username.SetValue(activityDB.ApnUsn.Value);

            if (activityDB.PLMN.IsValid)
                PLMN.SetValue(activityDB.PLMN.Value);

            if (activityDB.ApnPwd.IsValid)
                Password.SetValue(activityDB.ApnPwd.Value);

            WakeUps.WorkOrder = WorkOrder;

            if (activityDB.AwakeningTime1.IsValid)
                WakeUps.AwakeningTime1.SetValue(activityDB.AwakeningTime1.Value);

            if (activityDB.AwakeningTime2.IsValid)
                WakeUps.AwakeningTime2.SetValue(activityDB.AwakeningTime2.Value);

            if (activityDB.AwakeningTime3.IsValid)
                WakeUps.AwakeningTime3.SetValue(activityDB.AwakeningTime3.Value);

            if (activityDB.AwakeningTime4.IsValid)
                WakeUps.AwakeningTime4.SetValue(activityDB.AwakeningTime4.Value);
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
            IEnigmaDeviceValues enigmaValues = values.Enigma;
            values.LocalTime.Value = DateTime.Now;

            values.Disco.Value = Disco.Value;
            values.Apn.Value = APN.Value;
            values.Username.Value = Username.Value;
            values.Password.Value = Password.Value;
            values.SimPin.Value = SimPin.SimPinValue.Value;
            values.SimTelephoneNumber.SetValue(SimTelephoneNumber.Value);
            values.PLMN.Value = PLMN.Value;

            WakeUps.OnSetupActivityForWriting(values);
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();

            Organizer organizer = WorkOrder.Organizer;
            IOrganizerRows activityDB = Activity.DB;

            organizer.Disco.SetValue(Disco.Value);
            activityDB.Apn.SetValue(APN.Value);
            activityDB.ApnUsn.SetValue(Username.Value);
            activityDB.ApnPwd.SetValue(Password.Value);
            activityDB.SimPin.SetValue(SimPin.SimPinValue.Value);
            activityDB.SimTelephoneNumber.SetValue(SimTelephoneNumber.Value);

            activityDB.AwakeningTime1.SetValue(WakeUps.AwakeningTime1.Value);
            activityDB.AwakeningTime2.SetValue(WakeUps.AwakeningTime2.Value);
            activityDB.AwakeningTime3.SetValue(WakeUps.AwakeningTime3.Value);
            activityDB.AwakeningTime4.SetValue(WakeUps.AwakeningTime4.Value);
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

        public KvpStringObservableCollection TimeZones { get; protected set; }

        private KnownTimeZoneValues? KnownTimeZone
        {
            get
            {
                KnownTimeZoneValues? knownTimeZone = TimeZone.Value != null && TimeZone.Value.Value != null ? DBEnum<KnownTimeZoneValues>.ParseDBValue(TimeZone.Value.Key) : (KnownTimeZoneValues?)null;
                return knownTimeZone;
            }
        }

        public RETIAMMValueInfo<KVStringPair> TimeZone { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs PinArgs = ValueInfoPropertyChangedEventArgs.Create<InstallationBaseViewModel>(x => x.SimPin);
        public SimPinViewModel SimPin { get; protected set; }

        public RETIAMMValueInfo<string> APN { get; protected set; }

        public RETIAMMValueInfo<string> Username { get; protected set; }

        public RETIAMMValueInfo<string> Password { get; protected set; }
        public RETIAMMValueInfo<string> PLMN { get; protected set; }

        public RETIAMMValueInfo<string> Disco { get; protected set; }

        public RETIAMMValueInfo<string> SimTelephoneNumber { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs WakeUpsArgs = ValueInfoPropertyChangedEventArgs.Create<InstallationBaseViewModel>(x => x.WakeUps);
        public WakeUpsViewModel WakeUps { get; set; }

        public RelayCommand FormatDiscoCommand { get; protected set; }

        private void FormatDisco()
        {
            if (WorkOrder.Device.Model.Protocol == PROTValues.DLMS)
                Disco.SetValue(Disco.Value.FormatAsDlmsDisco());
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            FormatDiscoCommand = new RelayCommand(() => FormatDisco());
        }
    }
}