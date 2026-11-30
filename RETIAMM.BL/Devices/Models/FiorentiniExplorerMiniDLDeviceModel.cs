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
    internal class FiorentiniExplorerMiniDLDeviceModel : DeviceModel
    {
        public FiorentiniExplorerMiniDLDeviceModel()
            : base(Manufacturer.FIORENTINI, DeviceModelNames.FIORENTINI_EXPLORER_MINIDL, PROTValues.MODBUS, ProtocolVersions.UNDEFINED, ModelType.DataLogger, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.SN,
                        ModelParam.CLOCK,
                        ModelParam.MINIDL,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                        new UIModelParamInfo(UIModelParam.AUTO_DLS),
                        new UIModelParamInfo(UIModelParam.GAS_HOD),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                        new UIModelParamInfo(UIModelParam.MINIDL),
                        new UIModelParamInfo(UIModelParam.FW_H),
                        new UIModelParamInfo(UIModelParam.FW_H_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.FW_L),
                        new UIModelParamInfo(UIModelParam.FW_L_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_MINI),
                    },
                    new SequenceModelParam[]
                    {

                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        DeviceActivityCauses.DataReadings,
                        DeviceActivityCauses.FirmwareUpdate,
                        DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.CommunicationTest,
                        DeviceActivityCauses.BatteryChange,
                        DeviceActivityCauses.AdvancedSettings,
                    },
                    new Calibro[]
                    {
                    },
                    KnownDeviceModels.ManufacturerFiorentini)
        {
            AddDeviceModule(KnownSoftwareModules.FDL);
            UseWakeUpDurationMinutes(5);
            UseCommunicationTestAfterWritingDelaySeconds(30);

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