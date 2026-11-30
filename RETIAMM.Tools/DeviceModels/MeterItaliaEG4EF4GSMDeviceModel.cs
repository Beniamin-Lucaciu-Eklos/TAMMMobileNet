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
    internal class MeterItaliaEG4EF4GsmDeviceModel : DeviceModel
    {
        public MeterItaliaEG4EF4GsmDeviceModel()
            : base(Manufacturer.METERITALIA, DeviceModelNames.METERITALIA_EG4EF4_GSM, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS_METERITALIA, ModelType.GdM, CommunicationProfile.PP4,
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