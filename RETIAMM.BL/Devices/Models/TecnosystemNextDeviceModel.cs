using RETIAMM.Contracts.Devices;
using System.IO.Ports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Common;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.BL.Devices.Models
{
    internal class TecnosystemNextDeviceModel : DeviceModel
    {
        public TecnosystemNextDeviceModel()
            : base(Manufacturer.TECNOSYSTEM, DeviceModelNames.TECNOSYSTEM_NEXT, PROTValues.ENIGMA, ProtocolVersions.UNDEFINED, ModelType.Unknown, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.ENIGMA_NEXT,
                        ModelParam.LDN,
                        //ModelParam.DISCO,
                        ModelParam.PIN,
                        ModelParam.APN,
                        ModelParam.APN_USN,
                        ModelParam.APN_PWD,
                        //ModelParam.BATTERY_0,
                        //ModelParam.BATTERY_1,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        //new UIModelParamInfo(UIModelParam.CLOCK),
                        //new UIModelParamInfo(UIModelParam.TZONE),
                        //new UIModelParamInfo(UIModelParam.DISCO_ENIGMA),
                        new UIModelParamInfo(UIModelParam.PIN),
                        new UIModelParamInfo(UIModelParam.APN),
                        new UIModelParamInfo(UIModelParam.APN_USN),
                        new UIModelParamInfo(UIModelParam.APN_PWD),
                        new UIModelParamInfo(UIModelParam.ENIGMA_NEXT)
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_ENIGMA,
                        SequenceModelParam.SEQUENCE_INSTALLATION_ENIGMA,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                        //DeviceActivityCauses.CommunicationManagement,
                        //DeviceActivityCauses.RealTime,
                    },
                    new Calibro[]
                    {
                    },
                    new string[] { })
        {
            AddDeviceModule(KnownSoftwareModules.FIP)
            .AddDeviceModule(KnownSoftwareModules.DIP);

            if (RETIAMMDebug.DEBUG_ZVEI_ALIVE)
            {
                KeepZveiAlive = true;
                ZveiAliveIntervalMsecs = RETIAMMDebug.DebugZveiAliveIntervalMsecs;
            }

            KeepPhysicalLayerOpened = true;
            KeepConnectionOpened = true;
            Handshake = Handshake.RequestToSend;
        }
    }
}