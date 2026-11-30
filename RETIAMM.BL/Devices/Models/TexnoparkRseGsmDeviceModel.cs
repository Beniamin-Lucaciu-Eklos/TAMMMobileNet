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

namespace RETIAMM.BL.Devices.Models
{
    internal class TexnoparkRseGsmDeviceModel : SamgasRseGsmFw500AndLatestDeviceModel
    {
        public TexnoparkRseGsmDeviceModel()
        {
            SupportVersioning = false;
            _supportedParams.Remove(ModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            ManufacturerDescription = Manufacturer.TEXNOPARK;
            Name = DeviceModelNames.TEXNOPARK_RSE_GSM;
            Manufacturers.Add(KnownDeviceModels.ManufacturerTexnopark);
            ModelVersion = DeviceModelVersions.UNDEFINED;
        }
    }
}