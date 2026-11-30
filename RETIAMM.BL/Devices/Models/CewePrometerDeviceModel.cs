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
    internal class CewePrometerDeviceModel : DeviceModel
    {
        public CewePrometerDeviceModel()
            : base(Manufacturer.CEWE, DeviceModelNames.CEWE_PROMETER, PROTValues.IEC21, ProtocolVersions.UNDEFINED, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[]
                    {
                        ModelParam.SN,
                        ModelParam.CLOCK,
                    },
                    new UIModelParamInfo[]
                    {
                        new UIModelParamInfo(UIModelParam.SN),
                        new UIModelParamInfo(UIModelParam.CLOCK),
                    },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_INSTALLATION_CEWE_PROMETER_IEC,
                    },
                    new DeviceActivityCauses[]
                    {
                        DeviceActivityCauses.ReadDiagnostics,
                        DeviceActivityCauses.Installation,
                    },
                    new Calibro[]
                    {
                    },
                    KnownDeviceModels.ManufacturerCewe)
        {
            AddDeviceModule(KnownSoftwareModules.DIM);
            BaudRates = new int[] { 9600 };
            KeepConnectionOpened = true;

            KeepZveiAlive = false;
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
