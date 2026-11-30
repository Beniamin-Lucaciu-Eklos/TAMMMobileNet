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
    internal class DigicomGatewayDeviceModel : DeviceModel
    {
        public DigicomGatewayDeviceModel()
            : base(Manufacturer.DIGICOM, DeviceModelNames.DIGICOM_GATEWAY, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS, ModelType.Gateway, CommunicationProfile.PP4,
                    new ModelParam[] { }, 
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { }, 
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    KnownDeviceModels.ManufacturerDigicom)
        {       
        }
    }
}