using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using System;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using RETIAMM.Common.Events;
using System.IO;
using System.Windows;
using DBEnum;
using RETIAMM.Helpers;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class CloneConfigurationForMeterViewModel : DeviceActivityWriteBaseViewModel
    {
        private const string PrefixFileExportClone = "CLONE";

        public CloneConfigurationForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.CloneConfiguration, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            SelectedCloneConfigurationMode = new RETIAMMValueInfo<KVStringPair>(this, "SelectedCloneSetting");
            SelectedCloneConfigurationMode.ValueChanged += new EventHandler<EventArgs>(SelectedCloneConfigurationMode_ValueChanged).MakeWeak(eh => SelectedCloneConfigurationMode.ValueChanged -= eh);
            XmlImportFileName = new RETIAMMValueInfo<string>(this, "XmlImportFileName");
            XmlExportFileName = new RETIAMMValueInfo<string>(this, "XmlExportFileName");

            LoadDemographicsData();

            MeteringPointID = new RETIAMMValueInfo<bool>(this, "MeteringPointID");
            Disco = new RETIAMMValueInfo<bool>(this, "Disco");
            DateAndTime = new RETIAMMValueInfo<bool>(this, "DateAndTime");
            TimeZone = new RETIAMMValueInfo<bool>(this, "TimeZone");
            DaylightSavings = new RETIAMMValueInfo<bool>(this, "DaylightSavings");
            StartOfConventionalGasDay = new RETIAMMValueInfo<bool>(this, "StartOfConventionalGasDay");
            WakeUpTime = new RETIAMMValueInfo<bool>(this, "WakeUpTime");
            Pm1PushScheduler = new RETIAMMValueInfo<bool>(this, "Pm1PushScheduler");
            Client = new RETIAMMValueInfo<bool>(this, "Client");
            AutoConnect = new RETIAMMValueInfo<bool>(this, "AutoConnect");
            APN = new RETIAMMValueInfo<bool>(this, "APN");
            PIN = new RETIAMMValueInfo<bool>(this, "PIN");
            RadioModule = new RETIAMMValueInfo<bool>(this, "RadioModule");
            RfChannel = new RETIAMMValueInfo<bool>(this, "RfChannel");
            LeakageTest = new RETIAMMValueInfo<bool>(this, "LeakageTest");
            ValveConfigField = new RETIAMMValueInfo<bool>(this, "ValveConfigField");
            ValveStateField = new RETIAMMValueInfo<bool>(this, "ValveStateField");
            DeviceStatus = new RETIAMMValueInfo<bool>(this, "DeviceStatus");

            HeaderTitle = ResourcesHelper.FindResourceString("CloneSettings");
            HeaderIcon = ResourcesHelper.ImageHeaderConfiguration;
        }

        private void SelectedCloneConfigurationMode_ValueChanged(object sender, EventArgs e)
        {
            ForceValidationForImportExportXml();
            AssignVisibilityForConfigurationModes();
        }

        private void ForceValidationForImportExportXml()
        {
            Validate(XmlImportFileName.PropertyName, XmlImportFileName);
            Validate(XmlExportFileName.PropertyName, XmlExportFileName);
        }

        private void AssignVisibilityForConfigurationModes()
        {
            XmlImportFileName.Behavior.Visibility = IsImportConfigurationMode() ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
            XmlExportFileName.Behavior.Visibility = IsExportConfigurationMode() ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        }

        private bool IsExportConfigurationMode()
        {
            return SelectedCloneConfigurationMode.Value == CloneConfigurationModes.FirstOrDefault(x => x.Key == DBEnum.DBEnum<CloneConfigurationMode>.GetDBValue(CloneConfigurationMode.Export));
        }

        private bool IsImportConfigurationMode()
        {
            return SelectedCloneConfigurationMode.Value == CloneConfigurationModes.FirstOrDefault(x => x.Key == DBEnum.DBEnum<CloneConfigurationMode>.GetDBValue(CloneConfigurationMode.Import));
        }

        private void LoadDemographicsData()
        {
            CloneConfigurationModes = ObservableCollectionsHelper.UICloneConfigurationModes();
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForCloneConfiguration(SelectedCloneConfigurationMode, XmlImportFileName, XmlExportFileName);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        private void SetDataContextForDeviceField(RETIAMMValueInfo<bool> deviceField, bool isSupported)
        {
            deviceField.SetValue(isSupported);
            deviceField.Behavior.Visibility = isSupported ? Visibility.Visible : Visibility.Collapsed;
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = this.WorkOrder.Device;

            SelectedCloneConfigurationMode.SetValue(CloneConfigurationModes.FirstOrDefault(x => x.Key == DBEnum<CloneConfigurationMode>.GetDBValue(WorkOrder.Device.CloneConfigurationMode.Value)));

            if (IsImportConfigurationMode())
                XmlImportFileName.SetValue(WorkOrder.Device.CloneFilePath.Value);

            if (IsExportConfigurationMode())
                XmlExportFileName.SetValue(WorkOrder.Device.CloneFilePath.Value);

            IDeviceModel model = WorkOrder.Device.Model;

            if (IsImportConfigurationMode())
            {
                SetDataContextForDeviceField(MeteringPointID, model.OperationMap.IsOperationSupported(DeviceOperationType.PDR_S, model));
                SetDataContextForDeviceField(Disco, model.OperationMap.IsOperationSupported(DeviceOperationType.DIS_S, model));
                SetDataContextForDeviceField(DateAndTime, model.OperationMap.IsOperationSupported(DeviceOperationType.CLO_S, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.CLO_G, model));
                SetDataContextForDeviceField(TimeZone, model.OperationMap.IsOperationSupported(DeviceOperationType.TZO_S, model));
                SetDataContextForDeviceField(DaylightSavings, model.OperationMap.IsOperationSupported(DeviceOperationType.DST_S, model));
                SetDataContextForDeviceField(StartOfConventionalGasDay, model.OperationMap.IsOperationSupported(DeviceOperationType.GAS_S, model));
                SetDataContextForDeviceField(WakeUpTime, model.OperationMap.IsOperationSupported(DeviceOperationType.CAL_S, model));
                SetDataContextForDeviceField(Pm1PushScheduler, model.OperationMap.IsOperationSupported(DeviceOperationType.PS1_S, model));
                SetDataContextForDeviceField(Client, model.OperationMap.IsOperationSupported(DeviceOperationType.SAC_S, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.RCS_S, model));
                SetDataContextForDeviceField(AutoConnect, model.OperationMap.IsOperationSupported(DeviceOperationType.CAS_S, model));
                SetDataContextForDeviceField(APN, model.OperationMap.IsOperationSupported(DeviceOperationType.APN_S, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.PPP_S, model));
                SetDataContextForDeviceField(PIN, model.OperationMap.IsOperationSupported(DeviceOperationType.PIN_S, model));
                SetDataContextForDeviceField(RadioModule, model.OperationMap.IsOperationSupported(DeviceOperationType.MRF_A, model));
                SetDataContextForDeviceField(RfChannel, model.OperationMap.IsOperationSupported(DeviceOperationType.CHP_S, model));
                SetDataContextForDeviceField(LeakageTest, model.OperationMap.IsOperationSupported(DeviceOperationType.LTP_S, model));
                SetDataContextForDeviceField(ValveConfigField, model.OperationMap.IsOperationSupported(DeviceOperationType.PGV_S, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.SGC_S, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.VEP_S, model));
                SetDataContextForDeviceField(ValveStateField, model.OperationMap.IsOperationSupported(DeviceOperationType.SVL_A, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.CVL_A, model));
                SetDataContextForDeviceField(DeviceStatus, model.OperationMap.IsOperationSupported(DeviceOperationType.SCN_A, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.SMN_A, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.SNM_A, model));
            }
            else
            {
                SetDataContextForDeviceField(MeteringPointID, model.OperationMap.IsOperationSupported(DeviceOperationType.PDR_G, model));
                SetDataContextForDeviceField(Disco, model.OperationMap.IsOperationSupported(DeviceOperationType.DIS_G, model));
                SetDataContextForDeviceField(DateAndTime, model.OperationMap.IsOperationSupported(DeviceOperationType.CLO_G, model));
                SetDataContextForDeviceField(TimeZone, model.OperationMap.IsOperationSupported(DeviceOperationType.TZO_G, model));
                SetDataContextForDeviceField(DaylightSavings, model.OperationMap.IsOperationSupported(DeviceOperationType.DST_G, model));
                SetDataContextForDeviceField(StartOfConventionalGasDay, model.OperationMap.IsOperationSupported(DeviceOperationType.GAS_G, model));
                SetDataContextForDeviceField(WakeUpTime, model.OperationMap.IsOperationSupported(DeviceOperationType.CAL_G, model));
                SetDataContextForDeviceField(Pm1PushScheduler, model.OperationMap.IsOperationSupported(DeviceOperationType.PS1_G, model));
                SetDataContextForDeviceField(Client, model.OperationMap.IsOperationSupported(DeviceOperationType.SAC_G, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.RCS_G, model));
                SetDataContextForDeviceField(AutoConnect, model.OperationMap.IsOperationSupported(DeviceOperationType.CAS_G, model));
                SetDataContextForDeviceField(APN, model.OperationMap.IsOperationSupported(DeviceOperationType.APN_G, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.PPP_G, model));
                SetDataContextForDeviceField(PIN, model.OperationMap.IsOperationSupported(DeviceOperationType.PIN_G, model));
                SetDataContextForDeviceField(RadioModule, model.OperationMap.IsOperationSupported(DeviceOperationType.MRF_G, model));
                SetDataContextForDeviceField(RfChannel, model.OperationMap.IsOperationSupported(DeviceOperationType.CHP_G, model));
                SetDataContextForDeviceField(LeakageTest, model.OperationMap.IsOperationSupported(DeviceOperationType.LTP_G, model));
                SetDataContextForDeviceField(ValveConfigField, model.OperationMap.IsOperationSupported(DeviceOperationType.PGV_G, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.SGC_G, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.VEP_G, model));
                SetDataContextForDeviceField(ValveStateField, model.OperationMap.IsOperationSupported(DeviceOperationType.SVL_G, model) || model.OperationMap.IsOperationSupported(DeviceOperationType.CVL_G, model));
                SetDataContextForDeviceField(DeviceStatus, model.OperationMap.IsOperationSupported(DeviceOperationType.STA_G, model));
            }
        }

        protected override bool CanProceed()
        {
            return true;
        }

        public KvpStringObservableCollection CloneConfigurationModes { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> SelectedCloneConfigurationMode { get; protected set; }

        public RETIAMMValueInfo<string> XmlImportFileName { get; protected set; }

        public RETIAMMValueInfo<string> XmlExportFileName { get; protected set; }

        public RelayCommand AcquireImportFileCommand { get; private set; }
        public RelayCommand AcquireExportFileCommand { get; private set; }

        public RETIAMMValueInfo<bool> MeteringPointID { get; protected set; }
        public RETIAMMValueInfo<bool> Disco { get; protected set; }
        public RETIAMMValueInfo<bool> DateAndTime { get; protected set; }
        public RETIAMMValueInfo<bool> TimeZone { get; protected set; }
        public RETIAMMValueInfo<bool> DaylightSavings { get; protected set; }
        public RETIAMMValueInfo<bool> StartOfConventionalGasDay { get; protected set; }
        public RETIAMMValueInfo<bool> WakeUpTime { get; protected set; }
        public RETIAMMValueInfo<bool> Pm1PushScheduler { get; protected set; }
        public RETIAMMValueInfo<bool> Client { get; protected set; }
        public RETIAMMValueInfo<bool> AutoConnect { get; protected set; }
        public RETIAMMValueInfo<bool> APN { get; protected set; }
        public RETIAMMValueInfo<bool> PIN { get; protected set; }
        public RETIAMMValueInfo<bool> RadioModule { get; protected set; }
        public RETIAMMValueInfo<bool> RfChannel { get; protected set; }
        public RETIAMMValueInfo<bool> LeakageTest { get; protected set; }
        public RETIAMMValueInfo<bool> ValveConfigField { get; protected set; }
        public RETIAMMValueInfo<bool> ValveStateField { get; protected set; }
        public RETIAMMValueInfo<bool> DeviceStatus { get; protected set; }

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

            CloneConfigurationMode configurationModeValue = DBEnum<CloneConfigurationMode>.ParseDBValue(SelectedCloneConfigurationMode.Value.Key);
            values.CloneConfigurationMode.SetValue(configurationModeValue);
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            AcquireImportFileCommand = new RelayCommand(() =>
            {
                try
                {
                    string xmlImportFileName = this.BrowseForXmlFile();
                    XmlImportFileName.SetValue(xmlImportFileName);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            });

            AcquireExportFileCommand = new RelayCommand(() =>
            {
                try
                {
                    string folderPath = GuiHelper.BrowseForFolder();

                    string xmlExportFileName = !folderPath.IsNullOrEmpty()
                                                ? Path.Combine(folderPath, GetCloneExportFileName(WorkOrder.Device.SerialNumber.Value))
                                                : null;
                    XmlExportFileName.SetValue(xmlExportFileName);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            });
        }

        private string GetCloneExportFileName(string serialNumber)
        {
            return string.Format("{0}_{1}_{2}.xml", PrefixFileExportClone, serialNumber, DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));
        }
    }
}
