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
    internal class ItronRF1sVGDeviceModel : DeviceModel
    {
        public ItronRF1sVGDeviceModel()
            : base(Manufacturer.ITRON, DeviceModelNames.ITRON_RF1_SVG, PROTValues.DLMS, ProtocolVersions.DLMS_LLSCP_ITRON_GALLUS, ModelType.GdM, CommunicationProfile.PP4,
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