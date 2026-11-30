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
    internal class FastGeniusDeviceModel : DeviceModel
    {
        public FastGeniusDeviceModel()
            : base(Manufacturer.FAST, DeviceModelNames.FAST_GENIUS, PROTValues.CTR, ProtocolVersions.CTR_V8, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.KEYS_FOR_AUTHENTICATION,
                        ModelParam.PDR,
                        ModelParam.CLASS,
                        ModelParam.DISCO,
                        ModelParam.FW_UPDATE,
                        ModelParam.CLOCK,
                        ModelParam.TZONE,
                        ModelParam.BATTERY,
                        ModelParam.BATTERY_CHANGE,
                        ModelParam.BATTERY_CHANGE_FIORENTINI_HM,
                        ModelParam.AUTO_DLS,
                        ModelParam.SAC_IP,
                        ModelParam.SAC_PORT,
                        ModelParam.CLIENT1,
                        ModelParam.CLIENT2,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        ModelParam.SN_ANCORR,
                        ModelParam.PIN,
                        ModelParam.VB,
                        ModelParam.VE,
                        ModelParam.QB_H,
                        ModelParam.P,
                        ModelParam.T,
                        ModelParam.CTR_ALL_PAR,
                        ModelParam.METROLOGICAL_LOGBOOK,
                        ModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE,
                        ModelParam.METROLOGICAL_LOGBOOK_PROFILE_ENTRIES,
                        ModelParam.METROLOGICAL_LOGBOOK_RESET,
                        ModelParam.GAS_HOD,
                        ModelParam.WAKE_UP1,
                        ModelParam.SAC_COMM_TEST,
                        ModelParam.ENABLE_SAC_COMMUNICATION,
                        ModelParam.TRACE_QB_H,
                        ModelParam.TRACE_P_H,
                        ModelParam.TRACE_T_H,
                        ModelParam.UNITS_STATUS,
                        ModelParam.CURRENT_DIAGNOSTIC,
                        ModelParam.TRACE_QB_H,
                        ModelParam.TRACE_P_H,
                        ModelParam.TRACE_T_H,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.PDR),
                        new UIModelParamInfo(UIModelParam.DISCO_CTR),
                        new UIModelParamInfo(UIModelParam.FW),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.TZONE),
                        new UIModelParamInfo(UIModelParam.VB),
                        new UIModelParamInfo(UIModelParam.VE),
                        new UIModelParamInfo(UIModelParam.GAS_HOD),
                        new UIModelParamInfo(UIModelParam.QB_H),
                        new UIModelParamInfo(UIModelParam.P),
                        new UIModelParamInfo(UIModelParam.P_H),
                        new UIModelParamInfo(UIModelParam.T),
                       //temporary removed new UIModelParamInfo(UIModelParam.SIGILLO_HW_SWITCH11_FIORENTINI_EXPLORER_PLUS),
                       //temporary removed new UIModelParamInfo(UIModelParam.SIGILLO_HW_SWITCH11_FIORENTINI_EXPLORER_MINI),
                        new UIModelParamInfo(UIModelParam.BATTERY_M2_CTR),
                        new UIModelParamInfo(UIModelParam.BATTERY_M4_CTR),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_CTR),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_ENTRIES_IN_USE),
                        new UIModelParamInfo(UIModelParam.METROLOGICAL_LOGBOOK_RESET),
                        new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                        new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_FIORENTINI_HM),
                        new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                        new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTIC_CTR),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.TEL),
                        new UIModelParamInfo(UIModelParam.CLIENT1),
                        new UIModelParamInfo(UIModelParam.CLIENT2),
                        new UIModelParamInfo(UIModelParam.TRACE_QB_H),
                        new UIModelParamInfo(UIModelParam.TRACE_P_H),
                        new UIModelParamInfo(UIModelParam.TRACE_T_H),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_CTR,
                        SequenceModelParam.SEQUENCE_INSTALLATION_CTR,
                        SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_CTR,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_CTR,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_CTR,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_CTR,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.CommunicationTest,
                        DeviceActivityCauses.DataReadings,
                        //temporary removed DeviceActivityCauses.FirmwareUpdate,
                        DeviceActivityCauses.ResetCurrentDiagnostics,
                        DeviceActivityCauses.BatteryChange,
                        //temporary removed DeviceActivityCauses.AdvancedSettings,
                    },
                    new Calibro[]
                    {
                        Calibro.G10,
                        Calibro.G16,
                        Calibro.G25,
                    },
                    new CcaCiaAssociations[]
                    {
                         new CcaCiaAssociations("0000", new string[] { "GENDL", "GENSL" }),
                    },
                    KnownDeviceModels.ManufacturerFiorentini)
        {
            AddDeviceModule(KnownSoftwareModules.C10)
            .UseCommunicationTestAfterWritingDelaySeconds(60)
            .UseWakeUpDurationMinutes(5);

            KeyC = "42424242424242424242424242424242";
            User0 = "0";
            User0Password = new byte[] { 0x30, 0x30, 0x30, 0x30, 0x30, 0x31 };
            BaudRates = new int[] { 9600 };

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