using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Modbus.Methods.FIO.MiniDL;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Communication;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.FlowComputer;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Calibration;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Batteries;
using RETIAMM.Comm.Modbus.Attributes.FIO;

namespace RETIAMM.Comm.Modbus
{
    public sealed class MiniDLDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<MiniDLDeviceOperationMap> _map = new Lazy<MiniDLDeviceOperationMap>(() => new MiniDLDeviceOperationMap());

        public static MiniDLDeviceOperationMap Instance { get { return _map.Value; } }

        private MiniDLDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationType.SRN_G, FIOModbusSerialNumberAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.STA_G, MiniDLMaintenanceStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PTC_G, MiniDLPlantCodeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PTC_S, MiniDLPlantCodeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CLO_G, FIOModbusClockTimeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLO_S, MiniDLInstallationDateTimeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLX_A, MiniDLImmediateClockAlignmentMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DST_G, MiniDLDLSEnableAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DST_S, MiniDLDLSEnableAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.GAS_G, MiniDLStartOfConventionalDayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.GAS_S, MiniDLStartOfConventionalDayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAL_G, MiniDLModemWakeUpAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAL_S, MiniDLModemWakeUpAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LT1_G, MiniDLSensor1LowerThresholdAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LT1_S, MiniDLSensor1LowerThresholdAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LT2_G, MiniDLSensor2LowerThresholdAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LT2_S, MiniDLSensor2LowerThresholdAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.UT1_G, MiniDLSensor1UpperThresholdAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.UT1_S, MiniDLSensor1UpperThresholdAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.UT2_G, MiniDLSensor2UpperThresholdAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.UT2_S, MiniDLSensor2UpperThresholdAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RCS_G, MiniDLRetryStrategyAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyDelayBetweenCallsAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyDelayBetweenCallRetriesAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyNumberOfCallRetriesAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.RCS_S, MiniDLRetryStrategyAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyDelayBetweenCallsAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyDelayBetweenCallRetriesAttribute.CreateInfo(),
                                                            MiniDLPeriodicStrategyNumberOfCallRetriesAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CAS_G, MiniDLCallStrategyAttribute.CreateInfo(), MiniDLCalendarStrategyAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAS_S, MiniDLCallStrategyAttribute.CreateInfo(), MiniDLCalendarStrategyAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DES_G, MiniDLAddressTypeSet1Attribute.CreateInfo(), MiniDLAddressSet1Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet2Attribute.CreateInfo(), MiniDLAddressSet2Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet3Attribute.CreateInfo(), MiniDLAddressSet3Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet4Attribute.CreateInfo(), MiniDLAddressSet4Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DES_S, MiniDLAddressTypeSet1Attribute.CreateInfo(), MiniDLAddressSet1Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet2Attribute.CreateInfo(), MiniDLAddressSet2Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet3Attribute.CreateInfo(), MiniDLAddressSet3Attribute.CreateInfo(),
                                                         MiniDLAddressTypeSet4Attribute.CreateInfo(), MiniDLAddressSet4Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.AL1_G, MiniDLSensor1AlarmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.AL1_S, MiniDLSensor1AlarmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.AL2_G, MiniDLSensor2AlarmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.AL2_S, MiniDLSensor2AlarmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.APN_G, MiniDLGPRSAPNAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.APN_S, MiniDLGPRSAPNAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIN_G, MiniDLSimPinAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIN_S, MiniDLSimPinAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.ICC_G, MiniDLSimICCIDAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.ICC_S, MiniDLSimICCIDAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PPP_G, MiniDLGPRSUsernameAttribute.CreateInfo(), MiniDLGPRSPasswordAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PPP_S, MiniDLGPRSUsernameAttribute.CreateInfo(), MiniDLGPRSPasswordAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DCO_G, MiniDLCurrentDiagnosticsAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FWH_G, MiniDLFirmwareHAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FWL_G, MiniDLFirmwareLAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.S1V_G, MiniDLSensor1CurrentValueAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.S2V_G, MiniDLSensor2CurrentValueAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.S1T_G, MiniDLSensor1TypeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.S2T_G, MiniDLSensor2TypeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LGS_G, MiniDLLoggingStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DIV_G, MiniDLDigitalInputValueAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BRE_G, MiniDLEVCDBatteryRemainAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BRM_G, MiniDLModemBatteryRemainAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.GSM_G, MiniDLGSMSignalAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.S1S_G, MiniDLSensor1AlarmStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.S2S_G, MiniDLSensor2AlarmStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CST_A, MiniDLDeviceStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SCN_A, MiniDLEnterNormalStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SNM_A, MiniDLEnterMaintenanceStatusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TCO_A, MiniDLModemCallMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LGI_G, MiniDLLoggingStatusSlave3Attribute.CreateInfo(),
                                                            MiniDLMaxNumberOfRecordsLogSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingTypesSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategiesSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingStatusSlave4Attribute.CreateInfo(),
                                                            MiniDLMaxNumberOfRecordsLogSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingTypesSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategiesSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingStatusSlave5Attribute.CreateInfo(),
                                                            MiniDLMaxNumberOfRecordsLogSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingTypesSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategiesSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave5Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LGI_S, MiniDLLoggingRateSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingTypesSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategiesSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave3Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingTypesSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategiesSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave4Attribute.CreateInfo(),
                                                            MiniDLLoggingRateSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingTypesSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingStrategiesSlave5Attribute.CreateInfo(),
                                                            MiniDLLoggingParametersSlave5Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LOE_S,
               MiniDLLogSlave3StopMethod.CreateInfo(),
               MiniDLLogSlave3EraseMethod.CreateInfo(),
               MiniDLLogSlave4StopMethod.CreateInfo(),
               MiniDLLogSlave4EraseMethod.CreateInfo(),
               MiniDLLogSlave5StopMethod.CreateInfo(),
               MiniDLLogSlave5EraseMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LOS_S, MiniDLLogSlave3StartMethod.CreateInfo(), MiniDLLogSlave4StartMethod.CreateInfo(), MiniDLLogSlave5StartMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.BTC_A, MiniDLBatteryChangeMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BTC_G, MiniDLBatteryChangeMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.C1S_S,
                MiniDLLogSlave3StopMethod.CreateInfo(),
                MiniDLLogSlave3EraseMethod.CreateInfo(),
                MiniDLLogSlave4StopMethod.CreateInfo(),
                MiniDLLogSlave4EraseMethod.CreateInfo(),
                MiniDLLogSlave5StopMethod.CreateInfo(),
                MiniDLLogSlave5EraseMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.C1E_G, MiniDLLogSlave4StartMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.C1E_S, MiniDLLogSlave4StartMethod.CreateInfo());

            // unused at the moment: AddModelOpeParams(DeviceOperationType.CLV_G, MiniDLCalibrationValueAttribute.CreateInfo(), MiniDLCalibrationSensorAttribute.CreateInfo(), MiniDLCalibrationCommandAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLB_A, MiniDLCalibrationStartCommandAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLF_A, MiniDLCalibrationSensorAttribute.CreateInfo(),
                                                            MiniDLCalibrationValueAttribute.CreateInfo(),
                                                            MiniDLCalibrationFirstPointCommandAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLS_A, MiniDLCalibrationSensorAttribute.CreateInfo(),
                                                            MiniDLCalibrationValueAttribute.CreateInfo(),
                                                            MiniDLCalibrationSecondPointCommandAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLE_A, MiniDLCalibrationSaveCommandAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLC_A, MiniDLCalibrationCancelCommandAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DIA_G, MiniDLDigitalInputsAlarmsAndEventsSettingsAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DIA_S, MiniDLDigitalInputsAlarmsAndEventsSettingsAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DO1_G, MiniDLDigitalOutput1PrescalerAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1ModeAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandLengthAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandPeriodAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandStateAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1VolumeIdentifierAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DO1_S, MiniDLDigitalOutput1PrescalerAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1ModeAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CurrentDiagnosticsFlagAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandLengthAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandPeriodAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1CommandStateAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput1VolumeIdentifierAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DO2_G, MiniDLDigitalOutput2PrescalerAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2ModeAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandLengthAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandPeriodAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandStateAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2VolumeIdentifierAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DO2_S, MiniDLDigitalOutput2PrescalerAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2ModeAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CurrentDiagnosticsFlagAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandLengthAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandPeriodAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2CommandStateAttribute.CreateInfo(),
                                                            MiniDLDigitalOutput2VolumeIdentifierAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DAN_G, MiniDLTSCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLPSCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLTHSCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLTGRCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLPGRCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLCO2CurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLCOCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLGRGRCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLH2CurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLHVCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLN2CurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLPDCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLRHOSCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLTDCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLTHCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLZFormulaCurrentlyUsedAttribute.CreateInfo(),
                                                             MiniDLZSPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DAN_S, MiniDLFlowComputerResetConfigurationToCurrentSettingsMethod.CreateInfo(),
                                                            MiniDLTSModificationAreaAttribute.CreateInfo(),
                                                            MiniDLPSModificationAreaAttribute.CreateInfo(),
                                                            MiniDLTHSModificationAreaAttribute.CreateInfo(),
                                                            MiniDLTGRModificationAreaAttribute.CreateInfo(),
                                                            MiniDLPGRModificationAreaAttribute.CreateInfo(),
                                                            MiniDLCO2ModificationAreaAttribute.CreateInfo(),
                                                            MiniDLCOModificationAreaAttribute.CreateInfo(),
                                                            MiniDLGRGRModificationAreaAttribute.CreateInfo(),
                                                            MiniDLH2ModificationAreaAttribute.CreateInfo(),
                                                            MiniDLHVModificationAreaAttribute.CreateInfo(),
                                                            MiniDLN2ModificationAreaAttribute.CreateInfo(),
                                                            MiniDLPDModificationAreaAttribute.CreateInfo(),
                                                            MiniDLRHOSModificationAreaAttribute.CreateInfo(),
                                                            MiniDLTDModificationAreaAttribute.CreateInfo(),
                                                            MiniDLTHModificationAreaAttribute.CreateInfo(),
                                                            MiniDLZFormulaModificationAreaAttribute.CreateInfo(),
                                                            MiniDLZSPAttribute.CreateInfo(),
                                                            MiniDLFlowComputerSetConfigurationMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.QBI_G, MiniDLQBAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.QMI_G, MiniDLQMAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TVB_G, MiniDLVBAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TVM_G, MiniDLVMAttribute.CreateInfo(), MiniDLVMSetAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TVM_S, MiniDLVMSetAttribute.CreateInfo(),
                                                            MiniDLApplyVMSetMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TVA_G, MiniDLVEAttribute.CreateInfo(),
                                                            MiniDLVMEAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RVB_A, MiniDLClearVBMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RVE_A, MiniDLClearVErrAndVBEMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TEL_G, MiniDLSimTelephoneNumberAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TEL_S, MiniDLSimTelephoneNumberAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.UMS_G, MiniDLPressureUnitAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.UMS_S, MiniDLPressureUnitAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PIV_G, MiniDLPulseWeightVMAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIV_S, MiniDLPulseWeightVMAttribute.CreateInfo());
        }
    }
}