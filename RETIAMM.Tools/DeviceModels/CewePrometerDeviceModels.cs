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

namespace RETIAMM.Tools.DeviceModels
{
    internal class CewePrometerV1DeviceModel : DeviceModel
    {
        public CewePrometerV1DeviceModel()
            : base(Manufacturer.CEWE, DeviceModelNames.CEWE_PROMETER_V1, PROTValues.IEC21, ProtocolVersions.UNDEFINED, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerCewe)
        {
        }
    }

    internal class CewePrometerV2DeviceModel : DeviceModel
    {
        public CewePrometerV2DeviceModel()
            : base(Manufacturer.CEWE, DeviceModelNames.CEWE_PROMETER_V2, PROTValues.IEC21, ProtocolVersions.UNDEFINED, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerCewe)
        {
        }
    }
}
