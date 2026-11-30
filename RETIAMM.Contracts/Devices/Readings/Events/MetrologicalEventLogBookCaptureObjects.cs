using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.Devices.Readings.Events
{
    public abstract class MetrologicalEventLogBookCaptureObjects : EventCaptureObjects
    {
        public MetrologicalEventLogBookCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }

        public override DeviceEvent ToDeviceEvent()
        {
            throw new NotImplementedException();
        }
    }
}
