using RETIAMM.Contracts.Devices;
using System.IO.Ports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Common;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Tools.DeviceModels
{
    internal class TecnosystemNextDeviceModel : DeviceModel
    {
        public TecnosystemNextDeviceModel()
            : base(Manufacturer.TECNOSYSTEM, DeviceModelNames.TECNOSYSTEM_NEXT, PROTValues.ENIGMA, ProtocolVersions.UNDEFINED, ModelType.Unknown, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    new string[] { })
        {
        }
    }
}