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
    internal class JanzC3801R4LRFNBIoTDeviceModel : DeviceModel
    {
        public JanzC3801R4LRFNBIoTDeviceModel()
            : base(Manufacturer.JANZ, DeviceModelNames.JANZ_C3801R4LRF_NBIOT, PROTValues.DLMS, ProtocolVersions.DLMS_LLSCP_JANZ, ModelType.GdM, CommunicationProfile.NBIoT,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerJanz)
        {
        }
    }
}