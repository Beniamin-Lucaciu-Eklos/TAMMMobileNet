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
    internal class JanzC3801R4LRFNBIoTDeviceModel : DeviceModel
    {
        public JanzC3801R4LRFNBIoTDeviceModel()
            : base(DeviceService.Electric, Manufacturer.JANZ, DeviceModelNames.JANZ_C3801R4LRF_NBIOT, DeviceModelVersions.UNDEFINED, PROTValues.DLMS, ProtocolVersions.DLMS_LLSCP_JANZ, ModelType.GdM, CommunicationProfile.NBIoT,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.LDN,
                        ModelParam.DEVICE_ID,
                        ModelParam.CLOCK,
                        ModelParam.TZONE,
                        ModelParam.AUTO_DLS,
                        ModelParam.VALVE_STATE,
                        ModelParam.VALVE_REMOTE_CONTROL,
                        ModelParam.VALVE_REMOTE_DISCONNECT,
                        ModelParam.VALVE_REMOTE_RECONNECT,
                        ModelParam.POD,
                        ModelParam.FW_M,
                        ModelParam.FW_NM,
                        ModelParam.ACTIVE_ENERGY_IMPORT_TOT,
                        ModelParam.ACTIVE_ENERGY_EXPORT_TOT,
                        ModelParam.REACTIVE_ENERGY_QI_TOT,
                        ModelParam.REACTIVE_ENERGY_QII_TOT,
                        ModelParam.REACTIVE_ENERGY_QIII_TOT,
                        ModelParam.REACTIVE_ENERGY_QIV_TOT,
                        ModelParam.MAX_DEMAND_ACTIVE_POWER_EXPORT_TOT,
                        ModelParam.MAX_DEMAND_ACTIVE_POWER_EXPORT_TIMESTAMP,
                        ModelParam.MAX_DEMAND_ACTIVE_POWER_IMPORT_TOT,
                        ModelParam.MAX_DEMAND_ACTIVE_POWER_IMPORT_TIMESTAMP,
                        ModelParam.MODEM_STATUS,
                        ModelParam.FW_UPDATE,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        ModelParam.PIN,
                        ModelParam.SAC_IP,
                        ModelParam.INSTANTANEOUS_ACTIVE_POWER_EXPORT,
                        ModelParam.INSTANTANEOUS_ACTIVE_POWER_IMPORT,
                        ModelParam.STANDARD_EVENT,
                        ModelParam.POWER_CONTRACT_EVENT,
                        ModelParam.FIRMWARE_EVENT,
                        ModelParam.SYNCHRONIZATION_EVENT,
                        ModelParam.CONFIGURATION_EVENT,
                        ModelParam.DISCONNECT_CONTROL_EVENT,
                        ModelParam.POWER_FAILURES_EVENT,
                        ModelParam.QUALITY_OF_SERVICES_EVENT,
                        ModelParam.FRAUD_EVENT,
                        ModelParam.DEMAND_MANAGEMENT_EVENT,
                        ModelParam.COMMON_EVENT,
                        ModelParam.STANDARD_EVENT_ENTRIES_IN_USE,
                        ModelParam.POWER_CONTRACT_EVENT_ENTRIES_IN_USE,
                        ModelParam.FIRMWARE_EVENT_ENTRIES_IN_USE,
                        ModelParam.SYNCHRONIZATION_EVENT_ENTRIES_IN_USE,
                        ModelParam.CONFIGURATION_EVENT_ENTRIES_IN_USE,
                        ModelParam.DISCONNECT_CONTROL_EVENT_ENTRIES_IN_USE,
                        ModelParam.POWER_FAILURES_EVENT_ENTRIES_IN_USE,
                        ModelParam.QUALITY_OF_SERVICES_EVENT_ENTRIES_IN_USE,
                        ModelParam.FRAUD_EVENT_ENTRIES_IN_USE,
                        ModelParam.DEMAND_MANAGEMENT_EVENT_ENTRIES_IN_USE,
                        ModelParam.COMMON_EVENT_ENTRIES_IN_USE,
                        ModelParam.MONTHLY_LOAD_PROFILE,
                        ModelParam.TRACE_LOAD_PROFILE,
                        ModelParam.TRACE_LOAD_PROFILE_PERIOD,
                        ModelParam.DAILY_LOAD_PROFILE,
                        ModelParam.PUSH_FREQUENCY1,
                        ModelParam.PUSH_FREQUENCY2,
                        ModelParam.INTERNAL_IP,
                        ModelParam.INTERNAL_PORT,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.TZONE),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.SUPPLY_STATE),
                        new UIModelParamInfo(UIModelParam.SUPPLY_REMOTE_CONTROL),
                        new UIModelParamInfo(UIModelParam.SUPPLY_REMOTE_DISCONNECT),
                        new UIModelParamInfo(UIModelParam.SUPPLY_REMOTE_RECONNECT),
                        new UIModelParamInfo(UIModelParam.POD),
                        new UIModelParamInfo(UIModelParam.FW_M),
                        new UIModelParamInfo(UIModelParam.FW_NM),
                        new UIModelParamInfo(UIModelParam.MODEM_STATUS),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_HASHTAG),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_KDL),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.PUSH_FREQUENCY1),
                        new UIModelParamInfo(UIModelParam.PUSH_FREQUENCY2),
                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_EXPORT_TOT),
                        new UIModelParamInfo(UIModelParam.ACTIVE_ENERGY_IMPORT_TOT),
                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_QI_TOT),
                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_QII_TOT),
                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_QIII_TOT),
                        new UIModelParamInfo(UIModelParam.REACTIVE_ENERGY_QIV_TOT),
                        new UIModelParamInfo(UIModelParam.MAX_DEMAND_ACTIVE_POWER_EXPORT_TOT),
                        new UIModelParamInfo(UIModelParam.MAX_DEMAND_ACTIVE_POWER_IMPORT_TOT),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_ACTIVE_POWER_EXPORT),
                        new UIModelParamInfo(UIModelParam.INSTANTANEOUS_ACTIVE_POWER_IMPORT),
                        new UIModelParamInfo(UIModelParam.STANDARD_EVENT),
                        new UIModelParamInfo(UIModelParam.STANDARD_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.POWER_CONTRACT_EVENT),
                        new UIModelParamInfo(UIModelParam.POWER_CONTRACT_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.FIRMWARE_EVENT),
                        new UIModelParamInfo(UIModelParam.FIRMWARE_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.SYNCHRONIZATION_EVENT),
                        new UIModelParamInfo(UIModelParam.SYNCHRONIZATION_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.CONFIGURATION_EVENT),
                        new UIModelParamInfo(UIModelParam.CONFIGURATION_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.DISCONNECT_CONTROL_EVENT),
                        new UIModelParamInfo(UIModelParam.DISCONNECT_CONTROL_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.POWER_FAILURES_EVENT),
                        new UIModelParamInfo(UIModelParam.POWER_FAILURES_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.QUALITY_OF_SERVICES_EVENT),
                        new UIModelParamInfo(UIModelParam.QUALITY_OF_SERVICES_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.FRAUD_EVENT),
                        new UIModelParamInfo(UIModelParam.FRAUD_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.DEMAND_MANAGEMENT_EVENT),
                        new UIModelParamInfo(UIModelParam.DEMAND_MANAGEMENT_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.COMMON_EVENT),
                        new UIModelParamInfo(UIModelParam.COMMON_EVENT_DATE_RANGE),
                        new UIModelParamInfo(UIModelParam.JANZ_TRACE_LOAD_PROFILE_PERIOD),
                        new UIModelParamInfo(UIModelParam.MONTHLY_ENERGY_SAMPLES),
                        new UIModelParamInfo(UIModelParam.TRACE_ENERGY_SAMPLES),
                        new UIModelParamInfo(UIModelParam.DAILY_ENERGY_SAMPLES),
                        new UIModelParamInfo(UIModelParam.SAC_IP),
                        new UIModelParamInfo(UIModelParam.SAC_PORT),
                        new UIModelParamInfo(UIModelParam.MODEM_NETWORK_STATUS),
                        new UIModelParamInfo(UIModelParam.RADIO_SIGNAL_QUALITY),
                        new UIModelParamInfo(UIModelParam.JANZ_INTERNAL_IP_PORT),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_DLMS,
                        SequenceModelParam.SEQUENCE_STANDARD_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_POWER_CONTRACT_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_FIRMWARE_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_SYNCHRONIZATION_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_CONFIGURATION_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_DISCONNECT_CONTROL_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_POWER_QUALITY_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_FINISHED_POWER_QUALITY_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_FRAUD_DETECTION_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_DEMAND_MANAGEMENT_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_COMMON_EVENTS_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_MONTHLY_LOAD_PROFILE_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_TRACE_LOAD_PROFILE_DOWNLOAD_JANZ_EE_DLMS,
                        SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_JANZ_EE_DLMS,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.DataReadings,
                        DeviceActivityCauses.FirmwareUpdate,
                        DeviceActivityCauses.ValveStateManagement,
                        DeviceActivityCauses.ValveConfiguration,
                    },
                    new Calibro[]
                    {
                    },
                    null,
                    KnownDeviceModels.ManufacturerJanz)
        {
            this.AddDeviceModule(KnownSoftwareModules.EBM);

            BaudRates = new int[] { 19200 };
            SkipReleaseAssociation = true;

            KeyC = KnownDeviceModels.JanzDefaultLLSPassword;

            UseTraceLoadProfileMaxBufferLength(5);
            UseMonthlyLoadProfileMaxBufferLength(5);

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }
        }
    }
}