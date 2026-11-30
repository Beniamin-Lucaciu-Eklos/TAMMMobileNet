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
    internal class FiorentiniExplorerPlusDeviceModel : DeviceModel
    {
        public FiorentiniExplorerPlusDeviceModel()
            : base(Manufacturer.FIORENTINI, DeviceModelNames.FIORENTINI_EXPLORER_PLUS, PROTValues.CTR, ProtocolVersions.CTR_V2_PF, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                     new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[]
                    {
                        Calibro.G40,
                    },
                    new CcaCiaAssociations[]
                    {
                        new CcaCiaAssociations("ExP4", new string[] { "ExP-4" }),
                        new CcaCiaAssociations(string.Empty, new string[] { "ExP-4" }),
                    },
                    KnownDeviceModels.ManufacturerFiorentini)
        {           
        }
    }
}