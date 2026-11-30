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
    internal class ItronGallusCellDeviceModel : DeviceModel
    {
        public ItronGallusCellDeviceModel()
            : base(Manufacturer.ITRON, DeviceModelNames.ITRON_GALLUS_CELL, PROTValues.DLMS, ProtocolVersions.DLMS_LLSCP_ITRON_GALLUS, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.LDN,
                        ModelParam.PDR,
                        ModelParam.CLOCK,
                        ModelParam.AUTO_DLS,
                        ModelParam.TZONE,
                        ModelParam.GAS_HOD,
                        ModelParam.FW_M,
                        ModelParam.FW_NM,
                        ModelParam.UNITS_STATUS,
                        ModelParam.CHANGE_UNITS_STATUS,
                        ModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_MAINTENANCE,
                        ModelParam.UNITS_STATUS_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                        ModelParam.CURRENT_DIAGNOSTIC,
                        ModelParam.CURRENT_DIAGNOSTICS_MODEM_ITRON_GALLUS_CELL,
                        ModelParam.CURRENT_DIAGNOSTIC_RESET,
                        ModelParam.WAKE_UP1,
                        ModelParam.IM_SETUP,
                        ModelParam.BATTERY_0,
                        ModelParam.BATTERY_1,
                        ModelParam.BATTERY_CHANGE,
                        ModelParam.VALVE_STATE,
                        ModelParam.VALVE_REMOTE_CONTROL,
                        ModelParam.VALVE_CLOSURE_CAUSE,
                        ModelParam.VALVE_CONFIGURATION_PGV,
                        ModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON,
                        ModelParam.VALVE_ENABLE_PASSWORD,
                        ModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD,
                        ModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD,
                        ModelParam.VALVE_REMOTE_DISCONNECT,
                        ModelParam.VALVE_REMOTE_RECONNECT,
                        ModelParam.VB,
                        ModelParam.VE,
                        ModelParam.DAILY_LOAD_PROFILE,
                        ModelParam.SAC_IP,
                        ModelParam.SAC_PORT,
                        ModelParam.SAC_COMM_TEST,
                        ModelParam.MDM_SAC_COMM_TEST_RESULT,
                        ModelParam.PIN,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        ModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,  
                        ModelParam.METROLOGICAL_LOGBOOK,
                        ModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE,
                        ModelParam.METROLOGICAL_LOGBOOK_PROFILE_ENTRIES,
                        ModelParam.METROLOGICAL_LOGBOOK_RESET,
                        ModelParam.EVENT_LOGBOOK,
                        ModelParam.EVENT_LOGBOOK_ENTRIES,
                        ModelParam.EVENT_LOGBOOK_PROFILE_ENTRIES,
                        ModelParam.EVENT_LOGBOOK_RESET,
                        ////ModelParam.FW_UPDATE,
                        
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.PDR),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.TZONE),
                        new UIModelParamInfo(UIModelParam.GAS_HOD),
                        new UIModelParamInfo(UIModelParam.FW_M),
                        new UIModelParamInfo(UIModelParam.FW_NM),
                        new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                        new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_UNITS_METER),
                        new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_RESET),
                        //new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_MODEM_ITRON_GALLUS),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.WAKE_UP_DURATION),
                        // //new UIModelParamInfo(UIModelParam.IM_SETUP),
                        new UIModelParamInfo(UIModelParam.BATTERY_0),
                        new UIModelParamInfo(UIModelParam.BATTERY_1),
                        new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_ITRON_GALLUS),
                        new UIModelParamInfo(UIModelParam.VALVE_STATE),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_CONTROL),
                        new UIModelParamInfo(UIModelParam.VALVE_CLOSURE_CAUSE),
                        new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV),
                        new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON),
                        new UIModelParamInfo(UIModelParam.VALVE_ENABLE_PASSWORD),
                        new UIModelParamInfo(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_DISCONNECT),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_RECONNECT),
                        new UIModelParamInfo(UIModelParam.VB),
                        new UIModelParamInfo(UIModelParam.VE),
                        new UIModelParamInfo(UIModelParam.DAILY_LOAD_PROFILE),
                        new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                        new UIModelParamInfo(UIModelParam.SAC_IP),
                        new UIModelParamInfo(UIModelParam.SAC_PORT),
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),                        
                        new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION),
                        new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_FLOW), 
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_RESET),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_ENTRIES),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_RESET),

                        /*
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_TRANSFER_MODE),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_HASHTAG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_KDL),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_MG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_IM),*/

                        new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                        //new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN_ENDING_CAPABILITY),
                        new UIModelParamInfo(UIModelParam.WARNING_STATUS_NC_MN_DEPENDENT_SEQUENCE),
                        new UIModelParamInfo(UIModelParam.WARNING_STATUS_NO_MN_DEPENDENT_SEQUENCE),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_DLMS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_ITRON_GALLUS_CELL_DLMS,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_METER_DLMS,
                        SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METER_DLMS,
                        SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METER_DLMS,
                        //SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_METER_DLMS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_METROLOGICAL_LOGBOOK_DOWNLOAD_ITRON_GALLUS_CELL_DLMS,
                        SequenceModelParam.SEQUENCE_EVENT_LOGBOOK_DOWNLOAD_ITRON_GALLUS_CELL_DLMS,
                        SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_ITRON_GALLUS_CELL_DLMS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METER_DLMS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_ITRON_GALLUS_CELL,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_INSIDE_INSTALLATION_STRATEGY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_BATTERY_CHANGE_ITRON_GALLUS_CELL_DLMS,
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
                        //DeviceActivityCauses.FirmwareUpdate,
                        DeviceActivityCauses.DataReadings,
                        DeviceActivityCauses.AdvancedSettings,
                        DeviceActivityCauses.BatteryChange,
                    },
                    new Calibro[]
                    {
                    },
                    KnownDeviceModels.ManufacturerItron)
        {
            AddDeviceModule(KnownSoftwareModules.DIP)
            .UseType("03")
            .UseMetrologicalLogBookProfileEntriesMaxCount(256)
            .UseEventLogBookProfileEntriesMaxCount(256)
            .UseCommunicationTestAfterWritingDelaySeconds(30)
            .UseWakeUpDurationMinutes(5)
            .UseLeakageTestDurationSec(60,600)
            .UseLeakageTestFlowLh(3, 30);

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 3;

#if DEBUG
            KeyC = KnownDeviceModels.ItronGallusITGG034200160271DefaultLLSPassword;
#endif

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }
        }
    }
}