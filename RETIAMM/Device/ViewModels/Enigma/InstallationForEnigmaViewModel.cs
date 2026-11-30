using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.Contracts.Devices;
using RETIAMM.Extensions;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.WorkOrder;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Contracts;
using DBEnum;
using RETIAMM.Common.Helpers;
using RETIAMM.Device.Controls.Enigma.DroneKompact;
using RETIAMM.Device.Controls.GPS;
using RETIAMM.Device.Views.Enigma;
using RETIAMM.BL.Domain;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class InstallationForEnigmaViewModel : InstallationBaseViewModel
    {
        public InstallationForEnigmaViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            GprsPrimaryClientAddress = new AddressSettingsForEnigmaViewModel(this, "GprsPrimaryClientAddress");

            PrimaryDataClientNumber = new RETIAMMValueInfo<string>(this, "PrimaryDataClientNumber");
            PrimaryDataClientNumber.MaxLength = Constants.ClientNumberMaxLength;
            SMSMainClientNumber = new RETIAMMValueInfo<string>(this, "SMSMainClientNumber");
            SMSMainClientNumber.MaxLength = Constants.ClientNumberMaxLength;
            SMSAlarmsClientNumber = new RETIAMMValueInfo<string>(this, "SMSAlarmsClientNumber");
            SMSAlarmsClientNumber.MaxLength = Constants.ClientNumberMaxLength;
            SMSPostcardsClientNumber = new RETIAMMValueInfo<string>(this, "SMSPostcardsClientNumber");
            SMSPostcardsClientNumber.MaxLength = Constants.ClientNumberMaxLength;

            SelectedDeviceWorkingModeValue = new RETIAMMValueInfo<KVPair<EnigmaDeviceWorkingModeValues, string>>(this, "SelectedDeviceWorkingModeValue");
            SelectedPowerSupplyModeValue = new RETIAMMValueInfo<KVPair<EnigmaPowerSupplyModeValues, string>>(this, "SelectedPowerSupplyModeValue");
            SelectedPostCardReasonValue = new RETIAMMValueInfo<KVPair<EnigmaPostCardReasonValues, string>>(this, "SelectedPostCardReasonValue");

            ChannelsConfigurationViewModel = new ChannelsConfigurationForDroneKompactViewModel(this, "ChannelsConfigurationViewModel");
            AuthorityCode = new RETIAMMValueInfo<string>(this, "AuthorityCode");
            AuthorityCode.MaxLength = Constants.AuthorityCodeMaxLength;

            DiscoViewModel = new DiscoForDroneKompactViewModel(this, "DiscoViewModel");

            GeoPosition = new GeoPositionViewModel(this, "GeoPosition");

            CustomerCode = new RETIAMMValueInfo<KVStringPair>(this, "CustomerCode");

            HeaderTitle = ResourcesHelper.FindResourceString("NewInstallation");
            HeaderIcon = ResourcesHelper.ImageHeaderNewInstallation;

            LoadDemographicsData();
        }

        protected override void LoadDemographicsData()
        {
            base.LoadDemographicsData();

            DeviceWorkingModeValues = ObservableCollectionsHelper.UIDeviceWorkingModeValues();
            PowerSupplyModeValues = ObservableCollectionsHelper.UIPowerSupplyModeValues();
            PostCardReasonValues = ObservableCollectionsHelper.UIPostCardReasonValues();

            var azis = AZIDB.SearchInPathFor(App.UserContext.IDN);
            CustomerCodes = azis.CreateObservable(azi => new KVStringPair(azi.DISCO, string.Format("{0} ({1})", azi.DAZ, azi.DISCO)), withEmptyItem: true);
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            OrganizerRows organizerRows = new OrganizerRows();

            DiscoViewModel.SetupValidations(this);

            this.AddValidationForMismatch(() => AuthorityCode)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Enigma.AuthorityCode.IsValid)
                        isMismatch = AuthorityCode.Value != WorkOrder.Device.Enigma.AuthorityCode.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(WorkOrder.Device.Model));

            GprsPrimaryClientAddress.SetupValidations(this, () => WorkOrder.Device.Model, WorkOrder.Device.Enigma.PrimaryGprsAddress);

            this.AddValidationForMismatch(() => PrimaryDataClientNumber)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Enigma.PrimaryDataClientNumber.IsValid)
                        isMismatch = PrimaryDataClientNumber.Value != WorkOrder.Device.Enigma.PrimaryDataClientNumber.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(WorkOrder.Device.Model));

            this.AddValidationForMismatch(() => SMSMainClientNumber)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Enigma.SMSMainClientNumber.IsValid)
                        isMismatch = SMSMainClientNumber.Value != WorkOrder.Device.Enigma.SMSMainClientNumber.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(WorkOrder.Device.Model));

            this.AddValidationForMismatch(() => SMSAlarmsClientNumber)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Enigma.SMSAlarmsClientNumber.IsValid)
                        isMismatch = SMSAlarmsClientNumber.Value != WorkOrder.Device.Enigma.SMSAlarmsClientNumber.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(WorkOrder.Device.Model));

            this.AddValidationForMismatch(() => SMSPostcardsClientNumber)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Enigma.SMSPostcardsClientNumber.IsValid)
                        isMismatch = SMSPostcardsClientNumber.Value != WorkOrder.Device.Enigma.SMSPostcardsClientNumber.Value;

                    return isMismatch;
                })
               .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(WorkOrder.Device.Model));

            this.AddValidationForFatal(() => SimTelephoneNumber)
                .When(() => SimTelephoneNumber.Value.IsNullOrWhiteSpace())
                .ExceptWhenNot(() => UIDeviceRules.IsSimTelephoneSupported(WorkOrder.Device.Model));

            //EX999DK Actually not implemented for DK
            /*
            this.AddValidationForFatal(() => SelectedDeviceWorkingModeValue)
                .When(() => SelectedDeviceWorkingModeValue.Value == null)
                .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(WorkOrder.Device.Model));
                */

            //EX999DK Actually not implemented for DK
            /*
            this.AddValidationForMismatch(() => SelectedDeviceWorkingModeValue)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Enigma.DeviceWorkingModeValue.IsValid)
                        isMismatch = SelectedDeviceWorkingModeValue.Value.With(x => x.Key) != WorkOrder.Device.Enigma.DeviceWorkingModeValue.Value;

                    return isMismatch;
                })
                 .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(WorkOrder.Device.Model));
                 */

            //EX999DK Actually not implemented for DK
            /*
            this.AddValidationForFatal(() => SelectedPowerSupplyModeValue)
                .When(() => SelectedPowerSupplyModeValue.Value == null)
                .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(WorkOrder.Device.Model));

            this.AddValidationForMismatch(() => SelectedPowerSupplyModeValue)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Enigma.PowerSupplyModeValue.IsValid)
                        isMismatch = SelectedPowerSupplyModeValue.Value.With(x => x.Key) != WorkOrder.Device.Enigma.PowerSupplyModeValue.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(WorkOrder.Device.Model));
            */

            //EX99: disabled at the moment
            //this.AddValidationForSelectedPostCardReasonValue(SelectedPostCardReasonValue, () => WorkOrder);

            ChannelsConfigurationViewModel.SetupValidations(this, UIDeviceRules.IsDroneKompactSupported(WorkOrder.Device.Model));

            GeoPosition.SetupValidations(this);

            CustomerCode.MaxLength = Constants.CustomerCodeMaxLength;

            this.AddValidationForMismatch(() => CustomerCode)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (WorkOrder.Device.Enigma.CustomerCode.IsValid)
                        isMismatch = CustomerCode.Value.With(x => x.Key) != WorkOrder.Device.Enigma.CustomerCode.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(WorkOrder.Device.Model));
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            IDevice device = WorkOrder.Device;
            IEnigmaDeviceValues enigmaValues = WorkOrder.Device.Enigma;

            AuthorityCode.SetValue(enigmaValues.AuthorityCode.Value);

            DiscoViewModel.Bind(enigmaValues.Disco);

            if (TimeZone.Value == null)
            {
                TimeZone.SetValue(TimeZones.FirstOrDefault(x => x.Key == device.TimeZone.Value.With(tz => DBEnum<KnownTimeZoneValues>.GetDBValue(tz.Value))));
            }

            GprsPrimaryClientAddress.IpAddress.SetValue(enigmaValues.PrimaryGprsAddress.Value.With(x => x.IpAddress));
            GprsPrimaryClientAddress.Port.SetValue(enigmaValues.PrimaryGprsAddress.Value.With(x => x.Port));

            var selectedNetworkCommunicationProtocol = enigmaValues.PrimaryGprsAddress.Value != null
                                                        ? (NetworkCommunicationProtocols?)enigmaValues.PrimaryGprsAddress.Value.Protocol
                                                        : null;

            GprsPrimaryClientAddress.SetSelectedNetworkCommunicationProtocol(selectedNetworkCommunicationProtocol);

            PrimaryDataClientNumber.SetValue(enigmaValues.PrimaryDataClientNumber.Value);
            SMSMainClientNumber.SetValue(enigmaValues.SMSMainClientNumber.Value);
            SMSAlarmsClientNumber.SetValue(enigmaValues.SMSAlarmsClientNumber.Value);
            SMSPostcardsClientNumber.SetValue(enigmaValues.SMSPostcardsClientNumber.Value);

            //EX999DK Actually not implemented for DK
            //SelectedDeviceWorkingModeValue.SetValue(DeviceWorkingModeValues.FirstOrDefault(x => x.Key == enigmaValues.DeviceWorkingModeValue.Value));
            //SelectedPowerSupplyModeValue.SetValue(PowerSupplyModeValues.FirstOrDefault(x => x.Key == enigmaValues.PowerSupplyModeValue.Value));

            ChannelsConfigurationViewModel.Bind(enigmaValues);

            GeoPosition.Bind(() => WorkOrder.Device.Model, enigmaValues.GeoPosition);

            KVStringPair kvpCustomerCode = CustomerCodes.GetItemWithKey(enigmaValues.CustomerCode.Value);
            if (kvpCustomerCode == null)
                kvpCustomerCode = CustomerCodes.Add(enigmaValues.CustomerCode.Value);
            CustomerCode.SetValue(kvpCustomerCode);

            Parent.ShowActivityWarning(ResourcesHelper.FindResourceString("MessagePressButtonOnDeviceForActivityWarning"));

            Validate();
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

            enigmaValues.AuthorityCode.Value = AuthorityCode.Value;
            enigmaValues.Disco.Value = DiscoViewModel.GetValue();

            values.Apn.Value = APN.Value;
            values.Username.Value = Username.Value;
            values.Password.Value = Password.Value;
            values.SimTelephoneNumber.SetValue(SimTelephoneNumber.Value);
            values.SimPin.Value = SimPin.SimPinValue.Value;

            enigmaValues.PrimaryGprsAddress.SetValue(GprsPrimaryClientAddress.GetGprsCommunication());
            enigmaValues.PrimaryDataClientNumber.SetValue(PrimaryDataClientNumber.Value);
            enigmaValues.SMSMainClientNumber.SetValue(SMSMainClientNumber.Value);
            enigmaValues.SMSPostcardsClientNumber.SetValue(SMSPostcardsClientNumber.Value);
            enigmaValues.SMSAlarmsClientNumber.SetValue(SMSAlarmsClientNumber.Value);

            //EX999DK Actually not implemented for DK
            //enigmaValues.DeviceWorkingModeValue.SetValue(SelectedDeviceWorkingModeValue.Value.With(x=>x.Key));
            //enigmaValues.PowerSupplyModeValue.SetValue(SelectedPowerSupplyModeValue.Value.With(x=>x.Key));

            //EX99: disabled at the moment
            //enigmaValues.PostCardReasonValue.SetValue(SelectedPostCardReasonValue.Value.Key);

            enigmaValues.GeoPosition.SetValue(new GeoPosition(GeoPosition.Latitude.GetValue(), GeoPosition.Longitude.GetValue()));

            enigmaValues.CustomerCode.Value = CustomerCode.Value.With(x => x.Key);

            ChannelsConfigurationViewModel.OnSetupActivityForWriting(enigmaValues);
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();

            Organizer organizer = WorkOrder.Organizer;
            IOrganizerRows activityDB = Activity.DB;

            organizer.Disco.SetValue(DiscoViewModel.GetValue().ToString());
            activityDB.Apn.SetValue(APN.Value);
            activityDB.ApnUsn.SetValue(Username.Value);
            activityDB.ApnPwd.SetValue(Password.Value);
        }

        public override void OnExecutionResult(IDeviceActivityPerformEventArgs e)
        {
            try
            {
                base.OnExecutionResult(e);
                e.AuxiliaryActionText = ResourcesHelper.FindResourceString("ModemDiagnostics");
                e.AuxiliaryAction = () => ShowModemDiagnosticsRealTimeForEnigmaView();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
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

        public AddressSettingsForEnigmaViewModel GprsPrimaryClientAddress { get; protected set; }

        public RETIAMMValueInfo<string> PrimaryDataClientNumber { get; protected set; }

        public RETIAMMValueInfo<string> SMSMainClientNumber { get; protected set; }

        public RETIAMMValueInfo<string> SMSAlarmsClientNumber { get; protected set; }

        public RETIAMMValueInfo<string> SMSPostcardsClientNumber { get; protected set; }

        public RETIAMMValueInfo<KVPair<EnigmaDeviceWorkingModeValues, string>> SelectedDeviceWorkingModeValue { get; protected set; }

        public ObservableCollectionEx<KVPair<EnigmaDeviceWorkingModeValues, string>> DeviceWorkingModeValues { get; set; }

        public RETIAMMValueInfo<KVPair<EnigmaPowerSupplyModeValues, string>> SelectedPowerSupplyModeValue { get; protected set; }

        public ObservableCollectionEx<KVPair<EnigmaPowerSupplyModeValues, string>> PowerSupplyModeValues { get; set; }

        public RETIAMMValueInfo<KVPair<EnigmaPostCardReasonValues, string>> SelectedPostCardReasonValue { get; protected set; }

        public ObservableCollectionEx<KVPair<EnigmaPostCardReasonValues, string>> PostCardReasonValues { get; protected set; }

        public RETIAMMValueInfo<string> AuthorityCode { get; protected set; }

        public DiscoForDroneKompactViewModel DiscoViewModel { get; protected set; }

        public ChannelsConfigurationForDroneKompactViewModel ChannelsConfigurationViewModel { get; protected set; }

        public GeoPositionViewModel GeoPosition { get; set; }

        public KvpStringObservableCollection CustomerCodes { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> CustomerCode { get; protected set; }

        public RelayCommand ShowModemDiagnosticsRealTimeForEnigmaViewCommand { get; protected set; }

        public RelayCommand PostcardSMSCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            PostcardSMSCommand = new RelayCommand(() => ExecutePostcardSMSCommand());
            ShowModemDiagnosticsRealTimeForEnigmaViewCommand = new RelayCommand(() => ShowModemDiagnosticsRealTimeForEnigmaView());
        }

        private void ShowModemDiagnosticsRealTimeForEnigmaView()
        {
            try
            {
                using (var vmModemDiagnosticsRealTime = new ModemDiagnosticsRealTimeForEnigmaViewModel(Parent))
                {
                    WindowHelper.ShowDialog<ModemDiagnosticsRealTimeForEnigmaView, ModemDiagnosticsRealTimeForEnigmaViewModel>(vmModemDiagnosticsRealTime);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ExecutePostcardSMSCommand()
        {
            try
            {
                using (PostCardSMSViewModel vmPostCardSMS = new PostCardSMSViewModel(Parent))
                {
                    WindowHelper.ShowDialog<PostCardSMSDialog, PostCardSMSViewModel>(vmPostCardSMS);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}