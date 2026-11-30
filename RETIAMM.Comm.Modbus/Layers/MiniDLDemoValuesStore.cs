using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings.Alarms;
using RETIAMM.Contracts.Devices.Readings.Billing;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Contracts.Devices.Readings.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.MiniDL.Layers
{
    public class MiniDLDemoValuesStore: DemoValuesStore
    {
        private static readonly Lazy<MiniDLDemoValuesStore> _instance = new Lazy<MiniDLDemoValuesStore>(() => new MiniDLDemoValuesStore());

        public static MiniDLDemoValuesStore Instance { get { return _instance.Value; } }

        private MiniDLDemoValuesStore()
        {
            Initialize();
        }

        private void Initialize()
        {
            Values.SACCommunicationEnabled.SetValue(true);

            Values.QB.SetValue(13.4);
            Values.QM.SetValue(202);
            Values.VM.SetValue(24.5d);
            Values.VE.SetValue(52.23d);
            Values.VB.SetValue(83.03d);
            Values.VME.SetValue(1.6d);

            Values.MiniDL.Sensor1Type.SetValue(10);
            Values.MiniDL.Sensor1CurrentValue.SetValue(23.430f);

            Values.MiniDL.Sensor2Type.SetValue(13);
            Values.MiniDL.Sensor2CurrentValue.SetValue(123.31f);

            Values.DaylightSavingsEnabled.SetValue(false);
            Values.StartOfConventionalGasDay.SetValue(new TimeSpan(5, 30, 0));
            Values.SimPin.SetValue("1234");
            Values.ICCID.SetValue("66666615008");
            Values.Apn.SetValue("ibox.tim.it");
            Values.Username.SetValue("User name 1");
            Values.Password.SetValue("Password 1");
            Values.MiniDL.PlantCode.SetValue(15008);

            //UnitMeasure resticted to Pressure DBTag
            Values.MiniDL.PressureUnit.SetValue(UnitMeasures.Pressure_HPa);
            Values.MiniDL.IsImmediateClockAlignmentNeeded.SetValue(true);

            Values.AwakeningTime1.SetValue(new TimeSpan(15, 9, 0));
            Values.MiniDL.RetryStrategy.SetValue(0);

            Values.MiniDL.CalibrationValue.SetValue(10);

            Values.MiniDL.Sensor1UpperThreshold.SetValue(1);
            Values.MiniDL.Sensor1LowerThreshold.SetValue(2);
            Values.MiniDL.Sensor2UpperThreshold.SetValue(3);
            Values.MiniDL.Sensor2LowerThreshold.SetValue(6);

            Values.MiniDL.Sensor1AlarmThresholds.SetValue(new MiniDLAlarmThresholds());
            Values.MiniDL.Sensor2AlarmThresholds.SetValue(new MiniDLAlarmThresholds());

            var slave3LoggingSettings = new Contracts.Devices.Readings.Logging.MiniDLSlaveLoggingSettings( ModbusSlaves.Slave3)
            {
                Rate = 30,
                Strategy = MiniDLLoggingStrategies.Circular,
                Type = MiniDLLoggingTypes.MeanValue,
                MaxNumberOfRecords = 32000,
            };

            var minidlLoggingParametersForSlave3 = new MiniDLLoggingParameters
            {
                Parameter1 = MiniDLLogParametersValues.G1,
                Parameter2 = MiniDLLogParametersValues.G2,
                Parameter3 = MiniDLLogParametersValues.Diagn,
                Parameter4 = MiniDLLogParametersValues.TFSmaxG1,
                Parameter5 = MiniDLLogParametersValues.TFSminG1,
                Parameter6 = MiniDLLogParametersValues.TFSmaxG2,
                Parameter7 = MiniDLLogParametersValues.TFSminG2,
                Parameter8 = MiniDLLogParametersValues.Vb,
                Parameter9 = MiniDLLogParametersValues.Vm,
                Parameter10 = MiniDLLogParametersValues.Vme,
            };

            slave3LoggingSettings.Parameters.GetValuesFrom(minidlLoggingParametersForSlave3);
            Values.MiniDL.Slave3LoggingSettings.SetValue(slave3LoggingSettings);

            var slave4LoggingSettings = new Contracts.Devices.Readings.Logging.MiniDLSlaveLoggingSettings( ModbusSlaves.Slave4)
            {
                Rate = 43,
                Strategy = MiniDLLoggingStrategies.StopWhenFull,
                Type = MiniDLLoggingTypes.MeanValue,
                MaxNumberOfRecords = 100,
            };

            var minidlLoggingParametersForSlave4 = new MiniDLLoggingParameters
            {
                Parameter1 = MiniDLLogParametersValues.Diagn,
                Parameter2 = MiniDLLogParametersValues.G1,
                Parameter3 = MiniDLLogParametersValues.G2,
                Parameter4 = MiniDLLogParametersValues.TFSmaxG1,
                Parameter5 = MiniDLLogParametersValues.TFSmaxG2,
                Parameter6 = MiniDLLogParametersValues.TFSminG1,
                Parameter7 = MiniDLLogParametersValues.TFSminG2,
                Parameter8 = MiniDLLogParametersValues.Vb,
                Parameter9 = MiniDLLogParametersValues.Vm,
                Parameter10 = MiniDLLogParametersValues.Vme,
            };
            slave4LoggingSettings.Parameters.GetValuesFrom(minidlLoggingParametersForSlave4);
            Values.MiniDL.Slave4LoggingSettings.SetValue(slave4LoggingSettings);

            var slave5LoggingSettings = new Contracts.Devices.Readings.Logging.MiniDLSlaveLoggingSettings( ModbusSlaves.Slave5)
            {
                Rate = 90,
                Strategy = MiniDLLoggingStrategies.Circular,
                Type = MiniDLLoggingTypes.Statistical,
                MaxNumberOfRecords = 2000,
            };
            var minidlLoggingParametersForSlave5 = new MiniDLLoggingParameters
            {
                Parameter1 = MiniDLLogParametersValues.Undefined,
                Parameter2 = MiniDLLogParametersValues.Vb,
                Parameter3 = MiniDLLogParametersValues.Undefined,
                Parameter4 = MiniDLLogParametersValues.Vb,
                Parameter5 = MiniDLLogParametersValues.Vb,
                Parameter6 = MiniDLLogParametersValues.Undefined,
                Parameter7 = MiniDLLogParametersValues.Vm,
                Parameter8 = MiniDLLogParametersValues.Undefined,
                Parameter9 = MiniDLLogParametersValues.Vm,
                Parameter10 = MiniDLLogParametersValues.Vme,
            };
            slave5LoggingSettings.Parameters.GetValuesFrom(minidlLoggingParametersForSlave5);
            Values.MiniDL.Slave5LoggingSettings.SetValue(slave5LoggingSettings);

            Values.IsLogSlave3ToBeDownloaded.SetValue(true);
            Values.IsLogSlave4ToBeDownloaded.SetValue(true);
            Values.IsLogSlave5ToBeDownloaded.SetValue(true);
            Values.IsAlarmsDatabaseToBeDownloaded.SetValue(true);
            Values.IsEventsDatabaseToBeDownloaded.SetValue(true);
            AssignDataReadings(Values);

            CurrentDiagnosticsFlags digitalOutput1DiagnosticsFlags = new CurrentDiagnosticsFlags();
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.DigitalInput1Status, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.DigitalInput2Status, false);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.GeneralAlarm, false);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmSensor1, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmSensor2, false);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.RTCError, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmLogged, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.CommunicationError, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.ConversionError, true);


            var dgAlarmsEvents = new MiniDLDigitalInputsAlarmsAndEventsSettings();
            dgAlarmsEvents.DigitalInput1AlarmTypes = MiniDLDigitalInputAlarmTypes.Alarm;
            dgAlarmsEvents.Duration = 20;
            dgAlarmsEvents.DigitalInput1RaisesAlarms = true;
            dgAlarmsEvents.DigitalInput1RaisesEvents = true;
            dgAlarmsEvents.DigitalInput2RaisesEvents = true;
            dgAlarmsEvents.DigitalInput2RaisesAlarms = true;
            dgAlarmsEvents.DigitalInput2AlarmTypes = MiniDLDigitalInputAlarmTypes.Event;
            Values.MiniDL.DigitalInputsAlarmsAndEventsSettings.SetValue(dgAlarmsEvents);

            Values.MiniDL.DigitalOutput1Settings.Mode.SetValue(MiniDLDigitalOutputMode.PulseRepetition);
            Values.MiniDL.DigitalOutput2Settings.Mode.SetValue(MiniDLDigitalOutputMode.Diagnostics);
            Values.MiniDL.DigitalOutput1Settings.CommandLength.SetValue(10);
            Values.MiniDL.DigitalOutput2Settings.CommandLength.SetValue(20);
            Values.MiniDL.DigitalOutput1Settings.CommandPeriod.SetValue(2);
            Values.MiniDL.DigitalOutput2Settings.CommandPeriod.SetValue(1);
            Values.MiniDL.DigitalOutput1Settings.CommandState.SetValue(MiniDLDigitalOutputCommandState.Closed);
            Values.MiniDL.DigitalOutput2Settings.CommandState.SetValue(MiniDLDigitalOutputCommandState.Open);
            Values.MiniDL.DigitalOutput1Settings.VolumeIdentifier.SetValue(MiniDLDigitalOutputVolumeIdentifier.NotConfigured);
            Values.MiniDL.DigitalOutput2Settings.VolumeIdentifier.SetValue(MiniDLDigitalOutputVolumeIdentifier.Vb);
            Values.MiniDL.DigitalOutput1Settings.DiagnosticsFlags.SetValue(digitalOutput1DiagnosticsFlags);
            Values.MiniDL.DigitalOutput2Settings.DiagnosticsFlags.SetValue(new CurrentDiagnosticsFlags());
            Values.MiniDL.DigitalOutput1Settings.Prescaler.SetValue(MiniDLDigitalOutputPrescalers.Prescaler001);
            Values.MiniDL.DigitalOutput2Settings.Prescaler.SetValue(MiniDLDigitalOutputPrescalers.Prescaler1);

            Values.MiniDL.AnalysisData.CO.SetValue(1);
            Values.MiniDL.AnalysisData.CO2.SetValue(2);
            Values.MiniDL.AnalysisData.H2.SetValue(4);
            Values.MiniDL.AnalysisData.TS.SetValue(11);
            Values.MiniDL.AnalysisData.PS.SetValue(0);
            Values.MiniDL.AnalysisData.THS.SetValue(2);
            Values.MiniDL.AnalysisData.TGR.SetValue(4);
            Values.MiniDL.AnalysisData.PGR.SetValue(5);
            Values.MiniDL.AnalysisData.N2.SetValue(0);
            Values.MiniDL.AnalysisData.HV.SetValue(120);
            Values.MiniDL.AnalysisData.PD.SetValue(103);
            Values.MiniDL.AnalysisData.GRGR.SetValue(140);
            Values.MiniDL.AnalysisData.RHOS.SetValue(0.6F);
            Values.MiniDL.AnalysisData.ZSP.SetValue(105);
            Values.MiniDL.AnalysisData.ZFormula.SetValue(MiniDLCompressibilityFormula.ISO12213_3);
            Values.MiniDL.AnalysisData.TD.SetValue(150);
            Values.MiniDL.AnalysisData.TH.SetValue(150);

            Values.MiniDL.FlowComputer.VolumesVMSet.SetValue(24453);
            Values.MiniDL.FlowComputer.VolumesClearVBNeeded.SetValue(true);
            Values.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.SetValue(false);

            Values.SimTelephoneNumber.SetValue("0880124805");

            Values.MiniDL.AddressTypeSet1.SetValue(MiniDLAddressTypes.TCP);
            Values.MiniDL.AddressSet1.SetValue("192.168.1.1:7000");
            Values.MiniDL.AddressTypeSet2.SetValue(MiniDLAddressTypes.SMS);
            Values.MiniDL.AddressSet2.SetValue("112312132");

            Values.MiniDL.AddressTypeSet3.SetValue(MiniDLAddressTypes.TCP);
            Values.MiniDL.AddressSet3.SetValue("192.166.5.4:6000");
            Values.MiniDL.AddressTypeSet4.SetValue(MiniDLAddressTypes.SMS);
            Values.MiniDL.AddressSet4.SetValue("235345345");

            Values.MiniDL.CalibrationSensor.SetValue(MiniDLSensors.Sensor2);
            Values.MiniDL.PeriodicStrategyNumberOfCallRetries.SetValue(7);
            Values.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.SetValue(12);
            Values.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.SetValue(1200);
            Values.PulseWeightVM.SetValue(34.243f);
        }

        private void AssignDataReadings(IDeviceValues device)
        {
            MiniDLLogRecord meanRecord = new MiniDLLogRecord();
            meanRecord.TimeStamp = DateTime.Now;
            meanRecord.Values.Add(MiniDLLogParametersValues.G1, new MiniDLLogRecordValueItem(MiniDLLogParametersValues.G1, MiniDLLoggingTypes.MeanValue, LogValueType.Float)
            {
                Value = 0.2D
            });
            meanRecord.Values.Add(MiniDLLogParametersValues.G2, new MiniDLLogRecordValueItem(MiniDLLogParametersValues.G2, MiniDLLoggingTypes.MeanValue, LogValueType.Float)
            {
                Value = 0.4D
            });
            meanRecord.Values.Add(MiniDLLogParametersValues.TFSmaxG2, new MiniDLLogRecordValueItem(MiniDLLogParametersValues.G2, MiniDLLoggingTypes.MeanValue, LogValueType.Float)
            {
                Value = 10D
            });
            MiniDLLogRecord meanRecord2 = new MiniDLLogRecord();
            meanRecord2.TimeStamp = DateTime.Now;
            meanRecord2.Values.Add(MiniDLLogParametersValues.G1, new MiniDLLogRecordValueItem(MiniDLLogParametersValues.G1, MiniDLLoggingTypes.MeanValue, LogValueType.Float)
            {
                Value = 0.2D
            });
            meanRecord2.Values.Add(MiniDLLogParametersValues.G2, new MiniDLLogRecordValueItem(MiniDLLogParametersValues.G2, MiniDLLoggingTypes.MeanValue, LogValueType.Float)
            {
                Value = 0.4D
            });
            meanRecord2.Values.Add(MiniDLLogParametersValues.TFSmaxG2, new MiniDLLogRecordValueItem(MiniDLLogParametersValues.G2, MiniDLLoggingTypes.MeanValue, LogValueType.Float)
            {
                Value = 10D
            });

            MiniDLLogRecord statisticalRecord = new MiniDLLogRecord();
            statisticalRecord.TimeStamp = DateTime.Now;
            statisticalRecord.Values.Add(MiniDLLogParametersValues.G1, new MiniDLLogRecordValueItem(MiniDLLogParametersValues.G1, MiniDLLoggingTypes.Statistical, LogValueType.Float)
            {
                MeanValue = 0.2D,
                MaximumValue = 0.4D,
                MinimumValue = 0D,
                StandardDeviation = 0.2D
            });
            statisticalRecord.Values.Add(MiniDLLogParametersValues.G2, new MiniDLLogRecordValueItem(MiniDLLogParametersValues.G2, MiniDLLoggingTypes.Statistical, LogValueType.Float)
            {
                MeanValue = 0.4D,
                MaximumValue = 0.6D,
                MinimumValue = 2D,
                StandardDeviation = 0.4D
            });

            var emptyLogRecords = new List<MiniDLLogRecord>();

            device.MiniDL.LogsSlave3.Value = new MiniDLDownloadedLogRecords(DateTime.Now.AddMinutes(30));
            if (device.IsLogSlave3ToBeDownloaded.Value)
            {
                device.MiniDL.LogsSlave3.Value.Records.Add(meanRecord);
                device.MiniDL.LogsSlave3.Value.Records.Add(meanRecord2);
            }
            else
                device.MiniDL.LogsSlave3.Value.Records = emptyLogRecords;

            device.MiniDL.LogsSlave4.Value = new MiniDLDownloadedLogRecords(DateTime.Now.AddMinutes(60));
            if (device.IsLogSlave4ToBeDownloaded.Value)
                device.MiniDL.LogsSlave4.Value.Records.Add(meanRecord);
            else
                device.MiniDL.LogsSlave4.Value.Records = emptyLogRecords;

            device.MiniDL.LogsSlave5.Value = new MiniDLDownloadedLogRecords(DateTime.Now.AddMinutes(90));
            if (device.IsLogSlave5ToBeDownloaded.Value)
                device.MiniDL.LogsSlave5.Value.Records.Add(statisticalRecord);
            else
                device.MiniDL.LogsSlave5.Value.Records = emptyLogRecords;

            CurrentDiagnosticsFlags alarmsDiagnosticsFlags = new CurrentDiagnosticsFlags();
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.DigitalInput1Status, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.DigitalInput2Status, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.GeneralAlarm, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmSensor1, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmSensor2, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.RTCError, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AlarmLogged, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.CommunicationError, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.ConversionError, true);

            List<MiniDLAlarm> alarms = new List<MiniDLAlarm>
            {
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(1),
                    ID = 1,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventTypes.Analogue,
                    ParametersValues = MiniDLLogParametersValues.G1,
                    AnalogInputAlarmOrEventType = MiniDLAlarmOrEventAnalogInputValues.A_AlarmThresholdHigh,
                    ValueType= LogValueType.Float,
                    Value =1234.56D
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(2),
                    ID = 2,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventTypes.Counter,
                    ParametersValues = MiniDLLogParametersValues.Vm,
                    AnalogInputAlarmOrEventType = MiniDLAlarmOrEventAnalogInputValues.FLS_FaultThresholdHigh,
                    ValueType= LogValueType.Int,
                    Value = 123456
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(3),
                    ID = 3,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.Digital,
                    ValueType= LogValueType.Diagnostics,
                    Value = alarmsDiagnosticsFlags,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(4),
                    ID = 4,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.ConfigurationChange,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(5),
                    ID = 5,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventTypes.StartEndCalibration,
                    StartEndCalibrationOperations= MiniDLStartEndCalibrationOperations.Abandon,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(6),
                    ID = 6,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventTypes.NormalOperatingStatusON,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(7),
                    ID = 7,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventTypes.RTCError,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(8),
                    ID = 8,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventTypes.CommunicationEvent,
                    CommunicationEvents = MiniDLCommunicationEvents.OutgoingCallsTerminatedWithoutEOC
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(9),
                    ID = 9,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.HWReset,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(10),
                    ID = 10,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventTypes.AnalogueError,
                    ParametersValues = MiniDLLogParametersValues.G2,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(11),
                    ID = 11,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventTypes.LowBattery,
                    BatteryType = MiniDLBatteryTypes.Modem,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(12),
                    ID = 12,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventTypes.GeneralAlarm,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(13),
                    ID = 13,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.EvtRegErase,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(14),
                    ID = 14,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.SetDateTime,
                    ValueType = LogValueType.DateTime,
                    Value = DateTime.Now,
                    PreviousValue = new DateTime(2000, 1, 30),
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(15),
                    ID = 15,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventTypes.ConfigurationDataModified,
                    ConfigurationDataChanges = MiniDLConfigurationDataChangeEvents.GRGR,
                    Value = 123456,
                    PreviousValue = 456,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(16),
                    ID = 16,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.MaintenanceStatus,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(17),
                    ID = 17,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.NewFWReceived,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(18),
                    ID = 18,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.NewFWActivated,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(19),
                    ID = 19,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.PowerOff,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(20),
                    ID = 20,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.ProgKeyActivation,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(21),
                    ID = 21,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.Reset,
                    ResetHistoricalDataEvents = MiniDLResetHistoricalDataEvents.LogID2,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(22),
                    ID = 22,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventTypes.BatterySubstitution,
                    BatteryChangeEvents = MiniDLBatteryChangeEvents.Modem2Batteries,
                },
            };
            if (!device.IsAlarmsDatabaseToBeDownloaded.Value)
                alarms = new List<MiniDLAlarm>();
            device.MiniDL.AlarmsDatabase.Value = new MiniDLAlarms(DateTime.Now, alarms);

            List<MiniDLEvent> events = new List<MiniDLEvent>
            {
                new MiniDLEvent {
                    TimeStamp = DateTime.Now,
                    ID = 1,
                    Type = MiniDLAlarmOrEventTypes.Analogue,
                    Status = AlarmStatus.Return,
                    Value = 3,
                    AnalogInputAlarmOrEventType = MiniDLAlarmOrEventAnalogInputValues.B_AlarmThresholdLow,
                    BatteryChangeEvents = MiniDLBatteryChangeEvents.Cpu,
                    BatteryType = MiniDLBatteryTypes.Modem,
                    CommunicationEvents= MiniDLCommunicationEvents.GsmNetworkSignalLow,
                    ConfigurationDataChanges = MiniDLConfigurationDataChangeEvents.H2,
                    ParametersValues = MiniDLLogParametersValues.Undefined,
                    ResetHistoricalDataEvents = MiniDLResetHistoricalDataEvents.LogID2,
                    StartEndCalibrationOperations = MiniDLStartEndCalibrationOperations.Save,
                    ValueType = LogValueType.Diagnostics,
                    PreviousValue = 10
                },
                new MiniDLEvent {
                   TimeStamp = DateTime.Now.AddDays(1),
                    ID = 2,
                    Type = MiniDLAlarmOrEventTypes.AnalogueError,
                    Status = AlarmStatus.Rise,
                    AnalogInputAlarmOrEventType = (int)MiniDLAlarmOrEventAnalogInputValues.FLI_FaultThresholdLow,
                    BatteryChangeEvents = MiniDLBatteryChangeEvents.Modem1Battery,
                    BatteryType = MiniDLBatteryTypes.Modem,
                    CommunicationEvents= MiniDLCommunicationEvents.RegistrationFailed,
                    ConfigurationDataChanges = MiniDLConfigurationDataChangeEvents.H2,
                    ParametersValues = MiniDLLogParametersValues.TFSmaxG2,
                    ResetHistoricalDataEvents = MiniDLResetHistoricalDataEvents.LogID3,
                    StartEndCalibrationOperations = MiniDLStartEndCalibrationOperations.Save,
                    ValueType = LogValueType.Diagnostics,
                    Value = new CurrentDiagnosticsFlags(),
                    PreviousValue = new CurrentDiagnosticsFlags()},
            };
            if (!device.IsEventsDatabaseToBeDownloaded.Value)
                events = new List<MiniDLEvent>();

            device.MiniDL.EventsDatabase.Value = new MiniDLEvents(DateTime.Now, events);
        }

        public override void AcknowledgeReading(IDeviceValues valuesForReading)
        {
            Values.Model.GetValuesFrom(valuesForReading.Model);

            valuesForReading.SACCommunicationEnabled.GetValuesFrom(Values.SACCommunicationEnabled);

            valuesForReading.QB.GetValuesFrom(Values.QB);
            valuesForReading.QM.GetValuesFrom(Values.QM);
            valuesForReading.VM.GetValuesFrom(Values.VM);
            valuesForReading.VE.GetValuesFrom(Values.VE);
            valuesForReading.VB.GetValuesFrom(Values.VB);
            valuesForReading.VME.GetValuesFrom(Values.VME);

            valuesForReading.MiniDL.Sensor1Type.GetValuesFrom(Values.MiniDL.Sensor1Type);
            valuesForReading.MiniDL.Sensor1CurrentValue.GetValuesFrom(Values.MiniDL.Sensor1CurrentValue);

            valuesForReading.MiniDL.Sensor2Type.GetValuesFrom(Values.MiniDL.Sensor2Type);
            valuesForReading.MiniDL.Sensor2CurrentValue.GetValuesFrom(Values.MiniDL.Sensor2CurrentValue);

            valuesForReading.DaylightSavingsEnabled.GetValuesFrom(Values.DaylightSavingsEnabled);
            valuesForReading.StartOfConventionalGasDay.GetValuesFrom(Values.StartOfConventionalGasDay);
            valuesForReading.ICCID.GetValuesFrom(Values.ICCID);
            valuesForReading.SimPin.GetValuesFrom(Values.SimPin);
            valuesForReading.Apn.GetValuesFrom(Values.Apn);
            valuesForReading.Username.GetValuesFrom(Values.Username);
            valuesForReading.Password.GetValuesFrom(Values.Password);
            valuesForReading.MiniDL.PlantCode.GetValuesFrom(Values.MiniDL.PlantCode);
            valuesForReading.MiniDL.IsImmediateClockAlignmentNeeded.GetValuesFrom(Values.MiniDL.IsImmediateClockAlignmentNeeded);
            valuesForReading.MiniDL.PressureUnit.GetValuesFrom(Values.MiniDL.PressureUnit);

            valuesForReading.AwakeningTime1.GetValuesFrom(Values.AwakeningTime1);
            valuesForReading.MiniDL.RetryStrategy.GetValuesFrom(Values.MiniDL.RetryStrategy);

            valuesForReading.MiniDL.CalibrationValue.GetValuesFrom(Values.MiniDL.CalibrationValue);

            valuesForReading.MiniDL.Sensor1UpperThreshold.GetValuesFrom(Values.MiniDL.Sensor1UpperThreshold);
            valuesForReading.MiniDL.Sensor1LowerThreshold.GetValuesFrom(Values.MiniDL.Sensor1LowerThreshold);
            valuesForReading.MiniDL.Sensor2UpperThreshold.GetValuesFrom(Values.MiniDL.Sensor2UpperThreshold);
            valuesForReading.MiniDL.Sensor2LowerThreshold.GetValuesFrom(Values.MiniDL.Sensor2LowerThreshold);

            valuesForReading.MiniDL.Sensor1AlarmThresholds.GetValuesFrom(Values.MiniDL.Sensor1AlarmThresholds);
            valuesForReading.MiniDL.Sensor2AlarmThresholds.GetValuesFrom(Values.MiniDL.Sensor2AlarmThresholds);

            valuesForReading.MiniDL.Slave3LoggingSettings.GetValuesFrom(Values.MiniDL.Slave3LoggingSettings);
            valuesForReading.MiniDL.Slave4LoggingSettings.GetValuesFrom(Values.MiniDL.Slave4LoggingSettings);
            valuesForReading.MiniDL.Slave5LoggingSettings.GetValuesFrom(Values.MiniDL.Slave5LoggingSettings);

            valuesForReading.IsLogSlave3ToBeDownloaded.GetValuesFrom(Values.IsLogSlave3ToBeDownloaded);
            valuesForReading.IsLogSlave4ToBeDownloaded.GetValuesFrom(Values.IsLogSlave4ToBeDownloaded);
            valuesForReading.IsLogSlave5ToBeDownloaded.GetValuesFrom(Values.IsLogSlave5ToBeDownloaded);
            valuesForReading.IsAlarmsDatabaseToBeDownloaded.GetValuesFrom(Values.IsAlarmsDatabaseToBeDownloaded);
            valuesForReading.IsEventsDatabaseToBeDownloaded.GetValuesFrom(Values.IsEventsDatabaseToBeDownloaded);
            AssignDataReadings(valuesForReading);

            valuesForReading.MiniDL.DigitalInputsAlarmsAndEventsSettings.GetValuesFrom(Values.MiniDL.DigitalInputsAlarmsAndEventsSettings);

            valuesForReading.MiniDL.DigitalOutput1Settings.Mode.GetValuesFrom(Values.MiniDL.DigitalOutput1Settings.Mode);
            valuesForReading.MiniDL.DigitalOutput2Settings.Mode.GetValuesFrom(Values.MiniDL.DigitalOutput2Settings.Mode);
            valuesForReading.MiniDL.DigitalOutput1Settings.CommandLength.GetValuesFrom(Values.MiniDL.DigitalOutput1Settings.CommandLength);
            valuesForReading.MiniDL.DigitalOutput2Settings.CommandLength.GetValuesFrom(Values.MiniDL.DigitalOutput2Settings.CommandLength);
            valuesForReading.MiniDL.DigitalOutput1Settings.CommandState.GetValuesFrom(Values.MiniDL.DigitalOutput1Settings.CommandState);
            valuesForReading.MiniDL.DigitalOutput2Settings.CommandState.GetValuesFrom(Values.MiniDL.DigitalOutput2Settings.CommandState);
            valuesForReading.MiniDL.DigitalOutput1Settings.CommandPeriod.GetValuesFrom(Values.MiniDL.DigitalOutput1Settings.CommandPeriod);
            valuesForReading.MiniDL.DigitalOutput2Settings.CommandPeriod.GetValuesFrom(Values.MiniDL.DigitalOutput2Settings.CommandPeriod);
            valuesForReading.MiniDL.DigitalOutput1Settings.VolumeIdentifier.GetValuesFrom(Values.MiniDL.DigitalOutput1Settings.VolumeIdentifier);
            valuesForReading.MiniDL.DigitalOutput2Settings.VolumeIdentifier.GetValuesFrom(Values.MiniDL.DigitalOutput2Settings.VolumeIdentifier);
            valuesForReading.MiniDL.DigitalOutput1Settings.DiagnosticsFlags.GetValuesFrom(Values.MiniDL.DigitalOutput1Settings.DiagnosticsFlags);
            valuesForReading.MiniDL.DigitalOutput2Settings.DiagnosticsFlags.GetValuesFrom(Values.MiniDL.DigitalOutput2Settings.DiagnosticsFlags);
            valuesForReading.MiniDL.DigitalOutput1Settings.Prescaler.GetValuesFrom(Values.MiniDL.DigitalOutput1Settings.Prescaler);
            valuesForReading.MiniDL.DigitalOutput2Settings.Prescaler.GetValuesFrom(Values.MiniDL.DigitalOutput2Settings.Prescaler);

            valuesForReading.MiniDL.AnalysisData.CO.GetValuesFrom(Values.MiniDL.AnalysisData.CO);
            valuesForReading.MiniDL.AnalysisData.CO2.GetValuesFrom(Values.MiniDL.AnalysisData.CO2);
            valuesForReading.MiniDL.AnalysisData.H2.GetValuesFrom(Values.MiniDL.AnalysisData.H2);
            valuesForReading.MiniDL.AnalysisData.TS.GetValuesFrom(Values.MiniDL.AnalysisData.TS);
            valuesForReading.MiniDL.AnalysisData.PS.GetValuesFrom(Values.MiniDL.AnalysisData.PS);
            valuesForReading.MiniDL.AnalysisData.THS.GetValuesFrom(Values.MiniDL.AnalysisData.THS);
            valuesForReading.MiniDL.AnalysisData.TGR.GetValuesFrom(Values.MiniDL.AnalysisData.TGR);
            valuesForReading.MiniDL.AnalysisData.PGR.GetValuesFrom(Values.MiniDL.AnalysisData.PGR);
            valuesForReading.MiniDL.AnalysisData.N2.GetValuesFrom(Values.MiniDL.AnalysisData.N2);
            valuesForReading.MiniDL.AnalysisData.HV.GetValuesFrom(Values.MiniDL.AnalysisData.HV);
            valuesForReading.MiniDL.AnalysisData.PD.GetValuesFrom(Values.MiniDL.AnalysisData.PD);
            valuesForReading.MiniDL.AnalysisData.GRGR.GetValuesFrom(Values.MiniDL.AnalysisData.GRGR);
            valuesForReading.MiniDL.AnalysisData.RHOS.GetValuesFrom(Values.MiniDL.AnalysisData.RHOS);
            valuesForReading.MiniDL.AnalysisData.ZSP.GetValuesFrom(Values.MiniDL.AnalysisData.ZSP);
            valuesForReading.MiniDL.AnalysisData.ZFormula.GetValuesFrom(Values.MiniDL.AnalysisData.ZFormula);
            valuesForReading.MiniDL.AnalysisData.TD.GetValuesFrom(Values.MiniDL.AnalysisData.TD);
            valuesForReading.MiniDL.AnalysisData.TH.GetValuesFrom(Values.MiniDL.AnalysisData.TH);

            valuesForReading.MiniDL.FlowComputer.VolumesVMSet.GetValuesFrom(Values.MiniDL.FlowComputer.VolumesVMSet);
            valuesForReading.MiniDL.FlowComputer.VolumesClearVBNeeded.GetValuesFrom(Values.MiniDL.FlowComputer.VolumesClearVBNeeded);
            valuesForReading.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.GetValuesFrom(Values.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded);

            valuesForReading.SimTelephoneNumber.GetValuesFrom(Values.SimTelephoneNumber);

            valuesForReading.MiniDL.AddressTypeSet1.GetValuesFrom(Values.MiniDL.AddressTypeSet1);
            valuesForReading.MiniDL.AddressSet1.GetValuesFrom(Values.MiniDL.AddressSet1);
            valuesForReading.MiniDL.AddressTypeSet2.GetValuesFrom(Values.MiniDL.AddressTypeSet2);
            valuesForReading.MiniDL.AddressSet2.GetValuesFrom(Values.MiniDL.AddressSet2);

            valuesForReading.MiniDL.AddressTypeSet3.GetValuesFrom(Values.MiniDL.AddressTypeSet3);
            valuesForReading.MiniDL.AddressSet3.GetValuesFrom(Values.MiniDL.AddressSet3);
            valuesForReading.MiniDL.AddressTypeSet4.GetValuesFrom(Values.MiniDL.AddressTypeSet4);
            valuesForReading.MiniDL.AddressSet4.GetValuesFrom(Values.MiniDL.AddressSet4);

            valuesForReading.MiniDL.CalibrationSensor.GetValuesFrom(Values.MiniDL.CalibrationSensor);
            valuesForReading.MiniDL.PeriodicStrategyNumberOfCallRetries.GetValuesFrom(Values.MiniDL.PeriodicStrategyNumberOfCallRetries);
            valuesForReading.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.GetValuesFrom(Values.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes);
            valuesForReading.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.GetValuesFrom(Values.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds);
            valuesForReading.PulseWeightVM.GetValuesFrom(Values.PulseWeightVM);
        }

        public override void AcknowledgeWriting(IDeviceValues valuesForWriting)
        {
            Values.SACCommunicationEnabled.GetValuesFrom(valuesForWriting.SACCommunicationEnabled);

            Values.QB.GetValuesFrom(valuesForWriting.QB);
            Values.QM.GetValuesFrom(valuesForWriting.QM);
            Values.VM.GetValuesFrom(valuesForWriting.VM);
            Values.VE.GetValuesFrom(valuesForWriting.VE);
            Values.VB.GetValuesFrom(valuesForWriting.VB);
            Values.VME.GetValuesFrom(valuesForWriting.VME);

            Values.MiniDL.Sensor1Type.GetValuesFrom(valuesForWriting.MiniDL.Sensor1Type);
            Values.MiniDL.Sensor1CurrentValue.GetValuesFrom(valuesForWriting.MiniDL.Sensor1CurrentValue);

            Values.MiniDL.Sensor2Type.GetValuesFrom(valuesForWriting.MiniDL.Sensor2Type);
            Values.MiniDL.Sensor2CurrentValue.GetValuesFrom(valuesForWriting.MiniDL.Sensor2CurrentValue);

            Values.DaylightSavingsEnabled.GetValuesFrom(valuesForWriting.DaylightSavingsEnabled);
            Values.StartOfConventionalGasDay.GetValuesFrom(valuesForWriting.StartOfConventionalGasDay);
            Values.ICCID.GetValuesFrom(valuesForWriting.ICCID);
            Values.SimPin.GetValuesFrom(valuesForWriting.SimPin);
            Values.Apn.GetValuesFrom(valuesForWriting.Apn);
            Values.Username.GetValuesFrom(valuesForWriting.Username);
            Values.Password.GetValuesFrom(valuesForWriting.Password);
            Values.MiniDL.PlantCode.GetValuesFrom(valuesForWriting.MiniDL.PlantCode);
            Values.MiniDL.IsImmediateClockAlignmentNeeded.GetValuesFrom(valuesForWriting.MiniDL.IsImmediateClockAlignmentNeeded);
            Values.MiniDL.PressureUnit.GetValuesFrom(valuesForWriting.MiniDL.PressureUnit);

            Values.AwakeningTime1.GetValuesFrom(valuesForWriting.AwakeningTime1);
            Values.MiniDL.RetryStrategy.GetValuesFrom(valuesForWriting.MiniDL.RetryStrategy);

            Values.MiniDL.CalibrationValue.GetValuesFrom(valuesForWriting.MiniDL.CalibrationValue);

            Values.MiniDL.Sensor1UpperThreshold.GetValuesFrom(valuesForWriting.MiniDL.Sensor1UpperThreshold);
            Values.MiniDL.Sensor1LowerThreshold.GetValuesFrom(valuesForWriting.MiniDL.Sensor1LowerThreshold);
            Values.MiniDL.Sensor2UpperThreshold.GetValuesFrom(valuesForWriting.MiniDL.Sensor2UpperThreshold);
            Values.MiniDL.Sensor2LowerThreshold.GetValuesFrom(valuesForWriting.MiniDL.Sensor2LowerThreshold);

            Values.MiniDL.Sensor1AlarmThresholds.GetValuesFrom(valuesForWriting.MiniDL.Sensor1AlarmThresholds);
            Values.MiniDL.Sensor2AlarmThresholds.GetValuesFrom(valuesForWriting.MiniDL.Sensor2AlarmThresholds);

            Values.MiniDL.Slave3LoggingSettings.GetValuesFrom(valuesForWriting.MiniDL.Slave3LoggingSettings);
            Values.MiniDL.Slave4LoggingSettings.GetValuesFrom(valuesForWriting.MiniDL.Slave4LoggingSettings);
            Values.MiniDL.Slave5LoggingSettings.GetValuesFrom(valuesForWriting.MiniDL.Slave5LoggingSettings);

            Values.IsLogSlave3ToBeDownloaded.GetValuesFrom(valuesForWriting.IsLogSlave3ToBeDownloaded);
            Values.IsLogSlave4ToBeDownloaded.GetValuesFrom(valuesForWriting.IsLogSlave4ToBeDownloaded);
            Values.IsLogSlave5ToBeDownloaded.GetValuesFrom(valuesForWriting.IsLogSlave5ToBeDownloaded);
            Values.IsAlarmsDatabaseToBeDownloaded.GetValuesFrom(valuesForWriting.IsAlarmsDatabaseToBeDownloaded);
            Values.IsEventsDatabaseToBeDownloaded.GetValuesFrom(valuesForWriting.IsEventsDatabaseToBeDownloaded);
            AssignDataReadings(valuesForWriting);

            Values.MiniDL.DigitalInputsAlarmsAndEventsSettings.GetValuesFrom(valuesForWriting.MiniDL.DigitalInputsAlarmsAndEventsSettings);

            Values.MiniDL.DigitalOutput1Settings.Mode.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.Mode);
            Values.MiniDL.DigitalOutput2Settings.Mode.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.Mode);
            Values.MiniDL.DigitalOutput1Settings.CommandLength.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.CommandLength);
            Values.MiniDL.DigitalOutput2Settings.CommandLength.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.CommandLength);
            Values.MiniDL.DigitalOutput1Settings.CommandState.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.CommandState);
            Values.MiniDL.DigitalOutput2Settings.CommandState.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.CommandState);
            Values.MiniDL.DigitalOutput1Settings.CommandPeriod.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.CommandPeriod);
            Values.MiniDL.DigitalOutput2Settings.CommandPeriod.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.CommandPeriod);
            Values.MiniDL.DigitalOutput1Settings.VolumeIdentifier.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.VolumeIdentifier);
            Values.MiniDL.DigitalOutput2Settings.VolumeIdentifier.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.VolumeIdentifier);
            Values.MiniDL.DigitalOutput1Settings.DiagnosticsFlags.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.DiagnosticsFlags);
            Values.MiniDL.DigitalOutput2Settings.DiagnosticsFlags.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.DiagnosticsFlags);
            Values.MiniDL.DigitalOutput1Settings.Prescaler.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.Prescaler);
            Values.MiniDL.DigitalOutput2Settings.Prescaler.GetValuesFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.Prescaler);

            Values.MiniDL.AnalysisData.CO.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.CO);
            Values.MiniDL.AnalysisData.CO2.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.CO2);
            Values.MiniDL.AnalysisData.H2.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.H2);
            Values.MiniDL.AnalysisData.TS.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.TS);
            Values.MiniDL.AnalysisData.PS.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.PS);
            Values.MiniDL.AnalysisData.THS.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.THS);
            Values.MiniDL.AnalysisData.TGR.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.TGR);
            Values.MiniDL.AnalysisData.PGR.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.PGR);
            Values.MiniDL.AnalysisData.N2.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.N2);
            Values.MiniDL.AnalysisData.HV.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.HV);
            Values.MiniDL.AnalysisData.PD.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.PD);
            Values.MiniDL.AnalysisData.GRGR.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.GRGR);
            Values.MiniDL.AnalysisData.RHOS.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.RHOS);
            Values.MiniDL.AnalysisData.ZSP.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.ZSP);
            Values.MiniDL.AnalysisData.ZFormula.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.ZFormula);
            Values.MiniDL.AnalysisData.TD.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.TD);
            Values.MiniDL.AnalysisData.TH.GetValuesFrom(valuesForWriting.MiniDL.AnalysisData.TH);

            Values.MiniDL.FlowComputer.VolumesVMSet.GetValuesFrom(valuesForWriting.MiniDL.FlowComputer.VolumesVMSet);
            Values.MiniDL.FlowComputer.VolumesClearVBNeeded.GetValuesFrom(valuesForWriting.MiniDL.FlowComputer.VolumesClearVBNeeded);
            Values.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.GetValuesFrom(valuesForWriting.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded);

            Values.SimTelephoneNumber.GetValuesFrom(valuesForWriting.SimTelephoneNumber);

            Values.MiniDL.AddressTypeSet1.GetValuesFrom(valuesForWriting.MiniDL.AddressTypeSet1);
            Values.MiniDL.AddressSet1.GetValuesFrom(valuesForWriting.MiniDL.AddressSet1);
            Values.MiniDL.AddressTypeSet2.GetValuesFrom(valuesForWriting.MiniDL.AddressTypeSet2);
            Values.MiniDL.AddressSet2.GetValuesFrom(valuesForWriting.MiniDL.AddressSet2);

            Values.MiniDL.AddressTypeSet3.GetValuesFrom(valuesForWriting.MiniDL.AddressTypeSet3);
            Values.MiniDL.AddressSet3.GetValuesFrom(valuesForWriting.MiniDL.AddressSet3);
            Values.MiniDL.AddressTypeSet4.GetValuesFrom(valuesForWriting.MiniDL.AddressTypeSet4);
            Values.MiniDL.AddressSet4.GetValuesFrom(valuesForWriting.MiniDL.AddressSet4);

            Values.MiniDL.CalibrationSensor.GetValuesFrom(valuesForWriting.MiniDL.CalibrationSensor);
            Values.MiniDL.PeriodicStrategyNumberOfCallRetries.GetValuesFrom(valuesForWriting.MiniDL.PeriodicStrategyNumberOfCallRetries);
            Values.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.GetValuesFrom(valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes);
            Values.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.GetValuesFrom(valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds);
            Values.PulseWeightVM.GetValuesFrom(valuesForWriting.PulseWeightVM);
        }
    }
}
