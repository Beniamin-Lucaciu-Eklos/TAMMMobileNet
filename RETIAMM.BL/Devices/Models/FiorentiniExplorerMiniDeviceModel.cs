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
    internal class FiorentiniExplorerMiniDeviceModel : DeviceModel
    {
        public FiorentiniExplorerMiniDeviceModel()
            : base(Manufacturer.FIORENTINI, DeviceModelNames.FIORENTINI_EXPLORER_MINI, PROTValues.CTR, ProtocolVersions.CTR_V2_PF, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.PDR,
                        ModelParam.CLASS,
                        ModelParam.FW_UPDATE,
                        ModelParam.CLOCK,
                        ModelParam.TZONE,
                        ModelParam.BATTERY,
                        ModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_MINI,
                        ModelParam.AUTO_DLS,
                        ModelParam.SAC_IP,
                        ModelParam.SAC_PORT,
                        ModelParam.SIM_TEL,
                        ModelParam.CLIENT1,
                        ModelParam.CLIENT2,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        ModelParam.SN_ANCORR,
                        ModelParam.PIN,
                        ModelParam.QB_H,
                        ModelParam.P,
                        ModelParam.P_H,
                        ModelParam.T,
                        ModelParam.T_H,
                        ModelParam.VB,
                        ModelParam.VM,
                        ModelParam.VME,
                        ModelParam.CTR_ALL_PAR,
                        ModelParam.METROLOGICAL_LOGBOOK,
                        ModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE,
                        ModelParam.METROLOGICAL_LOGBOOK_PROFILE_ENTRIES,
                        ModelParam.METROLOGICAL_LOGBOOK_RESET,
                        ModelParam.GAS_HOD,
                        ModelParam.WAKE_UP1,
                        ModelParam.SAC_COMM_TEST,
                        ModelParam.MDM_SAC_COMM_TEST_RESULT,
                        ModelParam.GSM_MODEM_STATUS,
                        ModelParam.TRACE_QM_H,
                        ModelParam.TRACE_QB_H,
                        ModelParam.UNITS_STATUS,
                        ModelParam.CHANGE_UNITS_STATUS,
                        ModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_MAINTENANCE,
                        ModelParam.UNITS_STATUS_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        ModelParam.CURRENT_DIAGNOSTIC,
                        ModelParam.CURRENT_DIAGNOSTIC_RESET,

                       //Gestione SIM On Chip (sbloccare solo dopo implementazione Kyklos)
                       //ModelParam.CTRV2_CCID_FIOTEC,
                       //ModelParam.CTRV2_SIM_ON_CHIP_FIOTEC,
                       ModelParam.SIM_TEL,

                     },
                     new UIModelParamInfo[]
                     {
                         new UIModelParamInfo(UIModelParam.PDR),
                         new UIModelParamInfo(UIModelParam.CLOCK),
                         new UIModelParamInfo(UIModelParam.TZONE),
                         new UIModelParamInfo(UIModelParam.BATTERY_0),
                         new UIModelParamInfo(UIModelParam.BATTERY_1),
                         new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_MINI),
                         new UIModelParamInfo(UIModelParam.AUTO_DLS),
                         new UIModelParamInfo(UIModelParam.SAC_IP),
                         new UIModelParamInfo(UIModelParam.SAC_PORT),
                         new UIModelParamInfo(UIModelParam.TEL),
                         new UIModelParamInfo(UIModelParam.CLIENT1),
                         new UIModelParamInfo(UIModelParam.CLIENT2),
                         new UIModelParamInfo(UIModelParam.APN),
                         new UIModelParamInfo(UIModelParam.APN_USN),
                         new UIModelParamInfo(UIModelParam.APN_PWD),
                         new UIModelParamInfo(UIModelParam.SN),
                         new UIModelParamInfo(UIModelParam.PIN),
                         new UIModelParamInfo(UIModelParam.QB_H),
                         new UIModelParamInfo(UIModelParam.P),
                         new UIModelParamInfo(UIModelParam.P_H),
                         new UIModelParamInfo(UIModelParam.T),
                         new UIModelParamInfo(UIModelParam.T_H),
                         new UIModelParamInfo(UIModelParam.VB),
                         new UIModelParamInfo(UIModelParam.VM),
                         new UIModelParamInfo(UIModelParam.VM_S),
                         new UIModelParamInfo(UIModelParam.VME),
                         new UIModelParamInfo(UIModelParam.FW),
                         new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK),
                         new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_CTR),
                         new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE),
                         new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_RESET),
                         new UIModelParamInfo(UIModelParam.GAS_HOD),
                         new UIModelParamInfo(UIModelParam.WAKE_UP1),
                         new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                         new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                         new UIModelParamInfo(UIModelParam.TRACE_QM_H),
                         new UIModelParamInfo(UIModelParam.TRACE_QB_H),
                         new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                         new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_CTR),
                         new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_RESET),
                         new UIModelParamInfo(UIModelParam.SIGILLO_HW_SWITCH11_FIORENTINI_EXPLORER_MINI),
                         new UIModelParamInfo(UIModelParam.SIGILLO_HW_TASTO_PROG_FIORENTINI_EXPLORER_MINI),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION),

                         //Gestione SIM On Chip (sbloccare solo dopo implementazione Kyklos)
                         //new UIModelParamInfo(UIModelParam.SIM_ON_CHIP),
                         new UIModelParamInfo(UIModelParam.SIM_TEL),
                         //new UIModelParamInfo(UIModelParam.SIM_ICCID),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_CTR,
                        SequenceModelParam.SEQUENCE_INSTALLATION_CTR,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_CTR,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_EXPLORER,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_CTR,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_CTR,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_CTR,
                        SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_CTR,
                        SequenceModelParam.SEQUENCE_BATTERY_CHANGE_CTR,
                        SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_CTR,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.CommunicationTest,
                        DeviceActivityCauses.DataReadings,
                        //DeviceActivityCauses.FirmwareUpdate,
                        DeviceActivityCauses.ResetCurrentDiagnostics,
                        DeviceActivityCauses.BatteryChange,
                        DeviceActivityCauses.AdvancedSettings,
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
                        new CcaCiaAssociations("ExM1", new string[] { "ExM-1" }),
                        new CcaCiaAssociations(string.Empty, new string[] { "ExM-1" }),
                    },
                    KnownDeviceModels.ManufacturerFiorentini)
        {
            AddDeviceModule(KnownSoftwareModules.C10)
            .AddDeviceModule(KnownSoftwareModules.F10);
            KeyC = "30313233343536373839414243444546";
            KeyGarante = "30313233343536370000000000000000";
            User0 = "0";
            User0Password = new byte[] { 0x30, 0x30, 0x30, 0x30, 0x30, 0x31 };
            UseWakeUpDurationMinutes(5);
            UseCommunicationTestAfterWritingDelaySeconds(3);

            BaudRates = new int[] { 9600 };

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            VolumeIntegerDigits = 7;
            VolumeFractionDigits = 1;
        }
    }
}