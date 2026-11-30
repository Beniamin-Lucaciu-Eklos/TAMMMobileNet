using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device
{
    public class DeviceAttachEventArgs : EventArgs
    {
        public DeviceAttachEventArgs(IDevice device)
        {
            Device = device;
        }

        public IDevice Device { get; protected set; }
    }
}
