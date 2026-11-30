using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Device.Views.Enigma;
using RETIAMM.WorkOrder;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using RETIAMM.BL.Devices;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class DeviceMainForDroneKompactViewModel : DeviceMainBaseViewModel
    {
        public DeviceValueInfo<string> FirmwareVersion { get; protected set; }

        public new DeviceValueInfo<EnigmaDisco> Disco { get; protected set; }

        public DeviceValueInfo<TimeSpan?> EndOfMetrologicalDay { get; protected set; }

        public ChannelsReadingsForEnigmaViewModel LastChannelsReadings { get; protected set; }

        public DeviceValueInfo<EnigmaPowerSupplyModeValues> PowerSupplyModeValue { get; protected set; }

        public DeviceValueInfo<EnigmaDeviceWorkingModeValues> DeviceWorkingModeValue { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel1Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel2Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel3Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel4Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel5Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel6Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel7Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel8Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel9Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel10Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel11Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactReadViewModel Channel12Configuration { get; protected set; }

        public DeviceValueInfo<int?> BatteryPercent { get; protected set; }

        public System.Windows.Visibility MissingBatteriesVisibility { get; protected set; }

        public DeviceValueInfo<DeviceStatus> DeviceStatus { get; protected set; }

        public DeviceValueInfo<bool> NoCurrentDiagnosticsIssues { get; protected set; }

        public DeviceValueInfo<bool> AlarmCH1DC { get; protected set; }

        public DeviceValueInfo<bool> AlarmCH2DC { get; protected set; }

        public DeviceValueInfo<bool> AlarmCH3DC { get; protected set; }

        public DeviceValueInfo<bool> AlarmCH4DC { get; protected set; }

        public DeviceValueInfo<bool> AlarmCH1AC { get; protected set; }

        public DeviceValueInfo<bool> AlarmCH2AC { get; protected set; }

        public DeviceValueInfo<bool> AlarmCH3AC { get; protected set; }

        public DeviceValueInfo<bool> AlarmCH4AC { get; protected set; }

        public DeviceValueInfo<bool> AlarmCHOff { get; protected set; }

        public DeviceValueInfo<bool> AlarmCHFreq { get; protected set; }

        public DeviceValueInfo<bool> AlarmDiagnostics { get; protected set; }

        public DeviceValueInfo<bool> AlarmBattery { get; protected set; }

        public DeviceValueInfo<bool> AlarmEXTPowerline { get; protected set; }

        public DeviceValueInfo<bool> AlarmPermanentData { get; protected set; }

        public DeviceValueInfo<bool> HardwareFailure { get; protected set; }

        public DeviceValueInfo<bool> Alarm16 { get; protected set; }

        public RelayCommand ShowModemDiagnosticsRealTimeForEnigmaViewCommand { get; protected set; }

        private List<ATC> _measurePointAttributes;
        private List<SHUCAR> _shunts;

        public DeviceMainForDroneKompactViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            FirmwareVersion = new DeviceValueInfo<string>(this, "FirmwareVersion", vi => new DeviceDefaultBehavior(vi));

            Disco = new DeviceValueInfo<EnigmaDisco>(this, "Disco", vi => new DeviceDefaultBehavior(vi));

            EndOfMetrologicalDay = new DeviceValueInfo<TimeSpan?>(this, "EndOfMetrologicalDay", vi => new DeviceDefaultBehavior(vi));

            LastChannelsReadings = new ChannelsReadingsForEnigmaViewModel(this, "LastChannelsReadings");

            Channel1Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel1Configuration");
            Channel2Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel2Configuration");
            Channel3Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel3Configuration");
            Channel4Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel4Configuration");
            Channel5Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel5Configuration");
            Channel6Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel6Configuration");
            Channel7Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel7Configuration");
            Channel8Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel8Configuration");
            Channel9Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel9Configuration");
            Channel10Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel10Configuration");
            Channel11Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel11Configuration");
            Channel12Configuration = new ChannelConfigurationForDroneKompactReadViewModel(this, "Channel12Configuration");

            BatteryPercent = new DeviceValueInfo<int?>(this, "BatteryPercent", vi => new DeviceDefaultBehavior(vi));

            PowerSupplyModeValue = new DeviceValueInfo<EnigmaPowerSupplyModeValues>(this, "PowerSupplyModeValue", vi => new DeviceDefaultBehavior(vi));
            DeviceWorkingModeValue = new DeviceValueInfo<EnigmaDeviceWorkingModeValues>(this, "DeviceWorkingModeValue", vi => new DeviceDefaultBehavior(vi));

            DeviceStatus = new DeviceValueInfo<DeviceStatus>(this, "DeviceStatus", vi => new DeviceStatusBehavior(vi));

            NoCurrentDiagnosticsIssues = new DeviceValueInfo<bool>(this, "NoCurrentDiagnosticsIssues", vi => new CurrentDiagnosticsIssuePresenceBehavior(vi));
            AlarmCH1DC = new DeviceValueInfo<bool>(this, "AlarmCH1DC", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmCH2DC = new DeviceValueInfo<bool>(this, "AlarmCH2DC", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmCH3DC = new DeviceValueInfo<bool>(this, "AlarmCH3DC", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmCH4DC = new DeviceValueInfo<bool>(this, "AlarmCH4DC", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmCH1AC = new DeviceValueInfo<bool>(this, "AlarmCH1AC", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmCH2AC = new DeviceValueInfo<bool>(this, "AlarmCH2AC", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmCH3AC = new DeviceValueInfo<bool>(this, "AlarmCH3AC", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmCH4AC = new DeviceValueInfo<bool>(this, "AlarmCH4AC", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmCHOff = new DeviceValueInfo<bool>(this, "AlarmCHOff", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmCHFreq = new DeviceValueInfo<bool>(this, "AlarmCHFreq", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmDiagnostics = new DeviceValueInfo<bool>(this, "AlarmDiagnostics", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmBattery = new DeviceValueInfo<bool>(this, "AlarmBattery", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmEXTPowerline = new DeviceValueInfo<bool>(this, "AlarmEXTPowerline", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmPermanentData = new DeviceValueInfo<bool>(this, "AlarmPermanentData", vi => new CurrentDiagnosticsFlagBehavior(vi));
            HardwareFailure = new DeviceValueInfo<bool>(this, "HardwareFailure", vi => new CurrentDiagnosticsFlagBehavior(vi));
            Alarm16 = new DeviceValueInfo<bool>(this, "Alarm16", vi => new CurrentDiagnosticsFlagBehavior(vi));

            LoadDemographicsData();

            HeaderTitle = ResourcesHelper.FindResourceString("Device");
            HeaderIcon = ResourcesHelper.ImageHeaderDeviceMain;
        }

        private void LoadDemographicsData()
        {
            _measurePointAttributes = ATCDB.SearchFor(App.UserContext.IDN, Device.Model.Name);
            _shunts = SHUCARDB.SearchFor(App.UserContext.IDN, Parent.Device.Model.Name);
        }

        public override void Bind(BLWorkOrder workOrder, IDeviceActivity activity)
        {
            base.Bind(workOrder, activity);

            IDevice device = workOrder.Device;

            var enigmaValues = device.Enigma;

            FirmwareVersion.GetValuesFrom(device.FirmwareVersion, true);
            FirmwareVersion.Behavior.Description = device.FirmwareVersion.Value;

            BindDisco(enigmaValues);

            EndOfMetrologicalDay.GetValuesFrom(enigmaValues.EndOfMetrologicalDay);
            EndOfMetrologicalDay.Behavior.Description = enigmaValues.EndOfMetrologicalDay.IsValid ? enigmaValues.EndOfMetrologicalDay.Value.FormatAsUITime() : null;

            LastChannelsReadings.Bind(enigmaValues);

            Channel1Configuration.Bind(enigmaValues.Channel1Configuration);
            Channel2Configuration.Bind(enigmaValues.Channel2Configuration);
            Channel3Configuration.Bind(enigmaValues.Channel3Configuration);
            Channel4Configuration.Bind(enigmaValues.Channel4Configuration);
            Channel5Configuration.Bind(enigmaValues.Channel5Configuration);
            Channel6Configuration.Bind(enigmaValues.Channel6Configuration);
            Channel7Configuration.Bind(enigmaValues.Channel7Configuration);
            Channel8Configuration.Bind(enigmaValues.Channel8Configuration);
            Channel9Configuration.Bind(enigmaValues.Channel9Configuration);
            Channel10Configuration.Bind(enigmaValues.Channel10Configuration);
            Channel11Configuration.Bind(enigmaValues.Channel11Configuration);
            Channel12Configuration.Bind(enigmaValues.Channel12Configuration);

            BatteryPercent.GetValuesFrom(enigmaValues.BatteryPercent);
            BatteryPercent.Behavior.Description = enigmaValues.BatteryPercent.IsValid ?
                string.Format(ResourcesHelper.FindResourceString("PercentualFormat"), enigmaValues.BatteryPercent.Value.Value.FormatAsUINumeric()) : null;

            DeviceWorkingModeValue.GetValuesFrom(enigmaValues.DeviceWorkingModeValue);
            DeviceWorkingModeValue.Behavior.Description = enigmaValues.DeviceWorkingModeValue.IsValid ? ContractsResources.GetLocalizedDBDescription(enigmaValues.DeviceWorkingModeValue.Value) : null;

            PowerSupplyModeValue.GetValuesFrom(enigmaValues.PowerSupplyModeValue);
            PowerSupplyModeValue.Behavior.Description = enigmaValues.PowerSupplyModeValue.IsValid ? ContractsResources.GetLocalizedDBDescription(enigmaValues.PowerSupplyModeValue.Value) : null;

            DeviceStatus.GetValuesFrom(device.Status);

            if (device.CurrentDiagnostics.Value == null)
                device.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), device.CurrentDiagnostics.ValueException);

            ValueExceptionBase exDiagnostics = WorkOrder.Device.CurrentDiagnostics.ValueException;

            AlarmCH1DC.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH1_DC), exDiagnostics);
            AlarmCH2DC.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH2_DC), exDiagnostics);
            AlarmCH3DC.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH3_DC), exDiagnostics);
            AlarmCH4DC.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH4_DC), exDiagnostics);
            AlarmCH1AC.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH1_AC), exDiagnostics);
            AlarmCH2AC.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH2_AC), exDiagnostics);
            AlarmCH3AC.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH3_AC), exDiagnostics);
            AlarmCH4AC.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH4_AC), exDiagnostics);
            AlarmCHOff.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH_OFF), exDiagnostics);
            AlarmCHFreq.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_CH_FREQ), exDiagnostics);
            AlarmDiagnostics.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_DIAGNOSTICS), exDiagnostics);
            AlarmBattery.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_BATTERY), exDiagnostics);
            AlarmEXTPowerline.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_EXT_POWERLINE), exDiagnostics);
            AlarmPermanentData.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_PERMANENT_DATA), exDiagnostics);
            HardwareFailure.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.HARDWARE_FAILURE), exDiagnostics);
            Alarm16.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ALARM_16), exDiagnostics);

            NoCurrentDiagnosticsIssues.SetValue(this.AreNoCurrentDiagnosticsIssues(), device.CurrentDiagnostics.ValueException);
            NoCurrentDiagnosticsIssues.Behavior.Description = device.CurrentDiagnostics.IsValid && NoCurrentDiagnosticsIssues.Value ? ResourcesHelper.FindResourceString("CurrentDiagnosticNoIssuesDetected") : null;

            Validate();
        }

        private void BindDisco(IEnigmaDeviceValues enigmaValues)
        {
            Disco.GetValuesFrom(enigmaValues.Disco);

            if (Disco.Value != null)
            {
                var measurePointAttribute = _measurePointAttributes.FirstOrDefault(x => x.TATC.ToString(CultureInfo.InvariantCulture) == Disco.Value.MeasurePointAttribute);
                string measurePointAttributeDescription = measurePointAttribute != null ? measurePointAttribute.DESA : Disco.Value.MeasurePointAttribute;

                var internalShunt = _shunts.FirstOrDefault(x => x.IDCARSH == Disco.Value.InternalShunt);
                string internalShuntDescription = internalShunt != null ? internalShunt.DESS : Disco.Value.InternalShunt;

                var externalShunt = _shunts.FirstOrDefault(x => x.IDCARSH == Disco.Value.ExternalShunt);
                string externalShuntDescription = externalShunt != null ? externalShunt.DESS : Disco.Value.ExternalShunt;

                Disco.Behavior.Description = string.Format(ResourcesHelper.FindResourceString("EnigmaDiscoDescriptionMask"),
                                                              measurePointAttributeDescription,
                                                              internalShuntDescription,
                                                              externalShuntDescription);
            }
        }

        private bool AreNoCurrentDiagnosticsIssues()
        {
            bool anyIssue = false;

            anyIssue |= AlarmCH1DC.Value;
            anyIssue |= AlarmCH2DC.Value;
            anyIssue |= AlarmCH3DC.Value;
            anyIssue |= AlarmCH4DC.Value;
            anyIssue |= AlarmCH1AC.Value;
            anyIssue |= AlarmCH2AC.Value;
            anyIssue |= AlarmCH3AC.Value;
            anyIssue |= AlarmCH4AC.Value;
            anyIssue |= AlarmCHOff.Value;
            anyIssue |= AlarmCHFreq.Value;
            anyIssue |= AlarmDiagnostics.Value;
            anyIssue |= AlarmBattery.Value;
            anyIssue |= AlarmEXTPowerline.Value;
            anyIssue |= AlarmPermanentData.Value;
            anyIssue |= HardwareFailure.Value;
            anyIssue |= Alarm16.Value;

            return !anyIssue;
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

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
    }
}
