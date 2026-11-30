using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.BL.WorkOrder;
using RETIAMM.BL.Security;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using System.ComponentModel;
using RETIAMM.Common.Observable;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.IValue;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common.Devices;

namespace RETIAMM.BL.Devices
{
    public class BLDevice : DeviceBase
    {
        public BLDevice(IWorkOrder parent, IDeviceModel model)
            : base(parent, model)
        {
        }
    }
}
