using RETIAMM.Common;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.BL.Devices.Models
{
    internal class SamgasRseNBIoTBaseDeviceModel : DeviceModel
    {
        public SamgasRseNBIoTBaseDeviceModel()
            : base(DeviceService.Gas, Manufacturer.SAMGAS, DeviceModelNames.SAMGAS_RSE_NBIOT, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS, ModelType.GdM, CommunicationProfile.NBIoT,
                    new ModelParam[]
                    {
                        ModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.LDN,
                        ModelParam.IM_FRAME_COUNTER,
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
                        ModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                        ModelParam.SAC_IP_PUSH_SETUP1_NBIOT_SAMGAS_GEN2,
                        ModelParam.SAC_IP_PUSH_SETUP2_NBIOT_SAMGAS_GEN2,
                        ModelParam.SAC_IP_PUSH_SETUP3_NBIOT_SAMGAS_GEN2,
                        ModelParam.SAC_IP_PUSH_SETUP4_NBIOT_SAMGAS_GEN2,
                        ModelParam.SAC_PORT,
                        ModelParam.GSM_NBIoT_SIGNAL_DBM,
                        ModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN2,
                        ModelParam.PM1_WAKE_UP1_SAMGAS_WITH_FIORENTINI_FW,
                        ModelParam.PM1_PUSH,
                        ModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL,
                        ModelParam.PIN_NBIoT,
                        ModelParam.PLMN_SAMGAS_GEN2,
                        ModelParam.APN_SAMGAS_NBIoT_FIORENTINI_FW,
                        ModelParam.APN_USN_SAMGAS_WITH_FIORENTINI_FW,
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
                        ModelParam.CLIENT1,
                        ModelParam.FW_UPDATE,
                        ModelParam.DAILY_LOAD_PROFILE,
                        ModelParam.IM_SETUP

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
                        new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_SAMGAS_DLMS_UNITS),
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
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                        new UIModelParamInfo(UIModelParam.GSM_SIGNAL_DBM_LAST_COM),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.WAKE_UP2),
                        new UIModelParamInfo(UIModelParam.WAKE_UP3),
                        new UIModelParamInfo(UIModelParam.WAKE_UP4),
                        new UIModelParamInfo(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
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
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_TRANSFER_MODE),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_HASHTAG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_KDL),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_MG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_IM),
                        new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                        new UIModelParamInfo(UIModelParam.MONITORING_COMMUNICATION_DATA),
                        new UIModelParamInfo(UIModelParam.PP4_MODEM_STATUS),
                        new UIModelParamInfo(UIModelParam.NETWORK_STATUS_CONNECTION_STATE),
                        new UIModelParamInfo(UIModelParam.NETWORK_STATUS_STRATEGY),
                        new UIModelParamInfo(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION),
                        new UIModelParamInfo(UIModelParam.NETWORK_STATUS_ORPHAN_STATE),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN2_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_INSIDE_INSTALLATION_STRATEGY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_SAMGAS_NBIOT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS,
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
                        DeviceActivityCauses.FirmwareUpdate,
                    },
                    new Calibro[]
                    {
                        Calibro.G1_6,
                        Calibro.G2_5,
                        Calibro.G4,
                        Calibro.G6,
                    },
                    new string[] { KnownDeviceModels.ManufacturerSamgas, KnownDeviceModels.ManufacturerFiorentini })
        {
            AddDeviceModule(KnownSoftwareModules.FIB)
            .AddDeviceModule(KnownSoftwareModules.DIB)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogBookProfileEntriesMaxCount(180)
            .UseMetrologicalLogBookProfileMaxBufferLength(7)
            .UseEventLogBookProfileEntriesMaxCount(180)
            .UseEventLogBookProfileMaxBufferLength(1)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxBufferLength(7)
            .UseCommunicationTestAfterWritingDelaySeconds(60)
            .UseWakeUpDurationMinutes(3);

            SupportVersioning = true;

            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }

    internal class FiorentiniRseNBIoTGen2DeviceModel : SamgasRseNBIoTBaseDeviceModel
    {
        public FiorentiniRseNBIoTGen2DeviceModel()
        {
            SupportVersioning = false;
            ModelVersion = DeviceModelVersions.FiorentiniNBIoTGen2;
            _supportedParams.Remove(ModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            RemoveUIModelParam(UIModelParam.PP4_MODEM_STATUS);
            RemoveUIModelParam(UIModelParam.NETWORK_STATUS_CONNECTION_STATE);
            RemoveUIModelParam(UIModelParam.NETWORK_STATUS_STRATEGY);
            RemoveUIModelParam(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION);
            RemoveUIModelParam(UIModelParam.NETWORK_STATUS_ORPHAN_STATE);
            RemoveUIModelParam(UIModelParam.MONITORING_COMMUNICATION_DATA);
        }
    }

    internal class FiorentiniRseNBIoTGen3DeviceModel : SamgasRseNBIoTBaseDeviceModel
    {
        public FiorentiniRseNBIoTGen3DeviceModel()
        {
            SupportVersioning = false;
            ModelVersion = DeviceModelVersions.FiorentiniNBIoTGen3;

            _supportedParams.Remove(ModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.Remove(ModelParam.APN_USN_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Remove(ModelParam.APN_PWD);
            _supportedParams.Add(ModelParam.APN_USN_PWD_NBIoT_WITH_FIORENTINI_FW);
            _supportedParams.Remove(ModelParam.PLMN_SAMGAS_GEN2);
            _supportedParams.Add(ModelParam.PLMN);
            _supportedParams.Remove(ModelParam.SAC_IP_PUSH_SETUP1_NBIOT_SAMGAS_GEN2);
            _supportedParams.Remove(ModelParam.SAC_IP_PUSH_SETUP2_NBIOT_SAMGAS_GEN2);
            _supportedParams.Remove(ModelParam.SAC_IP_PUSH_SETUP3_NBIOT_SAMGAS_GEN2);
            _supportedParams.Remove(ModelParam.SAC_IP_PUSH_SETUP4_NBIOT_SAMGAS_GEN2);
            _supportedParams.Add(ModelParam.SAC_IP_PUSH_SETUP1_UNITS_12);
            _supportedParams.Add(ModelParam.SAC_IP_PUSH_SETUP2_UNITS_12);
            _supportedParams.Add(ModelParam.SAC_IP_PUSH_SETUP3_UNITS_12);
            _supportedParams.Add(ModelParam.SAC_IP_PUSH_SETUP4_UNITS_12);
            _supportedParams.Remove(ModelParam.PM1_PUSH);
            _supportedParams.Add(ModelParam.MANUAL_COMMUNICATION);
            _supportedParams.Remove(ModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN2);
            _supportedParams.Add(ModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN3);
            _supportedParams.Remove(ModelParam.PM1_WAKE_UP1_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Remove(ModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL);

            _supportedParams.Add(ModelParam.PUSH_SCHEDULER_FOR_OPENED_VALVE_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Add(ModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Add(ModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Add(ModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Add(ModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_VALVE);
            _supportedParams.Add(ModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE);
            _supportedParams.Add(ModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE);
            _supportedParams.Add(ModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS);

            _supportedParams.Add(ModelParam.PP4_NETWORK_STATUS);
            _supportedParams.Add(ModelParam.LTE_QOS_MONITORING);
            _supportedParams.Add(ModelParam.LTE_ECL_MONITORING);
            _supportedParams.Add(ModelParam.MANUAL_COMMUNICATION_PARAMETERS);
            _supportedParams.Add(ModelParam.MONITORING_COMMUNICATION_DATA);

            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.PUSH_SETTINGS_ON_CLOSED_VALVE));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.PUSH_SETTINGS_ON_OPENED_VALVE));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.PUSH_SETTINGS_ON_ORPHAN_STATE));
            RemoveUIModelParam(UIModelParam.WAKE_UP1);
            RemoveUIModelParam(UIModelParam.WAKE_UP2);
            RemoveUIModelParam(UIModelParam.WAKE_UP3);
            RemoveUIModelParam(UIModelParam.WAKE_UP4);
            RemoveUIModelParam(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL);
            
            RemoveUIModelParam(UIModelParam.GSM_SIGNAL_DBM_LAST_COM);

            _supportedSequenceParams.Remove(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN2_DLMS_UNITS);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN3_DLMS_UNITS);

            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.LTE_ECL));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.LTE_RSRP));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.LTE_RSRQ));

            RemoveUIModelParam(UIModelParam.SAC_COMM_TEST);

            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS));

            SacManualCommunicationDefaultDelay = 15;
            SacManualCommunicationDefaultPushIndex = 1;

            CommunicationTestAfterWritingDelaySeconds = 5;
        }
    }
}