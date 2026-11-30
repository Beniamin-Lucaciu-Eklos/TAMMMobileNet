using RETIAMM.Comm.Dlms.Attributes.UniTS.Batteries;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Clock;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware.LandisGyr;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Valve;
using RETIAMM.Comm.Dlms.Attributes.UniTSMeterItalia.Firmware;
using RETIAMM.Comm.Dlms.Attributes.UniTSMeterItalia.General;
using RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.General;
using RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Readings.Events;
using RETIAMM.Comm.Dlms.Attributes.UniTSSiconia.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTSSiconia.Valve;
using RETIAMM.Comm.Dlms.Methods.UniTS.Batteries;
using RETIAMM.Comm.Dlms.Methods.UniTS.Firmware;
using RETIAMM.Comm.Dlms.Methods.UniTS.General;
using RETIAMM.Comm.Dlms.Methods.UniTS.Valve;
using RETIAMM.Contracts.Devices;
using System;

namespace RETIAMM.Comm.Dlms
{
    public sealed class DLMSUniTSDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSUniTSDeviceOperationMap> _map = new Lazy<DLMSUniTSDeviceOperationMap>(() => new DLMSUniTSDeviceOperationMap());

        public static DLMSUniTSDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSUniTSDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationType.IMS_G, IMSetupForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.APN_G, ApnForUniTSAttribute.CreateInfo(),
                                                         ApnForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         ApnForUniTSNBIoTAttribute.CreateInfo(), 
                                                         ApnForUniTSSamgasNBIoTWithFiorentiniFwAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.APN_S, ApnForUniTSAttribute.CreateInfo(), 
                                                         ApnForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(), 
                                                         ApnForUniTSNBIoTAttribute.CreateInfo(),
                                                         ApnForUniTSSamgasNBIoTWithFiorentiniFwAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CHP_G, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CHP_S, PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TXP_G, PhyTransmittingERPowerForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.BTR_G, Battery0RemainingUseTimeForUniTSAttribute.CreateInfo(), 
                                                         Battery1RemainingUseTimeForUniTSAttribute.CreateInfo(), 
                                                         Battery0InitialCapacityForUniTSAttribute.CreateInfo(), 
                                                         Battery1InitialCapacityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.BTA_G, BatteryChangeAuthorizationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BTA_S, BatteryChangeAuthorizationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BI0_S, Battery0InitialCapacityForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BI1_S, Battery1InitialCapacityForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BCR_A, BatteryChangeResetAuthorizationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CAL_G, AutoConnectCallingWindowForUniTSAttribute.CreateInfo(),
                                                         AutoConnectCallingWindowForUniTSDigicomFWAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAL_S, AutoConnectCallingWindowForUniTSAttribute.CreateInfo(),
                                                         AutoConnectCallingWindowForUniTSDigicomFWAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PS1_G, PushScheduler1ForUniTSAttribute.CreateInfo(),
                                                         PushScheduler2ForUniTSAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSSamgasWithDigicomFwAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PM1PushScheduler2ForDLMSUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOpenedValveExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnClosedValveExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnOpenedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnClosedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOpenedValveExecutionTimeForUniTSSiconiaNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnClosedValveExecutionTimeForUniTSSiconiaNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTSSiconiaNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTSSiconiaNBIoTAttribute.CreateInfo(),
                                                         PM1RandomisationStartIntervalForUniTSAttribute.CreateInfo(),
                                                         PushSetupOnOpenedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOrphanStateRandomisationStartIntervalForUniTS12Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PS1_S, PushScheduler1ForUniTSAttribute.CreateInfo(),
                                                         PushScheduler2ForUniTSAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSSamgasWithDigicomFwAttribute.CreateInfo(),
                                                         PM1PushScheduler1ForDLMSUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PM1PushScheduler2ForDLMSUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOpenedValveExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnClosedValveExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute.CreateInfo(),            
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTS12Attribute.CreateInfo(),
                                                         PushSchedulerOnOpenedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnClosedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PushSchedulerOnOpenedValveExecutionTimeForUniTSSiconiaNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnClosedValveExecutionTimeForUniTSSiconiaNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTSSiconiaNBIoTAttribute.CreateInfo(),
                                                         PushSchedulerOnOrphanStateExecutionTimeForUniTSSiconiaNBIoTAttribute.CreateInfo(),
                                                         PM1RandomisationStartIntervalForUniTSAttribute.CreateInfo(),
                                                         PushSetupOnOpenedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnClosedValveRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute.CreateInfo(),
                                                         PushSetupOnOrphanStateRandomisationStartIntervalForUniTS12Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CLO_G, ClockTimeForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLO_S, UnixTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DCO_G, CurrentDiagnosticsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DIS_G, RFModuleSecondaryDeviceAddressForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DIS_S, RFModuleSecondaryDeviceAddressForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DST_G, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DST_S, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(), 
                                                         ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FRC_G, IMFrameCounterForUniTSAttribute.CreateInfo(), 
                                                         MGOfflineFrameCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FWV_G, MetrologicalFirmwareVersionForUniTSAttribute.CreateInfo(), 
                                                         NonMetrologicalFirmwareVersionForUniTSAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForUniTSLandisGyr169Attribute.CreateInfo(),
                                                         MetrologicalFirmwareVersionForUniTSLandisGyr169Attribute.CreateInfo(),
                                                         MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute.CreateInfo(),
                                                         NonMetrologicalFirmwareVersionForUniTSMeterItaliaAttribute.CreateInfo(), 
                                                         MetrologicalFirmwareVersionForUniTSMeterItaliaAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.GAS_G, StartOfConventionalGasDayForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.GAS_S, StartOfConventionalGasDayForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.GSM_G, PP3CellInfoForUniTSAttribute.CreateInfo(), PP3CellInfoForNBIoTUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.COM_G, PP3StatusForUniTSAttribute.CreateInfo(),
                                                         PP3StatusForUniTSMeterItaliaAttribute.CreateInfo(),
                                                         PP3StatusForUniTSSamgasRseNBIoTGen2Attribute.CreateInfo(),
                                                         GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute.CreateInfo(),
                                                         MonitoringCommunicationDataForUniTS12Attribute.CreateInfo(),
                                                         PP4NetworkStatusUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.NTW_G, LTEMonitoringUniTSQoSAttribute.CreateInfo(),
                                                         LTEMonitoringUniTSEclAttribute.CreateInfo(),
                                                         PP4NetworkStatusUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.MAP_G, PM1AffiliationParamsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.MAP_S, PM1AffiliationParamsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.MAS_A, PM1ActivateAffiliationMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LB1_G, PM1LogBookEntriesInUseForUniTSAttribute.CreateInfo());

            //EX999: verifica esito affiliazione
            //AddModelOpeParams(DeviceOperationType.MAR_G, PM1LogBookEntriesInUseForUniTSAttribute.CreateInfo(), 
            //                                             DLMSUniTSPM1NetworkStatusDeviceField.createInfo(), 
            //                                             DLMSUniTSPM1LogBookCaptureObjectsDeviceField.createInfo());

            AddModelOpeParams(DeviceOperationType.DL1_G, PM1LogBookCaptureObjectsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DL1_R, PM1LogBookCaptureObjectsForUniTSSamgas169WithAccessParameterAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.MRF_A, PM1CommutationForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.MRF_G, PM1NetworkStatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.MCO_A, PM1OrphanCommutationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PDR_G, PdrForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PDR_S, PdrForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PIN_G, PinForUniTSAttribute.CreateInfo(), 
                                                         PinForNBIoTUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIN_S, PinForUniTSAttribute.CreateInfo(),
                                                         PinForNBIoTUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PLM_G, PLMNForNBioTUniTSAttribute.CreateInfo(), PLMNForNBioTUniTSSamgasGen2Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PLM_S, PLMNForNBioTUniTSAttribute.CreateInfo(), PLMNForNBioTUniTSSamgasGen2Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PPP_G, PPPAuthenticationForUniTSAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute.CreateInfo(), 
                                                         PPPAuthenticationForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSFiorentiniNBIoTAttribute.CreateInfo(), 
                                                         PPPAuthenticationForUniTSNBIoTAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PPP_S, PPPAuthenticationForUniTSAttribute.CreateInfo(), 
                                                         PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         PPPAuthenticationForUniTSFiorentiniNBIoTAttribute.CreateInfo(), 
                                                         PPPAuthenticationForUniTSNBIoTAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LBM_G, MetrologicalLogBookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         MetrologicalLogBookProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LMC_G, MetrologicalEventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LBE_G, EventLogBookEntriesInUseForUniTSAttribute.CreateInfo(),
                                                         EventLogBookProfileEntriesForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LEC_G, EventCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DLM_R, MetrologicalLogBookCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DLE_R, EventLogBookCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DLP_G, DailyLoadProfileEntriesInUseForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DLP_R, DailyLoadProfileCaptureObjectsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RPL_A, ResetPM1LogBookForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RSD_A, ResetCurrentDiagnosticsForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RLM_A, ResetMetrologicalLogForUniTSMethod.CreateInfo());

            //TODO: abilitare l'operazione nella UI
            AddModelOpeParams(DeviceOperationType.RLE_A, ResetEventLogForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SAC_G, AutoConnectDestinationListForUniTSAttribute.CreateInfo(), 
                                                         AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1SamgasNBioTGen2UniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SAC_S, AutoConnectDestinationListForUniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         AutoConnectRepetitionDelayForUniTSAttribute.CreateInfo(),
                                                         AutoConnectRepetitionsForUniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup2UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup3UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup4UniTS12Attribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup1SamgasNBioTGen2UniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup2SamgasNBioTGen2UniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup3SamgasNBioTGen2UniTSAttribute.CreateInfo(),
                                                         AutoConnectDestinationListForPushSetup4SamgasNBioTGen2UniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CAS_G, AutoConnectModeForUniTSAttribute.CreateInfo(),
                                                         AutoConnectModeModeDependentForDLMSUniTSSamgasDeviceField.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAS_S, AutoConnectModeForUniTSAttribute.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.STA_G, DeviceStatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CST_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SCN_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SMN_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SNM_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TCO_S, ManualCommunicationParametersForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TCO_A, AutoConnectForUniTSMethod.CreateInfo(), 
                                                         ManualCommunicationForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TVA_G, VEForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TVB_G, VBForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TVM_G, VMForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PSH_A, PM1PushSetupForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PGV_G, ValveConfigurationPGVForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PGV_S, ValveConfigurationPGVForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SGC_G, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SGC_S, NumberOfDaysWithoutCommsThresholdForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TAT_G, TamperingAttemptsThresholdForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.VEP_G, ValveEnablePinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.VEP_S, ValveEnablePinForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SVL_G, ValveOutputStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CVL_G, ValveControlStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SVL_A, ValveDisconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CVL_A, ValveReconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CSV_S, ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute.CreateInfo(),
                                                         ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute.CreateInfo(),
                                                         ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSSiconiaAttribute.CreateInfo(),
                                                         ValveOpeningCommandDurationValidityForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.VCC_G, ValveClosureCauseForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TEI_G, CurrentTemperatureForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LTP_G, LeakageTestParametersForUniTSAttribute.CreateInfo(), 
                                                         LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(), 
                                                         LeakageTestParametersForUniTSMeterItaliaAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LTP_S, LeakageTestParametersForUniTSAttribute.CreateInfo(),
                                                         LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute.CreateInfo(),
                                                         LeakageTestParametersForUniTSMeterItaliaAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DBG_G, ImageTransferStatusForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DBG_A, ImageActivationForUniTSMethod.CreateInfo());

            //AddModelOpeParams(DeviceOperationType.DGS_A, DLMSUniTSGlobalScriptDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationType.MCO_A, DLMSUniTSPM1OrfanoCommutationDeviceFieldMethod.createInfo());

            //AddModelOpeParams(DeviceOperationType.FAT_G, DLMSUniTSImageTransferEnabledDeviceField.createInfo());
            //AddModelOpeParams(DeviceOperationType.FAT_S, DLMSUniTSImageTransferEnabledDeviceField.createInfo());
            //AddModelOpeParams(DeviceOperationType.FIT_A, DLMSUniTSImageTransferInitiateDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationType.FBT_T, DLMSUniTSImageBlockTransferDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationType.FAI_A, DLMSUniTSImageActivateDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationType.FVI_A, DLMSUniTSImageVerifyDeviceFieldMethod.createInfo());
            //AddModelOpeParams(DeviceOperationType.FST_G, DLMSUniTSImageTransferStatusDeviceField.createInfo());
            //AddModelOpeParams(DeviceOperationType.FAT_P, DLMSUniTSImageTransferEnabledAndInitiatedDeviceField.createInfo());
        }
    }
}