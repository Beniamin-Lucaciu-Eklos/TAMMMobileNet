using DBEnum;
using RETIAMM.Common;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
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
    internal class TecnosystemPitagoraDeviceModel : DeviceModel
    {
        public TecnosystemPitagoraDeviceModel()
            : base(Manufacturer.TECNOSYSTEM, DeviceModelNames.TECNOSYSTEM_PITAGORA, PROTValues.CTR, ProtocolVersions.CTR_V8_TS, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.SN_ANCORR,
                        ModelParam.SN_CCODE,
                        ModelParam.SN_ANCONT,
                        ModelParam.PDR,
                        ModelParam.CLASS,
                        ModelParam.CLOCK,
                        ModelParam.AUTO_DLS,
                        ModelParam.TZONE,
                        ModelParam.GAS_HOD,
                        ModelParam.CTR_ALL_PAR,
                        ModelParam.UNITS_STATUS,
                        ModelParam.CHANGE_UNITS_STATUS,
                        ModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_MAINTENANCE,
                        ModelParam.UNITS_STATUS_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        ModelParam.CURRENT_DIAGNOSTIC,
                        ModelParam.WAKE_UP1,
                        ModelParam.CLIENT1,
                        ModelParam.CLIENT2,
                        ModelParam.BATTERY,
                        ModelParam.BATTERY_CHANGE,
                        ModelParam.BATTERY_CHANGE_TECNOSYSTEM_PITAGORA,
                        ModelParam.VB,
                        ModelParam.VM,
                        ModelParam.VME,
                        ModelParam.QM_H,
                        ModelParam.QB_H,
                        ModelParam.P,
                        ModelParam.P_H,
                        ModelParam.T,
                        ModelParam.T_H,
                        ModelParam.TRACE_P_H,
                        ModelParam.TRACE_QB_H,
                        ModelParam.TRACE_QM_H,
                        ModelParam.TRACE_T_H,
                        ModelParam.SAC_COMM_TEST,
                        ModelParam.MDM_SAC_COMM_TEST_RESULT,
                        ModelParam.ENABLE_SAC_COMMUNICATION,
                        ModelParam.GSM_SIGNAL_DBM,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        ModelParam.PIN_NULL_IS_0000,
                        ModelParam.METROLOGICAL_LOGBOOK,
                        ModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE,
                        ModelParam.METROLOGICAL_LOGBOOK_PROFILE_ENTRIES,
                        ModelParam.METROLOGICAL_LOGBOOK_RESET,
                        ModelParam.FW_UPDATE,

                        ModelParam.CO2,
                        ModelParam.H2,
                        ModelParam.PCS,
                        ModelParam.DGas,
                        ModelParam.PULSE_WEIGHT_VM,
                        ModelParam.SIZE_CONT,

                     },
                     new UIModelParamInfo[]
                     {
                         new UIModelParamInfo(UIModelParam.SN),
                         new UIModelParamInfo(UIModelParam.SN_CONT),
                         new UIModelParamInfo(UIModelParam.PDR),
                         new UIModelParamInfo(UIModelParam.CLOCK),
                         new UIModelParamInfo(UIModelParam.AUTO_DLS),
                         new UIModelParamInfo(UIModelParam.TZONE),
                         new UIModelParamInfo(UIModelParam.GAS_HOD),
                         new UIModelParamInfo(UIModelParam.FW),
                         new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                         new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_CTR),
                         new UIModelParamInfo(UIModelParam.WAKE_UP1),
                         new UIModelParamInfo(UIModelParam.BATTERY_M1_CTR),
                         new UIModelParamInfo(UIModelParam.BATTERY_M4_CTR),
                         new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_TECNOSYSTEM_PITAGORA),
                         new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_CTR),
                         new UIModelParamInfo(UIModelParam.VM),
                         new UIModelParamInfo(UIModelParam.VB),
                         new UIModelParamInfo(UIModelParam.VM_S),
                         new UIModelParamInfo(UIModelParam.VB_S),
                         new UIModelParamInfo(UIModelParam.VME),
                         new UIModelParamInfo(UIModelParam.QM_H),
                         new UIModelParamInfo(UIModelParam.QB_H),
                         new UIModelParamInfo(UIModelParam.P),
                         new UIModelParamInfo(UIModelParam.P_H),
                         new UIModelParamInfo(UIModelParam.T),
                         new UIModelParamInfo(UIModelParam.T_H),
                         new UIModelParamInfo(UIModelParam.TRACE_P_H),
                         new UIModelParamInfo(UIModelParam.TRACE_QB_H),
                         new UIModelParamInfo(UIModelParam.TRACE_QM_H),
                         new UIModelParamInfo(UIModelParam.TRACE_T_H),
                         new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                         new UIModelParamInfo(UIModelParam.SAC_IP),
                         new UIModelParamInfo(UIModelParam.SAC_PORT),
                         new UIModelParamInfo(UIModelParam.TEL),
                         new UIModelParamInfo(UIModelParam.CLIENT1),
                         new UIModelParamInfo(UIModelParam.CLIENT2),
                         new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                         new UIModelParamInfo(UIModelParam.PIN),
                         new UIModelParamInfo(UIModelParam.APN),
                         new UIModelParamInfo(UIModelParam.APN_USN),
                         new UIModelParamInfo(UIModelParam.APN_PWD),
                         new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK),
                         new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_CTR),
                         new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE),
                         new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_RESET),
                         new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                         new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION),
                         new UIModelParamInfo(UIModelParam.SIGILLO_HW_TASTO_PROG_TECNOSYSTEM_PITAGORA),
                         new UIModelParamInfo(UIModelParam.GSM_SIGNAL_DB_INSTANT),

                         new UIModelParamInfo(UIModelParam.PULSE_WEIGHT_VM),
                         new UIModelParamInfo(UIModelParam.SIZE_CONT),
                         new UIModelParamInfo(UIModelParam.CO2_CTR),
                         new UIModelParamInfo(UIModelParam.H2_CTR),
                         new UIModelParamInfo(UIModelParam.PCS_CTR),
                         new UIModelParamInfo(UIModelParam.DGAS_CTR),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_CTR,
                        SequenceModelParam.SEQUENCE_INSTALLATION_CTR,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_CTR,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_START_CTR,
                        SequenceModelParam.POSTSEQUENCE_COMMUNICATION_TEST_VERIFY_SAC_CONNECTIONS,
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
                        //DeviceActivityCauses.FirmwareUpdate, // in attesa di rilascio Kyklos
                        DeviceActivityCauses.ResetCurrentDiagnostics,
                        DeviceActivityCauses.BatteryChange,
                        DeviceActivityCauses.AdvancedSettings,
                        DeviceActivityCauses.VolumesAlignment,
                    },
                    DBEnum<Calibro>.GetConstants().Where(x => x.MaxFlow() >= Calibro.G10.MaxFlow()),
                    new CcaCiaAssociations[]
                    {
                        new CcaCiaAssociations(string.Empty, new string[] { "PITAG" }),
                    },
                    KnownDeviceModels.ManufacturerFiorentini)
        {
            AddDeviceModule(KnownSoftwareModules.C10)
            .AddDeviceModule(KnownSoftwareModules.F10)
            .AddDeviceModule(KnownSoftwareModules.TPT);

            KeyC = "5445434E4F53595354454D47524F5550";
            User0 = "0";
            User0Password = new byte[] { 0x30, 0x30, 0x30, 0x30, 0x30, 0x31 };
            UseCommunicationTestAfterWritingDelaySeconds(10);

            BaudRates = new int[] { 9600 };

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            VolumeIntegerDigits = 8;
            VolumeFractionDigits = 1;
        }
    }
}
