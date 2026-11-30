using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device
{
    interface IDeviceAttachService
    {
        event EventHandler<DeviceAttachEventArgs> DeviceAttached;
        IDevice Device { get; }
    }
}
