using RETIAMM.Common;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Tools.DeviceModels
{
    internal class Terranova169DeviceModel : DeviceModel
    {
        public Terranova169DeviceModel()
            : base(Manufacturer.TERRANOVA, DeviceModelNames.TERRANOVA_169, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS, ModelType.GdM, CommunicationProfile.PM1, new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerTerranova)
        {
        }
    }
}