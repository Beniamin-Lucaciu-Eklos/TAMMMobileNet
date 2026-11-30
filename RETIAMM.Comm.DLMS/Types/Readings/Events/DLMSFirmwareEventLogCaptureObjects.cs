using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public abstract class DLMSFirmwareEventLogCaptureObjects : DLMSEventLogCaptureObjectsBase
    {
        public string MetrologicalFirmwareVersion { get; protected set; }
        public string NonMetrologicalFirmwareVersion { get; protected set; }

        public DLMSFirmwareEventLogCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }
    }
}
