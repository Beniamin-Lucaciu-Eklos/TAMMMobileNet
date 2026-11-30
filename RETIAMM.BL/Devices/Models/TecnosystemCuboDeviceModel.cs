using RETIAMM.Common;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Models
{
    internal class TecnosystemCuboDeviceModel : FiorentiniExplorerPlusDeviceModel
    {
        public TecnosystemCuboDeviceModel() 
            : base()
        {
            Name = DeviceModelNames.TECNOSYSTEM_CUBO;
            ManufacturerDescription = Manufacturer.TECNOSYSTEM;
        }
        
    }
}