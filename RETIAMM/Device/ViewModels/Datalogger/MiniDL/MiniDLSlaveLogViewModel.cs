using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Helpers;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System.Globalization;
using RETIAMM.Contracts.Devices.Readings.Logging;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class MiniDLSlaveLogViewModel : RETIAMMViewModelBase
    {
        public const string MiniDLLogParametersValuesEnumTAG = "Unit";
        private Dictionary<MiniDLLogParametersValues, MiniDLLogRecordValueItem> _logParameterValues;

        public MiniDLSlaveLogViewModel(RETIAMMViewModelBase parent,
                                    Dictionary<MiniDLLogParametersValues, MiniDLLogRecordValueItem> logParameterValues,
                                    DateTime localTime)
            : base(parent, null, validateAfterUILoaded: false)
        {
            _logParameterValues = logParameterValues;
            LocalTime = localTime;
            Initialize();
            Bind();
            AcceptChanges();
        }

        protected override void Initialize()
        {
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
        }

        protected override void Bind()
        {
            base.Bind();

            LocalTimeDescription = LocalTime.ToString(DateTimeExtensions.FullDateTimeFormatString, Thread.CurrentThread.CurrentUICulture);

            LogParameterValuesFormatted = new List<string>();

            if (_logParameterValues != null)
            {
                HasDiagnostics = _logParameterValues.ContainsKey(MiniDLLogParametersValues.Diagn);

                foreach (KeyValuePair<MiniDLLogParametersValues, MiniDLLogRecordValueItem> logParameterValue in _logParameterValues)
                {
                    if (logParameterValue.Value.Parameter == MiniDLLogParametersValues.Diagn)
                    {
                        uint diagnosticsFlags = Convert.ToUInt32(logParameterValue.Value.Value, CultureInfo.InvariantCulture);
                        BindDiagnosticsFlags(diagnosticsFlags);
                    }
                    else
                    {
                        string logParameterValueFormatted = BuildLogParameterValuesDescription(logParameterValue);
                        LogParameterValuesFormatted.Add(logParameterValueFormatted);
                    }
                }
            }

            Validate();
        }

        private void BindDiagnosticsFlags(uint diagnosticsFlags)
        {
            DigitalInput1Status.SetValue((diagnosticsFlags & 0x1) != 0);
            DigitalInput2Status.SetValue((diagnosticsFlags & 0x2) != 0);
            BatteryLevelCritical.SetValue((diagnosticsFlags & 0x4) != 0);
            GeneralAlarm.SetValue((diagnosticsFlags & 0x8) != 0);
            AlarmSensor1.SetValue((diagnosticsFlags & 0x10) != 0);
            AlarmSensor2.SetValue((diagnosticsFlags & 0x20) != 0);
            RTCError.SetValue((diagnosticsFlags & 0x40) != 0);
            AlarmLogged.SetValue((diagnosticsFlags & 0x80) != 0);
            CommunicationError.SetValue((diagnosticsFlags & 0x100) != 0);
            ConversionError.SetValue((diagnosticsFlags & 0x200) != 0);
        }

        private string BuildLogParameterValuesDescription(KeyValuePair<MiniDLLogParametersValues, MiniDLLogRecordValueItem> logParameterValue)
        {
            string unitLogParameterValueLocalized = ContractsResources.GetLocalizedDBDescription(logParameterValue.Key, MiniDLLogParametersValuesEnumTAG);

            if (logParameterValue.Value.LoggingType == MiniDLLoggingTypes.MeanValue)
            {
                return string.Format("{0}: {1} [{2}]", logParameterValue.Key.ToString(), string.Format("{0:0.#######}", logParameterValue.Value.Value), unitLogParameterValueLocalized);
            }
            else
            {
                return string.Format("{0} [{1}]: {2}:{3} - {4}:{5} - {6}:{7} - {8}:{9}",
                                        logParameterValue.Key.ToString(),
                                        unitLogParameterValueLocalized,
                                        ClientResources.GetResourceString("MeanValue"),
                                        string.Format("{0:0.#######}", logParameterValue.Value.MeanValue),
                                        ClientResources.GetResourceString("MaximumValue"),
                                        string.Format("{0:0.#######}", logParameterValue.Value.MaximumValue),
                                        ClientResources.GetResourceString("MinimumValue"),
                                        string.Format("{0:0.#######}", logParameterValue.Value.MinimumValue),
                                        ClientResources.GetResourceString("StandardDeviation"),
                                        string.Format("{0:0.#######}", logParameterValue.Value.StandardDeviation));
            }
        }

        public DateTime LocalTime { get; protected set; }

        public string LocalTimeDescription { get; protected set; }

        public List<string> LogParameterValuesFormatted { get; protected set; }

        public bool HasDiagnostics { get; protected set; }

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
    }
}