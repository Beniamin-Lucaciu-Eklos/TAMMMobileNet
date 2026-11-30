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
    internal class TiesseGatewayDeviceModel : DeviceModel
    {
        public TiesseGatewayDeviceModel()
            : base(Manufacturer.TIESSE, DeviceModelNames.TIESSE_GATEWAY, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS_TIESSE, ModelType.Gateway, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.LDN,
                        ModelParam.IM_SETUP,
                        ModelParam.IM_FRAME_COUNTER,
                        ModelParam.MG_FRAME_COUNTER,
                        ModelParam.CLOCK,
                        ModelParam.AUTO_DLS,
                        ModelParam.TZONE,
                        ModelParam.BATTERY_0,
		                ModelParam.ENABLE_SAC_COMMUNICATION,
                        ModelParam.SAC_IP,
                        ModelParam.SAC_PORT,
                        ModelParam.SAC_COMM_TEST,
                        ModelParam.GSM_SIGNAL_DBM,
                        ModelParam.GSM_STATUS,
                        ModelParam.WAKE_UP1,
                        ModelParam.WAKE_UP2,
                        ModelParam.WAKE_UP3,
                        ModelParam.WAKE_UP4,
                        ModelParam.PIN,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        ModelParam.FW_NM_TIESSE_GATEWAY,
                        ModelParam.UNITS_STATUS,
                        ModelParam.CHANGE_UNITS_STATUS,
                        ModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_MAINTENANCE,
                        ModelParam.UNITS_STATUS_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                        ModelParam.CURRENT_DIAGNOSTIC_GATEWAY,
                        ModelParam.CURRENT_DIAGNOSTIC_RESET,
                        //ModelParam.DLMS_GLOBAL_SCRIPT,
                        ModelParam.CLIENT1,
                        ModelParam.PM1_CHANNEL_PLAN,
                        ModelParam.PM1_CHANNEL_PLAN_2_TIESSE_GATEWAY,
                        ModelParam.PM1_CHANNEL_PLAN_3_TIESSE_GATEWAY,
                        ModelParam.PM1_CHANNEL_PLAN_4_TIESSE_GATEWAY,
                        ModelParam.PM1_CHANNEL_PLAN_5_TIESSE_GATEWAY,
                        ModelParam.PM1_CHANNEL_PLAN_6_TIESSE_GATEWAY,
                        ModelParam.PM1_TX_ER_POWER,
                        ModelParam.PM1_TX_ER_POWER_2_TIESSE_GATEWAY,
                        ModelParam.PM1_TX_ER_POWER_3_TIESSE_GATEWAY,
                        ModelParam.PM1_TX_ER_POWER_4_TIESSE_GATEWAY,
                        ModelParam.PM1_TX_ER_POWER_5_TIESSE_GATEWAY,
                        ModelParam.PM1_TX_ER_POWER_6_TIESSE_GATEWAY,
                        ModelParam.NOT_ENROLLED_DETECTED_LIST,
                        ModelParam.NOT_ENROLLED_DETECTED_LIST_ENTRIES,
                        ModelParam.NOT_ENROLLED_DETECTED_LIST_PROFILE_ENTRIES,
                        ModelParam.NOT_ENROLLED_DETECTED_LIST_RESET,
                        ModelParam.ENROLLED_DETECTED_LIST,
                        ModelParam.ENROLLED_DETECTED_LIST_ENTRIES,
                        ModelParam.ENROLLED_DETECTED_LIST_PROFILE_ENTRIES,
                        ModelParam.ENROLLED_DETECTED_LIST_RESET,
                        ModelParam.WHITE_LIST,
                        ModelParam.WHITE_LIST_ENTRIES,
                        ModelParam.WHITE_LIST_PROFILE_ENTRIES,
                        ModelParam.WHITE_LIST_RESET,
                	ModelParam.EVENT_LOGBOOK_ENTRIES,
               		ModelParam.EVENT_LOGBOOK_RESET,
               		ModelParam.EVENT_LOGBOOK_PROFILE_ENTRIES,
               		ModelParam.EVENT_LOGBOOK,
                        ModelParam.FW_UPDATE,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.TZONE),
                        new UIModelParamInfo(UIModelParam.FW_NM),
                        new UIModelParamInfo(UIModelParam.BATTERY_0),
                        new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                        new UIModelParamInfo(UIModelParam.SAC_IP),
                        new UIModelParamInfo(UIModelParam.SAC_PORT),
                        new UIModelParamInfo(UIModelParam.GSM_SIGNAL_DBM_LAST_COM),
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.WAKE_UP2),
                        new UIModelParamInfo(UIModelParam.WAKE_UP3),
                        new UIModelParamInfo(UIModelParam.WAKE_UP4),
                        new UIModelParamInfo(UIModelParam.WAKE_UP_DURATION),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                        new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_UNITS_GATEWAY),
                        new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_RESET),
                        new UIModelParamInfo(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.PM1_CHANNEL_PLAN_2_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.PM1_CHANNEL_PLAN_3_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.PM1_CHANNEL_PLAN_4_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.PM1_CHANNEL_PLAN_5_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.PM1_CHANNEL_PLAN_6_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.PM1_TX_POWER),
                        new UIModelParamInfo(UIModelParam.PM1_TX_POWER_2),
                        new UIModelParamInfo(UIModelParam.PM1_TX_POWER_3),
                        new UIModelParamInfo(UIModelParam.PM1_TX_POWER_4),
                        new UIModelParamInfo(UIModelParam.PM1_TX_POWER_5),
                        new UIModelParamInfo(UIModelParam.PM1_TX_POWER_6),
                        new UIModelParamInfo(UIModelParam.NOT_ENROLLED_DETECTED_LIST),
                        new UIModelParamInfo(UIModelParam.NOT_ENROLLED_DETECTED_LIST_ENTRIES),
                        new UIModelParamInfo(UIModelParam.ENROLLED_DETECTED_LIST),
                        new UIModelParamInfo(UIModelParam.ENROLLED_DETECTED_LIST_ENTRIES),
                        new UIModelParamInfo(UIModelParam.WHITE_LIST),
                        new UIModelParamInfo(UIModelParam.WHITE_LIST_ENTRIES),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_DLMS_UNITS),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_ENTRIES),
                        new UIModelParamInfo(UIModelParam.EVENT_LOGBOOK_RESET),
                        new UIModelParamInfo(UIModelParam.NOT_ENROLLED_DETECTED_LIST_RESET),
                        new UIModelParamInfo(UIModelParam.ENROLLED_DETECTED_LIST_RESET),
                        new UIModelParamInfo(UIModelParam.WHITE_LIST_RESET),
                        //new UIModelParamInfo(UIModelParam.IM_SETUP),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_MG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_HASHTAG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_KDL),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_GATEWAY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_GSM_DIGICOM_GATEWAY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_INSIDE_INSTALLATION_STRATEGY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_STANDARD_GATEWAY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.CommunicationTest,
                        DeviceActivityCauses.ResetCurrentDiagnostics,
                        DeviceActivityCauses.DataReadings,
                        DeviceActivityCauses.AdvancedSettings,
                        DeviceActivityCauses.FirmwareUpdate,
                    },
                    new Calibro[]
                    {
                    },
                    KnownDeviceModels.ManufacturerTiesse)
        {
            this.AddDeviceModule(KnownSoftwareModules.DGT)
                .AddDeviceModule(KnownSoftwareModules.DGM)
                .UseType("03")
                .UseVersion("01")
                .UseCommunicationTestAfterWritingDelaySeconds(60)
                .UseWakeUpDurationMinutes(240)
                .UseEventLogBookProfileMaxBufferLength(50);

            KeyT = KnownDeviceModels.TiesseDefaultKeyT;

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }
        }
    }
}