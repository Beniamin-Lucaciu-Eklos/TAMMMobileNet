using RETIAMM.Common;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Models
{
    internal class SamgasRse169BaseDeviceModel : DeviceModel
    {
        public SamgasRse169BaseDeviceModel()
            : base(Manufacturer.SAMGAS, DeviceModelNames.SAMGAS_RSE_169, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS, ModelType.GdM, CommunicationProfile.PM1,
                    new ModelParam[]
                    {
                        ModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.LDN,
                        ModelParam.IM_FRAME_COUNTER,
                        ModelParam.MG_FRAME_COUNTER,
                        ModelParam.PDR,
                        ModelParam.DISCO,
                        ModelParam.CLOCK,
                        ModelParam.AUTO_DLS,
                        ModelParam.TZONE,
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
                        ModelParam.RADIO_MODULE,
                        ModelParam.PM1_ORFANO,
                        ModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL,
                        ModelParam.PM1_AFFILIATION,
                        ModelParam.PM1_PUSH,
                        ModelParam.PM1_CHANNEL_PLAN,
                        ModelParam.PM1_AFFILIATION_PARAMS,
                        ModelParam.PM1_TX_ER_POWER,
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
                        ModelParam.PM1_LOGBOOK,
                        ModelParam.PM1_LOGBOOK_ENTRIES,
                        ModelParam.PM1_LOGBOOK_RESET,
                        ModelParam.DAILY_LOAD_PROFILE,
		                //ModelParam.DLMS_GLOBAL_SCRIPT,
                        ModelParam.FW_UPDATE,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.PDR),
                        new UIModelParamInfo(UIModelParam.DISCO_DLMS),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.TZONE),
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
                        new UIModelParamInfo(UIModelParam.RADIO_MODULE),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.WAKE_UP2),
                        new UIModelParamInfo(UIModelParam.WAKE_UP3),
                        new UIModelParamInfo(UIModelParam.WAKE_UP4),
                        new UIModelParamInfo(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
                        new UIModelParamInfo(UIModelParam.PM1_AFFILIATION),
                        new UIModelParamInfo(UIModelParam.PM1_PUSH),
                        new UIModelParamInfo(UIModelParam.PM1_TX_POWER),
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
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_MG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                        new UIModelParamInfo(UIModelParam.PM1_INSTALLATION_MODE),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_TRANSFER_MODE),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_HASHTAG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_KDL),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_MG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_IM),
                        new UIModelParamInfo(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.PM1_ORFANO),
                        new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                        //new UIModelParamInfo(UIModelParam.IM_SETUP),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_PUSH_DATA_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_AFFILIATION_SAMGAS_169_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_SAMGAS_169_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.PM1Affiliation,
                        DeviceActivityCauses.PushData,
                        DeviceActivityCauses.ResetCurrentDiagnostics,
                        DeviceActivityCauses.ValveConfiguration,
                        DeviceActivityCauses.ValveStateManagement,
                        DeviceActivityCauses.FirmwareUpdate,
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
                    new string[] { KnownDeviceModels.ManufacturerSamgas, KnownDeviceModels.ManufacturerFiorentini })
        {
            AddDeviceModule(KnownSoftwareModules.FIM)
            .AddDeviceModule(KnownSoftwareModules.DIM)
           .UseType("03")
           .UseVersion("00")
           .UseMetrologicalLogBookProfileMaxBufferLength(7)
           .UseEventLogBookProfileEntriesMaxCount(180)
           .UseEventLogBookProfileMaxBufferLength(7)
           .UseDailyLoadProfileEntriesMaxCount(70)
           .UseDailyLoadProfileMaxBufferLength(7)
           .UseWakeUpDurationMinutes(5);

            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            SupportVersioning = true;

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }

    internal class SamgasRse169FwDigicomDeviceModel : SamgasRse169BaseDeviceModel
    {
        public SamgasRse169FwDigicomDeviceModel() : base()
        {
            SupportVersioning = false;
            ModelVersion = DeviceModelVersions.DIGICOM;
            _supportedParams.Remove(ModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
               new ModelParam[]
               {
                    ModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                    ModelParam.PM1_WAKE_UP1_SAMGAS_WITH_DIGICOM_FW,
                    ModelParam.VALVE_REMOTE_DISCONNECT,
                    ModelParam.VALVE_REMOTE_RECONNECT
               });
            _supportedUIParams.AddRange(
                 new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION)
                    });
            UseMetrologicalLogBookProfileEntriesMaxCount(180);
        }
    }

    internal class SamgasRse169FwDigicom300OrLatestDeviceModel : SamgasRse169BaseDeviceModel
    {
        public SamgasRse169FwDigicom300OrLatestDeviceModel() : base()
        {
            SupportVersioning = false;
            ModelVersion = DeviceModelVersions.DIGICOMFW300OrLatest;
            _supportedParams.Remove(ModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
               new ModelParam[]
               {
                    ModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                    ModelParam.PM1_WAKE_UP1_SAMGAS_WITH_DIGICOM_FW,
                    ModelParam.VALVE_MANAGEMENT_SCRIPT,
                    ModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME
               });
            _supportedUIParams.AddRange(
                 new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION)
                    });
            UseMetrologicalLogBookProfileEntriesMaxCount(180);
        }
    }

    internal class SamgasRse169FiorentiniFwBaseDeviceModel : SamgasRse169BaseDeviceModel
    {
        public SamgasRse169FiorentiniFwBaseDeviceModel() : base()
        {
            SupportVersioning = false;
            _supportedParams.Remove(ModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
               new ModelParam[]
               {
                    ModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_SAMGAS_WITH_FIORENTINI_FW,
                    ModelParam.PM1_WAKE_UP1_SAMGAS_WITH_FIORENTINI_FW,
                    ModelParam.VALVE_MANAGEMENT_SCRIPT,
                    ModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME
               });
            UseMetrologicalLogBookProfileEntriesMaxCount(500);

        }
    }

    internal class SamgasRse169Fw400DeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw400DeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW400;
            _supportedParams.Remove(ModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD);
            RemoveUIModelParam(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD);
        }
    }

    internal class SamgasRse169Fw401DeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw401DeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW401;
        }
    }

    internal class SamgasRse169Fw402DeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw402DeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW402;
        }
    }

    internal class SamgasRse169Fw601OrLatestDeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw601OrLatestDeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW601OrLatest;
        }
    }

}