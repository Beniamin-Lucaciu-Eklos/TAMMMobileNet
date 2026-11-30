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
    internal class MetersitDomusNext169DeviceModel : DeviceModel
    {
        public MetersitDomusNext169DeviceModel()
            : base(Manufacturer.METERSIT, DeviceModelNames.METERSIT_DOMUSNEXT_169_IEC, PROTValues.IEC21, ProtocolVersions.UNDEFINED, ModelType.GdM, CommunicationProfile.PM1,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerMetersit)
        {
        }
    }
}
