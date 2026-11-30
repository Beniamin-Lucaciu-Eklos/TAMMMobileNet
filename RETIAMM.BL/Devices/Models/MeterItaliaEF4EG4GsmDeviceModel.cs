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
    internal class MeterItaliaEF4EG4GsmDeviceModel : DeviceModel
    {
        public MeterItaliaEF4EG4GsmDeviceModel()
            : base(Manufacturer.METERITALIA, DeviceModelNames.METERITALIA_EG4EF4_GSM, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS_METERITALIA, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.LDN,
                        ModelParam.IM_FRAME_COUNTER,
                        ModelParam.IM_SETUP,
                        ModelParam.PDR,
                        ModelParam.CLOCK,
                        ModelParam.AUTO_DLS,
                        ModelParam.TZONE,
                        ModelParam.VB,
                        ModelParam.VE,
                        ModelParam.GAS_HOD,
                        ModelParam.BATTERY_0,
                        ModelParam.BATTERY_CHANGE,
                        ModelParam.BATTERY_CHANGE_RESET,
                        ModelParam.VALVE_STATE,
                        ModelParam.VALVE_REMOTE_DISCONNECT,
                        ModelParam.VALVE_REMOTE_RECONNECT,
                        ModelParam.VALVE_REMOTE_CONTROL,
                        ModelParam.VALVE_CLOSURE_CAUSE,
                        ModelParam.VALVE_CONFIGURATION_PGV,
                        ModelParam.VALVE_ENABLE_PASSWORD,
                        ModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD,
                        ModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD,
                        ModelParam.ENABLE_SAC_COMMUNICATION,
                        ModelParam.SAC_IP,
                        ModelParam.SAC_PORT,
                        ModelParam.SAC_COMM_TEST,
                        ModelParam.GSM_SIGNAL_DBM,
                        ModelParam.GSM_STATUS,
                        ModelParam.GSM_STATUS_METERITALIA,
                        ModelParam.WAKE_UP1,
                        ModelParam.PIN,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        ModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_METERITALIA,
                        ModelParam.FW_NM_METERITALIA,
                        ModelParam.FW_M_METERITALIA,
                        ModelParam.UNITS_STATUS,
                        ModelParam.CHANGE_UNITS_STATUS,
                        ModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_MAINTENANCE,
                        ModelParam.UNITS_STATUS_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                        ModelParam.DLMS_GLOBAL_SCRIPT,
                        ModelParam.CURRENT_DIAGNOSTIC,
                        ModelParam.CURRENT_DIAGNOSTIC_RESET,
                        ModelParam.METROLOGICAL_LOGBOOK_RESET,
                        ModelParam.METROLOGICAL_LOGBOOK_PROFILE_ENTRIES,
                        ModelParam.METROLOGICAL_LOGBOOK,
                        ModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE,
                        ModelParam.EVENT_LOGBOOK,
                        ModelParam.EVENT_LOGBOOK_ENTRIES,
                        ModelParam.EVENT_LOGBOOK_RESET,
                        ModelParam.EVENT_LOGBOOK_PROFILE_ENTRIES, 
                        ModelParam.DAILY_LOAD_PROFILE,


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
                        new UIModelParamInfo(UIModelParam.BATTERY_0),
                        new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_DISCONNECT),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_RECONNECT),
                        new UIModelParamInfo(UIModelParam.VALVE_STATE),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_CONTROL),
                        new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV),
                        new UIModelParamInfo(UIModelParam.VALVE_ENABLE_PASSWORD),
                        new UIModelParamInfo(UIModelParam.VALVE_CLOSURE_CAUSE),
                        new UIModelParamInfo(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                        new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_FLOW),
                        new UIModelParamInfo(UIModelParam.VB),
                        new UIModelParamInfo(UIModelParam.VE),
                        new UIModelParamInfo(UIModelParam.DAILY_LOAD_PROFILE),
                        new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                        new UIModelParamInfo(UIModelParam.SAC_IP),
                        new UIModelParamInfo(UIModelParam.SAC_PORT),
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.WAKE_UP_DURATION),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD), 
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_ENTRIES),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_RESET),
    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERITALIA_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_INSIDE_INSTALLATION_STRATEGY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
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
            AddDeviceModule(KnownSoftwareModules.DIP)
            .UseCommunicationTestAfterWritingDelaySeconds(60)
            .UseWakeUpDurationMinutes(5)
            .UseEventLogBookProfileMaxBufferLength(5)
            .UseMetrologicalLogBookProfileMaxBufferLength(5)
            .UseDailyLoadProfileMaxBufferLength(5);
            BaudRates = new int[] { 19200 };

#if DEBUG
            //KeyT = KnownDeviceModels.MeterItaliaMIT0030509211602DefaultKeyT;
#endif

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            VolumeIntegerDigits = 7;
            VolumeFractionDigits = 3;
        }
    }
    
}