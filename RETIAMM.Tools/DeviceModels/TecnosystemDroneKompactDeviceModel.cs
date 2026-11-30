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
    internal class TecnosystemDroneKompactDeviceModel : DeviceModel
    {
        public TecnosystemDroneKompactDeviceModel()
            : base(Manufacturer.TECNOSYSTEM, DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT, PROTValues.ENIGMA, ProtocolVersions.UNDEFINED, ModelType.Unknown, CommunicationProfile.PP4,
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