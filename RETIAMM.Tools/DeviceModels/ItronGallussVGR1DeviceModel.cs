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
    internal class ItronGallussVGR1DeviceModel : DeviceModel
    {
        public ItronGallussVGR1DeviceModel()
            : base(Manufacturer.ITRON, DeviceModelNames.Itron_Galluss_VGR1, PROTValues.DLMS, ProtocolVersions.DLMS_LLSCP_ITRON_GALLUS, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerItron)
        {         
        }
    }
}