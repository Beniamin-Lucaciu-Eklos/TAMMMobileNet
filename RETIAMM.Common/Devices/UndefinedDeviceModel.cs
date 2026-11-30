using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Devices
{
    public class UndefinedDeviceModel : DeviceModel
    {
        public UndefinedDeviceModel()
            : base(Manufacturer.UNDEFINED, DeviceModelNames.UNDEFINED, PROTValues.UNDEFINED, ProtocolVersions.UNDEFINED, ModelType.Unknown, CommunicationProfile.Undefined,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[]
                    {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                    },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { }
                    )
        {
        }
    }
}