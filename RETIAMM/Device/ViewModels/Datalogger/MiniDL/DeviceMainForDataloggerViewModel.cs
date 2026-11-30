using System;
using System.Collections.Generic;
using System.Linq;
using RETIAMM.BL.Settings;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using System.Linq.Expressions;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices.Readings.Logging;
using RETIAMM.MVVM.Helpers;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class DeviceMainForDataloggerViewModel : DeviceActivityReadBaseViewModel
    {
        public DeviceValueInfo<string> GeneralDiagnostics { get; set; }
        public DeviceValueInfo<string> Model { get; set; }
        public DeviceValueInfo<string> SerialNumber { get; set; }
        public DeviceValueInfo<int> PlantCode { get; set; }
        public DeviceValueInfo<string> FirmwareVersionH { get; set; }
        public DeviceValueInfo<string> FirmwareVersionL { get; set; }

        public DeviceValueInfo<bool> DaylightSavingsEnabled { get; set; }
        public DeviceValueInfo<DateTime?> LocalTime { get; set; }

        public DeviceValueInfo<float?> Sensor1 { get; set; }
        public DeviceValueInfo<string> Sensor1Title { get; set; }
        public DeviceValueInfo<float?> Sensor2 { get; set; }
        public DeviceValueInfo<string> Sensor2Title { get; set; }

        public DeviceValueInfo<string> GSMSignal { get; set; }
        public DeviceValueInfo<string> LogStatus { get; set; }

        public DeviceValueInfo<bool> DigitalInput1Value { get; set; }
        public DeviceValueInfo<bool> DigitalInput2Value { get; set; }

        public DeviceValueInfo<List<MiniDLLogRecord>> LogsSlave3 { get; set; }
        public DeviceValueInfo<List<MiniDLLogRecord>> LogsSlave4 { get; set; }
        public DeviceValueInfo<List<MiniDLLogRecord>> LogsSlave5 { get; set; }

        public DeviceValueInfo<long?> BatteryEVCDRemainUseTime { get; set; }
        public DeviceValueInfo<long?> BatteryModemRemainUseTime { get; set; }


        public DeviceValueInfo<bool> Sensor1AlarmStatus { get; set; }
        public DeviceValueInfo<bool> Sensor2AlarmStatus { get; set; }


        public DeviceValueInfo<bool> DigitalInput1Status { get; set; }
        public DeviceValueInfo<bool> DigitalInput2Status { get; set; }
        public DeviceValueInfo<bool> BatteryLevelCritical { get; set; }
        public DeviceValueInfo<bool> GeneralAlarm { get; set; }
        public DeviceValueInfo<bool> AlarmSensor1 { get; set; }
        public DeviceValueInfo<bool> AlarmSensor2 { get; set; }
        public DeviceValueInfo<bool> RTCError { get; set; }
        public DeviceValueInfo<bool> AlarmLogged { get; set; }
        public DeviceValueInfo<bool> CommunicationError { get; set; }
        public DeviceValueInfo<bool> ConversionError { get; set; }
        public DeviceValueInfo<bool> NoCurrentDiagnosticsIssues { get; set; }

        public DeviceValueInfo<double> VE { get; protected set; }
        public DeviceValueInfo<double> VME { get; protected set; }
        public DeviceValueInfo<double> QB { get; protected set; }
        public DeviceValueInfo<double> QM { get; protected set; }
        public DeviceValueInfo<double> VB { get; protected set; }
        public DeviceValueInfo<double> VM { get; protected set; }

        public DeviceMainForDataloggerViewModel(WorkOrderPerformViewModel parent)
            : base(parent, null, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            Model = new DeviceValueInfo<string>(this, "Model", vi => new DeviceDefaultBehavior(vi));
            SerialNumber = new DeviceValueInfo<string>(this, "SerialNumber", vi => new DeviceDefaultBehavior(vi));

            PlantCode = new DeviceValueInfo<int>(this, "PlantCode", vi => new DeviceDefaultBehavior(vi));
            FirmwareVersionH = new DeviceValueInfo<string>(this, "FirmwareVersionH", vi => new DeviceDefaultBehavior(vi));
            FirmwareVersionL = new DeviceValueInfo<string>(this, "FirmwareVersionL", vi => new DeviceDefaultBehavior(vi));

            DaylightSavingsEnabled = new DeviceValueInfo<bool>(this, "DaylightSavingsEnabled", vi => new DeviceDefaultBehavior(vi));
            LocalTime = new DeviceValueInfo<DateTime?>(this, "ActualDateTime", vi => new DeviceLocalTimeBehavior(vi));

            BatteryEVCDRemainUseTime = new DeviceValueInfo<long?>(this, "BatteryEVCDRemainUseTime", vi => new DeviceDefaultBehavior(vi));
            BatteryModemRemainUseTime = new DeviceValueInfo<long?>(this, "BatteryModemRemainUseTime", vi => new DeviceDefaultBehavior(vi));

            Sensor1 = new DeviceValueInfo<float?>(this, "Sensor1", vi => new MiniDLSensorBehavior(vi, () => this.WorkOrder.Device.MiniDL.Sensor1Type.Value));
            Sensor1Title = new DeviceValueInfo<string>(this, "Sensor1Title");

            Sensor2 = new DeviceValueInfo<float?>(this, "Sensor2", vi => new MiniDLSensorBehavior(vi, () => this.WorkOrder.Device.MiniDL.Sensor2Type.Value));
            Sensor2Title = new DeviceValueInfo<string>(this, "Sensor2Title");

            GSMSignal = new DeviceValueInfo<string>(this, "GSMSignal", vi => new DeviceDefaultBehavior(vi));
            LogStatus = new DeviceValueInfo<string>(this, "LogStatus", vi => new MiniDLLogStatusBehavior(vi));

            DigitalInput1Value = new DeviceValueInfo<bool>(this, "DigitalInput1Value", vi => new MiniDLDigitalInputValueBehavior(vi));
            DigitalInput2Value = new DeviceValueInfo<bool>(this, "DigitalInput2Value", vi => new MiniDLDigitalInputValueBehavior(vi));

            LogsSlave3 = new DeviceValueInfo<List<MiniDLLogRecord>>(this, "LogsSlave3");
            LogsSlave4 = new DeviceValueInfo<List<MiniDLLogRecord>>(this, "LogsSlave4");
            LogsSlave5 = new DeviceValueInfo<List<MiniDLLogRecord>>(this, "LogsSlave5");

            Sensor1AlarmStatus = new DeviceValueInfo<bool>(this, "Sensor1AlarmStatus", vi => new MiniDLSensorAlarmStatusBehavior(vi));
            Sensor2AlarmStatus = new DeviceValueInfo<bool>(this, "Sensor2AlarmStatus", vi => new MiniDLSensorAlarmStatusBehavior(vi));

            DigitalInput1Status = new DeviceValueInfo<bool>(this, "DigitalInput1Status", vi => new CurrentDiagnosticsFlagBehavior(vi));
            DigitalInput2Status = new DeviceValueInfo<bool>(this, "DigitalInput2Status", vi => new CurrentDiagnosticsFlagBehavior(vi));
            BatteryLevelCritical = new DeviceValueInfo<bool>(this, "BatteryLevelCritical", vi => new CurrentDiagnosticsFlagBehavior(vi));
            GeneralAlarm = new DeviceValueInfo<bool>(this, "GeneralAlarm", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmSensor1 = new DeviceValueInfo<bool>(this, "AlarmSensor1", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmSensor2 = new DeviceValueInfo<bool>(this, "AlarmSensor2", vi => new CurrentDiagnosticsFlagBehavior(vi));
            RTCError = new DeviceValueInfo<bool>(this, "RTCError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmLogged = new DeviceValueInfo<bool>(this, "AlarmLogged", vi => new CurrentDiagnosticsFlagBehavior(vi));
            CommunicationError = new DeviceValueInfo<bool>(this, "CommunicationError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ConversionError = new DeviceValueInfo<bool>(this, "ConversionError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            VE = new DeviceValueInfo<double>(this, "VE", vi => new DeviceDefaultBehavior(vi));
            VME = new DeviceValueInfo<double>(this, "VME", vi => new DeviceDefaultBehavior(vi));
            QB = new DeviceValueInfo<double>(this, "QB", vi => new DeviceDefaultBehavior(vi));
            QM = new DeviceValueInfo<double>(this, "QM", vi => new DeviceDefaultBehavior(vi));
            VB = new DeviceValueInfo<double>(this, "VB", vi => new DeviceDefaultBehavior(vi));
            VM = new DeviceValueInfo<double>(this, "VM", vi => new DeviceDefaultBehavior(vi));

            NoCurrentDiagnosticsIssues = new DeviceValueInfo<bool>(this, "NoCurrentDiagnosticsIssues", vi => new CurrentDiagnosticsIssuePresenceBehavior(vi));
            GeneralDiagnostics = new DeviceValueInfo<string>(this, "GeneralDiagnostics", vi => new DeviceGeneralDiagnosticsBehavior(vi, IsDeviceConnected, IsCurrentDiagnosticsValid));

            this.HeaderTitle = ResourcesHelper.FindResourceString("Device");
            this.HeaderIcon = ResourcesHelper.ImageHeaderDeviceMain;
        }

        private bool IsDeviceConnected()
        {
            return WorkOrder.Device.CommSessionData.IsConnected;
        }

        private bool IsCurrentDiagnosticsValid()
        {
            return AreAllValidAndExpectedFor(WorkOrder.Device.Model.CommProfile.Value)
                && AreNoCurrentDiagnosticsIssues();
        }

        protected override void Bind()
        {
            base.Bind();
            Bind(WorkOrder, Activity);
        }

        public void Bind(BLWorkOrder workOrder, IDeviceActivity activity)
        {
            this.HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);
            GetValuesFrom(workOrder, activity);

            Validate();
        }

        private void GetValuesFrom(BLWorkOrder workOrder, IDeviceActivity activity)
        {
            IDevice device = workOrder.Device;

            if (device.Model != null)
            {
                string modelName = ContractsResources.GetLocalizedDeviceModelName(device.Model.Name);
                Model.SetValue(modelName, device.SerialNumber.ValueException, true);
                Model.Behavior.Description = !device.Model.IsUndefined ? modelName : null;
            }
            else
            {
                Model.SetValue(null);
                Model.Behavior.Description = null;
            }

            SerialNumber.GetValuesFrom(device.SerialNumber);
            SerialNumber.IsExpected = !IsIntegrationMode || workOrder.Organizer.IDTLL == null || device.SerialNumber.Value == workOrder.Organizer.IDTLL;
            SerialNumber.Behavior.Description = device.SerialNumber.Value;

            PlantCode.GetValuesFrom(device.MiniDL.PlantCode, true);
            PlantCode.Behavior.Description = device.MiniDL.PlantCode.IsValid ? device.MiniDL.PlantCode.Value.ToStringNullIfZero() : string.Empty;

            FirmwareVersionH.GetValuesFrom(device.FirmwareVersionH, true);
            FirmwareVersionH.Behavior.Description = device.FirmwareVersionH.Value;
            FirmwareVersionL.GetValuesFrom(device.FirmwareVersionL, true);
            FirmwareVersionL.Behavior.Description = device.FirmwareVersionL.Value;

            DaylightSavingsEnabled.GetValuesFrom(device.DaylightSavingsEnabled);
            DaylightSavingsEnabled.IsExpected = !IsIntegrationMode || activity == null
                                                || activity.DB.AutoDst.Value == null
                                                || device.DaylightSavingsEnabled.Value == (activity.DB.AutoDst.Value == AutoDSTValues.Automatica);

            DaylightSavingsEnabled.Behavior.Description = device.DaylightSavingsEnabled.IsValid ? (device.DaylightSavingsEnabled.Value ? ResourcesHelper.FindResourceString("MessageEnabled") : ResourcesHelper.FindResourceString("MessageDisabled")) : null;

            LocalTime.SetValue(device.LocalTime.IsValid ? device.LocalTime.Value : (DateTime?)null, device.LocalTime.ValueException);
            LocalTime.IsExpected = (DateTime.Now - device.LocalTime.Value).TotalMinutes < RETIAMMSettings.MaxDeviceDateTimeDeviationMinutes;

            BatteryModemRemainUseTime.SetValue(device.Battery0.IsValid ? device.Battery0.Value.RemainingUseTime.Content : (long?)null, device.Battery0.ValueException);
            BatteryEVCDRemainUseTime.SetValue(device.Battery1.IsValid ? device.Battery1.Value.RemainingUseTime.Content : (long?)null, device.Battery1.ValueException);

            GSMSignal.SetValue(device.GSMSignal.Value.ToString(), device.GSMSignal.ValueException, true);
            GSMSignal.Behavior.Description = device.GSMSignal.IsValid ? device.GSMSignal.Value.ToString() : string.Empty;

            LogStatus.SetValue(device.MiniDL.LogStatus.Value.ToString(), device.MiniDL.LogStatus.ValueException);

            DigitalInput1Value.SetValue(device.MiniDL.DigitalInput1Value.Value, device.MiniDL.DigitalInput1Value.ValueException);
            DigitalInput2Value.SetValue(device.MiniDL.DigitalInput2Value.Value, device.MiniDL.DigitalInput2Value.ValueException);

            var pressureUnitMeasures = ObservableCollectionsHelper.UIMiniDLUnitMeasuresForPressure();
            var selectedPressureUnitMeasure = pressureUnitMeasures.FirstOrDefault(x => x.Key == device.MiniDL.PressureUnit.Value);

            Sensor1.SetValue(device.MiniDL.Sensor1CurrentValue.IsValid ? (float?)device.MiniDL.Sensor1CurrentValue.Value : null, device.MiniDL.Sensor1CurrentValue.ValueException);
            ushort sensor1Type = device.MiniDL.Sensor1Type.IsValid ? device.MiniDL.Sensor1Type.Value : (ushort)0;
            Sensor1Title.SetValue(String.Format("{0} {1}", ResourcesHelper.FindResourceString("Sensor1"), sensor1Type.FormatAsUISensorWithPressureUnitCaptionFormat(selectedPressureUnitMeasure.With(x => x.Value))));

            Sensor2.SetValue(device.MiniDL.Sensor2CurrentValue.IsValid ? (float?)device.MiniDL.Sensor2CurrentValue.Value : null, device.MiniDL.Sensor2CurrentValue.ValueException);
            ushort sensor2Type = device.MiniDL.Sensor2Type.IsValid ? device.MiniDL.Sensor2Type.Value : (ushort)0;
            Sensor2Title.SetValue(String.Format("{0} {1}", ResourcesHelper.FindResourceString("Sensor2"), sensor2Type.FormatAsUISensorWithPressureUnitCaptionFormat(selectedPressureUnitMeasure.With(x => x.Value))));

            Sensor1AlarmStatus.SetValue(device.MiniDL.Sensor1AlarmStatus.Value, device.MiniDL.Sensor1AlarmStatus.ValueException);
            Sensor2AlarmStatus.SetValue(device.MiniDL.Sensor2AlarmStatus.Value, device.MiniDL.Sensor2AlarmStatus.ValueException);

            if (device.CurrentDiagnostics.Value == null)
                device.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), device.CurrentDiagnostics.ValueException);

            ValueExceptionBase exDiagnostics = WorkOrder.Device.CurrentDiagnostics.ValueException;

            DigitalInput1Status.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.DigitalInput1Status), exDiagnostics);
            DigitalInput1Status.Behavior.Description = ResourcesHelper.FindResourceString("DigitalInput1Status");

            DigitalInput2Status.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.DigitalInput2Status), exDiagnostics);
            DigitalInput2Status.Behavior.Description = ResourcesHelper.FindResourceString("DigitalInput2Status");

            GeneralAlarm.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.GeneralAlarm), exDiagnostics);
            GeneralAlarm.Behavior.Description = ResourcesHelper.FindResourceString("GeneralAlarm");

            BatteryLevelCritical.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelCritical), exDiagnostics);
            BatteryLevelCritical.Behavior.Description = ResourcesHelper.FindResourceString("BatteryLevelCritical");

            AlarmSensor1.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.AlarmSensor1), exDiagnostics);
            AlarmSensor1.Behavior.Description = ResourcesHelper.FindResourceString("AlarmSensor1");

            AlarmSensor2.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.AlarmSensor2), exDiagnostics);
            AlarmSensor2.Behavior.Description = ResourcesHelper.FindResourceString("AlarmSensor2");

            RTCError.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.RTCError), exDiagnostics);
            RTCError.Behavior.Description = ResourcesHelper.FindResourceString("RTCError");

            AlarmLogged.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.AlarmLogged), exDiagnostics);
            AlarmLogged.Behavior.Description = ResourcesHelper.FindResourceString("AlarmLogged");

            CommunicationError.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.CommunicationError), exDiagnostics);
            CommunicationError.Behavior.Description = ResourcesHelper.FindResourceString("CommunicationError");

            ConversionError.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ConversionError), exDiagnostics);
            ConversionError.Behavior.Description = ResourcesHelper.FindResourceString("ConversionError");

            QB.GetValuesFrom(device.QB, true);
            QB.Behavior.Description = device.QB.IsValid ? device.QB.Value.FormatAsUINumeric() : null;

            QM.GetValuesFrom(device.QM, true);
            QM.Behavior.Description = device.QM.IsValid ? device.QM.Value.FormatAsUINumeric() : null;

            VB.GetValuesFrom(device.VB, true);
            VB.Behavior.Description = device.VB.IsValid ? FormatAsUIVolumeByModel(device.VB.Value) : null;

            VE.GetValuesFrom(device.VE, true);
            VE.Behavior.Description = device.VE.IsValid ? FormatAsUIVolumeByModel(device.VE.Value) : null;

            VM.GetValuesFrom(device.VM, true);
            VM.Behavior.Description = device.VM.IsValid ? FormatAsUIVolumeByModel(device.VM.Value) : null;

            VME.GetValuesFrom(device.VME, true);
            VME.Behavior.Description = device.VME.IsValid ? FormatAsUIVolumeByModel(device.VME.Value) : null;

            NoCurrentDiagnosticsIssues.SetValue(this.AreNoCurrentDiagnosticsIssues(), device.CurrentDiagnostics.ValueException);
            NoCurrentDiagnosticsIssues.Behavior.Description = device.CurrentDiagnostics.IsValid && NoCurrentDiagnosticsIssues.Value ? ResourcesHelper.FindResourceString("CurrentDiagnosticNoIssuesDetected") : null;
        }

        private string FormatAsUIVolumeByModel(double value)
        {
            switch (Device.Model.Name)
            {
                case DeviceModelNames.FIORENTINI_EXPLORER_MINIEVCD:
                    return value.FormatAsUIVolumeIntegerOnly();

                default:
                    return value.FormatAsUIVolume();
            }
        }

        public bool AreAllValidAndExpectedFor(CommunicationProfile commProfile)
        {
            bool isValid = true;

            isValid &= SerialNumber.IsValidAndExpected;
            isValid &= PlantCode.IsValidAndExpected;
            isValid &= FirmwareVersionH.IsValidAndExpected;
            isValid &= FirmwareVersionL.IsValidAndExpected;
            isValid &= DaylightSavingsEnabled.IsValidAndExpected;
            isValid &= LocalTime.IsValidAndExpected;
            isValid &= BatteryEVCDRemainUseTime.IsValidAndExpected;
            isValid &= BatteryModemRemainUseTime.IsValidAndExpected;
            isValid &= Sensor1.IsValidAndExpected;
            isValid &= Sensor2.IsValidAndExpected;
            isValid &= GSMSignal.IsValidAndExpected;
            isValid &= LogStatus.IsValidAndExpected;
            isValid &= DigitalInput1Value.IsValidAndExpected;
            isValid &= DigitalInput2Value.IsValidAndExpected;
            isValid &= Sensor1AlarmStatus.IsValidAndExpected;
            isValid &= Sensor2AlarmStatus.IsValidAndExpected;

            return isValid;
        }

        public bool AreNoCurrentDiagnosticsIssues()
        {
            bool anyIssue = false;

            anyIssue |= DigitalInput1Status.Value;
            anyIssue |= DigitalInput2Status.Value;
            anyIssue |= BatteryLevelCritical.Value;
            anyIssue |= GeneralAlarm.Value;
            anyIssue |= AlarmSensor1.Value;
            anyIssue |= AlarmSensor2.Value;
            anyIssue |= RTCError.Value;
            anyIssue |= AlarmLogged.Value;
            anyIssue |= CommunicationError.Value;
            anyIssue |= ConversionError.Value;

            return !anyIssue;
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
    }
}