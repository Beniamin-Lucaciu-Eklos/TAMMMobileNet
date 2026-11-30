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

namespace RETIAMM.Tools.DeviceModels
{
    internal class FiorentiniExplorerMiniDLDeviceModel : DeviceModel
    {
        public FiorentiniExplorerMiniDLDeviceModel()
            : base(Manufacturer.FIORENTINI, DeviceModelNames.FIORENTINI_EXPLORER_MINIDL, PROTValues.MODBUS, ProtocolVersions.UNDEFINED, ModelType.DataLogger, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerFiorentini)
        {
        }
    }
}