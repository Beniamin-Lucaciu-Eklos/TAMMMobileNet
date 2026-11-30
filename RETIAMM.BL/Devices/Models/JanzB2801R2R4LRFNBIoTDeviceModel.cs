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
    internal class JanzB2801R2R4LRFNBIoTDeviceModel : JanzC3801R4LRFNBIoTDeviceModel
    {
        public JanzB2801R2R4LRFNBIoTDeviceModel() 
            : base()
        {
            Name = DeviceModelNames.JANZ_B2801R2R4LRF_NBIOT;

            DeviceModules.Clear();
            this.AddDeviceModule(KnownSoftwareModules.EBT);
        }

    }
}