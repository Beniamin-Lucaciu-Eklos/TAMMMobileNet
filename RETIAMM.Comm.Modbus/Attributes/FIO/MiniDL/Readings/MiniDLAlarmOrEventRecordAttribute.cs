using RETIAMM.Comm.Modbus.Helpers;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings
{
    public abstract class MiniDLAlarmOrEventRecordAttribute<T> : ModbusAttribute<T> where T : MiniDLAlarmOrEventBase, new()
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLAlarmOrEventRecordAttribute(ushort address, ModbusSlaves slave, IDevice device)
            : base(address, 13, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            try
            {
                Value = new T();

                byte[] byValue = (byte[])value;

                try
                {
                    Value.TimeStamp = ParseHelper.ParseMiniDLTimestamp(byValue);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex, "Fail on acquire alarm date at:{0}", this.Address);
                    Value.TimeStamp = DateTime.MinValue;
                }

                Value.ID = BitConverter.ToUInt16(new byte[] { byValue[6], byValue[7] }, 0);

                Value.Type = (MiniDLAlarmOrEventTypes)BitConverter.ToUInt16(new byte[] { byValue[8], byValue[9] }, 0);

                ushort alarmNum = BitConverter.ToUInt16(new byte[] { byValue[10], byValue[11] }, 0);

                Func<AlarmStatus> parseRiseReturnStatus = () =>
                {
                    ushort status = BitConverter.ToUInt16(new byte[] { byValue[12], byValue[13] }, 0);
                    return status == 1 ? AlarmStatus.Return : AlarmStatus.Rise;
                };

                uint alarmMask = BitConverter.ToUInt32(new byte[] { byValue[16], byValue[17], byValue[14], byValue[15] }, 0);

                switch (Value.Type)
                {
                    case MiniDLAlarmOrEventTypes.Analogue:
                        Value.Status = parseRiseReturnStatus();
                        Value.ParametersValues = (MiniDLLogParametersValues)alarmNum;
                        Value.AnalogInputAlarmOrEventType = (MiniDLAlarmOrEventAnalogInputValues)alarmMask;
                        Value.ValueType = LogValueType.Float;
                        Value.Value = BitConverter.ToSingle(new byte[] { byValue[20], byValue[21], byValue[18], byValue[19] }, 0);
                        break;

                    case MiniDLAlarmOrEventTypes.Counter:
                        Value.Status = parseRiseReturnStatus();
                        Value.ParametersValues = (MiniDLLogParametersValues)alarmNum;
                        Value.AnalogInputAlarmOrEventType = (MiniDLAlarmOrEventAnalogInputValues)alarmMask;
                        Value.ValueType = LogValueType.Int;
                        Value.Value = BitConverter.ToInt32(new byte[] { byValue[20], byValue[21], byValue[18], byValue[19] }, 0);
                        break;

                    case MiniDLAlarmOrEventTypes.Digital:
                        Value.Status = parseRiseReturnStatus();
                        Value.ValueType = LogValueType.Diagnostics;

                        MiniDLCurrentDiagnosticsFlags deviceDiagnosticsFlags = (MiniDLCurrentDiagnosticsFlags)alarmMask;

                        Value.DiagnosticsFlags = new CurrentDiagnosticsFlags();
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.DigitalInput1Status, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput1Status));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.DigitalInput2Status, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.DigitalInput2Status));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.GeneralAlarm, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.GeneralAlarm));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.BatteryLevelCritical));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmSensor1, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor1));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmSensor2, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmSensor2));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.RTCError, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.RTCError));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmLogged, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.AlarmLogged));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.CommunicationError, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.CommunicationError));
                        Value.DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.ConversionError, deviceDiagnosticsFlags.HasFlag(MiniDLCurrentDiagnosticsFlags.ConversionError));
                        break;

                    case MiniDLAlarmOrEventTypes.ConfigurationChange:
                        Value.Status = parseRiseReturnStatus();
                        break;

                    case MiniDLAlarmOrEventTypes.StartEndCalibration:
                        Value.Status = parseRiseReturnStatus();
                        Value.StartEndCalibrationOperations = (MiniDLStartEndCalibrationOperations)alarmNum;
                        break;

                    case MiniDLAlarmOrEventTypes.NormalOperatingStatusON:
                    case MiniDLAlarmOrEventTypes.RTCError:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventTypes.CommunicationEvent:
                        Value.Status = AlarmStatus.RiseOnly;
                        Value.CommunicationEvents = (MiniDLCommunicationEvents)alarmNum;
                        break;

                    case MiniDLAlarmOrEventTypes.HWReset:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventTypes.AnalogueError:
                        Value.Status = parseRiseReturnStatus();
                        Value.ParametersValues = (MiniDLLogParametersValues)alarmNum;
                        break;

                    case MiniDLAlarmOrEventTypes.LowBattery:
                        Value.Status = parseRiseReturnStatus();
                        Value.BatteryType = (MiniDLBatteryTypes)alarmNum;
                        break;

                    case MiniDLAlarmOrEventTypes.GeneralAlarm:
                    case MiniDLAlarmOrEventTypes.EvtRegErase:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventTypes.SetDateTime:
                        Value.Status = AlarmStatus.RiseOnly;
                        //byte[] byDate;

                        //byDate = new byte[] { byValue[18], byValue[19], byValue[20], byValue[21] };
                        //byDate = new byte[] { byValue[20], byValue[21], byValue[18], byValue[19] };

                        //uint seconds = BitConverter.ToUInt32(byDate, 0);
                        //Value.Value = seconds.UnixSecondsToUtcTime();


                        //Value.Value = ParseHelper.ParseMiniDLTimestamp(byDate);

                        //byDate = new byte[] { byValue[22], byValue[23], byValue[24], byValue[25] };
                        //Value.PreviousValue = ParseHelper.ParseMiniDLTimestamp(byDate);

                        break;

                    case MiniDLAlarmOrEventTypes.ConfigurationDataModified:
                        Value.Status = AlarmStatus.RiseOnly;
                        Value.ConfigurationDataChanges = (MiniDLConfigurationDataChangeEvents)alarmNum;
                        Value.Value = BitConverter.ToSingle(new byte[] { byValue[20], byValue[21], byValue[18], byValue[19] }, 0);
                        Value.PreviousValue = BitConverter.ToSingle(new byte[] { byValue[24], byValue[25], byValue[22], byValue[23] }, 0);
                        break;

                    case MiniDLAlarmOrEventTypes.MaintenanceStatus:
                        Value.Status = parseRiseReturnStatus();
                        break;

                    case MiniDLAlarmOrEventTypes.NewFWReceived:
                    case MiniDLAlarmOrEventTypes.NewFWActivated:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventTypes.PowerOff:
                        Value.Status = parseRiseReturnStatus();
                        break;

                    case MiniDLAlarmOrEventTypes.ProgKeyActivation:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;

                    case MiniDLAlarmOrEventTypes.Reset:
                        Value.Status = AlarmStatus.RiseOnly;
                        Value.ResetHistoricalDataEvents = (MiniDLResetHistoricalDataEvents)alarmNum;
                        break;

                    case MiniDLAlarmOrEventTypes.BatterySubstitution:
                        Value.Status = AlarmStatus.RiseOnly;
                        Value.BatteryChangeEvents = (MiniDLBatteryChangeEvents)alarmNum;
                        break;

                    case MiniDLAlarmOrEventTypes.WarmRestart:
                    case MiniDLAlarmOrEventTypes.ColdRestart:
                    case MiniDLAlarmOrEventTypes.OperatorIntervention:
                        Value.Status = AlarmStatus.RiseOnly;
                        break;
                }
            }
            catch (Exception ex)
            {
                throw MiniDLValueParseException.Create(ex.Message, ex);
            }
        }

        public override T Value { get; protected set; }
    }
}