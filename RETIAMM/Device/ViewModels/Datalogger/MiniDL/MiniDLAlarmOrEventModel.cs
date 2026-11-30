using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Alarms;
using RETIAMM.Contracts.Devices.Readings.Events;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class MiniDLAlarmOrEventModel<T> where T : MiniDLAlarmOrEventBase
    {
        public MiniDLAlarmOrEventModel(T alarmOrEvent)
        {
            Initialize();
            Bind(alarmOrEvent);
        }

        public void Initialize()
        {
            DigitalInput1Status = new DeviceValueInfo<bool>(null, "DigitalInput1Status", vi => new CurrentDiagnosticsFlagBehavior(vi));
            DigitalInput2Status = new DeviceValueInfo<bool>(null, "DigitalInput2Status", vi => new CurrentDiagnosticsFlagBehavior(vi));
            BatteryLevelCritical = new DeviceValueInfo<bool>(null, "BatteryLevelCritical", vi => new CurrentDiagnosticsFlagBehavior(vi));
            GeneralAlarm = new DeviceValueInfo<bool>(null, "GeneralAlarm", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmSensor1 = new DeviceValueInfo<bool>(null, "AlarmSensor1", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmSensor2 = new DeviceValueInfo<bool>(null, "AlarmSensor2", vi => new CurrentDiagnosticsFlagBehavior(vi));
            RTCError = new DeviceValueInfo<bool>(null, "RTCError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            AlarmLogged = new DeviceValueInfo<bool>(null, "AlarmLogged", vi => new CurrentDiagnosticsFlagBehavior(vi));
            CommunicationError = new DeviceValueInfo<bool>(null, "CommunicationError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ConversionError = new DeviceValueInfo<bool>(null, "ConversionError", vi => new CurrentDiagnosticsFlagBehavior(vi));
        }

        protected virtual void Bind(T alarmOrEvent)
        {
            try
            {
                DisplayDateTime = alarmOrEvent.With(x => x.TimeStamp);
                AlarmTitle = string.Format("{0} ({1})",
        alarmOrEvent.TimeStamp.ToString(DateTimeExtensions.FullDateTimeFormatString), alarmOrEvent.ID);

                StringBuilder sbDescription = new StringBuilder();

                if (alarmOrEvent.Status == AlarmStatus.RiseOnly)
                {
                    sbDescription.Append(DescriptionFor(alarmOrEvent.Type));
                }
                else
                {
                    sbDescription.AppendFormat("{0}: {1}",
                                                DescriptionFor(alarmOrEvent.Status),
                                                DescriptionFor(alarmOrEvent.Type));
                }

                switch (alarmOrEvent.Type)
                {
                    case MiniDLAlarmOrEventTypes.Analogue:
                        sbDescription.AppendFormat(" {0}", DescriptionFor(alarmOrEvent.AnalogInputAlarmOrEventType));
                        sbDescription.AppendLine();
                        sbDescription.AppendFormat("{0} = {1}", DescriptionFor(alarmOrEvent.ParametersValues, MiniDLAlarmOrEventTypes.Analogue.ToString()),
                                                                FormattedValue(alarmOrEvent.ValueType, alarmOrEvent.Value));
                        break;

                    case MiniDLAlarmOrEventTypes.Counter:
                        sbDescription.AppendFormat(" {0}", DescriptionFor(alarmOrEvent.AnalogInputAlarmOrEventType));
                        sbDescription.AppendLine();
                        sbDescription.AppendFormat("{0} = {1}", DescriptionFor(alarmOrEvent.ParametersValues, MiniDLAlarmOrEventTypes.Counter.ToString()),
                                                                FormattedValue(alarmOrEvent.ValueType, alarmOrEvent.Value));
                        break;

                    case MiniDLAlarmOrEventTypes.Digital:
                        HasDiagnostics = true;
                        CurrentDiagnosticsFlags deviceDiagnosticsFlags = alarmOrEvent.DiagnosticsFlags;

                        DigitalInput1Status.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.DigitalInput1Status));
                        DigitalInput2Status.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.DigitalInput2Status));
                        BatteryLevelCritical.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.GeneralAlarm));
                        GeneralAlarm.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.BatteryLevelCritical));
                        AlarmSensor1.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.AlarmSensor1));
                        AlarmSensor2.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.AlarmSensor2));
                        RTCError.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.RTCError));
                        AlarmLogged.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.AlarmLogged));
                        CommunicationError.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.CommunicationError));
                        ConversionError.SetValue(deviceDiagnosticsFlags.GetFlag(CurrentDiagnosticsValues.ConversionError));
                        break;

                    case MiniDLAlarmOrEventTypes.ConfigurationChange:
                        break;

                    case MiniDLAlarmOrEventTypes.StartEndCalibration:
                        sbDescription.AppendFormat(" ({0})", DescriptionFor(alarmOrEvent.StartEndCalibrationOperations));
                        break;

                    case MiniDLAlarmOrEventTypes.NormalOperatingStatusON:
                    case MiniDLAlarmOrEventTypes.RTCError:
                        break;

                    case MiniDLAlarmOrEventTypes.CommunicationEvent:
                        sbDescription.AppendFormat(" ({0})", DescriptionFor(alarmOrEvent.CommunicationEvents));
                        break;

                    case MiniDLAlarmOrEventTypes.HWReset:
                        break;

                    case MiniDLAlarmOrEventTypes.AnalogueError:
                        sbDescription.AppendFormat(" ({0})", DescriptionFor(alarmOrEvent.ParametersValues, MiniDLAlarmOrEventTypes.Analogue.ToString()));
                        break;

                    case MiniDLAlarmOrEventTypes.LowBattery:
                        sbDescription.AppendFormat(" ({0})", DescriptionFor(alarmOrEvent.BatteryType));
                        break;

                    case MiniDLAlarmOrEventTypes.GeneralAlarm:
                    case MiniDLAlarmOrEventTypes.EvtRegErase:
                        break;

                    case MiniDLAlarmOrEventTypes.SetDateTime:
                        //string dtActual = ((DateTime)alarmOrEvent.Value).ToString(DateTimeExtensions.FullDateTimeFormatString);
                        //string dtPrevious = ((DateTime)alarmOrEvent.PreviousValue).ToString(DateTimeExtensions.FullDateTimeFormatString);
                        //sbDescription.AppendFormat(" {0} ({1})", dtActual, dtPrevious);
                        break;

                    case MiniDLAlarmOrEventTypes.ConfigurationDataModified:
                        sbDescription.AppendFormat(" {0} {1} ({2})", DescriptionFor(alarmOrEvent.ConfigurationDataChanges),
                                                                        alarmOrEvent.Value, alarmOrEvent.PreviousValue);
                        break;

                    case MiniDLAlarmOrEventTypes.MaintenanceStatus:
                    case MiniDLAlarmOrEventTypes.NewFWReceived:
                    case MiniDLAlarmOrEventTypes.NewFWActivated:
                    case MiniDLAlarmOrEventTypes.PowerOff:
                    case MiniDLAlarmOrEventTypes.ProgKeyActivation:
                        break;

                    case MiniDLAlarmOrEventTypes.Reset:
                        sbDescription.AppendFormat(" {0}", DescriptionFor(alarmOrEvent.ResetHistoricalDataEvents));
                        break;

                    case MiniDLAlarmOrEventTypes.BatterySubstitution:
                        sbDescription.AppendFormat(" ({0})", DescriptionFor(alarmOrEvent.BatteryChangeEvents));
                        break;

                    case MiniDLAlarmOrEventTypes.WarmRestart:
                    case MiniDLAlarmOrEventTypes.ColdRestart:
                    case MiniDLAlarmOrEventTypes.OperatorIntervention:
                        break;
                }

                AlarmDescription = sbDescription.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private string DescriptionFor<E>(E enumEntry)
        {
            return ContractsResources.GetLocalizedDBDescription(enumEntry);
        }

        private string DescriptionFor<E>(E enumEntry, string tag)
        {
            return ContractsResources.GetLocalizedDBDescription(enumEntry, tag);
        }

        private string FormattedValue(LogValueType valueType, object value)
        {
            string formattedValue;

            switch (valueType)
            {
                case LogValueType.Int:
                    formattedValue = string.Format("0", (value.With(x => (int)x)));
                    break;

                case LogValueType.Float:
                    //EX9999 cast double or float?
                    formattedValue = string.Format("{0:0.#######}", (value.With(x => (float)x)));
                    break;

                default:
                    formattedValue = value.With(x => x.ToString());
                    break;
            }

            return formattedValue;
        }

        public string AlarmTitle { get; protected set; }

        public string AlarmDescription { get; protected set; }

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

        public DateTime DisplayDateTime { get; protected set; }
    }

    public class MiniDLAlarmModel : MiniDLAlarmOrEventModel<MiniDLAlarm>
    {
        public MiniDLAlarmModel(MiniDLAlarm alarmOrEvent)
            : base(alarmOrEvent)
        {
        }
    }

    public class MiniDLEventModel : MiniDLAlarmOrEventModel<MiniDLEvent>
    {
        public MiniDLEventModel(MiniDLEvent alarmOrEvent)
            : base(alarmOrEvent)
        {
        }
    }
}