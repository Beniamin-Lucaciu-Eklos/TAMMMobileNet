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
    internal class FiorentiniHMEGsmDeviceModel : DeviceModel
    {
        public FiorentiniHMEGsmDeviceModel()
            : base(Manufacturer.FIORENTINI, DeviceModelNames.FIORENTINI_HME_GSM, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.LDN,
                        ModelParam.IM_FRAME_COUNTER,
                        ModelParam.MG_FRAME_COUNTER,
                        ModelParam.PDR,
                        ModelParam.CLOCK,
                        ModelParam.AUTO_DLS,
                        ModelParam.TZONE,
                        ModelParam.VB,
                        ModelParam.VE,
                        ModelParam.GAS_HOD,
                        ModelParam.BATTERY_0,
                        ModelParam.BATTERY_1,
                        ModelParam.BATTERY_CHANGE,
                        ModelParam.ENABLE_SAC_COMMUNICATION,
                        ModelParam.ENABLE_SAC_COMMUNICATION_MODE_DEPENDENT_SAMGAS,                       
                        ModelParam.SAC_PORT,
                        ModelParam.SAC_COMM_TEST,
                        ModelParam.GSM_SIGNAL_DBM,
                        ModelParam.GSM_STATUS,
                        ModelParam.PIN,
                        ModelParam.APN_PWD,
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
		                //ModelParam.DLMS_GLOBAL_SCRIPT,
		                ModelParam.CLIENT1,
                        ModelParam.FW_UPDATE,
                        ModelParam.DAILY_LOAD_PROFILE,
                        ModelParam.SAC_IP_SAMGAS_WITH_FIORENTINI_FW,
                        ModelParam.APN_USN_SAMGAS_WITH_FIORENTINI_FW,
                        ModelParam.APN_SAMGAS_WITH_FIORENTINI_FW,
                        ModelParam.ENABLE_SAC_COMMUNICATION_WINDOW_DEPENDENT_SAMGAS_WITH_FIORENTINI_FW,
                        ModelParam.WAKE_UP1,
                        ModelParam.T,
                        ModelParam.VALVE_STATE,
                        ModelParam.VALVE_REMOTE_CONTROL,
                        ModelParam.VALVE_CLOSURE_CAUSE,
                        ModelParam.VALVE_CONFIGURATION_PGV,
                        ModelParam.VALVE_ENABLE_PASSWORD,
                        ModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD,
                        ModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD,
                        ModelParam.VALVE_MANAGEMENT_SCRIPT,
                        ModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.PDR),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.TZONE),
                        new UIModelParamInfo(UIModelParam.VB),
                        new UIModelParamInfo(UIModelParam.VE),
                        new UIModelParamInfo(UIModelParam.GAS_HOD),
                        new UIModelParamInfo(UIModelParam.BATTERY_0),
                        new UIModelParamInfo(UIModelParam.BATTERY_1),
                        new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_SAMGAS_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.SAC_IP),
                        new UIModelParamInfo(UIModelParam.SAC_PORT),
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                        new UIModelParamInfo(UIModelParam.GSM_SIGNAL_DBM_LAST_COM),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.WAKE_UP_DURATION),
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
                        new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                        new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                        new UIModelParamInfo(UIModelParam.T_CELSIUS),
                        new UIModelParamInfo(UIModelParam.VALVE_STATE),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_CONTROL),
                        new UIModelParamInfo(UIModelParam.VALVE_CLOSURE_CAUSE),
                        new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV),
                        new UIModelParamInfo(UIModelParam.VALVE_ENABLE_PASSWORD),
                        new UIModelParamInfo(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_DISCONNECT),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_RECONNECT),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_GSM_DIGICOM_GATEWAY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_INSIDE_INSTALLATION_STRATEGY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_SAMGAS_GSM_DLMS_UNITS,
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
                        DeviceActivityCauses.FirmwareUpdate,
                        DeviceActivityCauses.DataReadings,
                        DeviceActivityCauses.AdvancedSettings,
                        DeviceActivityCauses.BatteryChange,
                    },
                    new Calibro[]
                    {
                        Calibro.G10,
                        Calibro.G16,
                    },
                    new string[] { KnownDeviceModels.ManufacturerFiorentini , KnownDeviceModels.ManufacturerTexnopark})
        {
            AddDeviceModule(KnownSoftwareModules.F10)
            .AddDeviceModule(KnownSoftwareModules.D10)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogBookProfileMaxBufferLength(7)
            .UseEventLogBookProfileEntriesMaxCount(180)
            .UseMetrologicalLogBookProfileEntriesMaxCount(500)
            .UseEventLogBookProfileMaxBufferLength(7)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxBufferLength(7)
            .UseCommunicationTestAfterWritingDelaySeconds(60)
            .UseWakeUpDurationMinutes(5);

            SupportVersioning = false;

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
}