using RETIAMM.Common;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.BL.Devices.Models
{
    internal class SiconiaNBIoTDeviceModel : DeviceModel
    {
        public SiconiaNBIoTDeviceModel()
            : base(DeviceService.Gas, Manufacturer.SICONIA, DeviceModelNames.SICONIA_NBIOT, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS_MG_SICONIA, ModelType.GdM, CommunicationProfile.NBIoT,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.LDN,
                        ModelParam.MG_FRAME_COUNTER,
                        ModelParam.PDR,
                        ModelParam.CLOCK,
                        ModelParam.TZONE,
                        ModelParam.AUTO_DLS,
                        ModelParam.VB,
                        ModelParam.VE,
                        ModelParam.GAS_HOD,
                        ModelParam.BATTERY_0,
                        ModelParam.BATTERY_1,
                        ModelParam.BATTERY_CHANGE,
                        ModelParam.VALVE_STATE,
                        ModelParam.VALVE_REMOTE_CONTROL,
                        ModelParam.VALVE_CLOSURE_CAUSE,
                        ModelParam.VALVE_CONFIGURATION_PGV,
                        ModelParam.VALVE_ENABLE_PASSWORD,
                        ModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD,
                        ModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD,
                        ModelParam.VALVE_MANAGEMENT_SCRIPT,
                        ModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME_SICONIA,
                        ModelParam.MANUAL_COMMUNICATION,
                        ModelParam.SAC_IP_PUSH_SETUP1_UNITS_12,
                        ModelParam.SAC_IP_PUSH_SETUP2_UNITS_12,
                        ModelParam.SAC_IP_PUSH_SETUP3_UNITS_12,
                        ModelParam.SAC_IP_PUSH_SETUP4_UNITS_12,
                        ModelParam.SAC_PORT,
                        ModelParam.GSM_NBIoT_SIGNAL_DBM,
                        ModelParam.PP4_NETWORK_STATUS,
                        ModelParam.MANUAL_COMMUNICATION_PARAMETERS,
                        ModelParam.MONITORING_COMMUNICATION_DATA,
                        ModelParam.PM1_PUSH,
                        ModelParam.PIN_NBIoT,
                        ModelParam.PLMN,
                        ModelParam.APN_NBIoT,
                        ModelParam.APN_USN_NBIoT,
                        ModelParam.APN_PWD,
                        ModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                        ModelParam.FW_M,
                        ModelParam.FW_NM,
                        ModelParam.UNITS_STATUS,
                        ModelParam.CHANGE_UNITS_STATUS,
                        ModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_MAINTENANCE,
                        ModelParam.UNITS_STATUS_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                        ModelParam.CURRENT_DIAGNOSTIC,
                        ModelParam.CURRENT_DIAGNOSTIC_RESET,
                        ModelParam.METROLOGICAL_LOGBOOK,
                        ModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE,
                        ModelParam.METROLOGICAL_LOGBOOK_RESET,
                        ModelParam.EVENT_LOGBOOK,
                        ModelParam.EVENT_LOGBOOK_ENTRIES,
                        ModelParam.EVENT_LOGBOOK_RESET,
                        ModelParam.DAILY_LOAD_PROFILE,
                        ModelParam.IM_SETUP,
                        ModelParam.PUSH_SCHEDULER_FOR_OPENED_VALVE_SICONIA_NBIOT,
                        ModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE_SICONIA_NBIOT,
                        ModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE_SICONIA_NBIOT,
                        ModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS_SICONIA_NBIOT,
                        ModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_VALVE,
                        ModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE,
                        ModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE,
                        ModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,                        
                        ModelParam.LTE_QOS_MONITORING,
                        ModelParam.LTE_ECL_MONITORING,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.PDR),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.TZONE),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.VB),
                        new UIModelParamInfo(UIModelParam.VE),
                        new UIModelParamInfo(UIModelParam.GAS_HOD),
                        new UIModelParamInfo(UIModelParam.BATTERY_0),
                        new UIModelParamInfo(UIModelParam.BATTERY_1),
                        new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_SICONIA_NBIOT),
                        new UIModelParamInfo(UIModelParam.VALVE_STATE),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_CONTROL),
                        new UIModelParamInfo(UIModelParam.VALVE_CLOSURE_CAUSE),
                        new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV),
                        new UIModelParamInfo(UIModelParam.VALVE_ENABLE_PASSWORD),
                        new UIModelParamInfo(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_DISCONNECT),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_RECONNECT),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.PLMN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.SAC_IP),
                        new UIModelParamInfo(UIModelParam.SAC_PORT),
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS),
                        new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION),
                        new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_FLOW),
                        new UIModelParamInfo(UIModelParam.FW_M),
                        new UIModelParamInfo(UIModelParam.FW_NM),
                        new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                        new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_UNITS_METER),
                        new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_RESET),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_RESET),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_ENTRIES),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_RESET),
                        new UIModelParamInfo(UIModelParam.DAILY_LOAD_PROFILE),
                        new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                        new UIModelParamInfo(UIModelParam.FW_M),
                        new UIModelParamInfo(UIModelParam.FW_NM),
                        new UIModelParamInfo(UIModelParam.PUSH_SETTINGS_ON_ORPHAN_STATE),
                        new UIModelParamInfo(UIModelParam.PUSH_SETTINGS_ON_CLOSED_VALVE),
                        new UIModelParamInfo(UIModelParam.PUSH_SETTINGS_ON_OPENED_VALVE),
                        new UIModelParamInfo(UIModelParam.MONITORING_COMMUNICATION_DATA),
                        new UIModelParamInfo(UIModelParam.PP4_MODEM_STATUS),
                        new UIModelParamInfo(UIModelParam.NETWORK_STATUS_CONNECTION_STATE),
                        new UIModelParamInfo(UIModelParam.NETWORK_STATUS_STRATEGY),
                        new UIModelParamInfo(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION),
                        new UIModelParamInfo(UIModelParam.NETWORK_STATUS_ORPHAN_STATE),
                        new UIModelParamInfo(UIModelParam.LTE_ECL),
                        new UIModelParamInfo(UIModelParam.LTE_RSRP),
                        new UIModelParamInfo(UIModelParam.LTE_RSRQ),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_INSIDE_INSTALLATION_STRATEGY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SICONIA_NBIOT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_BATTERY_CHANGE_SICONIA_NBIOT_DLMS_UNITS,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.CommunicationTest,
                        DeviceActivityCauses.ResetCurrentDiagnostics,
                        DeviceActivityCauses.ValveConfiguration,
                        DeviceActivityCauses.ValveStateManagement,
                        DeviceActivityCauses.DataReadings,
                        DeviceActivityCauses.AdvancedSettings,
                        DeviceActivityCauses.BatteryChange,
                    },
                    new Calibro[]
                    {
                        Calibro.G1_6,
                        Calibro.G2_5,
                        Calibro.G4,
                        Calibro.G6,
                    },
                    new string[] { KnownDeviceModels.ManufacturerMeterItalia })
        {

            AddDeviceModule(KnownSoftwareModules.DIB)
            .UseType("03")
            .UseMetrologicalLogBookProfileMaxBufferLength(5)
            .UseEventLogBookProfileMaxBufferLength(5)
            .UseDailyLoadProfileMaxBufferLength(5)
            .UseCommunicationTestAfterWritingDelaySeconds(30)
            .UseWakeUpDurationMinutes(3);

            BaudRates = new int[] { 19200 };

            SupportVersioning = false;

            FrameCounterShift = 99;

            SecondaryBatteryInitialCapacity = 19000;

#if DEBUG
            KeyC = KnownDeviceModels.SiconiaMIT0032014281217DefaultKeyC;
#endif

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            VolumeIntegerDigits = 7;
            VolumeFractionDigits = 3;

            SacManualCommunicationDefaultDelay = 15;
            SacManualCommunicationDefaultPushIndex = 1;

            CommunicationTestAfterWritingDelaySeconds = 10;
        }
    }
}