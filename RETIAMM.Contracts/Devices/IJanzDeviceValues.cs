using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.Devices
{
    public interface IJanzDeviceValues
    {
        IDeviceValue<object> RawGRPSParameters { get; }
    }
}
