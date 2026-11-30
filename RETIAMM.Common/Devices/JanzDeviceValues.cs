using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Devices
{
    public class JanzDeviceValues : IJanzDeviceValues
    {
        public JanzDeviceValues(IDeviceValues parent)
        {
            Initialize(parent);
        }

        private void Initialize(IDeviceValues parent)
        {
            RawGRPSParameters = parent.AddDeviceValue<object>("RawGRPSParameters");
        }

        public IDeviceValue<object> RawGRPSParameters { get; protected set; }
    }
}