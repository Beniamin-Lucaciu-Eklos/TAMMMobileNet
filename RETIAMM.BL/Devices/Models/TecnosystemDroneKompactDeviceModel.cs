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
    internal class TecnosystemDroneKompactDeviceModel : DeviceModel
    {
        public TecnosystemDroneKompactDeviceModel()
            : base(Manufacturer.TECNOSYSTEM, DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT, PROTValues.ENIGMA, ProtocolVersions.UNDEFINED, ModelType.Unknown, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.ENIGMA_DRONE_KOMPACT,
                        ModelParam.LDN,
                        //ModelParam.DISCO,
                        ModelParam.PIN,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        ModelParam.BATTERY_0,
                        ModelParam.WAKE_UP1,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.FW),
                        new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.WAKE_UP1),
                        new UIModelParamInfo(UIModelParam.ENIGMA_DRONE_KOMPACT),
                        new UIModelParamInfo(UIModelParam.DISCO_ENIGMA),
                        new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                        new UIModelParamInfo(UIModelParam.DEVICE_LOGIN_PASSWORD)
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_ENIGMA,
                        SequenceModelParam.SEQUENCE_INSTALLATION_ENIGMA,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DRONE_KOMPACT,
                        SequenceModelParam.SEQUENCE_POSTCARD_SMS_ENIGMA,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        //DeviceActivityCauses.CommunicationManagement,
                        DeviceActivityCauses.RealTime,
                        DeviceActivityCauses.PostcardSMS,
                        DeviceActivityCauses.ModemDiagnosticsRealTime,
                        DeviceActivityCauses.AdvancedSettings,
                        DeviceActivityCauses.FirmwareUpdate,
                    },
                    new Calibro[]
                    {
                    },
                    new string[] { })
        {
            AddDeviceModule(KnownSoftwareModules.FDK);

            KeepZveiAlive = true;
            ZveiAliveIntervalMsecs = 10000;
            User0Password = KnownDeviceModels.DroneKompactUser0Password.ToByteArrayWithZerosIfNull();

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            KeepPhysicalLayerOpened = true;
            KeepConnectionOpened = true;
        }
    }
}