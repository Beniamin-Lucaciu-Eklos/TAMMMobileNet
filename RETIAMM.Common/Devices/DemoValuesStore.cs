using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Devices
{
    public abstract class DemoValuesStore
    {
        public DemoValuesStore()
        {
            Values = new DeviceValues(null);
        }

        public IDeviceValues Values { get; private set; }

        public abstract void AcknowledgeReading(IDeviceValues valuesForReading);

        public abstract void AcknowledgeWriting(IDeviceValues valuesForWriting);
    }
}
