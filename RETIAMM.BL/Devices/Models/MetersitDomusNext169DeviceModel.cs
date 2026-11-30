using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.BL.Devices.Models
{
    internal class MetersitDomusNext169DeviceModel : DeviceModel
    {
        public MetersitDomusNext169DeviceModel()
            : base(Manufacturer.METERSIT, DeviceModelNames.METERSIT_DOMUSNEXT_169_IEC, PROTValues.IEC21, ProtocolVersions.UNDEFINED, ModelType.GdM, CommunicationProfile.PM1,
                    new ModelParam[]
                    {
                        ModelParam.SN,
                        ModelParam.PDR,
                        ModelParam.CLOCK,
                        ModelParam.AUTO_DLS,
                        ModelParam.VB,
                        ModelParam.VE,
                        ModelParam.VALVE_STATE,
                        ModelParam.VALVE_REMOTE_DISCONNECT,
                        ModelParam.VALVE_REMOTE_RECONNECT,
                        ModelParam.FW_M,
                        ModelParam.FW_NM,
                        ModelParam.UNITS_STATUS,
                        ModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        ModelParam.UNITS_STATUS_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                        ModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                        ModelParam.PM1_CHANNEL_PLAN,
                        ModelParam.PM1_WAKE_UP1,
                        ModelParam.RADIO_MODULE,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.PDR),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.TZONE_FOR_DLS),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.VB),
                        new UIModelParamInfo(UIModelParam.VE),
                        new UIModelParamInfo(UIModelParam.VALVE_STATE),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_DISCONNECT),
                        new UIModelParamInfo(UIModelParam.VALVE_REMOTE_RECONNECT),
                        new UIModelParamInfo(UIModelParam.FW_M),
                        new UIModelParamInfo(UIModelParam.FW_NM),
                        new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.RADIO_MODULE),
                        new UIModelParamInfo(UIModelParam.PM1_CHANNEL),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_INSTALLATION_METERSIT_IEC,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METERSIT_IEC,
                        SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METERSIT_IEC,
                        SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METERSIT_IEC,
                        SequenceModelParam.SEQUENCE_CLONE_DEVICE_METERSIT_IEC,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METERSIT_IEC,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.ValveConfiguration,
                        DeviceActivityCauses.ValveStateManagement,
                        DeviceActivityCauses.AdvancedSettings,
                    },
                    new Calibro[]
                    {
                        Calibro.G4,
                        Calibro.G6,
                        Calibro.G10,
                        Calibro.G16,
                        Calibro.G25,
                    },
                    KnownDeviceModels.ManufacturerMetersit)
        {
            AddDeviceModule(KnownSoftwareModules.DIM);
            BaudRates = new int[] { 9600 };
            KeepConnectionOpened = true;

            KeepZveiAlive = true;
            ZveiAliveIntervalMsecs = 3000;

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 3;
        }
    }
}
