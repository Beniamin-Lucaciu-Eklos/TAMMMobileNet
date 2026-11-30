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
    internal class SamgasRseGsmBaseDeviceModel : DeviceModel
    {
        public SamgasRseGsmBaseDeviceModel()
            : base(Manufacturer.SAMGAS, DeviceModelNames.SAMGAS_RSE_GSM, PROTValues.DLMS, ProtocolVersions.DLMS_UNITS, ModelType.GdM, CommunicationProfile.PP4,
                    new ModelParam[] { },
                    new UIModelParamInfo[] { },
                    new SequenceModelParam[] { },
                    new DeviceActivityCauses[] { },
                    new Calibro[] { },
                    new string[] { KnownDeviceModels.ManufacturerSamgas, KnownDeviceModels.ManufacturerFiorentini })
        {         
        }
    }

    internal class SamgasRseGsmFwDigicomDeviceModel : SamgasRseGsmBaseDeviceModel
    {
        public SamgasRseGsmFwDigicomDeviceModel() : base()
        {
            SupportVersioning = false;
            ModelVersion = DeviceModelVersions.DIGICOM;
        }
    }

    internal class SamgasRseGsmFiorentiniFwBaseDeviceModel : SamgasRseGsmBaseDeviceModel
    {
        public SamgasRseGsmFiorentiniFwBaseDeviceModel() : base()
        {
            SupportVersioning = false;
        }
    }

    internal class SamgasRseGsmFw301DeviceModel : SamgasRseGsmFiorentiniFwBaseDeviceModel
    {
        public SamgasRseGsmFw301DeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW301;

        }
    }

    internal class SamgasRseGsmFw302DeviceModel : SamgasRseGsmFiorentiniFwBaseDeviceModel
    {
        public SamgasRseGsmFw302DeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW302;
        }
    }

    internal class SamgasRseGsmFw500AndLatestDeviceModel : SamgasRseGsmFiorentiniFwBaseDeviceModel
    {
        public SamgasRseGsmFw500AndLatestDeviceModel() : base()
        {
            ModelVersion = DeviceModelVersions.FW500OrLatest;
        }
    }

}