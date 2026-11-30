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
    internal class MeterItaliaEcor4DeviceModel : DeviceModel
    {
        public MeterItaliaEcor4DeviceModel()
            : base(Manufacturer.METERITALIA, DeviceModelNames.METERITALIA_ECOR4, PROTValues.CTR, ProtocolVersions.CTR_V8_CPL, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.CLASS,
                        ModelParam.PDR,
                        ModelParam.FW_UPDATE,
                        ModelParam.CLOCK,
                        ModelParam.TZONE,
                        ModelParam.BATTERY,
                        ModelParam.BATTERY_CHANGE,
                        ModelParam.BATTERY_CHANGE_METERITALIA_ECOR4,
                        ModelParam.AUTO_DLS,
                        ModelParam.SAC_IP,
                        ModelParam.SAC_PORT,
                        ModelParam.ENABLE_SAC_COMMUNICATION,
                        ModelParam.CLIENT1,
                        ModelParam.CLIENT2,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        ModelParam.SN_ANCORR,
                        ModelParam.PIN,
                        ModelParam.VB,
                        ModelParam.VE,
                        ModelParam.VM,
                        ModelParam.VME,
                        ModelParam.METROLOGICAL_LOGBOOK,
                        ModelParam.METROLOGICAL_LOGBOOK_RESET,
                        ModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE,
                        ModelParam.METROLOGICAL_LOGBOOK_PROFILE_ENTRIES,
                        ModelParam.GAS_HOD,
                        ModelParam.WAKE_UP1,
                        ModelParam.TRACE_QM_H,
                        ModelParam.TRACE_QB_H,
                        ModelParam.TRACE_P_H,
                        ModelParam.TRACE_T_H,
                        ModelParam.QB,
                        ModelParam.QM,
                        ModelParam.P,
                        ModelParam.T,
                        ModelParam.SAC_COMM_TEST,
                        ModelParam.UNITS_STATUS,
                        ModelParam.CHANGE_UNITS_STATUS,
                        ModelParam.CURRENT_DIAGNOSTIC,
                        ModelParam.CTR_ALL_PAR,
                        ModelParam.MDM_SAC_COMM_TEST_RESULT,
                        ModelParam.UNITS_STATUS_MAINTENANCE,
                        ModelParam.UNITS_STATUS_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_CTR),
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.PDR),
                        new UIModelParamInfo(UIModelParam.FW),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.TZONE),
                        new UIModelParamInfo(UIModelParam.VM),
                        new UIModelParamInfo(UIModelParam.VB),
                        new UIModelParamInfo(UIModelParam.VME),
                        new UIModelParamInfo(UIModelParam.VE),
                        new UIModelParamInfo(UIModelParam.VM_S),
                        new UIModelParamInfo(UIModelParam.GAS_HOD),
                        new UIModelParamInfo(UIModelParam.QM),
                        new UIModelParamInfo(UIModelParam.QB),
                        new UIModelParamInfo(UIModelParam.P),
                        new UIModelParamInfo(UIModelParam.T),
                        new UIModelParamInfo(UIModelParam.BATTERY_M1_CTR),
                        new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                        new UIModelParamInfo(UIModelParam.SIGILLO_HW_ECOR),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_CTR),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE),
                        new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.TEL),
                        new UIModelParamInfo(UIModelParam.CLIENT1),
                        new UIModelParamInfo(UIModelParam.CLIENT2),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION),
                        new UIModelParamInfo(UIModelParam.FW),
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                        new UIModelParamInfo(UIModelParam.TRACE_P_H),
                        new UIModelParamInfo(UIModelParam.TRACE_QB_H),
                        new UIModelParamInfo(UIModelParam.TRACE_QM_H),
                        new UIModelParamInfo(UIModelParam.TRACE_T_H),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_RESET),
                        new UIModelParamInfo(UIModelParam.SIGILLO_HW_ECOR),
                        new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_METERITALIA_ECOR4),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_CTR,
                        SequenceModelParam.SEQUENCE_INSTALLATION_CTR,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_CTR,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_CTR,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_CTR,
                        SequenceModelParam.SEQUENCE_BATTERY_CHANGE_CTR,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_CTR,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_CTR,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_CTR,
                        SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_CTR,
                        SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_CTR,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_CTR,
    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.CommunicationTest,
                        DeviceActivityCauses.DataReadings,
                        DeviceActivityCauses.FirmwareUpdate,
                        DeviceActivityCauses.ResetCurrentDiagnostics,
                        DeviceActivityCauses.AdvancedSettings,
                        DeviceActivityCauses.BatteryChange,
                        DeviceActivityCauses.VolumesAlignment,
    },
                    new Calibro[]
                    {
                        Calibro.G10,
                        Calibro.G16,
                        Calibro.G25,
                    },
                    new CcaCiaAssociations[]
                    {
                       new CcaCiaAssociations("CPL", new string[] { "ECOR4" }),
                       new CcaCiaAssociations("MIT", new string[] { "ECOR4" }),                  
                    },
                    KnownDeviceModels.ManufacturerMeterItalia)
        {
            AddDeviceModule(KnownSoftwareModules.C10)
            .UseCommunicationTestAfterWritingDelaySeconds(20)
            .UseWakeUpDurationMinutes(5);

            KeyC = "F59DB842E6E71F5023CD89775ACACED8";
            User0 = "0";
            User0Password = new byte[] { 0x30, 0x30, 0x30, 0x30, 0x30, 0x31 };

            BaudRates = new int[] { 19200 };

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 2;
        }
    }
}