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
    internal class MetersitDomusNextGSMDeviceModel : DeviceModel
    {
        public MetersitDomusNextGSMDeviceModel()
            : base(Manufacturer.METERSIT, DeviceModelNames.METERSIT_DOMUSNEXT_GSM_IEC, PROTValues.IEC21, ProtocolVersions.UNDEFINED, ModelType.GdM, CommunicationProfile.PM1,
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
