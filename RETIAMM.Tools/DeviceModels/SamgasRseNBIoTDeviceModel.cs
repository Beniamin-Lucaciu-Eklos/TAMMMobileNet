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
    internal class SamgasRseNBIoTDeviceModel : DeviceModel
    {
        public SamgasRseNBIoTDeviceModel()
            : base(Manufacturer.SAMGAS, DeviceModelNames.SAMGAS_RSE_NBIOT, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    new string[] { KnownDeviceModels.ManufacturerSamgas, KnownDeviceModels.ManufacturerFiorentini })
        {
        }
    }
}