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
    internal class CPLConcordiaF4DeviceModel : DeviceModel
    {
        public CPLConcordiaF4DeviceModel()
            : base(Manufacturer.CPLCONCORDIA, DeviceModelNames.CPL_CONCORDIA_F4, PROTValues.CTR, ProtocolVersions.CTR_V8, ModelType.GdM, CommunicationProfile.PP4,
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