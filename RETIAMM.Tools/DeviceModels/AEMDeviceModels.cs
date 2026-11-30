using RETIAMM.Common.Devices;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Tools.DeviceModels
{
    public class AEMEUS2169DeviceModel : DeviceModel
    {
        public AEMEUS2169DeviceModel()
             : base(Manufacturer.AEM, DeviceModelNames.AEMEUS2169, PROTValues.DLMS, ProtocolVersions.UNDEFINED, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerAEM)
        {
        }
    }

    public class AEMEUS169DeviceModel : DeviceModel
    {
        public AEMEUS169DeviceModel()
             : base(Manufacturer.AEM, DeviceModelNames.AEMEUS169, PROTValues.DLMS, ProtocolVersions.UNDEFINED, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { }, 
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerAEM)
        {
        }
    }

    public class AEMEUSGSMDeviceModel : DeviceModel
    {
        public AEMEUSGSMDeviceModel()
             : base(Manufacturer.AEM, DeviceModelNames.AEMEUSGSM, PROTValues.DLMS, ProtocolVersions.UNDEFINED, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerAEM)
        {
        }
    }
}
