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
    internal class FiorentiniExplorerMiniDeviceModel : DeviceModel
    {
        public FiorentiniExplorerMiniDeviceModel()
            : base(Manufacturer.FIORENTINI, DeviceModelNames.FIORENTINI_EXPLORER_MINI, PROTValues.CTR, ProtocolVersions.CTR_V2_PF, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    new CcaCiaAssociations[] { },
                    KnownDeviceModels.ManufacturerFiorentini)
        {          
        }
    }
}