using System;
using System.Linq;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.Contracts.Devices;
using RETIAMM.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Device.Controls.WakeUp;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.WorkOrder;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;
using RETIAMM.Device.Controls.Communication.Sim;
using RETIAMM.Device.ActivityPerformers;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class CommunicationManagementForDataloggerViewModel : DeviceActivityWriteBaseViewModel
    {
        public CommunicationManagementForDataloggerViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.CommunicationManagement, validateAfterUILoaded: false)
        {
        }
        protected override void Initialize()
        {
            base.Initialize();

            Organizer organizer = new Organizer();

            WakeUps = new WakeUpsViewModel(this, WakeUpsArgs.PropertyName, WorkOrder);

            OrganizerRows organizerRows = new OrganizerRows();
            APN = new RETIAMMValueInfo<string>(this, "APN");
            Username = new RETIAMMValueInfo<string>(this, "Username");
            Username.ValueChanged += new EventHandler<EventArgs>(Username_ValueChanged).MakeWeak(eh => Username.ValueChanged -= eh);
            Password = new RETIAMMValueInfo<string>(this, "Password");
            Password.ValueChanged += new EventHandler<EventArgs>(Password_ValueChanged).MakeWeak(eh => Password.ValueChanged -= eh);

            SimICCID = new RETIAMMValueInfo<string>(this, "SimICCID");
            SimPin = new SimPinViewModel(this, SimPinArgs.PropertyName, WorkOrder, null, false);

            AddressesSetting1 = new MiniDLAddressesSettingViewModel(this, AddressesSetting1Args.PropertyName, 0, string.Empty);
            AddressesSetting2 = new MiniDLAddressesSettingViewModel(this, AddressesSetting2Args.PropertyName, 0, string.Empty);
            AddressesSetting3 = new MiniDLAddressesSettingViewModel(this, AddressesSetting3Args.PropertyName, 0, string.Empty);
            AddressesSetting4 = new MiniDLAddressesSettingViewModel(this, AddressesSetting4Args.PropertyName, 0, string.Empty);

            RetryStrategy = new RETIAMMValueInfo<ushort>(this, "RetryStrategy");
            SelectedRetryStrategy = new RETIAMMValueInfo<KVStringPair>(this, SelectedRetryStrategyPropertyChangeArgs.PropertyName);
            SelectedRetryStrategy.ValueChanged += (new EventHandler<EventArgs>(SelectedRetryStrategy_ValueChanged)).MakeWeak(eh => SelectedRetryStrategy.ValueChanged -= eh);

            ListRetryStrategy = ObservableCollectionsHelper.UIEMiniDLRetryStrategies();

            SimTelephoneNumber = new RETIAMMValueInfo<string>(this, "SimTelephoneNumber");

            PeriodicStrategyDelayBetweenCallsMinutes = new RETIAMMValueInfo<ushort?>(this, "PeriodicStrategyDelayBetweenCallsMinutes");
            PeriodicStrategyDelayBetweenCallRetriesSeconds = new RETIAMMValueInfo<ushort?>(this, "PeriodicStrategyDelayBetweenCallRetriesSeconds");
            PeriodicStrategyNumberOfCallRetries = new RETIAMMValueInfo<ushort?>(this, "PeriodicStrategyNumberOfCallRetries");

            HeaderTitle = ResourcesHelper.FindResourceString("NewInstallation");
            HeaderIcon = ResourcesHelper.ImageHeaderNewInstallation;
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

        protected override void SetupValidations()
        {
            base.SetupValidations();

            WakeUps.SetupValidations(this);

            SimPin.SetupValidations(this);

            this.AddValidationForSimICCID(SimICCID, () => WorkOrder, true);

            this.AddValidationForDataLoggerSimTelephoneNumber(SimTelephoneNumber, () => WorkOrder);

            this.AddValidationForAPN(APN, () => WorkOrder, true);

            this.AddValidationForUsername(Username, () => WorkOrder);

            this.AddValidationForPassword(Password, () => WorkOrder);

            this.AddValidationForSelectedRetryStrategy(SelectedRetryStrategy, () => WorkOrder);

            AddressesSetting1.SetupValidations(this);
            AddressesSetting2.SetupValidations(this);
            AddressesSetting3.SetupValidations(this);
            AddressesSetting4.SetupValidations(this);

            this.AddValidationForPeriodicStrategyDelayBetweenCallsMinutes(PeriodicStrategyDelayBetweenCallsMinutes, () => WorkOrder);

            this.AddValidationForPeriodicStrategyDelayBetweenCallRetriesSeconds(PeriodicStrategyDelayBetweenCallRetriesSeconds, () => WorkOrder);

            this.AddValidationForPeriodicStrategyNumberOfCallRetries(PeriodicStrategyNumberOfCallRetries, () => WorkOrder);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            WakeUps.WorkOrder = WorkOrder;
            WakeUps.AwakeningTime1.SetValue(activityDB.AwakeningTime1.Value);

            SimPin.WorkOrder = WorkOrder;
            SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            SimICCID.SetValue(WorkOrder.Device.ICCID.Value);
            SimTelephoneNumber.SetValue(activityDB.SimTelephoneNumber.Value);

            APN.SetValue(activityDB.Apn.Value);
            Username.SetValue(activityDB.ApnUsn.Value);
            Password.SetValue(activityDB.ApnPwd.Value);

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = WorkOrder.Device;

            if (WakeUps.AwakeningTime1.Value == null)
                device.AwakeningTime1.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime1.SetValue(ts));

            if (SimPin.SimPinValue.Value.IsNullOrEmpty())
                SimPin.SimPinValue.SetValue(device.SimPin.Value.FormatAsUIPin());

            if (SimICCID.Value.IsNullOrEmpty())
                SimICCID.SetValue(device.ICCID.Value);

            if (SimTelephoneNumber.Value.IsNullOrEmpty())
                SimTelephoneNumber.SetValue(device.SimTelephoneNumber.Value);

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

            PeriodicStrategyDelayBetweenCallsMinutes.SetValue(device.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.IsValid ? (ushort?)device.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.Value : null);
            PeriodicStrategyDelayBetweenCallRetriesSeconds.SetValue(device.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.IsValid ? (ushort?)device.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.Value : null);
            PeriodicStrategyNumberOfCallRetries.SetValue(device.MiniDL.PeriodicStrategyNumberOfCallRetries.IsValid ? (ushort?)device.MiniDL.PeriodicStrategyNumberOfCallRetries.Value : null);
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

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

            values.AwakeningTime1.Value = WakeUps.AwakeningTime1.Value;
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

            values.Apn.Value = APN.Value;

            values.SimPin.Value = SimPin.SimPinValue.Value;
            values.ICCID.Value = SimICCID.Value;
            values.SimTelephoneNumber.SetValue(SimTelephoneNumber.Value);

            values.Username.Value = Username.Value;
            values.Password.Value = Password.Value;

            values.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.SetValue(PeriodicStrategyDelayBetweenCallsMinutes.Value ?? 0);
            values.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.SetValue(PeriodicStrategyDelayBetweenCallRetriesSeconds.Value ?? 0);
            values.MiniDL.PeriodicStrategyNumberOfCallRetries.SetValue(PeriodicStrategyNumberOfCallRetries.Value ?? 0);
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();

            IOrganizerRows activityDB = Activity.DB;

            //activityDB.WUTT = WakeUps.AwakeningTime1.Value.PackTimeHHmm();
            //activityDB.WUTT2 = WakeUps.AwakeningTime2.Value.PackTimeHHmm();
            //activityDB.WUTT3 = WakeUps.AwakeningTime3.Value.PackTimeHHmm();
            //activityDB.WUTT4 = WakeUps.AwakeningTime4.Value.PackTimeHHmm();
            //activityDB.PIN = SimPin.SimPinValue.Value;
            activityDB.Apn.SetValue(APN.Value);
            activityDB.ApnUsn.SetValue(Username.Value);
            activityDB.ApnPwd.SetValue(Password.Value);
        }

        public RETIAMMValueInfo<ushort> RetryStrategy { get; protected set; }

        private string _installationDateTime;
        public string InstallationDateTime
        {
            get
            {
                return _installationDateTime;
            }
            set
            {
                _installationDateTime = value;
                OnPropertyChanged(() => InstallationDateTime);
            }
        }

        private static readonly ValueInfoPropertyChangedEventArgs WakeUpsArgs = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForDataloggerViewModel>(x => x.WakeUps);
        public WakeUpsViewModel WakeUps { get; set; }

        private static readonly ValueInfoPropertyChangedEventArgs SimPinArgs = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForDataloggerViewModel>(x => x.SimPin);
        public SimPinViewModel SimPin { get; set; }

        public RETIAMMValueInfo<string> SimICCID { get; protected set; }

        public RETIAMMValueInfo<string> APN { get; protected set; }

        public RETIAMMValueInfo<string> Username { get; protected set; }

        public RETIAMMValueInfo<string> Password { get; protected set; }

        private string _maxDurationMinutes;
        public string MaxDurationMinutes
        {
            get { return _maxDurationMinutes; }
            set { _maxDurationMinutes = value; OnPropertyChanged(() => MaxDurationMinutes); }
        }

        private static readonly ValueInfoPropertyChangedEventArgs AddressesSetting1Args = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForDataloggerViewModel>(x => x.AddressesSetting1);
        public MiniDLAddressesSettingViewModel AddressesSetting1 { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs AddressesSetting2Args = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForDataloggerViewModel>(x => x.AddressesSetting2);
        public MiniDLAddressesSettingViewModel AddressesSetting2 { get; protected set; }
        private static readonly ValueInfoPropertyChangedEventArgs AddressesSetting3Args = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForDataloggerViewModel>(x => x.AddressesSetting3);
        public MiniDLAddressesSettingViewModel AddressesSetting3 { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs AddressesSetting4Args = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForDataloggerViewModel>(x => x.AddressesSetting4);
        public MiniDLAddressesSettingViewModel AddressesSetting4 { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> SelectedRetryStrategy { get; protected set; }

        public KvpStringObservableCollection ListRetryStrategy { get; protected set; }
        private static readonly ValueInfoPropertyChangedEventArgs SelectedRetryStrategyPropertyChangeArgs = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForDataloggerViewModel>(x => x.SelectedRetryStrategy);

        public RETIAMMValueInfo<string> SimTelephoneNumber { get; protected set; }

        public RETIAMMValueInfo<ushort?> PeriodicStrategyDelayBetweenCallsMinutes { get; protected set; }
        public RETIAMMValueInfo<ushort?> PeriodicStrategyDelayBetweenCallRetriesSeconds { get; protected set; }
        public RETIAMMValueInfo<ushort?> PeriodicStrategyNumberOfCallRetries { get; protected set; }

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