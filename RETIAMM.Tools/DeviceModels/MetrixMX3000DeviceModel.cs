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
    internal class MetrixMX3000DeviceModel : DeviceModel
    {
        public MetrixMX3000DeviceModel()
            :base(Manufacturer.ELGAS, DeviceModelNames.Metrix_MX3000, PROTValues.CTR, ProtocolVersions.CTR_V8, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    new CcaCiaAssociations[] { },
                    KnownDeviceModels.ManufacturerMeterItalia)
        {
        }
    }
}
