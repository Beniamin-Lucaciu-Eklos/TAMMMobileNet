using RETIAMM.Common;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Tools.DeviceModels
{
    internal class FiorentiniExplorerMiniEVCDDeviceModel : FiorentiniExplorerMiniDLDeviceModel
    {
        public FiorentiniExplorerMiniEVCDDeviceModel() : base()
        {
            Name = DeviceModelNames.FIORENTINI_EXPLORER_MINIEVCD;
        }
    }
}