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
    internal class SamgasRse169BaseDeviceModel : DeviceModel
    {
        public SamgasRse169BaseDeviceModel()
            : base(Manufacturer.SAMGAS, DeviceModelNames.SAMGAS_RSE_169, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS, ModelType.GdM, CommunicationProfile.PM1,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    new string[] { KnownDeviceModels.ManufacturerSamgas, KnownDeviceModels.ManufacturerFiorentini })
        {            
        }
    }

    internal class SamgasRse169FwDigicomDeviceModel : SamgasRse169BaseDeviceModel
    {
        public SamgasRse169FwDigicomDeviceModel() : base()
        {
            SupportVersioning = false;
            ModelVersion = DeviceModelVersions.DIGICOM;
        }
    }

    internal class SamgasRse169FiorentiniFwBaseDeviceModel : SamgasRse169BaseDeviceModel
    {
        public SamgasRse169FiorentiniFwBaseDeviceModel() : base()
        {
            SupportVersioning = false;
        }
    }

    internal class SamgasRse169Fw400DeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw400DeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW400;
        }
    }

    internal class SamgasRse169Fw401DeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw401DeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW401;
        }
    }

    internal class SamgasRse169Fw402DeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw402DeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW402;
        }
    }

    internal class SamgasRse169Fw601OrLatestDeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw601OrLatestDeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW601OrLatest;
        }
    }

}